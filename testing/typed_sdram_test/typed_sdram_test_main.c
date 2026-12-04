/* NSH built-in board verification utility for external FMC SDRAM:
 *   - info              : mallinfo() heap summary & live memory window status
 *   - memtest [size_mb] : 32-bit addr-XOR + D-Cache flush/invalidate, walking
 *                         1/0 & byte-lane (LDQM/UDQM), unaligned 16/32-bit,
 *                         and sequential write/read/memcpy bandwidth (MB/s)
 *   - dma               : SDRAM aligned/unaligned os_dma mapping & optional
 *                         live SDMMC LBA 0 -> SDRAM DMA coherency check
 *
 * Strictly zero vendor HAL headers, zero parent-relative includes, zero bare
 * void* interfaces, and zero large stack arrays.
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

#define SDRAM_EXT_BASE_MIN     UINT32_C(0xC0000000)
#define SDRAM_EXT_BASE_END     UINT64_C(0xE0000000)
#define SDRAM_DEFAULT_TEST_MB  16u
#define SDRAM_MAX_TEST_MB      256u
#define SDRAM_HEADROOM_BYTES   (UINT32_C(512) * 1024u)
#define SDRAM_DMA_ALLOC_BYTES  (UINT32_C(1024) * 1024u)
#define SDRAM_SECTOR_BYTES     512u
#define SDRAM_CANARY_BYTE      0xA5u
#define SDRAM_CANARY_FRONT     67u   /* 64 + 3: neither 32B nor 4B aligned */
#define SDRAM_CANARY_REAR      61u   /* 67 + 512 + 61 = 640 (32B multiple) */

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

static const os_memory_window *find_external_sdram_window(void)
{
  const os_memory_topology *topo = os_dma_get_memory_topology();
  const os_memory_window *windows = NULL;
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
      if (windows[i].cpu_base >= SDRAM_EXT_BASE_MIN &&
          (uint64_t)windows[i].cpu_base + (uint64_t)windows[i].size <=
              SDRAM_EXT_BASE_END &&
          windows[i].size > 0u)
        {
          return &windows[i];
        }
    }

  return NULL;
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
  printf("Usage: typed_sdram_test <info | memtest [size_mb] | dma>\n");
  printf("  info              Show NuttX heap stats and live memory windows\n");
  printf("  memtest [size_mb] Run SDRAM integrity & bandwidth test (default %u MB)\n",
         (unsigned int)SDRAM_DEFAULT_TEST_MB);
  printf("  dma               Verify SDRAM DMA mappings and optional SDMMC->SDRAM DMA\n");
}

static int cmd_info(void)
{
  struct mallinfo mi = mallinfo();
  const os_memory_topology *topo = os_dma_get_memory_topology();
  const os_memory_window *windows = NULL;
  uint32_t win_count = 0u;
  uint32_t dev_count;
  uint32_t i;

  printf("=== Typed SDRAM & Heap Info ===\n");
  printf("  Heap total (arena)   : %d bytes (%d KB)\n",
         mi.arena, mi.arena / 1024);
  printf("  Heap used (uordblks) : %d bytes (%d KB)\n",
         mi.uordblks, mi.uordblks / 1024);
  printf("  Heap free (fordblks) : %d bytes (%d KB)\n",
         mi.fordblks, mi.fordblks / 1024);
  printf("  Max free (mxordblk)  : %d bytes (%d KB)\n",
         mi.mxordblk, mi.mxordblk / 1024);
  printf("  Free chunks          : %d\n", mi.ordblks);

  if (topo != NULL && topo->windows != NULL && topo->window_count > 0u)
    {
      windows = topo->windows;
      win_count = topo->window_count;
      printf("  Topology source      : live os_dma topology (%lu windows)\n",
             (unsigned long)win_count);
    }
  else
    {
      windows = os_platform_memory_windows(&win_count);
      printf("  Topology source      : platform DTB windows (%lu windows)\n",
             (unsigned long)win_count);
    }

  if (windows != NULL)
    {
      for (i = 0u; i < win_count; i++)
        {
          const os_memory_window *w = &windows[i];
          bool is_ext = (w->cpu_base >= SDRAM_EXT_BASE_MIN &&
                         (uint64_t)w->cpu_base < SDRAM_EXT_BASE_END);

          printf("  Window[%lu] %-12s base=0x%08lx size=%lu KB cache=%-4s line=%uB masters=0x%08lx%s\n",
                 (unsigned long)i,
                 w->name != NULL ? w->name : "?",
                 (unsigned long)w->cpu_base,
                 (unsigned long)(w->size / 1024u),
                 cache_policy_label(w->cache_policy),
                 (unsigned int)w->cache_line_bytes,
                 (unsigned long)w->master_mask,
                 is_ext ? "  [EXT-SDRAM]" : "");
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
  struct mallinfo mi = mallinfo();
  uint32_t size_mb = SDRAM_DEFAULT_TEST_MB;
  size_t bytes;
  size_t word_count;
  uint8_t *buf;
  uintptr_t base;
  volatile uint32_t *words;
  size_t i;
  uint32_t bit;
  uint64_t t0;
  uint64_t dt_ns;
  uint64_t mbps_x100;
  volatile uint32_t read_sink = 0u;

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
    }
  else
    {
      uint32_t avail_bytes = (mi.mxordblk > (int)SDRAM_HEADROOM_BYTES) ?
          (uint32_t)(mi.mxordblk - (int)SDRAM_HEADROOM_BYTES) : 0u;
      uint32_t avail_mb = avail_bytes >> 20;

      if (avail_mb > 0u && avail_mb < size_mb)
        {
          size_mb = avail_mb;
        }
    }

  bytes = (size_t)size_mb * 1024u * 1024u;
  buf = (uint8_t *)memalign(32u, bytes);
  if (buf == NULL)
    {
      printf("[FAIL] memalign(32, %lu MB) returned NULL (mxordblk=%d)\n",
             (unsigned long)size_mb, mi.mxordblk);
      return 1;
    }

  base = (uintptr_t)buf;
  if (base < SDRAM_EXT_BASE_MIN ||
      (uint64_t)base + (uint64_t)bytes > SDRAM_EXT_BASE_END)
    {
      printf("[FAIL] Buffer 0x%08lx (%lu MB) is NOT in external SDRAM (0xC0000000+)\n",
             (unsigned long)base, (unsigned long)size_mb);
      free(buf);
      return 1;
    }

  printf("=== Typed SDRAM Memtest (%lu MB at 0x%08lx) ===\n",
         (unsigned long)size_mb, (unsigned long)base);

  words = (volatile uint32_t *)(uintptr_t)buf;
  word_count = bytes / sizeof(uint32_t);

  /* 1. Full 32-bit address-XOR coverage + D-Cache Clean/Invalidate + verify */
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
          free(buf);
          return 1;
        }
    }

  printf("  [PASS] Step 1: 32-bit addr-XOR (%lu MB, D-Cache flushed & invalidated)\n",
         (unsigned long)size_mb);

  /* 2. Walking 1/0 bits & 8-bit/16-bit/32-bit byte-lane (LDQM/UDQM) test */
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
          free(buf);
          return 1;
        }
    }

  /* Byte-lane write test (LDQM / UDQM) on 4 KB slice */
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
            free(buf);
            return 1;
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
            free(buf);
            return 1;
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
            free(buf);
            return 1;
          }
      }
  }

  printf("  [PASS] Step 2: Walking 1/0 & 8/16/32-bit byte-lane masks (LDQM/UDQM)\n");

  /* 3. Unaligned 16-bit and 32-bit read/write verification (proves Normal MPU) */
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
            free(buf);
            return 1;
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
            free(buf);
            return 1;
          }
      }
  }

  printf("  [PASS] Step 3: Unaligned 16/32-bit accesses (Normal MPU active)\n");

  /* 4. Sequential Write / Sequential Read / memcpy Bandwidth */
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

  free(buf);
  printf("[PASS] SDRAM memtest complete\n");
  return 0;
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
  const os_memory_window *win = find_external_sdram_window();
  uint8_t master_id = 0u;
  uint8_t *buf;
  uint8_t *aligned_buf;
  uint8_t *unaligned_arena;
  uint8_t *unaligned_ptr;
  os_dma_mapping map = OS_DMA_MAPPING_NONE;
  os_dma_mapping_info info;
  os_result res;
  uint32_t bit;

  printf("=== Typed SDRAM DMA & Cache Coherency Test ===\n");

  if (win == NULL)
    {
      printf("[FAIL] No external SDRAM memory window (0xC0000000+) in active topology\n");
      return 1;
    }

  printf("  SDRAM Window : %s base=0x%08lx size=%lu MB cache=%s line=%uB masters=0x%08lx\n",
         win->name != NULL ? win->name : "?",
         (unsigned long)win->cpu_base,
         (unsigned long)(win->size >> 20),
         cache_policy_label(win->cache_policy),
         (unsigned int)win->cache_line_bytes,
         (unsigned long)win->master_mask);

  for (bit = 2u; bit < 64u; bit++)
    {
      if ((win->master_mask & (UINT64_C(1) << bit)) != 0u)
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

  /* Allocate 1 MB (> 320 KB AXI SRAM) to guarantee placement in external SDRAM */
  buf = (uint8_t *)memalign(32u, SDRAM_DMA_ALLOC_BYTES);
  if (buf == NULL)
    {
      printf("[FAIL] memalign(32, 1 MB) failed\n");
      return 1;
    }

  if ((uintptr_t)buf < win->cpu_base ||
      (uintptr_t)buf + SDRAM_DMA_ALLOC_BYTES > win->cpu_base + win->size)
    {
      printf("[FAIL] Allocation 0x%08lx did not land in SDRAM window 0x%08lx\n",
             (unsigned long)(uintptr_t)buf, (unsigned long)win->cpu_base);
      free(buf);
      return 1;
    }

  aligned_buf = buf;
  unaligned_arena = buf + 4096u;
  unaligned_ptr = unaligned_arena + SDRAM_CANARY_FRONT;

  /* 1. Aligned 32B SDRAM TX & RX zero-copy DMA mapping check */
  memset(aligned_buf, 0x3Cu, SDRAM_SECTOR_BYTES);
  res = os_dma_prepare_tx(master_id, aligned_buf, SDRAM_SECTOR_BYTES,
                          32u, false, &map);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_dma_prepare_tx(aligned SDRAM, master=%u) code=%u\n",
             (unsigned int)master_id, (unsigned int)res.code);
      free(buf);
      return 1;
    }

  memset(&info, 0, sizeof(info));
  res = os_dma_mapping_get_info(map, &info);
  (void)os_dma_mapping_complete(map, SDRAM_SECTOR_BYTES, true);
  (void)os_dma_mapping_release(map);
  if (res.code != OS_OK || info.bounced ||
      info.bus_addr != (uintptr_t)aligned_buf)
    {
      printf("[FAIL] Aligned TX info unexpected (code=%u bounced=%u bus=0x%08lx)\n",
             (unsigned int)res.code, (unsigned int)info.bounced,
             (unsigned long)info.bus_addr);
      free(buf);
      return 1;
    }

  res = os_dma_prepare_rx(master_id, aligned_buf, SDRAM_SECTOR_BYTES,
                          32u, false, &map);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_dma_prepare_rx(aligned SDRAM, master=%u) code=%u\n",
             (unsigned int)master_id, (unsigned int)res.code);
      free(buf);
      return 1;
    }

  memset(&info, 0, sizeof(info));
  res = os_dma_mapping_get_info(map, &info);
  (void)os_dma_mapping_complete(map, SDRAM_SECTOR_BYTES, true);
  (void)os_dma_mapping_release(map);
  if (res.code != OS_OK || info.bounced ||
      info.bus_addr != (uintptr_t)aligned_buf)
    {
      printf("[FAIL] Aligned RX info unexpected (code=%u bounced=%u bus=0x%08lx)\n",
             (unsigned int)res.code, (unsigned int)info.bounced,
             (unsigned long)info.bus_addr);
      free(buf);
      return 1;
    }

  printf("  [PASS] Step 1: 32B-aligned SDRAM (0x%08lx) TX/RX zero-copy DMA mapped (master=%u)\n",
         (unsigned long)(uintptr_t)aligned_buf, (unsigned int)master_id);

  /* 2. Unaligned SDRAM (+3 mod 4) TX & RX bounce mapping & canary preservation */
  memset(unaligned_arena, SDRAM_CANARY_BYTE,
         SDRAM_CANARY_FRONT + SDRAM_SECTOR_BYTES + SDRAM_CANARY_REAR);
  memset(unaligned_ptr, 0x5Au, SDRAM_SECTOR_BYTES);

  res = os_dma_prepare_tx(master_id, unaligned_ptr, SDRAM_SECTOR_BYTES,
                          32u, true, &map);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_dma_prepare_tx(unaligned SDRAM) code=%u\n",
             (unsigned int)res.code);
      free(buf);
      return 1;
    }

  memset(&info, 0, sizeof(info));
  (void)os_dma_mapping_get_info(map, &info);
  (void)os_dma_mapping_complete(map, SDRAM_SECTOR_BYTES, true);
  (void)os_dma_mapping_release(map);

  res = os_dma_prepare_rx(master_id, unaligned_ptr, SDRAM_SECTOR_BYTES,
                          32u, true, &map);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_dma_prepare_rx(unaligned SDRAM) code=%u\n",
             (unsigned int)res.code);
      free(buf);
      return 1;
    }

  memset(&info, 0, sizeof(info));
  res = os_dma_mapping_get_info(map, &info);
  (void)os_dma_mapping_complete(map, SDRAM_SECTOR_BYTES, true);
  (void)os_dma_mapping_release(map);
  if (res.code != OS_OK ||
      (win->cache_line_bytes > 0u && !info.bounced) ||
      !verify_canaries(unaligned_arena))
    {
      printf("[FAIL] Unaligned RX check failed (code=%u bounced=%u canaries=%s)\n",
             (unsigned int)res.code, (unsigned int)info.bounced,
             verify_canaries(unaligned_arena) ? "ok" : "corrupted");
      free(buf);
      return 1;
    }

  printf("  [PASS] Step 2: Unaligned SDRAM (0x%08lx) RX bounce=%s, canaries intact\n",
         (unsigned long)(uintptr_t)unaligned_ptr,
         info.bounced ? "yes" : "no");

  /* 3. Live SDMMC LBA 0 -> SDRAM DMA vs AXI SRAM reference */
#if defined(CONFIG_OS_BLOCK) && defined(OS_ALIAS_SDCARD)
  {
    bool suspended_am = false;
    os_block blk = { 0u };

    memset(&g_am_info, 0, sizeof(g_am_info));
    if (os_block_automount_get_info(&g_am_info).code == OS_OK &&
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
                free(buf);
                return 1;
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
                free(buf);
                return 1;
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

  free(buf);
  printf("[PASS] SDRAM DMA coherency test complete\n");
  return 0;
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
