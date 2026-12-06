/* NSH built-in board verification utility for external FMC SDRAM (Path B):
 *   - info                         : KRN_HEAP (axi_heap) mallinfo(), OS multi-domain
 *                                    heaps (os_dma_get_heap_info), and live Table-1
 *                                    /memory-windows status
 *   - memtest [size_mb] [res_mb]   : Path B runtime takeover lifecycle:
 *                                    discover FMC_SDRAM1 -> optional reserved-prefix
 *                                    canaries -> os_dma_register_heap("sdram_heap") ->
 *                                    os_dma_alloc_from_heap() -> integrity/cache/width/
 *                                    unaligned/bandwidth benchmarks -> verify prefix
 *                                    canaries -> os_dma_free() -> os_dma_unregister_heap()
 *   - dma                          : Path B register -> alloc -> aligned/unaligned
 *                                    os_dma mapping & optional live SDMMC LBA 0 ->
 *                                    SDRAM DMA coherency check -> free -> unregister
 *
 * Strictly zero vendor HAL headers, zero parent-relative includes, zero bare
 * void* interfaces, zero hardcoded SDRAM addresses/sizes, and zero large stack arrays.
 */
#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/dma.h>
#include <nuttx/typed/platform.h>
#include <nuttx/typed/types.h>
#ifdef CONFIG_OS_BLOCK
#  include <nuttx/typed/block.h>
#endif

#include <inttypes.h>
#include <malloc.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#define SDRAM_WINDOW_NAME      "FMC_SDRAM1"
#define SDRAM_WINDOW_PREFIX    "FMC_SDRAM"
#define SDRAM_HEAP_NAME        "sdram_heap"
#define SDRAM_DEFAULT_TEST_MB  16u
#define SDRAM_MAX_TEST_MB      256u
#define SDRAM_HEADROOM_BYTES   (UINT32_C(512) * 1024u)
#define SDRAM_DMA_ALLOC_BYTES  (UINT32_C(1024) * 1024u)
#define SDRAM_SECTOR_BYTES     512u
#define SDRAM_CANARY_BYTE      0xA5u
#define SDRAM_CANARY_FRONT     67u   /* 64 + 3: neither 32B nor 4B aligned */
#define SDRAM_CANARY_REAR      61u   /* 67 + 512 + 61 = 640 (32B multiple) */
#define SDRAM_RESERVE_MAGIC    UINT32_C(0x4E414F54) /* "NAOT" */

#if defined(CONFIG_OS_BLOCK) && defined(OS_ALIAS_SDCARD)
OS_CACHE_ALIGNED(32)
static uint8_t g_axi_sector[SDRAM_SECTOR_BYTES];
static os_block_automount_info g_am_info;
#endif

static const char *cache_policy_label(uint8_t policy)
{
  switch (policy)
    {
      case OS_CACHE_POLICY_WRITE_BACK:    return "WBWA";
      case OS_CACHE_POLICY_WRITE_THROUGH: return "WT";
      case OS_CACHE_POLICY_NONE:          return "NONE";
      default:                            return "UNKNOWN";
    }
}

static const char *access_label(uint8_t access)
{
  bool r = (access & OS_MEMORY_ACCESS_READ) != 0u;
  bool w = (access & OS_MEMORY_ACCESS_WRITE) != 0u;
  bool x = (access & OS_MEMORY_ACCESS_EXECUTE) != 0u;

  if (r && w && x) return "RWX";
  if (r && w)      return "RW";
  if (r && x)      return "RX";
  if (r)           return "R";
  if (w)           return "W";
  return "NONE";
}

static const char *dev_state_label(os_device_state st)
{
  switch (st)
    {
      case OS_DEVICE_STATE_UNPROBED: return "UNPROBED";
      case OS_DEVICE_STATE_READY:    return "READY";
      case OS_DEVICE_STATE_FAILED:   return "FAILED";
      default:                       return "UNKNOWN";
    }
}

static void sdram_cache_clean(uintptr_t addr, size_t len)
{
  const os_memory_topology *topo = os_dma_get_memory_topology();

  if (topo == NULL || topo->cache_ops == NULL || len == 0u)
    {
      return;
    }

  if (topo->cache_ops->clean != NULL)
    {
      topo->cache_ops->clean(addr, len);
    }
}

static void sdram_cache_flush_invalidate(uintptr_t addr, size_t len)
{
  const os_memory_topology *topo = os_dma_get_memory_topology();

  if (topo == NULL || topo->cache_ops == NULL || len == 0u)
    {
      return;
    }

  if (topo->cache_ops->clean != NULL)
    {
      topo->cache_ops->clean(addr, len);
    }

  if (topo->cache_ops->invalidate != NULL)
    {
      topo->cache_ops->invalidate(addr, len);
    }
}

static void sdram_cache_invalidate(uintptr_t addr, size_t len)
{
  const os_memory_topology *topo = os_dma_get_memory_topology();

  if (topo == NULL || topo->cache_ops == NULL || len == 0u)
    {
      return;
    }

  if (topo->cache_ops->invalidate != NULL)
    {
      topo->cache_ops->invalidate(addr, len);
    }
}

static const os_memory_window *find_sdram_window(void)
{
  const os_memory_topology *topo = os_dma_get_memory_topology();
  const os_memory_window *windows = NULL;
  const os_memory_window *prefix_match = NULL;
  uint32_t count = 0u;
  uint32_t i;

  if (topo != NULL && topo->windows != NULL && topo->window_count > 0u)
    {
      windows = topo->windows;
      count = topo->window_count;
    }
  else
    {
      windows = os_platform_memory_windows(&count);
    }

  if (windows == NULL)
    {
      return NULL;
    }

  for (i = 0u; i < count; i++)
    {
      const os_memory_window *w = &windows[i];

      if (w->name == NULL || w->size == 0u)
        {
          continue;
        }

      if (strcmp(w->name, SDRAM_WINDOW_NAME) == 0)
        {
          return w;
        }

      if (prefix_match == NULL &&
          strncmp(w->name, SDRAM_WINDOW_PREFIX,
                  sizeof(SDRAM_WINDOW_PREFIX) - 1u) == 0)
        {
          prefix_match = w;
        }
    }

  return prefix_match;
}

static bool is_window_mounted_as_heap(const os_memory_window *w)
{
  uint32_t heap_count = os_dma_heap_count();
  uint32_t i;

  if (w == NULL || w->size == 0u)
    {
      return false;
    }

  for (i = 0u; i < heap_count; i++)
    {
      os_dma_heap_info hinfo;

      memset(&hinfo, 0, sizeof(hinfo));
      if (os_dma_get_heap_info(i, &hinfo, NULL, 0u).code == OS_OK &&
          hinfo.total_bytes > 0u)
        {
          if (hinfo.cpu_base >= w->cpu_base &&
              (uint64_t)hinfo.cpu_base < (uint64_t)w->cpu_base + (uint64_t)w->size)
            {
              return true;
            }
        }
    }

  return false;
}

/* Derive SDRAM heap master_mask dynamically from Table 1 & primary (pref=0) heap
 * so specialized small-SRAM-only masters (such as ETH and BDMA) stay isolated.
 */
static uint64_t compute_sdram_heap_master_mask(const os_memory_window *win)
{
  uint32_t heap_count = os_dma_heap_count();
  uint64_t primary_mask = 0u;
  uint32_t i;

  for (i = 0u; i < heap_count; i++)
    {
      os_dma_heap_info hinfo;

      memset(&hinfo, 0, sizeof(hinfo));
      if (os_dma_get_heap_info(i, &hinfo, NULL, 0u).code == OS_OK &&
          hinfo.preference == 0u &&
          hinfo.master_mask != 0u)
        {
          primary_mask |= hinfo.master_mask;
        }
    }

  if (primary_mask != 0u && (win->master_mask & primary_mask) != 0u)
    {
      return win->master_mask & primary_mask;
    }

  return win->master_mask;
}

static uint64_t calc_mbps_x100(size_t bytes, uint64_t dt_ns)
{
  uint64_t dt_us = dt_ns / UINT64_C(1000);
  uint64_t kb = (uint64_t)(bytes / 1024u);

  if (dt_us == 0u)
    {
      dt_us = 1u;
    }

  return (kb * UINT64_C(100000000)) / (dt_us * UINT64_C(1024));
}

static void print_usage(void)
{
  printf("Usage: typed_sdram_test <info | memtest [size_mb] [reserve_mb] | dma>\n");
  printf("  info                         Show KRN_HEAP, OS domain heaps, and Table-1 windows\n");
  printf("  memtest [size_mb] [res_mb]   Path B dynamic takeover, integrity & bandwidth test\n");
  printf("                               (default size=%u MB, reserve=0 MB)\n",
         (unsigned int)SDRAM_DEFAULT_TEST_MB);
  printf("  dma                          Path B register -> SDRAM DMA & SDMMC coherency -> unregister\n");
}

static void fill_reserve_canary_offsets(size_t reserve_bytes, size_t offsets[3])
{
  offsets[0] = 0u;
  offsets[1] = (reserve_bytes / 2u) & ~(size_t)31u;
  offsets[2] = (reserve_bytes - 32u) & ~(size_t)31u;
}

static uint32_t reserve_canary_word(size_t offset)
{
  return SDRAM_RESERVE_MAGIC ^ (uint32_t)offset;
}

static void write_reserve_canaries(uintptr_t base, size_t reserve_bytes)
{
  size_t offsets[3];
  uint32_t i;

  fill_reserve_canary_offsets(reserve_bytes, offsets);
  for (i = 0u; i < 3u; i++)
    {
      volatile uint32_t *word = (volatile uint32_t *)(base + offsets[i]);

      *word = reserve_canary_word(offsets[i]);
      sdram_cache_flush_invalidate(base + offsets[i], 32u);
    }
}

static bool verify_and_clear_reserve_canaries(uintptr_t base, size_t reserve_bytes)
{
  size_t offsets[3];
  bool ok = true;
  uint32_t i;

  fill_reserve_canary_offsets(reserve_bytes, offsets);
  for (i = 0u; i < 3u; i++)
    {
      volatile uint32_t *word = (volatile uint32_t *)(base + offsets[i]);
      uint32_t exp = reserve_canary_word(offsets[i]);
      uint32_t got;

      sdram_cache_invalidate(base + offsets[i], 32u);
      got = *word;
      if (got != exp)
        {
          printf("[FAIL] Reserved prefix canary corrupted at 0x%08lx (exp=0x%08lx got=0x%08lx)\n",
                 (unsigned long)(base + offsets[i]),
                 (unsigned long)exp,
                 (unsigned long)got);
          ok = false;
        }

      *word = 0u;
      sdram_cache_clean(base + offsets[i], 32u);
    }

  return ok;
}

static int cmd_info(void)
{
  struct mallinfo mi = mallinfo();
  const os_memory_topology *topo = os_dma_get_memory_topology();
  const os_memory_window *windows = NULL;
  uint32_t win_count = 0u;
  uint32_t heap_count = os_dma_heap_count();
  uint32_t dev_count;
  uint32_t i;

  printf("=== Typed SDRAM & Multi-Domain Heap Info ===\n");
  printf("  KRN_HEAP (axi_heap):\n");
  printf("    total (arena)      : %d bytes (%d KB)\n",
         mi.arena, mi.arena / 1024);
  printf("    used (uordblks)    : %d bytes (%d KB)\n",
         mi.uordblks, mi.uordblks / 1024);
  printf("    free (fordblks)    : %d bytes (%d KB)\n",
         mi.fordblks, mi.fordblks / 1024);
  printf("    max free (mxordblk): %d bytes (%d KB)\n",
         mi.mxordblk, mi.mxordblk / 1024);
  printf("    free chunks        : %d\n", mi.ordblks);

  printf("  OS Domain Heaps (%lu active):\n", (unsigned long)heap_count);
  for (i = 0u; i < heap_count; i++)
    {
      os_dma_heap_info hinfo;
      char hname[64];

      memset(&hinfo, 0, sizeof(hinfo));
      if (os_dma_get_heap_info(i, &hinfo, hname, sizeof(hname)).code == OS_OK)
        {
          printf("    Heap[%lu] %-12s pref=%u base=0x%08lx total=%lu KB used=%lu KB free=%lu KB max=%lu KB allocs=%lu masters=0x%08" PRIx64 "\n",
                 (unsigned long)i,
                 hinfo.window_name != NULL ? hinfo.window_name : "?",
                 (unsigned int)hinfo.preference,
                 (unsigned long)hinfo.cpu_base,
                 (unsigned long)(hinfo.total_bytes / 1024u),
                 (unsigned long)(hinfo.used_bytes / 1024u),
                 (unsigned long)(hinfo.free_bytes / 1024u),
                 (unsigned long)(hinfo.largest_free_bytes / 1024u),
                 (unsigned long)hinfo.alloc_count,
                 hinfo.master_mask);
        }
    }

  if (topo != NULL && topo->windows != NULL && topo->window_count > 0u)
    {
      windows = topo->windows;
      win_count = topo->window_count;
      printf("  Table-1 Windows      : live os_dma topology (%lu windows)\n",
             (unsigned long)win_count);
    }
  else
    {
      windows = os_platform_memory_windows(&win_count);
      printf("  Table-1 Windows      : platform DTB windows (%lu windows)\n",
             (unsigned long)win_count);
    }

  if (windows != NULL)
    {
      for (i = 0u; i < win_count; i++)
        {
          const os_memory_window *w = &windows[i];
          bool is_sdram = (w->name != NULL &&
                           strncmp(w->name, SDRAM_WINDOW_PREFIX,
                                   sizeof(SDRAM_WINDOW_PREFIX) - 1u) == 0);
          bool mounted = is_window_mounted_as_heap(w);
          const char *tag = "";

          if (is_sdram)
            {
              tag = mounted ? "  [EXT-SDRAM:HEAP]" : "  [EXT-SDRAM:UNMOUNTED/PATH-B]";
            }

          printf("    Window[%lu] %-12s base=0x%08lx size=%lu KB acc=%-4s cache=%-4s line=%uB masters=0x%08" PRIx64 "%s\n",
                 (unsigned long)i,
                 w->name != NULL ? w->name : "?",
                 (unsigned long)w->cpu_base,
                 (unsigned long)(w->size / 1024u),
                 access_label(w->access),
                 cache_policy_label(w->cache_policy),
                 (unsigned int)w->cache_line_bytes,
                 w->master_mask,
                 tag);
        }
    }

  dev_count = os_platform_device_count();
  for (i = 0u; i < dev_count; i++)
    {
      const os_device_desc *d = os_platform_device_at(i);

      if (d != NULL && d->compatible != NULL &&
          strstr(d->compatible, "sdram") != NULL)
        {
          printf("  Device   /dev/typed/%s compat=%s state=%s stage=%u\n",
                 d->name != NULL ? d->name : "?",
                 d->compatible,
                 dev_state_label(d->state),
                 (unsigned int)d->init_level);
        }
    }

  return 0;
}

static int cmd_memtest(int argc, char *argv[])
{
  const os_memory_window *win = find_sdram_window();
  os_dma_heap_desc heap_desc;
  uint32_t size_mb = SDRAM_DEFAULT_TEST_MB;
  uint32_t reserve_mb = 0u;
  bool size_explicit = false;
  size_t reserve_bytes;
  size_t heap_size;
  size_t bytes;
  size_t word_count;
  uint8_t *buf = NULL;
  uintptr_t dma_addr = 0u;
  uintptr_t base;
  volatile uint32_t *words;
  os_result res;
  bool heap_registered = false;
  bool reserve_armed = false;
  size_t i;
  uint32_t bit;
  uint64_t t0;
  uint64_t dt_ns;
  uint64_t mbps_x100;
  volatile uint32_t read_sink = 0u;
  int ret = 1;

  if (win == NULL)
    {
      printf("[FAIL] No %s window found in Table-1 os_dma topology\n",
             SDRAM_WINDOW_NAME);
      return 1;
    }

  if ((win->access & OS_MEMORY_ACCESS_RW) != OS_MEMORY_ACCESS_RW)
    {
      printf("[FAIL] Window %s is not ReadWrite (access=%s)\n",
             win->name, access_label(win->access));
      return 1;
    }

  if (argc >= 3)
    {
      char *endp = NULL;
      unsigned long parsed = strtoul(argv[2], &endp, 10);

      if (endp == argv[2] || *endp != '\0' ||
          parsed < 1ul || parsed > (unsigned long)SDRAM_MAX_TEST_MB)
        {
          printf("[FAIL] Invalid size_mb '%s' (expected 1..%u)\n",
                 argv[2], (unsigned int)SDRAM_MAX_TEST_MB);
          return 1;
        }

      size_mb = (uint32_t)parsed;
      size_explicit = true;
    }

  if (argc >= 4)
    {
      char *endp = NULL;
      unsigned long parsed = strtoul(argv[3], &endp, 10);

      if (endp == argv[3] || *endp != '\0' ||
          parsed > (unsigned long)SDRAM_MAX_TEST_MB)
        {
          printf("[FAIL] Invalid reserve_mb '%s' (expected 0..%u)\n",
                 argv[3], (unsigned int)SDRAM_MAX_TEST_MB);
          return 1;
        }

      reserve_mb = (uint32_t)parsed;
    }

  reserve_bytes = (size_t)reserve_mb * 1024u * 1024u;
  if (reserve_bytes >= win->size ||
      (win->size - reserve_bytes) <= SDRAM_HEADROOM_BYTES)
    {
      printf("[FAIL] reserve_mb=%lu MB leaves insufficient space in %s (%lu MB)\n",
             (unsigned long)reserve_mb,
             win->name,
             (unsigned long)(win->size >> 20));
      return 1;
    }

  heap_size = win->size - reserve_bytes;
  if (!size_explicit)
    {
      uint32_t avail_mb = (uint32_t)((heap_size - SDRAM_HEADROOM_BYTES) >> 20);

      if (avail_mb > 0u && avail_mb < size_mb)
        {
          size_mb = avail_mb;
        }
    }

  bytes = (size_t)size_mb * 1024u * 1024u;
  if (bytes > heap_size)
    {
      printf("[FAIL] Requested test %lu MB exceeds remaining SDRAM heap %lu MB (total=%lu MB, reserve=%lu MB)\n",
             (unsigned long)size_mb,
             (unsigned long)(heap_size >> 20),
             (unsigned long)(win->size >> 20),
             (unsigned long)reserve_mb);
      return 1;
    }

  /* 1. Arm reserved-prefix canaries when simulating Path B NativeAOT prefix */
  if (reserve_bytes > 0u)
    {
      write_reserve_canaries(win->cpu_base, reserve_bytes);
      reserve_armed = true;
    }

  /* 2. Dynamically register [win->cpu_base + reserve_bytes, heap_size) as "sdram_heap" */
  memset(&heap_desc, 0, sizeof(heap_desc));
  heap_desc.name         = SDRAM_HEAP_NAME;
  heap_desc.cpu_base     = win->cpu_base + reserve_bytes;
  heap_desc.dma_base     = win->dma_base + reserve_bytes;
  heap_desc.size         = heap_size;
  heap_desc.master_mask  = compute_sdram_heap_master_mask(win);
  heap_desc.preference   = 1u;
  heap_desc.use_krn_heap = false;

  res = os_dma_register_heap(&heap_desc);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_dma_register_heap(\"%s\", base=0x%08lx, size=%lu MB) failed (code=%u)\n",
             SDRAM_HEAP_NAME,
             (unsigned long)heap_desc.cpu_base,
             (unsigned long)(heap_desc.size >> 20),
             (unsigned int)res.code);
      goto cleanup;
    }

  heap_registered = true;

  /* 3. Allocate test buffer exclusively from dynamically registered "sdram_heap" */
  res = os_dma_alloc_from_heap(SDRAM_HEAP_NAME, bytes, 32u, &buf, &dma_addr);
  if (res.code != OS_OK || buf == NULL)
    {
      printf("[FAIL] os_dma_alloc_from_heap(\"%s\", %lu MB) failed (code=%u)\n",
             SDRAM_HEAP_NAME, (unsigned long)size_mb, (unsigned int)res.code);
      goto cleanup;
    }

  base = (uintptr_t)buf;
  if (base < heap_desc.cpu_base ||
      (uint64_t)base + (uint64_t)bytes >
          (uint64_t)heap_desc.cpu_base + (uint64_t)heap_desc.size)
    {
      printf("[FAIL] Buffer 0x%08lx (%lu MB) outside registered %s [0x%08lx, +0x%08lx)\n",
             (unsigned long)base,
             (unsigned long)size_mb,
             SDRAM_HEAP_NAME,
             (unsigned long)heap_desc.cpu_base,
             (unsigned long)heap_desc.size);
      goto cleanup;
    }

  printf("=== Typed SDRAM Path-B Memtest (%lu MB at 0x%08lx, window=%s, reserve=%lu MB, heap=%s@0x%08lx+%lu MB) ===\n",
         (unsigned long)size_mb,
         (unsigned long)base,
         win->name,
         (unsigned long)reserve_mb,
         SDRAM_HEAP_NAME,
         (unsigned long)heap_desc.cpu_base,
         (unsigned long)(heap_desc.size >> 20));

  words = (volatile uint32_t *)(uintptr_t)buf;
  word_count = bytes / sizeof(uint32_t);

  /* Step 1: Full 32-bit address-XOR coverage + D-Cache Clean/Invalidate + verify */
  for (i = 0u; i < word_count; i++)
    {
      uint32_t addr = (uint32_t)(base + (i * sizeof(uint32_t)));
      words[i] = addr ^ UINT32_C(0xA5A55A5A);
    }

  sdram_cache_flush_invalidate(base, bytes);

  for (i = 0u; i < word_count; i++)
    {
      uint32_t addr = (uint32_t)(base + (i * sizeof(uint32_t)));
      uint32_t exp = addr ^ UINT32_C(0xA5A55A5A);
      uint32_t got = words[i];

      if (got != exp)
        {
          printf("[FAIL] Step 1 (addr-XOR) mismatch at 0x%08lx: exp=0x%08lx got=0x%08lx\n",
                 (unsigned long)addr, (unsigned long)exp, (unsigned long)got);
          goto cleanup;
        }
    }

  printf("  [PASS] Step 1: 32-bit addr-XOR (%lu MB, D-Cache flushed & invalidated)\n",
         (unsigned long)size_mb);

  /* Step 2: Walking 1/0 bits & 8-bit/16-bit/32-bit byte-lane (LDQM/UDQM) test */
  for (bit = 0u; bit < 32u; bit++)
    {
      words[bit] = UINT32_C(1) << bit;
      words[32u + bit] = ~(UINT32_C(1) << bit);
    }

  sdram_cache_flush_invalidate(base, 64u * sizeof(uint32_t));

  for (bit = 0u; bit < 32u; bit++)
    {
      uint32_t exp1 = UINT32_C(1) << bit;
      uint32_t exp0 = ~exp1;

      if (words[bit] != exp1 || words[32u + bit] != exp0)
        {
          printf("[FAIL] Step 2 (walking bit %u): w1=0x%08lx w0=0x%08lx\n",
                 (unsigned int)bit,
                 (unsigned long)words[bit],
                 (unsigned long)words[32u + bit]);
          goto cleanup;
        }
    }

  {
    volatile uint8_t *bptr = (volatile uint8_t *)(uintptr_t)buf;
    volatile uint16_t *hptr = (volatile uint16_t *)(uintptr_t)buf;

    for (i = 0u; i < 1024u; i++)
      {
        words[i] = 0u;
      }

    for (i = 0u; i < 1024u; i++)
      {
        bptr[(i * 4u) + 0u] = 0x11u;
        bptr[(i * 4u) + 1u] = 0x22u;
        bptr[(i * 4u) + 2u] = 0x33u;
        bptr[(i * 4u) + 3u] = 0x44u;
      }

    sdram_cache_flush_invalidate(base, 4096u);

    for (i = 0u; i < 1024u; i++)
      {
        if (words[i] != UINT32_C(0x44332211))
          {
            printf("[FAIL] Step 2 (8-bit lane write) at idx=%lu got=0x%08lx\n",
                   (unsigned long)i, (unsigned long)words[i]);
            goto cleanup;
          }
      }

    for (i = 0u; i < 1024u; i++)
      {
        words[i] = UINT32_C(0xFFFFFFFF);
        bptr[(i * 4u) + (i & 3u)] = 0x00u;
      }

    sdram_cache_flush_invalidate(base, 4096u);

    for (i = 0u; i < 1024u; i++)
      {
        uint32_t exp = ~(UINT32_C(0xFF) << ((i & 3u) * 8u));

        if (words[i] != exp)
          {
            printf("[FAIL] Step 2 (8-bit lane mask) at idx=%lu exp=0x%08lx got=0x%08lx\n",
                   (unsigned long)i, (unsigned long)exp, (unsigned long)words[i]);
            goto cleanup;
          }
      }

    for (i = 0u; i < 1024u; i++)
      {
        words[i] = 0u;
        hptr[(i * 2u) + 0u] = 0x1234u;
        hptr[(i * 2u) + 1u] = 0x5678u;
      }

    sdram_cache_flush_invalidate(base, 4096u);

    for (i = 0u; i < 1024u; i++)
      {
        if (words[i] != UINT32_C(0x56781234))
          {
            printf("[FAIL] Step 2 (16-bit halfword lane) at idx=%lu got=0x%08lx\n",
                   (unsigned long)i, (unsigned long)words[i]);
            goto cleanup;
          }
      }
  }

  printf("  [PASS] Step 2: Walking 1/0 & 8/16/32-bit byte-lane masks (LDQM/UDQM)\n");

  /* Step 3: Unaligned 16-bit and 32-bit read/write verification (proves Normal MPU) */
  {
    typedef uint32_t __attribute__((aligned(1))) unaligned_u32_t;
    typedef uint16_t __attribute__((aligned(1))) unaligned_u16_t;
    uintptr_t slice = base + 4096u;
    uint32_t off;

    memset(buf + 4096u, 0, 64u);
    for (off = 1u; off <= 3u; off++)
      {
        uint32_t pat32 = UINT32_C(0x13572460) + off;
        volatile unaligned_u32_t *u32p =
            (volatile unaligned_u32_t *)(slice + off);
        uint32_t got32;

        *u32p = pat32;
        sdram_cache_flush_invalidate(slice, 64u);
        got32 = *u32p;
        if (got32 != pat32)
          {
            printf("[FAIL] Step 3 (unaligned 32b +%u): exp=0x%08lx got=0x%08lx\n",
                   (unsigned int)off, (unsigned long)pat32, (unsigned long)got32);
            goto cleanup;
          }
      }

    for (off = 1u; off <= 3u; off += 2u)
      {
        uint16_t pat16 = (uint16_t)(0xBEE0u + off);
        volatile unaligned_u16_t *u16p =
            (volatile unaligned_u16_t *)(slice + off);
        uint16_t got16;

        *u16p = pat16;
        sdram_cache_flush_invalidate(slice, 64u);
        got16 = *u16p;
        if (got16 != pat16)
          {
            printf("[FAIL] Step 3 (unaligned 16b +%u): exp=0x%04x got=0x%04x\n",
                   (unsigned int)off, (unsigned int)pat16, (unsigned int)got16);
            goto cleanup;
          }
      }
  }

  printf("  [PASS] Step 3: Unaligned 16/32-bit accesses (Normal MPU active)\n");

  /* Step 4: Sequential Write / Sequential Read / memcpy Bandwidth */
  {
    uint32_t *w32 = (uint32_t *)(uintptr_t)buf;
    size_t half = bytes / 2u;
    uint32_t acc = 0u;

    t0 = os_typed_now_ns();
    for (i = 0u; i < word_count; i++)
      {
        w32[i] = (uint32_t)i;
      }
    sdram_cache_clean(base, bytes);
    dt_ns = os_typed_now_ns() - t0;
    mbps_x100 = calc_mbps_x100(bytes, dt_ns);
    printf("  [BENCH] Seq Write  (%lu MB): %lu.%02lu MB/s\n",
           (unsigned long)size_mb,
           (unsigned long)(mbps_x100 / 100u),
           (unsigned long)(mbps_x100 % 100u));

    sdram_cache_invalidate(base, bytes);
    t0 = os_typed_now_ns();
    for (i = 0u; i < word_count; i++)
      {
        acc ^= w32[i];
      }
    dt_ns = os_typed_now_ns() - t0;
    read_sink = acc;
    (void)read_sink;
    mbps_x100 = calc_mbps_x100(bytes, dt_ns);
    printf("  [BENCH] Seq Read   (%lu MB): %lu.%02lu MB/s\n",
           (unsigned long)size_mb,
           (unsigned long)(mbps_x100 / 100u),
           (unsigned long)(mbps_x100 % 100u));

    sdram_cache_invalidate(base, bytes);
    t0 = os_typed_now_ns();
    memcpy(buf + half, buf, half);
    sdram_cache_clean(base + half, half);
    dt_ns = os_typed_now_ns() - t0;
    mbps_x100 = calc_mbps_x100(half, dt_ns);
    if (half >= (UINT32_C(1) << 20))
      {
        printf("  [BENCH] Memcpy     (%lu MB): %lu.%02lu MB/s\n",
               (unsigned long)(half >> 20),
               (unsigned long)(mbps_x100 / 100u),
               (unsigned long)(mbps_x100 % 100u));
      }
    else
      {
        printf("  [BENCH] Memcpy     (%lu KB): %lu.%02lu MB/s\n",
               (unsigned long)(half >> 10),
               (unsigned long)(mbps_x100 / 100u),
               (unsigned long)(mbps_x100 % 100u));
      }
  }

  /* Step 5: Verify reserved prefix remained 100% untouched */
  if (reserve_armed)
    {
      reserve_armed = false;
      if (!verify_and_clear_reserve_canaries(win->cpu_base, reserve_bytes))
        {
          goto cleanup;
        }

      printf("  [PASS] Step 5: Reserved prefix [0x%08lx, +%lu MB) canaries intact\n",
             (unsigned long)win->cpu_base,
             (unsigned long)reserve_mb);
    }

  ret = 0;

cleanup:
  if (reserve_armed)
    {
      (void)verify_and_clear_reserve_canaries(win->cpu_base, reserve_bytes);
    }

  if (buf != NULL)
    {
      res = os_dma_free(buf);
      if (res.code != OS_OK)
        {
          printf("[FAIL] os_dma_free() failed (code=%u)\n", (unsigned int)res.code);
          ret = 1;
        }
    }

  if (heap_registered)
    {
      res = os_dma_unregister_heap(SDRAM_HEAP_NAME);
      if (res.code != OS_OK)
        {
          printf("[FAIL] os_dma_unregister_heap(\"%s\") failed (code=%u)\n",
                 SDRAM_HEAP_NAME, (unsigned int)res.code);
          ret = 1;
        }
    }

  if (ret == 0)
    {
      printf("[PASS] SDRAM Path-B memtest complete (heap unregistered cleanly)\n");
    }

  return ret;
}

static bool verify_canaries(const uint8_t *arena)
{
  size_t i;

  for (i = 0u; i < SDRAM_CANARY_FRONT; i++)
    {
      if (arena[i] != SDRAM_CANARY_BYTE)
        {
          return false;
        }
    }

  for (i = 0u; i < SDRAM_CANARY_REAR; i++)
    {
      if (arena[SDRAM_CANARY_FRONT + SDRAM_SECTOR_BYTES + i] !=
          SDRAM_CANARY_BYTE)
        {
          return false;
        }
    }

  return true;
}

static int cmd_dma(void)
{
  const os_memory_window *win = find_sdram_window();
  os_dma_heap_desc heap_desc;
  uint8_t master_id = 0u;
  uint8_t *buf = NULL;
  uintptr_t dma_addr = 0u;
  uint8_t *aligned_buf;
  uint8_t *unaligned_arena;
  uint8_t *unaligned_ptr;
  os_dma_mapping map = OS_DMA_MAPPING_NONE;
  os_dma_mapping_info info;
  os_result res;
  bool heap_registered = false;
  uint32_t bit;
  int ret = 1;

  printf("=== Typed SDRAM Path-B DMA & Cache Coherency Test ===\n");

  if (win == NULL)
    {
      printf("[FAIL] No %s window in active Table-1 topology\n",
             SDRAM_WINDOW_NAME);
      return 1;
    }

  if ((win->access & OS_MEMORY_ACCESS_RW) != OS_MEMORY_ACCESS_RW)
    {
      printf("[FAIL] Window %s is not ReadWrite (access=%s)\n",
             win->name, access_label(win->access));
      return 1;
    }

  printf("  SDRAM Window : %s base=0x%08lx size=%lu MB cache=%s line=%uB masters=0x%08" PRIx64 "\n",
         win->name,
         (unsigned long)win->cpu_base,
         (unsigned long)(win->size >> 20),
         cache_policy_label(win->cache_policy),
         (unsigned int)win->cache_line_bytes,
         win->master_mask);

  memset(&heap_desc, 0, sizeof(heap_desc));
  heap_desc.name         = SDRAM_HEAP_NAME;
  heap_desc.cpu_base     = win->cpu_base;
  heap_desc.dma_base     = win->dma_base;
  heap_desc.size         = win->size;
  heap_desc.master_mask  = compute_sdram_heap_master_mask(win);
  heap_desc.preference   = 1u;
  heap_desc.use_krn_heap = false;

  for (bit = 2u; bit < 64u; bit++)
    {
      if ((heap_desc.master_mask & (UINT64_C(1) << bit)) != 0u)
        {
          master_id = (uint8_t)bit;
          break;
        }
    }

  if (master_id == 0u)
    {
      printf("[FAIL] SDRAM window has no DMA bus masters enabled in master_mask\n");
      return 1;
    }

  res = os_dma_register_heap(&heap_desc);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_dma_register_heap(\"%s\") failed (code=%u)\n",
             SDRAM_HEAP_NAME, (unsigned int)res.code);
      return 1;
    }

  heap_registered = true;

  res = os_dma_alloc_from_heap(SDRAM_HEAP_NAME, SDRAM_DMA_ALLOC_BYTES, 32u,
                               &buf, &dma_addr);
  if (res.code != OS_OK || buf == NULL)
    {
      printf("[FAIL] os_dma_alloc_from_heap(\"%s\", 1 MB) failed (code=%u)\n",
             SDRAM_HEAP_NAME, (unsigned int)res.code);
      goto cleanup;
    }

  printf("  Buffer source: %s (cpu=0x%08lx dma=0x%08lx masters=0x%08" PRIx64 ")\n",
         SDRAM_HEAP_NAME,
         (unsigned long)(uintptr_t)buf,
         (unsigned long)dma_addr,
         heap_desc.master_mask);

  if ((uintptr_t)buf < win->cpu_base ||
      (uint64_t)(uintptr_t)buf + (uint64_t)SDRAM_DMA_ALLOC_BYTES >
          (uint64_t)win->cpu_base + (uint64_t)win->size)
    {
      printf("[FAIL] Allocation 0x%08lx did not land in SDRAM window 0x%08lx\n",
             (unsigned long)(uintptr_t)buf, (unsigned long)win->cpu_base);
      goto cleanup;
    }

  aligned_buf = buf;
  unaligned_arena = buf + 4096u;
  unaligned_ptr = unaligned_arena + SDRAM_CANARY_FRONT;

  /* Step 1: Aligned 32B SDRAM TX & RX zero-copy DMA mapping check */
  memset(aligned_buf, 0x3Cu, SDRAM_SECTOR_BYTES);
  res = os_dma_prepare_tx(master_id, aligned_buf, SDRAM_SECTOR_BYTES,
                          32u, false, &map);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_dma_prepare_tx(aligned SDRAM, master=%u) code=%u\n",
             (unsigned int)master_id, (unsigned int)res.code);
      goto cleanup;
    }

  memset(&info, 0, sizeof(info));
  res = os_dma_mapping_get_info(&map, &info);
  (void)os_dma_mapping_complete(&map, SDRAM_SECTOR_BYTES, true);
  (void)os_dma_mapping_release(&map);
  if (res.code != OS_OK || info.bounced ||
      info.bus_addr != dma_addr)
    {
      printf("[FAIL] Aligned TX info unexpected (code=%u bounced=%u bus=0x%08lx exp=0x%08lx)\n",
             (unsigned int)res.code, (unsigned int)info.bounced,
             (unsigned long)info.bus_addr, (unsigned long)dma_addr);
      goto cleanup;
    }

  res = os_dma_prepare_rx(master_id, aligned_buf, SDRAM_SECTOR_BYTES,
                          32u, false, &map);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_dma_prepare_rx(aligned SDRAM, master=%u) code=%u\n",
             (unsigned int)master_id, (unsigned int)res.code);
      goto cleanup;
    }

  memset(&info, 0, sizeof(info));
  res = os_dma_mapping_get_info(&map, &info);
  (void)os_dma_mapping_complete(&map, SDRAM_SECTOR_BYTES, true);
  (void)os_dma_mapping_release(&map);
  if (res.code != OS_OK || info.bounced ||
      info.bus_addr != dma_addr)
    {
      printf("[FAIL] Aligned RX info unexpected (code=%u bounced=%u bus=0x%08lx exp=0x%08lx)\n",
             (unsigned int)res.code, (unsigned int)info.bounced,
             (unsigned long)info.bus_addr, (unsigned long)dma_addr);
      goto cleanup;
    }

  printf("  [PASS] Step 1: 32B-aligned SDRAM (0x%08lx) TX/RX zero-copy DMA mapped (master=%u)\n",
         (unsigned long)(uintptr_t)aligned_buf, (unsigned int)master_id);

  /* Step 2: Unaligned SDRAM (+3 mod 4) TX & RX bounce mapping & canary preservation */
  memset(unaligned_arena, SDRAM_CANARY_BYTE,
         SDRAM_CANARY_FRONT + SDRAM_SECTOR_BYTES + SDRAM_CANARY_REAR);
  memset(unaligned_ptr, 0x5Au, SDRAM_SECTOR_BYTES);

  res = os_dma_prepare_tx(master_id, unaligned_ptr, SDRAM_SECTOR_BYTES,
                          32u, true, &map);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_dma_prepare_tx(unaligned SDRAM) code=%u\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  memset(&info, 0, sizeof(info));
  (void)os_dma_mapping_get_info(&map, &info);
  (void)os_dma_mapping_complete(&map, SDRAM_SECTOR_BYTES, true);
  (void)os_dma_mapping_release(&map);

  res = os_dma_prepare_rx(master_id, unaligned_ptr, SDRAM_SECTOR_BYTES,
                          32u, true, &map);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_dma_prepare_rx(unaligned SDRAM) code=%u\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  memset(&info, 0, sizeof(info));
  res = os_dma_mapping_get_info(&map, &info);
  (void)os_dma_mapping_complete(&map, SDRAM_SECTOR_BYTES, true);
  (void)os_dma_mapping_release(&map);
  if (res.code != OS_OK ||
      (win->cache_line_bytes > 0u && !info.bounced) ||
      !verify_canaries(unaligned_arena))
    {
      printf("[FAIL] Unaligned RX check failed (code=%u bounced=%u canaries=%s)\n",
             (unsigned int)res.code, (unsigned int)info.bounced,
             verify_canaries(unaligned_arena) ? "ok" : "corrupted");
      goto cleanup;
    }

  printf("  [PASS] Step 2: Unaligned SDRAM (0x%08lx) RX bounce=%s, canaries intact\n",
         (unsigned long)(uintptr_t)unaligned_ptr,
         info.bounced ? "yes" : "no");

  /* Step 3: Live SDMMC LBA 0 -> SDRAM DMA vs AXI SRAM reference */
#if defined(CONFIG_OS_BLOCK) && defined(OS_ALIAS_SDCARD)
  {
    bool suspended_am = false;
    os_block blk = { 0u };

    memset(&g_am_info, 0, sizeof(g_am_info));
    if (os_block_automount_get_info_alias(OS_ALIAS_SDCARD,
                                          &g_am_info,
                                          NULL, 0u,
                                          NULL, 0u).code == OS_OK &&
        g_am_info.running && !g_am_info.suspended)
      {
        if (os_block_automount_suspend(OS_ALIAS_SDCARD, false).code == OS_OK)
          {
            suspended_am = true;
          }
      }

    res = os_block_open(OS_ALIAS_SDCARD, &blk);
    if (res.code == OS_OK)
      {
        memset(g_axi_sector, 0xCCu, sizeof(g_axi_sector));
        res = os_block_read(blk, 0u, g_axi_sector, 1u, OS_DEADLINE_MS(3000));
        if (res.code == OS_NO_MEDIA)
          {
            printf("  [SKIP] Step 3: No SD card inserted; skipping live SDMMC->SDRAM read\n");
          }
        else if (res.code != OS_OK)
          {
            printf("  [SKIP] Step 3: SD card LBA 0 read returned code=%u\n",
                   (unsigned int)res.code);
          }
        else
          {
            /* Aligned SDRAM direct IDMA read (pre-dirtied cache lines) */
            memset(aligned_buf, 0x5Au, SDRAM_SECTOR_BYTES);
            res = os_block_read(blk, 0u, aligned_buf, 1u, OS_DEADLINE_MS(3000));
            if (res.code != OS_OK ||
                memcmp(aligned_buf, g_axi_sector, SDRAM_SECTOR_BYTES) != 0)
              {
                printf("[FAIL] Step 3: SDMMC -> aligned SDRAM mismatch (code=%u)\n",
                       (unsigned int)res.code);
                (void)os_block_close(blk, OS_DEADLINE_MS(2000));
                if (suspended_am)
                  {
                    (void)os_block_automount_resume(OS_ALIAS_SDCARD);
                  }
                goto cleanup;
              }

            /* Unaligned SDRAM bounced IDMA read + neighbor canary check */
            memset(unaligned_arena, SDRAM_CANARY_BYTE,
                   SDRAM_CANARY_FRONT + SDRAM_SECTOR_BYTES + SDRAM_CANARY_REAR);
            memset(unaligned_ptr, 0x5Au, SDRAM_SECTOR_BYTES);
            res = os_block_read(blk, 0u, unaligned_ptr, 1u, OS_DEADLINE_MS(3000));
            if (res.code != OS_OK ||
                memcmp(unaligned_ptr, g_axi_sector, SDRAM_SECTOR_BYTES) != 0 ||
                !verify_canaries(unaligned_arena))
              {
                printf("[FAIL] Step 3: SDMMC -> unaligned SDRAM mismatch (code=%u canaries=%s)\n",
                       (unsigned int)res.code,
                       verify_canaries(unaligned_arena) ? "ok" : "corrupted");
                (void)os_block_close(blk, OS_DEADLINE_MS(2000));
                if (suspended_am)
                  {
                    (void)os_block_automount_resume(OS_ALIAS_SDCARD);
                  }
                goto cleanup;
              }

            printf("  [PASS] Step 3: SDMMC LBA 0 -> SDRAM (aligned & unaligned) matches AXI reference\n");
          }

        (void)os_block_close(blk, OS_DEADLINE_MS(2000));
      }
    else
      {
        printf("  [SKIP] Step 3: OS_ALIAS_SDCARD unavailable (code=%u); skipping live SD read\n",
               (unsigned int)res.code);
      }

    if (suspended_am)
      {
        (void)os_block_automount_resume(OS_ALIAS_SDCARD);
      }
  }
#else
  printf("  [SKIP] Step 3: CONFIG_OS_BLOCK / OS_ALIAS_SDCARD not enabled on this build\n");
#endif

  ret = 0;

cleanup:
  if (buf != NULL)
    {
      res = os_dma_free(buf);
      if (res.code != OS_OK)
        {
          printf("[FAIL] os_dma_free() failed (code=%u)\n", (unsigned int)res.code);
          ret = 1;
        }
    }

  if (heap_registered)
    {
      res = os_dma_unregister_heap(SDRAM_HEAP_NAME);
      if (res.code != OS_OK)
        {
          printf("[FAIL] os_dma_unregister_heap(\"%s\") failed (code=%u)\n",
                 SDRAM_HEAP_NAME, (unsigned int)res.code);
          ret = 1;
        }
    }

  if (ret == 0)
    {
      printf("[PASS] SDRAM Path-B DMA coherency test complete (heap unregistered cleanly)\n");
    }

  return ret;
}

int main(int argc, char *argv[])
{
  if (argc < 2)
    {
      print_usage();
      return 1;
    }

  if (strcmp(argv[1], "info") == 0)
    {
      return cmd_info();
    }

  if (strcmp(argv[1], "memtest") == 0)
    {
      return cmd_memtest(argc, argv);
    }

  if (strcmp(argv[1], "dma") == 0)
    {
      return cmd_dma();
    }

  print_usage();
  return 1;
}
