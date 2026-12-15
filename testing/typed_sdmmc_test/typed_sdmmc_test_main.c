/* NSH built-in board verification & multi-threaded VFS test utility for
 * OS_FAMILY_BLOCK and OS_SDMMC (ICS V1.3 H723.SDMMC2 / /dev/sd0).
 *
 * Strictly zero vendor HAL headers, zero parent-relative includes, and
 * zero >=128B stack objects (max frame 96B under -Og, 240B scalar spills under -O0 vs 8192B task stack).
 */
#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/block.h>
#include <nuttx/typed/dma.h>
#include <nuttx/typed/platform.h>
#include <nuttx/typed/types.h>

#include <errno.h>
#include <fcntl.h>
#include <inttypes.h>
#include <limits.h>
#include <pthread.h>
#include <stdbool.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <sys/stat.h>
#include <time.h>
#include <unistd.h>

#define SDMMC_TEST_SECTOR_BYTES  512u
#define SDMMC_TEST_MAX_SECTORS   4u
#define SDMMC_TEST_CANARY_BYTE   0xA5u
#define SDMMC_TEST_CANARY_FRONT  67u   /* 64 + 3: neither 32B nor 4B aligned */
#define SDMMC_TEST_CANARY_REAR   61u   /* 67 + 2048 + 61 = 2176 (64B mult) */
#define SDMMC_TEST_CANARY_CAP \
  (SDMMC_TEST_CANARY_FRONT + \
   (SDMMC_TEST_MAX_SECTORS * SDMMC_TEST_SECTOR_BYTES) + \
   SDMMC_TEST_CANARY_REAR)

#define SDMMC_TEST_DTCM_GUARD    64u   /* 64B front & rear 0xA5 canaries */
#define SDMMC_TEST_DTCM_SECTORS  2u
#define SDMMC_TEST_DTCM_CAP \
  (SDMMC_TEST_DTCM_GUARD + \
   (SDMMC_TEST_DTCM_SECTORS * SDMMC_TEST_SECTOR_BYTES) + \
   SDMMC_TEST_DTCM_GUARD)

#define MT_MAX_THREADS           4u
#define MT_DEFAULT_THREADS       3u
#define MT_DEFAULT_ITERATIONS    8u
#define MT_RECORD_BYTES          1024u /* 2 sectors per worker slot */
#define MT_WORKER_STACK_DEFAULT  8192u
#ifdef PTHREAD_STACK_MIN
#  define MT_WORKER_STACK_BYTES \
  (((size_t)(PTHREAD_STACK_MIN) > (size_t)MT_WORKER_STACK_DEFAULT) \
     ? (size_t)(PTHREAD_STACK_MIN) : (size_t)MT_WORKER_STACK_DEFAULT)
#else
#  define MT_WORKER_STACK_BYTES  ((size_t)MT_WORKER_STACK_DEFAULT)
#endif
#define MT_GUARD_FRONT           67u
#define MT_GUARD_REAR            61u
#define MT_ARENA_BYTES           (MT_GUARD_FRONT + MT_RECORD_BYTES + MT_GUARD_REAR)
#define BENCH_CHUNK_SECTORS      64u   /* 32 KiB zero-copy IDMA burst */
#define BENCH_CHUNK_BYTES        (BENCH_CHUNK_SECTORS * SDMMC_TEST_SECTOR_BYTES)
#define BENCH_DEFAULT_VFS_MB     8u
#define BENCH_DEFAULT_RAW_MB     16u
#define BENCH_MAX_MB             256u

#if defined(__GNUC__) && defined(CONFIG_ARCH_CHIP_STM32H7) && \
    defined(CONFIG_ARMV7M_HAVE_DTCM)
#  define SDMMC_TEST_HAS_DTCM_SECTION 1
#  define SDMMC_TEST_DTCM_LABEL       "DTCM"
#else
#  define SDMMC_TEST_HAS_DTCM_SECTION 0
#  define SDMMC_TEST_DTCM_LABEL       "BSS-fallback"
#endif

/* Deterministic non-zero (1..251) Flash .rodata 512B sector for zero-copy TX */
#define RODATA_BYTE(idx) ((uint8_t)(((((idx) * 73u) + 41u) % 251u) + 1u))
#define RODATA_ROW16(base) \
  RODATA_BYTE((base) +  0u), RODATA_BYTE((base) +  1u), \
  RODATA_BYTE((base) +  2u), RODATA_BYTE((base) +  3u), \
  RODATA_BYTE((base) +  4u), RODATA_BYTE((base) +  5u), \
  RODATA_BYTE((base) +  6u), RODATA_BYTE((base) +  7u), \
  RODATA_BYTE((base) +  8u), RODATA_BYTE((base) +  9u), \
  RODATA_BYTE((base) + 10u), RODATA_BYTE((base) + 11u), \
  RODATA_BYTE((base) + 12u), RODATA_BYTE((base) + 13u), \
  RODATA_BYTE((base) + 14u), RODATA_BYTE((base) + 15u)

OS_CACHE_ALIGNED(64)
static const uint8_t k_rodata_sector[SDMMC_TEST_SECTOR_BYTES] =
{
  RODATA_ROW16(0x000u), RODATA_ROW16(0x010u),
  RODATA_ROW16(0x020u), RODATA_ROW16(0x030u),
  RODATA_ROW16(0x040u), RODATA_ROW16(0x050u),
  RODATA_ROW16(0x060u), RODATA_ROW16(0x070u),
  RODATA_ROW16(0x080u), RODATA_ROW16(0x090u),
  RODATA_ROW16(0x0A0u), RODATA_ROW16(0x0B0u),
  RODATA_ROW16(0x0C0u), RODATA_ROW16(0x0D0u),
  RODATA_ROW16(0x0E0u), RODATA_ROW16(0x0F0u),
  RODATA_ROW16(0x100u), RODATA_ROW16(0x110u),
  RODATA_ROW16(0x120u), RODATA_ROW16(0x130u),
  RODATA_ROW16(0x140u), RODATA_ROW16(0x150u),
  RODATA_ROW16(0x160u), RODATA_ROW16(0x170u),
  RODATA_ROW16(0x180u), RODATA_ROW16(0x190u),
  RODATA_ROW16(0x1A0u), RODATA_ROW16(0x1B0u),
  RODATA_ROW16(0x1C0u), RODATA_ROW16(0x1D0u),
  RODATA_ROW16(0x1E0u), RODATA_ROW16(0x1F0u)
};

typedef struct raw_cmd_args
{
  const char *dev_path;
  uint64_t    read_lba;
  uint64_t    write_lba;
  uint32_t    sectors;
  uint32_t    threads;
  uint32_t    iterations;
  bool        do_write;
} raw_cmd_args;

typedef struct mt_worker_ctx
{
  uint32_t tid;
  uint32_t iterations;
  int      sh_fd;
  uint64_t read_lba;
  uint64_t write_lba;
  bool     do_write;
  bool     allow_cancelled;
  int      status;
  uint32_t fail_step;
  int      fail_errno;
  uint32_t fail_iter;
  uint32_t fail_slice_off;
  uint32_t fail_kind;      /* 1=os_result, 2=memcmp, 3=canary */
  uint32_t fail_offset;
  uint32_t fail_diff_cnt;
  uint8_t  fail_got;
  uint8_t  fail_exp;
  uintptr_t fail_rx_addr;
  os_block_info info_scratch;
  char     priv_path[96];
  OS_CACHE_ALIGNED(64) uint8_t tx_arena[MT_ARENA_BYTES];
  OS_CACHE_ALIGNED(64) uint8_t rx_arena[MT_ARENA_BYTES];
} mt_worker_ctx;

/* All large sector, canary, path, stat, and thread structures reside in .bss */

OS_CACHE_ALIGNED(64)
static uint8_t g_aligned_arena[SDMMC_TEST_MAX_SECTORS * SDMMC_TEST_SECTOR_BYTES];

OS_CACHE_ALIGNED(64)
static uint8_t g_canary_arena[SDMMC_TEST_CANARY_CAP];

OS_CACHE_ALIGNED(64)
static uint8_t g_backup_arena[SDMMC_TEST_MAX_SECTORS * SDMMC_TEST_SECTOR_BYTES];

OS_CACHE_ALIGNED(64)
static uint8_t g_pattern_arena[SDMMC_TEST_MAX_SECTORS * SDMMC_TEST_SECTOR_BYTES];

OS_CACHE_ALIGNED(64)
static uint8_t g_bench_buf[BENCH_CHUNK_BYTES];

#if SDMMC_TEST_HAS_DTCM_SECTION
__attribute__((section(".dtcm_bss")))
#endif
OS_CACHE_ALIGNED(64)
static uint8_t g_dtcm_arena[SDMMC_TEST_DTCM_CAP];

static os_block_info           g_info_scratch;
static os_block_automount_info g_am_info_scratch;
static char g_am_dev_scratch[64];
static char g_am_mp_scratch[64];
static struct stat             g_stat_scratch;
static raw_cmd_args    g_raw_args;
static mt_worker_ctx   g_mt_workers[MT_MAX_THREADS];
static pthread_t       g_mt_threads[MT_MAX_THREADS];
static pthread_attr_t  g_mt_attr;
static char            g_mt_norm_dir[80];
static char            g_mt_shared_path[96];
static os_block        g_mt_raw_blk;
static uint64_t        g_mt_raw_expect_sectors;
static pthread_mutex_t g_cmd_lock       = PTHREAD_MUTEX_INITIALIZER;

static const char *media_kind_label(os_block_media_kind kind)
{
  switch (kind)
    {
      case OS_BLOCK_MEDIA_SDSC:
        return "SDSC";
      case OS_BLOCK_MEDIA_SDHC:
        return "SDHC";
      case OS_BLOCK_MEDIA_SDXC:
        return "SDXC";
      case OS_BLOCK_MEDIA_EMMC:
        return "eMMC";
      case OS_BLOCK_MEDIA_OTHER:
        return "OTHER";
      default:
        return "UNKNOWN";
    }
}

static const char *dev_state_label(os_device_state st)
{
  switch (st)
    {
      case OS_DEVICE_STATE_UNPROBED:
        return "UNPROBED";
      case OS_DEVICE_STATE_READY:
        return "READY";
      case OS_DEVICE_STATE_FAILED:
        return "FAILED";
      default:
        return "UNKNOWN";
    }
}

static uint32_t crc32_calc(const uint8_t *buf, size_t len)
{
  uint32_t crc = UINT32_C(0xFFFFFFFF);
  size_t i;

  for (i = 0u; i < len; i++)
    {
      uint32_t b = (uint32_t)buf[i];
      unsigned int bit;

      crc ^= b;
      for (bit = 0u; bit < 8u; bit++)
        {
          if ((crc & 1u) != 0u)
            {
              crc = (crc >> 1u) ^ UINT32_C(0xEDB88320);
            }
          else
            {
              crc >>= 1u;
            }
        }
    }

  return crc ^ UINT32_C(0xFFFFFFFF);
}

static void arm_canary_arena(uint8_t *arena,
                             size_t arena_cap,
                             size_t payload_off,
                             size_t payload_len)
{
  memset(arena, SDMMC_TEST_CANARY_BYTE, arena_cap);
  memset(arena + payload_off, 0, payload_len);
}

static bool check_canary_arena(const uint8_t *arena,
                               size_t arena_cap,
                               size_t payload_off,
                               size_t payload_len,
                               size_t *out_bad_idx)
{
  size_t rear_start = payload_off + payload_len;
  size_t i;

  for (i = 0u; i < payload_off; i++)
    {
      if (arena[i] != SDMMC_TEST_CANARY_BYTE)
        {
          *out_bad_idx = i;
          return false;
        }
    }

  for (i = rear_start; i < arena_cap; i++)
    {
      if (arena[i] != SDMMC_TEST_CANARY_BYTE)
        {
          *out_bad_idx = i;
          return false;
        }
    }

  return true;
}

static void fill_test_pattern(uint8_t *dst,
                              size_t len,
                              uint64_t seed_a,
                              uint32_t seed_b)
{
  uint32_t state = (uint32_t)(seed_a ^ (seed_a >> 32u)) ^
                   (seed_b * UINT32_C(0x9E3779B1)) ^ UINT32_C(0xA55AA55A);
  size_t i;

  for (i = 0u; i < len; i++)
    {
      state ^= state << 13u;
      state ^= state >> 17u;
      state ^= state << 5u;
      dst[i] = (uint8_t)((state + (uint32_t)i) & 0xFFu);
    }
}

static bool parse_u64_arg(const char *s, uint64_t *out)
{
  char *end = NULL;
  unsigned long long val;

  if (s == NULL || s[0] == '\0' || s[0] == '-')
    {
      return false;
    }

  errno = 0;
  val = strtoull(s, &end, 0);
  if (errno != 0 || end == s || *end != '\0')
    {
      return false;
    }

  *out = (uint64_t)val;
  return true;
}

static bool parse_u32_arg(const char *s, uint32_t *out)
{
  uint64_t v = 0u;

  if (!parse_u64_arg(s, &v) || v > UINT32_MAX)
    {
      return false;
    }

  *out = (uint32_t)v;
  return true;
}

static const char *target_block_label(const char *dev_path)
{
  if (dev_path != NULL)
    {
      return dev_path[0] != '\0' ? dev_path : "<empty --dev>";
    }
#ifdef OS_ALIAS_SDCARD
  return "OS_ALIAS_SDCARD";
#else
  return "<unspecified --dev>";
#endif
}

static os_result resolve_target_block_dev(const char *dev_path,
                                          const os_device_desc **out_dev)
{
  if (dev_path != NULL)
    {
      if (dev_path[0] == '\0')
        {
          *out_dev = NULL;
          return (os_result){ OS_INVALID_ARGUMENT, OS_DOMAIN_STORAGE, 0u, 0u };
        }
      return os_platform_resolve_path(dev_path, OS_FAMILY_BLOCK, out_dev);
    }
#ifdef OS_ALIAS_SDCARD
  return os_platform_resolve_alias(OS_ALIAS_SDCARD->name,
                                   OS_ALIAS_SDCARD->optional,
                                   OS_FAMILY_BLOCK,
                                   out_dev);
#else
  *out_dev = NULL;
  printf("[FAIL] Board has no default 'sdcard' alias; pass --dev /dev/typed/<name>\n");
  return (os_result){ OS_NOT_FOUND, OS_DOMAIN_STORAGE, 0u, 0u };
#endif
}

static os_result open_target_block(const char *dev_path, os_block *out)
{
  if (dev_path != NULL)
    {
      if (dev_path[0] == '\0')
        {
          if (out != NULL)
            {
              out->v = 0u;
            }
          return (os_result){ OS_INVALID_ARGUMENT, OS_DOMAIN_STORAGE, 0u, 0u };
        }
      return os_block_open_path(dev_path, out);
    }
#ifdef OS_ALIAS_SDCARD
  return os_block_open(OS_ALIAS_SDCARD, out);
#else
  if (out != NULL)
    {
      out->v = 0u;
    }
  printf("[FAIL] Board has no default 'sdcard' alias; pass --dev /dev/typed/<name>\n");
  return (os_result){ OS_NOT_FOUND, OS_DOMAIN_STORAGE, 0u, 0u };
#endif
}

__attribute__((noinline))
static int cmd_info(const char *dev_path, const char *vfs_path)
{
  const os_device_desc *dev = NULL;
  os_block blk = { 0u };
  os_result res;
  int st_rc;

  printf("=== Typed Block & SDMMC Info ===\n");

  res = resolve_target_block_dev(dev_path, &dev);
  if (res.code != OS_OK || dev == NULL)
    {
      printf("  Target %s : UNBOUND (code=%u)\n",
             target_block_label(dev_path), (unsigned int)res.code);
      return 1;
    }

  printf("  Typed Device   : /dev/typed/%s (state=%s, stage=%u, driver=%s)\n",
         dev->name != NULL ? dev->name : "?",
         dev_state_label(dev->state),
         (unsigned int)dev->init_level,
         (dev->driver != NULL && dev->driver->name != NULL)
           ? dev->driver->name : "-");

  memset(&g_stat_scratch, 0, sizeof(g_stat_scratch));
  st_rc = stat(vfs_path, &g_stat_scratch);
  if (st_rc == 0)
    {
      printf("  VFS Node       : %s (%s, mode=0%o)\n",
             vfs_path,
             S_ISBLK(g_stat_scratch.st_mode) ? "block-inode" : "non-block",
             (unsigned int)(g_stat_scratch.st_mode & 07777u));
    }
  else
    {
      printf("  VFS Node       : %s (absent, errno=%d)\n", vfs_path, errno);
    }

  res = open_target_block(dev_path, &blk);
  if (res.code == OS_NO_MEDIA)
    {
      printf("  Media Probe    : EMPTY SLOT (OS_NO_MEDIA=%u, controller READY)\n",
             (unsigned int)res.code);
      return 0;
    }

  if (res.code == OS_BUSY)
    {
      printf("  Media Probe    : VFS MOUNTED / EXCLUSIVE BUSY (OS_BUSY=%u)\n",
             (unsigned int)res.code);
      return 0;
    }

  if (res.code != OS_OK)
    {
      printf("[FAIL] open_target_block(%s) failed: code=%u detail=0x%"
             PRIx32 "\n",
             target_block_label(dev_path), (unsigned int)res.code, res.detail);
      return 1;
    }

  memset(&g_info_scratch, 0, sizeof(g_info_scratch));
  res = os_block_get_info(blk, &g_info_scratch);
  (void)os_block_close(blk, OS_DEADLINE_MS(500));
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_block_get_info failed: code=%u\n",
             (unsigned int)res.code);
      return 1;
    }

  printf("  Media Kind     : %s (MID=0x%02x, PNM=\"%s\")\n",
         media_kind_label(g_info_scratch.media_kind),
         (unsigned int)g_info_scratch.manufacturer_id,
         g_info_scratch.product_name);
  printf("  Geometry       : %" PRIu64 " sectors x %" PRIu32 " B (%" PRIu64
         " MiB), opt_io=%" PRIu32 " sectors\n",
         g_info_scratch.sector_count,
         g_info_scratch.sector_bytes,
         (g_info_scratch.sector_count * g_info_scratch.sector_bytes) >> 20u,
         g_info_scratch.optimal_io_sectors);
  printf("  Bus            : %" PRIu32 " Hz, %u-bit\n",
         g_info_scratch.bus_hz,
         (unsigned int)g_info_scratch.bus_width);
  printf("  Flags & Gen    : flags=0x%02" PRIx32 " [%s%s%s%s%s] media_gen=%"
         PRIu32 "\n",
         g_info_scratch.flags,
         (g_info_scratch.flags & OS_BLOCK_FLAG_REMOVABLE) != 0u
           ? "REMOVABLE " : "",
         (g_info_scratch.flags & OS_BLOCK_FLAG_MEDIA_PRESENT) != 0u
           ? "PRESENT " : "",
         (g_info_scratch.flags & OS_BLOCK_FLAG_READ_ONLY) != 0u
           ? "RO " : "RW ",
         (g_info_scratch.flags & OS_BLOCK_FLAG_SUPPORTS_TRIM) != 0u
           ? "TRIM " : "",
         (g_info_scratch.flags & OS_BLOCK_FLAG_VFS_MOUNTED) != 0u
           ? "VFS " : "",
         g_info_scratch.media_generation);

  return 0;
}

__attribute__((noinline))
static int run_raw_rodata_write_verify(os_block blk, uint64_t write_lba)
{
  os_result res;

  res = os_block_write(blk, write_lba, k_rodata_sector, 1u,
                       OS_DEADLINE_MS(5000));
  if (res.code == OS_OK)
    {
      res = os_block_sync(blk, OS_DEADLINE_MS(5000));
    }
  if (res.code != OS_OK)
    {
      printf("[FAIL] Flash .rodata (0x%08" PRIxPTR ") write/sync failed: code=%u\n",
             (uintptr_t)k_rodata_sector, (unsigned int)res.code);
      return 1;
    }

  memset(g_aligned_arena, 0, SDMMC_TEST_SECTOR_BYTES);
  res = os_block_read(blk, write_lba, g_aligned_arena, 1u,
                      OS_DEADLINE_MS(5000));
  if (res.code != OS_OK ||
      memcmp(g_aligned_arena, k_rodata_sector, SDMMC_TEST_SECTOR_BYTES) != 0)
    {
      printf("[FAIL] Flash .rodata readback mismatch @ LBA %" PRIu64
             " (code=%u)\n", write_lba, (unsigned int)res.code);
      return 1;
    }

  return 0;
}

__attribute__((noinline))
static int run_raw_dtcm_write_verify(os_block blk,
                                     uint64_t write_lba,
                                     uint32_t sectors,
                                     uint32_t media_gen)
{
  uint32_t dtcm_sectors =
    sectors > SDMMC_TEST_DTCM_SECTORS ? SDMMC_TEST_DTCM_SECTORS : sectors;
  size_t dtcm_bytes = (size_t)dtcm_sectors * SDMMC_TEST_SECTOR_BYTES;
  uint8_t *dtcm_buf = &g_dtcm_arena[SDMMC_TEST_DTCM_GUARD];
  size_t bad_idx = 0u;
  os_result res;

  fill_test_pattern(g_pattern_arena, dtcm_bytes, write_lba,
                    media_gen ^ UINT32_C(0xD7C30000));
  arm_canary_arena(g_dtcm_arena, sizeof(g_dtcm_arena),
                   SDMMC_TEST_DTCM_GUARD, dtcm_bytes);
  memcpy(dtcm_buf, g_pattern_arena, dtcm_bytes);

  res = os_block_write(blk, write_lba, dtcm_buf, dtcm_sectors,
                       OS_DEADLINE_MS(5000));
  if (res.code == OS_OK)
    {
      res = os_block_sync(blk, OS_DEADLINE_MS(5000));
    }
  if (res.code != OS_OK)
    {
      printf("[FAIL] %s (0x%08" PRIxPTR ") write/sync failed: code=%u\n",
             SDMMC_TEST_DTCM_LABEL, (uintptr_t)dtcm_buf,
             (unsigned int)res.code);
      return 1;
    }

  if (!check_canary_arena(g_dtcm_arena, sizeof(g_dtcm_arena),
                          SDMMC_TEST_DTCM_GUARD, dtcm_bytes, &bad_idx))
    {
      printf("[FAIL] %s canary corrupted during TX @ index %zu\n",
             SDMMC_TEST_DTCM_LABEL, bad_idx);
      return 1;
    }

  memset(g_aligned_arena, 0, dtcm_bytes);
  arm_canary_arena(g_dtcm_arena, sizeof(g_dtcm_arena),
                   SDMMC_TEST_DTCM_GUARD, dtcm_bytes);

  res = os_block_read(blk, write_lba, g_aligned_arena, dtcm_sectors,
                      OS_DEADLINE_MS(5000));
  if (res.code == OS_OK)
    {
      res = os_block_read(blk, write_lba, dtcm_buf, dtcm_sectors,
                          OS_DEADLINE_MS(5000));
    }
  if (res.code != OS_OK ||
      memcmp(g_aligned_arena, g_pattern_arena, dtcm_bytes) != 0 ||
      memcmp(dtcm_buf, g_pattern_arena, dtcm_bytes) != 0)
    {
      printf("[FAIL] %s readback mismatch @ LBA %" PRIu64 " (code=%u)\n",
             SDMMC_TEST_DTCM_LABEL, write_lba, (unsigned int)res.code);
      return 1;
    }

  if (!check_canary_arena(g_dtcm_arena, sizeof(g_dtcm_arena),
                          SDMMC_TEST_DTCM_GUARD, dtcm_bytes, &bad_idx))
    {
      printf("[FAIL] %s canary corrupted during RX @ index %zu\n",
             SDMMC_TEST_DTCM_LABEL, bad_idx);
      return 1;
    }

  return 0;
}

__attribute__((noinline))
static int run_raw_write_roundtrip(os_block blk,
                                   uint64_t write_lba,
                                   uint32_t sectors,
                                   uint32_t media_gen)
{
  size_t total_bytes = (size_t)sectors * SDMMC_TEST_SECTOR_BYTES;
  uint8_t *unaligned_buf = &g_canary_arena[SDMMC_TEST_CANARY_FRONT];
  bool trim_tested = false;
  size_t bad_idx = 0u;
  uint32_t orig_crc;
  os_result res;
  int rc = 0;

  if ((g_info_scratch.flags & OS_BLOCK_FLAG_READ_ONLY) != 0u)
    {
      printf("[FAIL] Media is read-only; cannot run --write-lba %" PRIu64 "\n",
             write_lba);
      return 1;
    }

  res = os_block_read(blk, write_lba, g_backup_arena, sectors,
                      OS_DEADLINE_MS(5000));
  if (res.code != OS_OK)
    {
      printf("[FAIL] Backup read @ LBA %" PRIu64 " failed: code=%u\n",
             write_lba, (unsigned int)res.code);
      return 1;
    }
  orig_crc = crc32_calc(g_backup_arena, total_bytes);

  /* 1. Unaligned (+3B) 0xA5 canary TX write + aligned & unaligned RX readback */
  fill_test_pattern(g_pattern_arena, total_bytes, write_lba, media_gen);
  arm_canary_arena(g_canary_arena, sizeof(g_canary_arena),
                   SDMMC_TEST_CANARY_FRONT, total_bytes);
  memcpy(unaligned_buf, g_pattern_arena, total_bytes);

  res = os_block_write(blk, write_lba, unaligned_buf, sectors,
                       OS_DEADLINE_MS(5000));
  if (res.code == OS_OK)
    {
      res = os_block_sync(blk, OS_DEADLINE_MS(5000));
    }
  if (res.code != OS_OK)
    {
      printf("[FAIL] Pattern write/sync @ LBA %" PRIu64 " failed: code=%u\n",
             write_lba, (unsigned int)res.code);
      rc = 1;
      goto restore;
    }

  if (!check_canary_arena(g_canary_arena, sizeof(g_canary_arena),
                          SDMMC_TEST_CANARY_FRONT, total_bytes, &bad_idx))
    {
      printf("[FAIL] Canary corrupted during TX @ index %zu\n", bad_idx);
      rc = 1;
      goto restore;
    }

  memset(g_aligned_arena, 0, total_bytes);
  arm_canary_arena(g_canary_arena, sizeof(g_canary_arena),
                   SDMMC_TEST_CANARY_FRONT, total_bytes);

  res = os_block_read(blk, write_lba, g_aligned_arena, sectors,
                      OS_DEADLINE_MS(5000));
  if (res.code == OS_OK)
    {
      res = os_block_read(blk, write_lba, unaligned_buf, sectors,
                          OS_DEADLINE_MS(5000));
    }
  if (res.code != OS_OK)
    {
      printf("[FAIL] Pattern readback @ LBA %" PRIu64 " failed: code=%u\n",
             write_lba, (unsigned int)res.code);
      rc = 1;
      goto restore;
    }

  if (memcmp(g_aligned_arena, g_pattern_arena, total_bytes) != 0 ||
      memcmp(unaligned_buf, g_pattern_arena, total_bytes) != 0)
    {
      printf("[FAIL] Pattern readback mismatch @ LBA %" PRIu64 "\n", write_lba);
      rc = 1;
      goto restore;
    }

  if (!check_canary_arena(g_canary_arena, sizeof(g_canary_arena),
                          SDMMC_TEST_CANARY_FRONT, total_bytes, &bad_idx))
    {
      printf("[FAIL] Canary corrupted during RX readback @ index %zu\n",
             bad_idx);
      rc = 1;
      goto restore;
    }

  /* 2. Flash .rodata (0x0800xxxx) zero-copy TX write -> readback verify */
  if (run_raw_rodata_write_verify(blk, write_lba) != 0)
    {
      rc = 1;
      goto restore;
    }

  /* 3. DTCM / fallback arena (with front/rear 64B 0xA5 canaries) TX/RX verify */
  if (run_raw_dtcm_write_verify(blk, write_lba, sectors, media_gen) != 0)
    {
      rc = 1;
      goto restore;
    }

  /* 4. os_block_trim verification when media advertises TRIM support */
  if ((g_info_scratch.flags & OS_BLOCK_FLAG_SUPPORTS_TRIM) != 0u)
    {
      res = os_block_trim(blk, write_lba, (uint64_t)sectors,
                          OS_DEADLINE_MS(5000));
      if (res.code != OS_OK)
        {
          printf("[FAIL] os_block_trim(LBA=%" PRIu64 ", n=%" PRIu32
                 ") failed: code=%u\n",
                 write_lba, sectors, (unsigned int)res.code);
          rc = 1;
          goto restore;
        }
      trim_tested = true;
    }

restore:
  res = os_block_write(blk, write_lba, g_backup_arena, sectors,
                       OS_DEADLINE_MS(5000));
  if (res.code == OS_OK)
    {
      res = os_block_sync(blk, OS_DEADLINE_MS(5000));
    }
  if (res.code == OS_OK)
    {
      memset(g_aligned_arena, 0, total_bytes);
      res = os_block_read(blk, write_lba, g_aligned_arena, sectors,
                          OS_DEADLINE_MS(5000));
    }
  if (res.code != OS_OK ||
      crc32_calc(g_aligned_arena, total_bytes) != orig_crc ||
      memcmp(g_aligned_arena, g_backup_arena, total_bytes) != 0)
    {
      printf("[FAIL] Restore verification failed @ LBA %" PRIu64
             " (code=%u)!\n", write_lba, (unsigned int)res.code);
      return 1;
    }

  if (rc == 0)
    {
      printf("[PASS] Lossless write->verify->restore @ LBA %" PRIu64
             " (%" PRIu32 " sectors, rodata=0x%08" PRIxPTR
             ", %s+64B-canary, trim=%s, backup_crc=0x%08" PRIx32 ")\n",
             write_lba, sectors, (uintptr_t)k_rodata_sector,
             SDMMC_TEST_DTCM_LABEL,
             trim_tested ? "PASS" : "SKIP-UNSUPPORTED",
             orig_crc);
    }

  return rc;
}

__attribute__((noinline))
static int cmd_raw(const raw_cmd_args *args)
{
  os_block blk = { 0u };
  uint32_t sectors = args->sectors;
  uint32_t dtcm_sectors;
  size_t dtcm_bytes;
  size_t total_bytes;
  size_t bad_idx = 0u;
  uint8_t *unaligned_rx = &g_canary_arena[SDMMC_TEST_CANARY_FRONT];
  uint8_t *dtcm_rx = &g_dtcm_arena[SDMMC_TEST_DTCM_GUARD];
  uint32_t crc_aligned;
  os_result res;
  int rc = 0;

  res = open_target_block(args->dev_path, &blk);
  if (res.code != OS_OK)
    {
      printf("[FAIL] open_target_block(%s) -> code=%u "
             "(unmount VFS first if OS_BUSY=2, insert card if OS_NO_MEDIA=20)\n",
             target_block_label(args->dev_path), (unsigned int)res.code);
      return 1;
    }

  memset(&g_info_scratch, 0, sizeof(g_info_scratch));
  res = os_block_get_info(blk, &g_info_scratch);
  if (res.code != OS_OK ||
      g_info_scratch.sector_bytes != SDMMC_TEST_SECTOR_BYTES ||
      g_info_scratch.sector_count == 0u)
    {
      printf("[FAIL] Invalid block geometry (code=%u, sector_bytes=%" PRIu32
             ")\n", (unsigned int)res.code, g_info_scratch.sector_bytes);
      (void)os_block_close(blk, OS_DEADLINE_MS(500));
      return 1;
    }

  if (args->read_lba >= g_info_scratch.sector_count)
    {
      printf("[FAIL] read LBA %" PRIu64 " out of range (total=%" PRIu64 ")\n",
             args->read_lba, g_info_scratch.sector_count);
      (void)os_block_close(blk, OS_DEADLINE_MS(500));
      return 1;
    }

  if (g_info_scratch.sector_count - args->read_lba < (uint64_t)sectors)
    {
      sectors = (uint32_t)(g_info_scratch.sector_count - args->read_lba);
    }
  total_bytes = (size_t)sectors * SDMMC_TEST_SECTOR_BYTES;

  /* 1. Tier-1 64B-aligned Write-Back SRAM read */
  memset(g_aligned_arena, 0, total_bytes);
  res = os_block_read(blk, args->read_lba, g_aligned_arena, sectors,
                      OS_DEADLINE_MS(5000));
  if (res.code != OS_OK)
    {
      printf("[FAIL] Tier-1 aligned os_block_read(LBA=%" PRIu64 ", n=%" PRIu32
             ") -> code=%u detail=0x%08" PRIx32 "\n",
             args->read_lba, sectors, (unsigned int)res.code, res.detail);
      (void)os_block_close(blk, OS_DEADLINE_MS(500));
      return 1;
    }
  crc_aligned = crc32_calc(g_aligned_arena, total_bytes);

  if (args->read_lba == 0u)
    {
      bool boot_sig = (g_aligned_arena[510] == 0x55u &&
                       g_aligned_arena[511] == 0xAAu);
      printf("  LBA 0 Sector   : sig=0x%02x%02x (%s), crc32=0x%08" PRIx32 "\n",
             (unsigned int)g_aligned_arena[510],
             (unsigned int)g_aligned_arena[511],
             boot_sig ? "MBR/VBR 0x55AA" : "raw/non-MBR",
             crc_aligned);
    }

  /* 2. Tier-2 unaligned (+3B mod 4 & mod 32) read surrounded by 0xA5 canaries */
  arm_canary_arena(g_canary_arena, sizeof(g_canary_arena),
                   SDMMC_TEST_CANARY_FRONT, total_bytes);
  res = os_block_read(blk, args->read_lba, unaligned_rx, sectors,
                      OS_DEADLINE_MS(5000));
  if (res.code != OS_OK)
    {
      printf("[FAIL] Tier-2 unaligned os_block_read -> code=%u detail=0x%08" PRIx32 "\n",
             (unsigned int)res.code, res.detail);
      (void)os_block_close(blk, OS_DEADLINE_MS(500));
      return 1;
    }

  if (memcmp(unaligned_rx, g_aligned_arena, total_bytes) != 0)
    {
      printf("[FAIL] Unaligned bounce read data differs from aligned DMA read!\n");
      (void)os_block_close(blk, OS_DEADLINE_MS(500));
      return 1;
    }

  if (!check_canary_arena(g_canary_arena, sizeof(g_canary_arena),
                          SDMMC_TEST_CANARY_FRONT, total_bytes, &bad_idx))
    {
      printf("[FAIL] 0xA5 canary sentinel corrupted at byte index %zu!\n",
             bad_idx);
      (void)os_block_close(blk, OS_DEADLINE_MS(500));
      return 1;
    }

  /* 3. Secondary region (DTCM on STM32H7, BSS-fallback elsewhere) + 64B canaries */
  dtcm_sectors =
    sectors > SDMMC_TEST_DTCM_SECTORS ? SDMMC_TEST_DTCM_SECTORS : sectors;
  dtcm_bytes = (size_t)dtcm_sectors * SDMMC_TEST_SECTOR_BYTES;
  arm_canary_arena(g_dtcm_arena, sizeof(g_dtcm_arena),
                   SDMMC_TEST_DTCM_GUARD, dtcm_bytes);
  res = os_block_read(blk, args->read_lba, dtcm_rx, dtcm_sectors,
                      OS_DEADLINE_MS(5000));
  if (res.code != OS_OK ||
      memcmp(dtcm_rx, g_aligned_arena, dtcm_bytes) != 0)
    {
      printf("[FAIL] %s (0x%08" PRIxPTR ") read failed (code=%u detail=0x%08" PRIx32 ")\n",
             SDMMC_TEST_DTCM_LABEL, (uintptr_t)dtcm_rx,
             (unsigned int)res.code, res.detail);
      (void)os_block_close(blk, OS_DEADLINE_MS(500));
      return 1;
    }

  if (!check_canary_arena(g_dtcm_arena, sizeof(g_dtcm_arena),
                          SDMMC_TEST_DTCM_GUARD, dtcm_bytes, &bad_idx))
    {
      printf("[FAIL] %s 0xA5 canary corrupted at byte index %zu!\n",
             SDMMC_TEST_DTCM_LABEL, bad_idx);
      (void)os_block_close(blk, OS_DEADLINE_MS(500));
      return 1;
    }

  printf("[PASS] Raw read verified @ LBA %" PRIu64 " (%" PRIu32
         " sectors, crc32=0x%08" PRIx32 ", unaligned=0x%08" PRIxPTR
         ", %s=0x%08" PRIxPTR ", all 0xA5 canaries intact)\n",
         args->read_lba, sectors, crc_aligned,
         (uintptr_t)unaligned_rx, SDMMC_TEST_DTCM_LABEL,
         (uintptr_t)dtcm_rx);

  /* 4. Optional lossless write->verify->restore roundtrip */
  if (args->do_write)
    {
      if (args->write_lba >= g_info_scratch.sector_count ||
          g_info_scratch.sector_count - args->write_lba < (uint64_t)sectors)
        {
          printf("[FAIL] --write-lba %" PRIu64 " out of range\n",
                 args->write_lba);
          rc = 1;
        }
      else
        {
          rc = run_raw_write_roundtrip(blk,
                                       args->write_lba,
                                       sectors,
                                       g_info_scratch.media_generation);
        }
    }

  (void)os_block_close(blk, OS_DEADLINE_MS(1000));
  return rc;
}

static int mt_rw_shared_slot(mt_worker_ctx *w,
                             const uint8_t *tx_ptr,
                             uint8_t *rx_ptr,
                             size_t rx_off)
{
  off_t slot_off = (off_t)(w->tid * MT_RECORD_BYTES);
  size_t bad_idx = 0u;
  ssize_t n;

  if (w->sh_fd < 0)
    {
      w->fail_step = 10u;
      w->fail_errno = EBADF;
      return -1;
    }

  if (lseek(w->sh_fd, slot_off, SEEK_SET) != slot_off)
    {
      w->fail_step = 11u;
      w->fail_errno = errno;
      return -1;
    }

  n = write(w->sh_fd, tx_ptr, MT_RECORD_BYTES);
  if (n != (ssize_t)MT_RECORD_BYTES)
    {
      w->fail_step = 12u;
      w->fail_errno = (n < 0) ? errno : EIO;
      return -1;
    }

  if (fsync(w->sh_fd) != 0)
    {
      w->fail_step = 12u;
      w->fail_errno = errno;
      return -1;
    }

  arm_canary_arena(w->rx_arena, sizeof(w->rx_arena), rx_off, MT_RECORD_BYTES);

  if (lseek(w->sh_fd, slot_off, SEEK_SET) != slot_off)
    {
      w->fail_step = 14u;
      w->fail_errno = errno;
      return -1;
    }

  n = read(w->sh_fd, rx_ptr, MT_RECORD_BYTES);
  if (n != (ssize_t)MT_RECORD_BYTES ||
      memcmp(rx_ptr, tx_ptr, MT_RECORD_BYTES) != 0 ||
      !check_canary_arena(w->rx_arena, sizeof(w->rx_arena),
                          rx_off, MT_RECORD_BYTES, &bad_idx))
    {
      w->fail_step = 15u;
      w->fail_errno = (n < 0) ? errno : EIO;
      return -1;
    }

  return 0;
}

static pthread_addr_t mt_worker_entry(pthread_addr_t arg)
{
  mt_worker_ctx *w = (mt_worker_ctx *)(uintptr_t)arg;
  uint32_t iter;

  for (iter = 0u; iter < w->iterations; iter++)
    {
      size_t slice_off = ((iter & 1u) != 0u) ? MT_GUARD_FRONT : 64u;
      uint8_t *tx_ptr = &w->tx_arena[slice_off];
      uint8_t *rx_ptr = &w->rx_arena[slice_off];
      size_t bad_idx = 0u;
      int saved_err;
      ssize_t n;
      int fd;

      arm_canary_arena(w->tx_arena, sizeof(w->tx_arena),
                       slice_off, MT_RECORD_BYTES);
      fill_test_pattern(tx_ptr, MT_RECORD_BYTES,
                        ((uint64_t)w->tid << 32u) | (uint64_t)iter,
                        0x5D3C0000u + w->tid);
      arm_canary_arena(w->rx_arena, sizeof(w->rx_arena),
                       slice_off, MT_RECORD_BYTES);

      /* 1. Lock-free concurrent independent file open/write/fsync/lseek/read/unlink */
      fd = open(w->priv_path, O_CREAT | O_TRUNC | O_RDWR, 0666);
      if (fd < 0)
        {
          saved_err = errno;
          w->fail_step = 1u;
          w->fail_errno = saved_err;
          w->status = 1;
          return (pthread_addr_t)1;
        }

      n = write(fd, tx_ptr, MT_RECORD_BYTES);
      if (n != (ssize_t)MT_RECORD_BYTES)
        {
          saved_err = (n < 0) ? errno : EIO;
          (void)close(fd);
          (void)unlink(w->priv_path);
          w->fail_step = 2u;
          w->fail_errno = saved_err;
          w->status = 1;
          return (pthread_addr_t)1;
        }

      if (fsync(fd) != 0)
        {
          saved_err = errno;
          (void)close(fd);
          (void)unlink(w->priv_path);
          w->fail_step = 2u;
          w->fail_errno = saved_err;
          w->status = 1;
          return (pthread_addr_t)1;
        }

      if (lseek(fd, 0, SEEK_SET) != 0)
        {
          saved_err = errno;
          (void)close(fd);
          (void)unlink(w->priv_path);
          w->fail_step = 3u;
          w->fail_errno = saved_err;
          w->status = 1;
          return (pthread_addr_t)1;
        }

      n = read(fd, rx_ptr, MT_RECORD_BYTES);
      saved_err = (n < 0) ? errno : EIO;
      (void)close(fd);
      if (n != (ssize_t)MT_RECORD_BYTES)
        {
          (void)unlink(w->priv_path);
          w->fail_step = 4u;
          w->fail_errno = saved_err;
          w->status = 1;
          return (pthread_addr_t)1;
        }

      if (unlink(w->priv_path) != 0)
        {
          saved_err = errno;
          w->fail_step = 4u;
          w->fail_errno = saved_err;
          w->status = 1;
          return (pthread_addr_t)1;
        }

      if (memcmp(rx_ptr, tx_ptr, MT_RECORD_BYTES) != 0 ||
          !check_canary_arena(w->tx_arena, sizeof(w->tx_arena),
                              slice_off, MT_RECORD_BYTES, &bad_idx) ||
          !check_canary_arena(w->rx_arena, sizeof(w->rx_arena),
                              slice_off, MT_RECORD_BYTES, &bad_idx))
        {
          w->fail_step = 5u;
          w->fail_errno = EIO;
          w->status = 1;
          return (pthread_addr_t)1;
        }

      /* 2. Interleaved shared file slot write/fsync/lseek/read verification */
      if (mt_rw_shared_slot(w, tx_ptr, rx_ptr, slice_off) != 0)
        {
          w->status = 1;
          return (pthread_addr_t)1;
        }
    }

  w->status = 0;
  return (pthread_addr_t)0;
}

__attribute__((noinline))
static int cmd_mt_vfs(const char *mount_dir,
                      const char *dev_path,
                      uint32_t threads,
                      uint32_t iterations)
{
  os_block probe_blk = { 0u };
  const char *path_prefix;
  size_t dir_len;
  uint32_t started = 0u;
  uint32_t i;
  int sh_fd;
  int path_len;
  int attr_rc;
  int rc = 0;

  if (threads == 0u || threads > MT_MAX_THREADS || iterations == 0u)
    {
      printf("[FAIL] threads must be 1..%u and iterations >= 1\n",
             MT_MAX_THREADS);
      return 1;
    }

  if (mount_dir == NULL || mount_dir[0] == '\0')
    {
      printf("[FAIL] Mount directory path must not be empty\n");
      return 1;
    }

  dir_len = strlen(mount_dir);
  if (dir_len >= sizeof(g_mt_norm_dir))
    {
      printf("[FAIL] Mount directory path too long\n");
      return 1;
    }
  memcpy(g_mt_norm_dir, mount_dir, dir_len + 1u);
  while (dir_len > 1u && g_mt_norm_dir[dir_len - 1u] == '/')
    {
      g_mt_norm_dir[--dir_len] = '\0';
    }
  path_prefix = (strcmp(g_mt_norm_dir, "/") == 0) ? "" : g_mt_norm_dir;

  memset(&g_stat_scratch, 0, sizeof(g_stat_scratch));
  if (stat(g_mt_norm_dir, &g_stat_scratch) != 0 ||
      !S_ISDIR(g_stat_scratch.st_mode))
    {
      printf("[FAIL] Mount directory '%s' is not accessible (errno=%d)\n",
             g_mt_norm_dir, errno);
      return 1;
    }

  /* Verify raw open_target_block is locked out with OS_BUSY while VFS is mounted */
#ifdef OS_ALIAS_SDCARD
  if (true)
#else
  if (dev_path != NULL)
#endif
    {
      os_result open_res = open_target_block(dev_path, &probe_blk);
      if (open_res.code == OS_BUSY)
        {
          printf("[PASS] Raw open_target_block(%s) blocked with OS_BUSY "
                 "while VFS is mounted\n",
                 target_block_label(dev_path));
        }
      else if (open_res.code == OS_OK)
        {
          (void)os_block_close(probe_blk, OS_DEADLINE_MS(200));
          printf("[FAIL] '%s' is not mounted on %s (raw open succeeded; "
                 "mount VFS on target block device first)\n",
                 g_mt_norm_dir, target_block_label(dev_path));
          return 1;
        }
      else
        {
          printf("[FAIL] open_target_block(%s) expected OS_BUSY while VFS is "
                 "mounted, got code=%u\n",
                 target_block_label(dev_path), (unsigned int)open_res.code);
          return 1;
        }
    }

  path_len = snprintf(g_mt_shared_path, sizeof(g_mt_shared_path),
                      "%s/mt_shd.bin", path_prefix);
  if (path_len <= 0 || (size_t)path_len >= sizeof(g_mt_shared_path))
    {
      printf("[FAIL] Mount directory path too long\n");
      return 1;
    }

  sh_fd = open(g_mt_shared_path, O_CREAT | O_TRUNC | O_RDWR, 0666);
  if (sh_fd < 0)
    {
      printf("[FAIL] Failed to create '%s' (errno=%d)\n",
             g_mt_shared_path, errno);
      return 1;
    }

  memset(g_aligned_arena, 0, MT_RECORD_BYTES);
  for (i = 0u; i < threads; i++)
    {
      ssize_t wr = write(sh_fd, g_aligned_arena, MT_RECORD_BYTES);
      if (wr != (ssize_t)MT_RECORD_BYTES)
        {
          int saved_err = (wr < 0) ? errno : EIO;
          (void)close(sh_fd);
          (void)unlink(g_mt_shared_path);
          printf("[FAIL] Pre-sizing shared file failed (errno=%d)\n",
                 saved_err);
          return 1;
        }
    }
  (void)fsync(sh_fd);
  (void)close(sh_fd);

  attr_rc = pthread_attr_init(&g_mt_attr);
  if (attr_rc != 0)
    {
      printf("[FAIL] pthread_attr_init failed: %d\n", attr_rc);
      (void)unlink(g_mt_shared_path);
      return 1;
    }

  attr_rc = pthread_attr_setstacksize(&g_mt_attr, MT_WORKER_STACK_BYTES);
  if (attr_rc != 0)
    {
      printf("[FAIL] pthread_attr_setstacksize(%zu) failed: %d\n",
             (size_t)MT_WORKER_STACK_BYTES, attr_rc);
      (void)pthread_attr_destroy(&g_mt_attr);
      (void)unlink(g_mt_shared_path);
      return 1;
    }

  for (i = 0u; i < MT_MAX_THREADS; i++)
    {
      g_mt_workers[i].sh_fd = -1;
    }

  for (i = 0u; i < threads; i++)
    {
      mt_worker_ctx *w = &g_mt_workers[i];
      int p_rc;

      memset(w, 0, sizeof(*w));
      w->tid = i;
      w->iterations = iterations;
      w->sh_fd = open(g_mt_shared_path, O_RDWR);
      if (w->sh_fd < 0)
        {
          printf("[FAIL] Pre-opening persistent shared fd for worker %" PRIu32
                 " failed (errno=%d)\n",
                 i, errno);
          rc = 1;
          break;
        }

      path_len = snprintf(w->priv_path, sizeof(w->priv_path),
                          "%s/mt_w%" PRIu32 ".bin", path_prefix, i);
      if (path_len <= 0 || (size_t)path_len >= sizeof(w->priv_path))
        {
          (void)close(w->sh_fd);
          w->sh_fd = -1;
          printf("[FAIL] Worker path overflow\n");
          rc = 1;
          break;
        }

      p_rc = pthread_create(&g_mt_threads[i], &g_mt_attr, mt_worker_entry,
                            (pthread_addr_t)(uintptr_t)w);
      if (p_rc != 0)
        {
          (void)close(w->sh_fd);
          w->sh_fd = -1;
          printf("[FAIL] pthread_create(%" PRIu32 ") failed: %d\n", i, p_rc);
          rc = 1;
          break;
        }
      started++;
    }

  for (i = 0u; i < started; i++)
    {
      (void)pthread_join(g_mt_threads[i], NULL);
      if (g_mt_workers[i].sh_fd >= 0)
        {
          (void)close(g_mt_workers[i].sh_fd);
          g_mt_workers[i].sh_fd = -1;
        }
      if (g_mt_workers[i].status != 0)
        {
          printf("[FAIL] Worker %" PRIu32 " failed at step %" PRIu32
                 " (errno=%d)\n",
                 i, g_mt_workers[i].fail_step, g_mt_workers[i].fail_errno);
          rc = 1;
        }
    }

  (void)pthread_attr_destroy(&g_mt_attr);

  /* Final cross-thread slot integrity verification on shared file */
  if (rc == 0 && started == threads)
    {
      sh_fd = open(g_mt_shared_path, O_RDONLY);
      if (sh_fd < 0)
        {
          printf("[FAIL] Final open('%s') failed (errno=%d)\n",
                 g_mt_shared_path, errno);
          rc = 1;
        }
      else
        {
          for (i = 0u; i < threads; i++)
            {
              fill_test_pattern(
                  g_pattern_arena,
                  MT_RECORD_BYTES,
                  ((uint64_t)i << 32u) | (uint64_t)(iterations - 1u),
                  0x5D3C0000u + i);
              if (read(sh_fd, g_aligned_arena, MT_RECORD_BYTES) !=
                  (ssize_t)MT_RECORD_BYTES ||
                  memcmp(g_aligned_arena, g_pattern_arena, MT_RECORD_BYTES) != 0)
                {
                  printf("[FAIL] Final shared file slot %" PRIu32
                         " data mismatch!\n", i);
                  rc = 1;
                  break;
                }
            }
          (void)close(sh_fd);
        }
    }

  for (i = 0u; i < started; i++)
    {
      if (g_mt_workers[i].priv_path[0] != '\0')
        {
          (void)unlink(g_mt_workers[i].priv_path);
        }
    }
  (void)unlink(g_mt_shared_path);

  if (rc == 0 && started == threads)
    {
      printf("[PASS] Multi-threaded VFS verified on '%s' (%" PRIu32
             " threads x %" PRIu32 " iterations, private + shared files, "
             "0xA5 canaries intact)\n",
             g_mt_norm_dir, threads, iterations);
    }

  return rc;
}

static void record_mt_raw_verify_fail(mt_worker_ctx *w,
                                      uint32_t step,
                                      uint32_t iter,
                                      size_t slice_off,
                                      os_result res,
                                      const uint8_t *rx_ptr,
                                      const uint8_t *expected)
{
  size_t bad_idx = 0u;

  w->fail_step = step;
  w->fail_errno = (int)res.code;
  w->fail_iter = iter;
  w->fail_slice_off = (uint32_t)slice_off;
  w->fail_rx_addr = (uintptr_t)rx_ptr;
  w->fail_diff_cnt = 0u;
  w->fail_offset = 0u;
  w->fail_got = 0u;
  w->fail_exp = 0u;

  if (res.code != OS_OK)
    {
      w->fail_kind = 1u;
    }
  else if (memcmp(rx_ptr, expected, SDMMC_TEST_SECTOR_BYTES) != 0)
    {
      size_t k;

      w->fail_kind = 2u;
      for (k = 0u; k < SDMMC_TEST_SECTOR_BYTES; k++)
        {
          if (rx_ptr[k] != expected[k])
            {
              if (w->fail_diff_cnt == 0u)
                {
                  w->fail_offset = (uint32_t)k;
                  w->fail_got = rx_ptr[k];
                  w->fail_exp = expected[k];
                }
              w->fail_diff_cnt++;
            }
        }
    }
  else if (!check_canary_arena(w->rx_arena, sizeof(w->rx_arena),
                               slice_off, SDMMC_TEST_SECTOR_BYTES, &bad_idx))
    {
      w->fail_kind = 3u;
      w->fail_offset = (uint32_t)bad_idx;
      w->fail_got = w->rx_arena[bad_idx];
      w->fail_exp = SDMMC_TEST_CANARY_BYTE;
      w->fail_diff_cnt = 1u;
    }
  else
    {
      w->fail_kind = 0u;
    }

  w->status = 1;
}

static void print_mt_raw_worker_fail(const char *tag,
                                     uint32_t idx,
                                     const mt_worker_ctx *w)
{
  const char *kind_str = "other";

  if (w->fail_kind == 1u)
    {
      kind_str = "api-err";
    }
  else if (w->fail_kind == 2u)
    {
      kind_str = "data-mismatch";
    }
  else if (w->fail_kind == 3u)
    {
      kind_str = "canary-corrupt";
    }

  if (w->fail_kind == 2u || w->fail_kind == 3u)
    {
      uint32_t j;
      size_t c_bad = 0u;
      bool c_ok = check_canary_arena(w->rx_arena, sizeof(w->rx_arena),
                                     w->fail_slice_off,
                                     SDMMC_TEST_SECTOR_BYTES, &c_bad);
      const uint8_t *rxp = &w->rx_arena[w->fail_slice_off];

      printf("[FAIL] %s worker %" PRIu32 " failed at step %" PRIu32
             " (code=%d, %s, iter=%" PRIu32 ", off=%" PRIu32
             ", rx=0x%" PRIxPTR ", lba=%" PRIu64 ", canary=%s(%zu)"
             ", pos=%" PRIu32 ", got=0x%02x, exp=0x%02x, diffs=%" PRIu32 ")\n",
             tag, idx, w->fail_step, w->fail_errno, kind_str,
             w->fail_iter, w->fail_slice_off, w->fail_rx_addr,
             w->read_lba, c_ok ? "OK" : "BAD", c_bad,
             w->fail_offset, (unsigned int)w->fail_got,
             (unsigned int)w->fail_exp, w->fail_diff_cnt);
      printf("  got[0..31]  :");
      for (j = 0u; j < 32u; j++)
        {
          printf(" %02x", (unsigned int)rxp[j]);
        }
      printf("\n  exp[0..31]  :");
      for (j = 0u; j < 32u; j++)
        {
          printf(" %02x", (unsigned int)g_pattern_arena[j]);
        }
      printf("\n  got[480..511]:");
      for (j = 480u; j < 512u; j++)
        {
          printf(" %02x", (unsigned int)rxp[j]);
        }
      printf("\n");
    }
  else
    {
      printf("[FAIL] %s worker %" PRIu32 " failed at step %" PRIu32
             " (code=%d, %s, iter=%" PRIu32 ", off=%" PRIu32 ")\n",
             tag, idx, w->fail_step, w->fail_errno, kind_str,
             w->fail_iter, w->fail_slice_off);
    }
}

static pthread_addr_t mt_raw_worker_entry(pthread_addr_t arg)
{
  mt_worker_ctx *w = (mt_worker_ctx *)(uintptr_t)arg;
  uint32_t iter;

  for (iter = 0u; iter < w->iterations; iter++)
    {
      size_t slice_off = ((iter & 1u) != 0u) ? MT_GUARD_FRONT : 64u;
      uint8_t *tx_ptr = &w->tx_arena[slice_off];
      uint8_t *rx_ptr = &w->rx_arena[slice_off];
      size_t bad_idx = 0u;
      os_result res;

      memset(&w->info_scratch, 0, sizeof(w->info_scratch));
      res = os_block_get_info(g_mt_raw_blk, &w->info_scratch);
      if (res.code == OS_CANCELLED && w->allow_cancelled)
        {
          continue;
        }
      if (res.code != OS_OK ||
          w->info_scratch.sector_count != g_mt_raw_expect_sectors ||
          w->info_scratch.sector_bytes != SDMMC_TEST_SECTOR_BYTES)
        {
          w->fail_step = 20u;
          w->fail_errno = (int)res.code;
          w->status = 1;
          return (pthread_addr_t)1;
        }

      arm_canary_arena(w->rx_arena, sizeof(w->rx_arena),
                       slice_off, SDMMC_TEST_SECTOR_BYTES);
      res = os_block_read(g_mt_raw_blk,
                          w->read_lba,
                          rx_ptr,
                          1u,
                          OS_DEADLINE_MS(2000));
      if (res.code == OS_CANCELLED && w->allow_cancelled)
        {
          continue;
        }
      if (res.code != OS_OK ||
          memcmp(rx_ptr, g_pattern_arena, SDMMC_TEST_SECTOR_BYTES) != 0 ||
          !check_canary_arena(w->rx_arena, sizeof(w->rx_arena),
                              slice_off, SDMMC_TEST_SECTOR_BYTES, &bad_idx))
        {
          record_mt_raw_verify_fail(w, 21u, iter, slice_off, res,
                                    rx_ptr, g_pattern_arena);
          return (pthread_addr_t)1;
        }

      if (w->do_write && !w->allow_cancelled)
        {
          uint64_t slot_lba = w->write_lba + (uint64_t)w->tid;

          arm_canary_arena(w->tx_arena, sizeof(w->tx_arena),
                           slice_off, SDMMC_TEST_SECTOR_BYTES);
          fill_test_pattern(tx_ptr,
                            SDMMC_TEST_SECTOR_BYTES,
                            slot_lba,
                            0x7A110000u + (w->tid << 8u) + iter);
          res = os_block_write(g_mt_raw_blk,
                               slot_lba,
                               tx_ptr,
                               1u,
                               OS_DEADLINE_MS(3000));
          if (res.code != OS_OK)
            {
              w->fail_step = 22u;
              w->fail_errno = (int)res.code;
              w->status = 1;
              return (pthread_addr_t)1;
            }

          res = os_block_sync(g_mt_raw_blk, OS_DEADLINE_MS(3000));
          if (res.code != OS_OK)
            {
              w->fail_step = 23u;
              w->fail_errno = (int)res.code;
              w->status = 1;
              return (pthread_addr_t)1;
            }

          arm_canary_arena(w->rx_arena, sizeof(w->rx_arena),
                           slice_off, SDMMC_TEST_SECTOR_BYTES);
          res = os_block_read(g_mt_raw_blk,
                              slot_lba,
                              rx_ptr,
                              1u,
                              OS_DEADLINE_MS(2000));
          if (res.code != OS_OK ||
              memcmp(rx_ptr, tx_ptr, SDMMC_TEST_SECTOR_BYTES) != 0 ||
              !check_canary_arena(w->rx_arena, sizeof(w->rx_arena),
                                  slice_off, SDMMC_TEST_SECTOR_BYTES, &bad_idx))
            {
              record_mt_raw_verify_fail(w, 24u, iter, slice_off, res,
                                        rx_ptr, tx_ptr);
              return (pthread_addr_t)1;
            }
        }
    }

  w->status = 0;
  return (pthread_addr_t)0;
}

__attribute__((noinline))
static int cmd_mt_raw(const raw_cmd_args *args)
{
  uint32_t threads = args->threads;
  uint32_t iterations = args->iterations;
  uint32_t started = 0u;
  uint32_t i;
  bool backed_up = false;
  int attr_rc;
  int rc = 0;
  os_result res;

  if (threads == 0u || threads > MT_MAX_THREADS || iterations == 0u)
    {
      printf("[FAIL] mt-raw threads must be 1..%u and iterations >= 1\n",
             MT_MAX_THREADS);
      return 1;
    }

  g_mt_raw_blk.v = 0u;
  res = open_target_block(args->dev_path, &g_mt_raw_blk);
  if (res.code != OS_OK)
    {
      printf("[FAIL] open_target_block(%s) failed: code=%u\n",
             target_block_label(args->dev_path), (unsigned int)res.code);
      return 1;
    }

  memset(&g_info_scratch, 0, sizeof(g_info_scratch));
  res = os_block_get_info(g_mt_raw_blk, &g_info_scratch);
  if (res.code != OS_OK ||
      g_info_scratch.sector_bytes != SDMMC_TEST_SECTOR_BYTES ||
      args->read_lba >= g_info_scratch.sector_count)
    {
      printf("[FAIL] Invalid media geometry or read_lba out of range\n");
      (void)os_block_close(g_mt_raw_blk, OS_DEADLINE_MS(500));
      return 1;
    }
  g_mt_raw_expect_sectors = g_info_scratch.sector_count;

  if (args->do_write)
    {
      if ((g_info_scratch.flags & OS_BLOCK_FLAG_READ_ONLY) != 0u ||
          args->write_lba >= g_info_scratch.sector_count ||
          (uint64_t)threads > (g_info_scratch.sector_count - args->write_lba) ||
          (args->read_lba >= args->write_lba &&
           args->read_lba < args->write_lba + (uint64_t)threads))
        {
          printf("[FAIL] Invalid or overlapping --write-lba span for mt-raw\n");
          (void)os_block_close(g_mt_raw_blk, OS_DEADLINE_MS(500));
          return 1;
        }

      res = os_block_read(g_mt_raw_blk,
                          args->write_lba,
                          g_backup_arena,
                          threads,
                          OS_DEADLINE_MS(3000));
      if (res.code != OS_OK)
        {
          printf("[FAIL] Backup read at LBA %" PRIu64 " failed: code=%u\n",
                 args->write_lba, (unsigned int)res.code);
          (void)os_block_close(g_mt_raw_blk, OS_DEADLINE_MS(500));
          return 1;
        }
      backed_up = true;
    }

  res = os_block_read(g_mt_raw_blk,
                      args->read_lba,
                      g_pattern_arena,
                      1u,
                      OS_DEADLINE_MS(2000));
  if (res.code != OS_OK)
    {
      printf("[FAIL] Baseline read at LBA %" PRIu64 " failed: code=%u\n",
             args->read_lba, (unsigned int)res.code);
      (void)os_block_close(g_mt_raw_blk, OS_DEADLINE_MS(500));
      return 1;
    }

  attr_rc = pthread_attr_init(&g_mt_attr);
  if (attr_rc != 0)
    {
      printf("[FAIL] pthread_attr_init failed: %d\n", attr_rc);
      (void)os_block_close(g_mt_raw_blk, OS_DEADLINE_MS(500));
      return 1;
    }
  attr_rc = pthread_attr_setstacksize(&g_mt_attr, MT_WORKER_STACK_BYTES);
  if (attr_rc != 0)
    {
      printf("[FAIL] pthread_attr_setstacksize failed: %d\n", attr_rc);
      (void)pthread_attr_destroy(&g_mt_attr);
      (void)os_block_close(g_mt_raw_blk, OS_DEADLINE_MS(500));
      return 1;
    }

  /* Phase 1: Multi-threaded FIFO waiter queueing (get_info + read + optional write/sync) */
  for (i = 0u; i < threads; i++)
    {
      mt_worker_ctx *w = &g_mt_workers[i];
      int p_rc;

      memset(w, 0, sizeof(*w));
      w->tid = i;
      w->iterations = iterations;
      w->sh_fd = -1;
      w->read_lba = args->read_lba;
      w->write_lba = args->write_lba;
      w->do_write = args->do_write;
      w->allow_cancelled = false;

      p_rc = pthread_create(&g_mt_threads[i], &g_mt_attr, mt_raw_worker_entry,
                            (pthread_addr_t)(uintptr_t)w);
      if (p_rc != 0)
        {
          printf("[FAIL] pthread_create(%" PRIu32 ") failed: %d\n", i, p_rc);
          rc = 1;
          break;
        }
      started++;
    }

  for (i = 0u; i < started; i++)
    {
      (void)pthread_join(g_mt_threads[i], NULL);
      if (g_mt_workers[i].status != 0)
        {
          print_mt_raw_worker_fail("mt-raw", i, &g_mt_workers[i]);
          rc = 1;
        }
    }

  /* Phase 2: Concurrent os_block_abort() + post-abort residual-flag recovery check */
  if (rc == 0)
    {
      started = 0u;
      for (i = 0u; i < threads; i++)
        {
          mt_worker_ctx *w = &g_mt_workers[i];
          w->iterations = iterations;
          w->do_write = false;
          w->allow_cancelled = true;
          w->status = 0;
          if (pthread_create(&g_mt_threads[i], &g_mt_attr, mt_raw_worker_entry,
                             (pthread_addr_t)(uintptr_t)w) != 0)
            {
              rc = 1;
              break;
            }
          started++;
        }

      res = os_block_abort(g_mt_raw_blk);
      if (res.code != OS_OK)
        {
          printf("[FAIL] os_block_abort failed: code=%u\n",
                 (unsigned int)res.code);
          rc = 1;
        }

      for (i = 0u; i < started; i++)
        {
          (void)pthread_join(g_mt_threads[i], NULL);
          if (g_mt_workers[i].status != 0)
            {
              print_mt_raw_worker_fail("mt-raw abort", i, &g_mt_workers[i]);
              rc = 1;
            }
        }

      /* Verify session remains clean & usable immediately after os_block_abort */
      if (rc == 0)
        {
          res = os_block_get_info(g_mt_raw_blk, &g_info_scratch);
          if (res.code == OS_OK)
            {
              res = os_block_read(g_mt_raw_blk,
                                  args->read_lba,
                                  g_aligned_arena,
                                  1u,
                                  OS_DEADLINE_MS(2000));
            }
          if (res.code != OS_OK ||
              memcmp(g_aligned_arena, g_pattern_arena, SDMMC_TEST_SECTOR_BYTES) != 0)
            {
              printf("[FAIL] Post-abort read/get_info verification failed: code=%u\n",
                     (unsigned int)res.code);
              rc = 1;
            }
        }
    }

  (void)pthread_attr_destroy(&g_mt_attr);

  if (backed_up)
    {
      os_result rres = os_block_write(g_mt_raw_blk,
                                      args->write_lba,
                                      g_backup_arena,
                                      threads,
                                      OS_DEADLINE_MS(3000));
      if (rres.code == OS_OK)
        {
          rres = os_block_sync(g_mt_raw_blk, OS_DEADLINE_MS(3000));
        }
      if (rres.code != OS_OK)
        {
          printf("[FAIL] Failed to restore backup sectors at LBA %" PRIu64
                 ": code=%u\n",
                 args->write_lba, (unsigned int)rres.code);
          rc = 1;
        }
    }

  res = os_block_close(g_mt_raw_blk, OS_DEADLINE_MS(1000));
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_block_close failed: code=%u\n", (unsigned int)res.code);
      rc = 1;
    }

  if (rc == 0)
    {
      printf("[PASS] Multi-threaded raw os_block verified on %s @ LBA %" PRIu64
             " (%" PRIu32 " threads x %" PRIu32 " iterations + os_block_abort recovery)\n",
             target_block_label(args->dev_path), args->read_lba,
             threads, iterations);
    }

  return rc;
}

static uint64_t bench_now_us(void)
{
  struct timespec ts;

  if (clock_gettime(CLOCK_MONOTONIC, &ts) != 0 ||
      ts.tv_sec < 0 || ts.tv_nsec < 0)
    {
      return 0u;
    }

  return (uint64_t)ts.tv_sec * UINT64_C(1000000) +
         (uint64_t)ts.tv_nsec / UINT64_C(1000);
}

static void bench_fill_chunk(uint8_t *buf, size_t len, uint32_t chunk_idx)
{
  uint32_t *w = (uint32_t *)(uintptr_t)buf;
  size_t words = len / 4u;
  uint32_t v = UINT32_C(0xA5110001) ^ (chunk_idx * UINT32_C(0x9E3779B1));
  size_t i;

  for (i = 0u; i < words; i++)
    {
      v = (v * UINT32_C(1664525)) + UINT32_C(1013904223);
      w[i] = v;
    }
}

static bool bench_verify_chunk(const uint8_t *buf,
                               size_t len,
                               uint32_t chunk_idx,
                               size_t *out_bad_off)
{
  const uint32_t *w = (const uint32_t *)(uintptr_t)buf;
  size_t words = len / 4u;
  uint32_t v = UINT32_C(0xA5110001) ^ (chunk_idx * UINT32_C(0x9E3779B1));
  size_t i;

  for (i = 0u; i < words; i++)
    {
      v = (v * UINT32_C(1664525)) + UINT32_C(1013904223);
      if (w[i] != v)
        {
          *out_bad_off = i * 4u;
          return false;
        }
    }

  return true;
}

static void print_rate_line(const char *label,
                            uint64_t total_bytes,
                            uint64_t elapsed_us,
                            uint64_t max_chunk_us)
{
  uint64_t eff_us = elapsed_us > 0u ? elapsed_us : 1u;
  uint64_t kbps = (total_bytes * UINT64_C(1000)) / eff_us;
  uint64_t mb_int = kbps / UINT64_C(1024);
  uint64_t mb_frac = ((kbps % UINT64_C(1024)) * UINT64_C(100)) / UINT64_C(1024);
  uint64_t ms_int = elapsed_us / UINT64_C(1000);
  uint64_t max_ms = max_chunk_us / UINT64_C(1000);
  uint64_t max_tenths = (max_chunk_us % UINT64_C(1000)) / UINT64_C(100);

  printf("  %-14s : %" PRIu64 ".%02" PRIu64 " MiB/s (%" PRIu64
         " KiB/s, %" PRIu64 " ms total, max_io=%" PRIu64 ".%" PRIu64 " ms)\n",
         label, mb_int, mb_frac, kbps, ms_int, max_ms, max_tenths);
}

__attribute__((noinline))
static int cmd_bench_raw(const char *dev_path, uint32_t size_mb)
{
  os_block blk;
  uint32_t chunks;
  uint32_t i;
  uint64_t total_bytes;
  uint64_t start_us;
  uint64_t elapsed_us;
  uint64_t max_io_us = 0u;
  uint64_t lba = 1u;
  uint64_t max_lba;
  os_result res;

  if (size_mb == 0u || size_mb > BENCH_MAX_MB)
    {
      printf("[FAIL] bench size_mb must be 1..%u\n", BENCH_MAX_MB);
      return 1;
    }

  blk.v = 0u;
  res = open_target_block(dev_path, &blk);
  if (res.code != OS_OK)
    {
      printf("[FAIL] open_target_block(%s) failed: code=%u\n",
             target_block_label(dev_path), (unsigned int)res.code);
      return 1;
    }

  memset(&g_info_scratch, 0, sizeof(g_info_scratch));
  res = os_block_get_info(blk, &g_info_scratch);
  if (res.code != OS_OK ||
      g_info_scratch.sector_bytes != SDMMC_TEST_SECTOR_BYTES ||
      g_info_scratch.sector_count <= (uint64_t)BENCH_CHUNK_SECTORS + 1u)
    {
      printf("[FAIL] Invalid media geometry for raw bench\n");
      (void)os_block_close(blk, OS_DEADLINE_MS(500));
      return 1;
    }

  max_lba = g_info_scratch.sector_count - (uint64_t)BENCH_CHUNK_SECTORS;
  chunks = (size_mb * 1024u * 1024u) / BENCH_CHUNK_BYTES;
  total_bytes = (uint64_t)chunks * (uint64_t)BENCH_CHUNK_BYTES;

  printf("=== Raw Sequential Read Bench (%s, %" PRIu32 " MiB, %u KiB/burst, %u Hz %u-bit) ===\n",
         target_block_label(dev_path), size_mb,
         (unsigned int)(BENCH_CHUNK_BYTES / 1024u),
         (unsigned int)g_info_scratch.bus_hz,
         (unsigned int)g_info_scratch.bus_width);

  start_us = bench_now_us();
  for (i = 0u; i < chunks; i++)
    {
      uint64_t t0 = bench_now_us();
      uint64_t dt;

      if (lba > max_lba)
        {
          lba = 1u;
        }

      res = os_block_read(blk, lba, g_bench_buf, BENCH_CHUNK_SECTORS,
                          OS_DEADLINE_MS(5000));
      dt = bench_now_us() - t0;
      if (dt > max_io_us)
        {
          max_io_us = dt;
        }
      if (res.code != OS_OK)
        {
          printf("[FAIL] Raw read failed at chunk %" PRIu32 " (LBA %" PRIu64
                 "): code=%u\n",
                 i, lba, (unsigned int)res.code);
          (void)os_block_close(blk, OS_DEADLINE_MS(500));
          return 1;
        }

      lba += BENCH_CHUNK_SECTORS;
    }
  elapsed_us = bench_now_us() - start_us;
  (void)os_block_close(blk, OS_DEADLINE_MS(1000));

  print_rate_line("Raw Read", total_bytes, elapsed_us, max_io_us);
  printf("[PASS] Raw sequential read bench completed (%" PRIu32 " MiB)\n",
         size_mb);
  return 0;
}

__attribute__((noinline))
static int cmd_bench_vfs(const char *mount_dir, uint32_t size_mb)
{
  size_t dir_len;
  const char *prefix;
  int path_len;
  int fd;
  uint32_t chunks;
  uint32_t i;
  uint64_t total_bytes;
  uint64_t t_start;
  uint64_t t_wr_only;
  uint64_t t_wr_sync;
  uint64_t t_rd;
  uint64_t max_wr_us = 0u;
  uint64_t max_rd_us = 0u;

  if (mount_dir == NULL || mount_dir[0] == '\0' ||
      size_mb == 0u || size_mb > BENCH_MAX_MB)
    {
      printf("[FAIL] bench mount_dir must be non-empty and size_mb 1..%u\n",
             BENCH_MAX_MB);
      return 1;
    }

  dir_len = strlen(mount_dir);
  if (dir_len >= sizeof(g_mt_norm_dir))
    {
      printf("[FAIL] Mount directory path too long\n");
      return 1;
    }
  memcpy(g_mt_norm_dir, mount_dir, dir_len + 1u);
  while (dir_len > 1u && g_mt_norm_dir[dir_len - 1u] == '/')
    {
      g_mt_norm_dir[--dir_len] = '\0';
    }
  prefix = (strcmp(g_mt_norm_dir, "/") == 0) ? "" : g_mt_norm_dir;

  memset(&g_stat_scratch, 0, sizeof(g_stat_scratch));
  if (stat(g_mt_norm_dir, &g_stat_scratch) != 0 ||
      !S_ISDIR(g_stat_scratch.st_mode))
    {
      printf("[FAIL] Mount directory '%s' is not accessible (errno=%d)\n",
             g_mt_norm_dir, errno);
      return 1;
    }

  path_len = snprintf(g_mt_shared_path, sizeof(g_mt_shared_path),
                      "%s/sd_bench.bin", prefix);
  if (path_len <= 0 || (size_t)path_len >= sizeof(g_mt_shared_path))
    {
      printf("[FAIL] Bench file path too long\n");
      return 1;
    }

  chunks = (size_mb * 1024u * 1024u) / BENCH_CHUNK_BYTES;
  total_bytes = (uint64_t)chunks * (uint64_t)BENCH_CHUNK_BYTES;

  printf("=== VFS Sequential File Bench ('%s', %" PRIu32 " MiB, %u KiB/chunk) ===\n",
         g_mt_shared_path, size_mb, (unsigned int)(BENCH_CHUNK_BYTES / 1024u));

  fd = open(g_mt_shared_path, O_CREAT | O_TRUNC | O_WRONLY, 0666);
  if (fd < 0)
    {
      printf("[FAIL] open('%s', O_WRONLY) failed: errno=%d\n",
             g_mt_shared_path, errno);
      return 1;
    }

  t_start = bench_now_us();
  for (i = 0u; i < chunks; i++)
    {
      uint64_t t0;
      uint64_t dt;
      ssize_t n;

      bench_fill_chunk(g_bench_buf, BENCH_CHUNK_BYTES, i);
      t0 = bench_now_us();
      n = write(fd, g_bench_buf, BENCH_CHUNK_BYTES);
      dt = bench_now_us() - t0;
      if (dt > max_wr_us)
        {
          max_wr_us = dt;
        }
      if (n != (ssize_t)BENCH_CHUNK_BYTES)
        {
          int err = (n < 0) ? errno : EIO;
          printf("[FAIL] write failed at chunk %" PRIu32 " (n=%zd, errno=%d)\n",
                 i, n, err);
          (void)close(fd);
          (void)unlink(g_mt_shared_path);
          return 1;
        }
    }
  t_wr_only = bench_now_us() - t_start;

  if (fsync(fd) != 0)
    {
      int err = errno;
      printf("[FAIL] fsync failed: errno=%d\n", err);
      (void)close(fd);
      (void)unlink(g_mt_shared_path);
      return 1;
    }
  (void)close(fd);
  t_wr_sync = bench_now_us() - t_start;

  fd = open(g_mt_shared_path, O_RDONLY);
  if (fd < 0)
    {
      printf("[FAIL] open('%s', O_RDONLY) failed: errno=%d\n",
             g_mt_shared_path, errno);
      (void)unlink(g_mt_shared_path);
      return 1;
    }

  t_start = bench_now_us();
  for (i = 0u; i < chunks; i++)
    {
      uint64_t t0 = bench_now_us();
      uint64_t dt;
      ssize_t n;
      size_t bad_off = 0u;

      n = read(fd, g_bench_buf, BENCH_CHUNK_BYTES);
      dt = bench_now_us() - t0;
      if (dt > max_rd_us)
        {
          max_rd_us = dt;
        }
      if (n != (ssize_t)BENCH_CHUNK_BYTES)
        {
          int err = (n < 0) ? errno : EIO;
          printf("[FAIL] read failed at chunk %" PRIu32 " (n=%zd, errno=%d)\n",
                 i, n, err);
          (void)close(fd);
          (void)unlink(g_mt_shared_path);
          return 1;
        }
      if (!bench_verify_chunk(g_bench_buf, BENCH_CHUNK_BYTES, i, &bad_off))
        {
          printf("[FAIL] Data mismatch at chunk %" PRIu32 " offset %zu!\n",
                 i, bad_off);
          (void)close(fd);
          (void)unlink(g_mt_shared_path);
          return 1;
        }
    }
  t_rd = bench_now_us() - t_start;
  (void)close(fd);
  (void)unlink(g_mt_shared_path);

  print_rate_line("File Write", total_bytes, t_wr_only, max_wr_us);
  print_rate_line("Write+fsync", total_bytes, t_wr_sync, max_wr_us);
  print_rate_line("File Read+Ver", total_bytes, t_rd, max_rd_us);
  printf("[PASS] VFS sequential bench verified (%" PRIu32 " MiB)\n", size_mb);
  return 0;
}

__attribute__((noinline))
static int cmd_automount(const char *action, const char *mount_dir)
{
  os_result res;

  if (action == NULL || strcmp(action, "status") == 0)
    {
      uint32_t count = os_block_automount_count();
      uint32_t i;

      if (count == 0u)
        {
          printf("=== Typed Block Automount Status ===\n");
          printf("  State   : STOPPED\n");
          printf("  Device  : <none> -> <none>\n");
          return 0;
        }

      for (i = 0u; i < count; i++)
        {
          memset(&g_am_info_scratch, 0, sizeof(g_am_info_scratch));
          res = os_block_automount_get_info_at(i,
                                               &g_am_info_scratch,
                                               g_am_dev_scratch,
                                               sizeof(g_am_dev_scratch),
                                               g_am_mp_scratch,
                                               sizeof(g_am_mp_scratch));
          if (res.code != OS_OK)
            {
              printf("[FAIL] os_block_automount_get_info_at(%" PRIu32
                     ") failed: code=%u\n",
                     i, (unsigned int)res.code);
              return 1;
            }

          printf("=== Typed Block Automount Status [%" PRIu32 "] ===\n", i);
          printf("  State   : %s\n",
                 g_am_info_scratch.running ? "RUNNING" : "STOPPED");
          printf("  Device  : %s -> %s\n",
                 (g_am_info_scratch.dev_path != NULL &&
                  g_am_info_scratch.dev_path[0] != '\0')
                   ? g_am_info_scratch.dev_path : "<none>",
                 (g_am_info_scratch.mount_point != NULL &&
                  g_am_info_scratch.mount_point[0] != '\0')
                   ? g_am_info_scratch.mount_point : "<none>");
          printf("  Media   : present=%s, mounted=%s\n",
                 g_am_info_scratch.present ? "YES" : "NO",
                 g_am_info_scratch.mounted ? "YES" : "NO");
          printf("  Events  : insert=%" PRIu32 ", remove=%" PRIu32
                 ", mount_ok=%" PRIu32 ", mount_fail=%" PRIu32
                 ", last_errno=%d\n",
                 g_am_info_scratch.insert_count,
                 g_am_info_scratch.remove_count,
                 g_am_info_scratch.mount_ok_count,
                 g_am_info_scratch.mount_fail_count,
                 g_am_info_scratch.last_mount_errno);
        }
      return 0;
    }

  if (strcmp(action, "stop") == 0)
    {
      res = os_block_automount_stop_all();
      if (res.code != OS_OK)
        {
          printf("[FAIL] os_block_automount_stop_all failed: code=%u\n",
                 (unsigned int)res.code);
          return 1;
        }

      printf("[PASS] Automount stopped (VFS unmounted if previously mounted)\n");
      return 0;
    }

  if (strcmp(action, "start") == 0)
    {
#ifdef OS_ALIAS_SDCARD
      const char *mp = (mount_dir != NULL && mount_dir[0] != '\0')
                         ? mount_dir : "/mnt/sd";
      res = os_block_automount_start(OS_ALIAS_SDCARD, mp, "vfat");
      if (res.code != OS_OK)
        {
          printf("[FAIL] os_block_automount_start(%s) failed: code=%u\n",
                 mp, (unsigned int)res.code);
          return 1;
        }

      printf("[PASS] Automount started on %s -> %s\n", "OS_ALIAS_SDCARD", mp);
      return 0;
#else
      (void)mount_dir;
      printf("[FAIL] No OS_ALIAS_SDCARD configured on this board\n");
      return 1;
#endif
    }

  printf("[FAIL] Unknown automount action '%s' (expected start|stop|status)\n",
         action);
  return 1;
}

static void print_usage(const char *prog)
{
  printf("Usage:\n");
  printf("  %s info [--dev /dev/typed/<name>] [--vfs /dev/sd0]\n", prog);
  printf("  %s raw [--dev /dev/typed/<name>] [--lba <n>] [--sectors <1..4>] [--write-lba <n>]\n", prog);
  printf("  %s mt-raw [threads 1..4] [iterations] [--dev /dev/typed/<name>] [--lba <n>] [--write-lba <n>]\n", prog);
  printf("  %s mt-vfs [mount_dir] [threads 1..4] [iterations] [--dev /dev/typed/<name>]\n", prog);
  printf("  %s bench [mount_dir|raw] [size_mb 1..%u]\n", prog, BENCH_MAX_MB);
  printf("  %s automount [status|stop|start [mount_dir]]\n", prog);
}

static bool is_nonempty_arg(const char *s)
{
  return s != NULL && s[0] != '\0';
}

int main(int argc, char *argv[])
{
  const char *prog =
    (argc > 0 && is_nonempty_arg(argv[0])) ? argv[0] : "typed_sdmmc_test";
  const char *subcmd = (argc >= 2) ? argv[1] : "info";
  int rc;

  if (pthread_mutex_trylock(&g_cmd_lock) != 0)
    {
      printf("[FAIL] Another %s instance is already running\n", prog);
      return 1;
    }

  if (!is_nonempty_arg(subcmd))
    {
      print_usage(prog);
      (void)pthread_mutex_unlock(&g_cmd_lock);
      return 1;
    }

  if (strcmp(subcmd, "info") == 0)
    {
      const char *dev_path = NULL;
      const char *vfs_path = "/dev/sd0";
      int idx = 2;

      while (idx < argc)
        {
          if (strcmp(argv[idx], "--dev") == 0 && (idx + 1) < argc &&
              is_nonempty_arg(argv[idx + 1]))
            {
              dev_path = argv[idx + 1];
              idx += 2;
            }
          else if (strcmp(argv[idx], "--vfs") == 0 && (idx + 1) < argc &&
                   is_nonempty_arg(argv[idx + 1]))
            {
              vfs_path = argv[idx + 1];
              idx += 2;
            }
          else
            {
              print_usage(prog);
              (void)pthread_mutex_unlock(&g_cmd_lock);
              return 1;
            }
        }

      rc = cmd_info(dev_path, vfs_path);
    }
  else if (strcmp(subcmd, "raw") == 0)
    {
      int idx = 2;

      memset(&g_raw_args, 0, sizeof(g_raw_args));
      g_raw_args.read_lba = 0u;
      g_raw_args.sectors  = 2u;
      g_raw_args.do_write = false;

      while (idx < argc)
        {
          if (strcmp(argv[idx], "--dev") == 0 && (idx + 1) < argc &&
              is_nonempty_arg(argv[idx + 1]))
            {
              g_raw_args.dev_path = argv[idx + 1];
              idx += 2;
            }
          else if (strcmp(argv[idx], "--lba") == 0 && (idx + 1) < argc &&
                   parse_u64_arg(argv[idx + 1], &g_raw_args.read_lba))
            {
              idx += 2;
            }
          else if (strcmp(argv[idx], "--sectors") == 0 && (idx + 1) < argc &&
                   parse_u32_arg(argv[idx + 1], &g_raw_args.sectors) &&
                   g_raw_args.sectors >= 1u &&
                   g_raw_args.sectors <= SDMMC_TEST_MAX_SECTORS)
            {
              idx += 2;
            }
          else if (strcmp(argv[idx], "--write-lba") == 0 && (idx + 1) < argc &&
                   parse_u64_arg(argv[idx + 1], &g_raw_args.write_lba))
            {
              g_raw_args.do_write = true;
              idx += 2;
            }
          else
            {
              print_usage(prog);
              (void)pthread_mutex_unlock(&g_cmd_lock);
              return 1;
            }
        }

      rc = cmd_raw(&g_raw_args);
    }
  else if (strcmp(subcmd, "mt-raw") == 0)
    {
      uint32_t pos_idx = 0u;
      int idx = 2;

      memset(&g_raw_args, 0, sizeof(g_raw_args));
      /* Default to LBA 1 (overridable via --lba) so high-iteration concurrent
       * reads do not trip white-label SD controller LBA-0 factory/MP knock
       * sequences (e.g., Chipsbank CBM3688C after ~64 consecutive CMD17(0)).
       */
      g_raw_args.read_lba   = 1u;
      g_raw_args.threads    = MT_DEFAULT_THREADS;
      g_raw_args.iterations = MT_DEFAULT_ITERATIONS;
      g_raw_args.do_write   = false;

      while (idx < argc)
        {
          if (strcmp(argv[idx], "--dev") == 0 && (idx + 1) < argc &&
              is_nonempty_arg(argv[idx + 1]))
            {
              g_raw_args.dev_path = argv[idx + 1];
              idx += 2;
            }
          else if (strcmp(argv[idx], "--lba") == 0 && (idx + 1) < argc &&
                   parse_u64_arg(argv[idx + 1], &g_raw_args.read_lba))
            {
              idx += 2;
            }
          else if (strcmp(argv[idx], "--write-lba") == 0 && (idx + 1) < argc &&
                   parse_u64_arg(argv[idx + 1], &g_raw_args.write_lba))
            {
              g_raw_args.do_write = true;
              idx += 2;
            }
          else if (pos_idx == 0u && parse_u32_arg(argv[idx], &g_raw_args.threads))
            {
              pos_idx++;
              idx++;
            }
          else if (pos_idx == 1u && parse_u32_arg(argv[idx], &g_raw_args.iterations))
            {
              pos_idx++;
              idx++;
            }
          else
            {
              print_usage(prog);
              (void)pthread_mutex_unlock(&g_cmd_lock);
              return 1;
            }
        }

      rc = cmd_mt_raw(&g_raw_args);
    }
  else if (strcmp(subcmd, "mt-vfs") == 0)
    {
      const char *mount_dir = "/mnt/sd";
      const char *dev_path  = NULL;
      uint32_t threads      = MT_DEFAULT_THREADS;
      uint32_t iterations   = MT_DEFAULT_ITERATIONS;
      uint32_t pos_idx      = 0u;
      int idx               = 2;

      while (idx < argc)
        {
          if (strcmp(argv[idx], "--dev") == 0 && (idx + 1) < argc &&
              is_nonempty_arg(argv[idx + 1]))
            {
              dev_path = argv[idx + 1];
              idx += 2;
            }
          else if (pos_idx == 0u && is_nonempty_arg(argv[idx]) &&
                   argv[idx][0] != '-')
            {
              mount_dir = argv[idx];
              pos_idx++;
              idx++;
            }
          else if (pos_idx == 1u && parse_u32_arg(argv[idx], &threads))
            {
              pos_idx++;
              idx++;
            }
          else if (pos_idx == 2u && parse_u32_arg(argv[idx], &iterations))
            {
              pos_idx++;
              idx++;
            }
          else
            {
              print_usage(prog);
              (void)pthread_mutex_unlock(&g_cmd_lock);
              return 1;
            }
        }

      rc = cmd_mt_vfs(mount_dir, dev_path, threads, iterations);
    }
  else if (strcmp(subcmd, "bench") == 0)
    {
      const char *target = "/mnt/sd";
      uint32_t size_mb = 0u;
      bool has_size = false;
      bool ok = true;
      int idx = 2;

      if (idx < argc && is_nonempty_arg(argv[idx]))
        {
          if (parse_u32_arg(argv[idx], &size_mb))
            {
              has_size = true;
              idx++;
            }
          else
            {
              target = argv[idx];
              idx++;
            }
        }
      if (idx < argc)
        {
          if (!has_size && parse_u32_arg(argv[idx], &size_mb))
            {
              has_size = true;
              idx++;
            }
          else
            {
              ok = false;
            }
        }
      if (idx < argc)
        {
          ok = false;
        }

      if (!ok)
        {
          print_usage(prog);
          rc = 1;
        }
      else if (strcmp(target, "raw") == 0)
        {
          rc = cmd_bench_raw(NULL, has_size ? size_mb : BENCH_DEFAULT_RAW_MB);
        }
      else
        {
          rc = cmd_bench_vfs(target, has_size ? size_mb : BENCH_DEFAULT_VFS_MB);
        }
    }
  else if (strcmp(subcmd, "automount") == 0)
    {
      const char *action = (argc >= 3 && is_nonempty_arg(argv[2]))
                             ? argv[2] : "status";
      const char *mount_dir = (argc >= 4 && is_nonempty_arg(argv[3]))
                                ? argv[3] : "/mnt/sd";
      if (argc > 4)
        {
          print_usage(prog);
          rc = 1;
        }
      else
        {
          rc = cmd_automount(action, mount_dir);
        }
    }
  else
    {
      print_usage(prog);
      rc = 1;
    }

  (void)pthread_mutex_unlock(&g_cmd_lock);
  return rc;
}
