/****************************************************************************
 * apps/testing/typed_mtd_test/typed_mtd_test_main.c
 *
 * Controller-agnostic on-board verification utility for OS_FAMILY_MTD
 * devices (STM32H7 QUADSPI Dual-Flash, OCTOSPI, SPI NOR, etc.) via the
 * typed MTD API (<nuttx/typed/mtd.h>).
 ****************************************************************************/

#include <nuttx/config.h>

#include <inttypes.h>
#include <stdbool.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#ifdef CONFIG_OS_MTD
#  include <nuttx/typed/mtd.h>
#  include <nuttx/typed/types.h>
#endif

#ifdef CONFIG_OS_MTD

#define MTD_TEST_DEFAULT_PATH    "/dev/typed/storage"
#define MTD_TEST_PATH_PREFIX     "/dev/typed/"
#define MTD_TEST_PATH_MAX        64u
#define MTD_TEST_BENCH_BYTES     UINT32_C(1048576) /* 1 MB sequential XIP read */

static void fill_pattern(uint8_t *buf, uint32_t len, uint64_t seed)
{
  uint32_t state = (uint32_t)(seed ^ UINT64_C(0xA55A1357));
  uint32_t i;

  for (i = 0u; i < len; i++)
    {
      state ^= state << 13;
      state ^= state >> 17;
      state ^= state << 5;
      buf[i] = (uint8_t)(state ^ (i * 0x5Du));
    }
}

static bool parse_offset_arg(const char *arg, uint64_t *out)
{
  char *endp = NULL;
  unsigned long long val;

  if (arg == NULL || arg[0] == '\0')
    {
      return false;
    }

  val = strtoull(arg, &endp, 0);
  if (endp == arg || *endp != '\0')
    {
      return false;
    }

  *out = (uint64_t)val;
  return true;
}

static bool resolve_dev_path(const char *spec, char *out, size_t out_size)
{
  int n;

  if (spec == NULL || spec[0] == '\0')
    {
      spec = MTD_TEST_DEFAULT_PATH;
    }

  if (spec[0] == '/')
    {
      n = snprintf(out, out_size, "%s", spec);
    }
  else
    {
      n = snprintf(out, out_size, "%s%s", MTD_TEST_PATH_PREFIX, spec);
    }

  return n > 0 && (size_t)n < out_size;
}

static int open_mtd_dev(const char *path,
                        os_mtd *out_mtd,
                        os_mtd_info *out_info)
{
  os_result res;

  *out_mtd = OS_MTD_INVALID;
  res = os_mtd_open_path(path, out_mtd);
  if (res.code != OS_OK)
    {
      printf("mtd_test: os_mtd_open_path(\"%s\") failed "
             "(code=%u domain=%u detail=%lu)\n",
             path,
             (unsigned int)res.code,
             (unsigned int)res.domain,
             (unsigned long)res.detail);
      return EXIT_FAILURE;
    }

  memset(out_info, 0, sizeof(*out_info));
  res = os_mtd_get_info(*out_mtd, out_info);
  if (res.code != OS_OK)
    {
      printf("mtd_test: os_mtd_get_info failed (code=%u detail=%lu)\n",
             (unsigned int)res.code,
             (unsigned long)res.detail);
      (void)os_mtd_close(*out_mtd, OS_DEADLINE_MS(2000));
      return EXIT_FAILURE;
    }

  return EXIT_SUCCESS;
}

static bool resolve_test_offset(const os_mtd_info *info,
                                bool has_explicit,
                                uint64_t explicit_offset,
                                uint64_t *out_offset)
{
  uint64_t offset;

  if (info->erase_size == 0u || info->total_bytes < (uint64_t)info->erase_size)
    {
      return false;
    }

  offset = has_explicit ? explicit_offset :
                          (info->total_bytes - (uint64_t)info->erase_size);
  if (offset >= info->total_bytes ||
      (offset % info->erase_size) != 0u ||
      (uint64_t)info->erase_size > info->total_bytes - offset)
    {
      return false;
    }

  *out_offset = offset;
  return true;
}

static int cmd_info(const char *path)
{
  os_mtd mtd;
  os_mtd_info info;

  if (open_mtd_dev(path, &mtd, &info) != EXIT_SUCCESS)
    {
      return EXIT_FAILURE;
    }

  printf("MTD info (%s):\n", path);
  printf("  total_bytes : %" PRIu64 " (%" PRIu64 " MB)\n",
         info.total_bytes,
         info.total_bytes >> 20);
  printf("  erase_size  : %" PRIu32 " B\n", info.erase_size);
  printf("  page_size   : %" PRIu32 " B\n", info.page_size);
  printf("  jedec_id    : 0x%06" PRIX32 "\n", info.jedec_id);
  printf("  xip_base    : 0x%08" PRIXPTR "\n", info.xip_base);
  printf("  caps        : 0x%08" PRIX32 " (XIP=%s)\n",
         info.caps,
         (info.caps & OS_MTD_CAP_XIP) != 0u ? "yes" : "no");

  (void)os_mtd_close(mtd, OS_DEADLINE_MS(2000));
  return EXIT_SUCCESS;
}

static int cmd_rw(const char *path, bool has_offset, uint64_t req_offset)
{
  os_mtd mtd;
  os_mtd_info info;
  uint64_t offset = 0u;
  uint8_t *tx_buf = NULL;
  uint8_t *rx_buf = NULL;
  uint32_t sector_bytes;
  uint32_t i;
  uint64_t t0;
  uint64_t t_erase;
  uint64_t t_write;
  uint64_t t_read;
  os_result res;
  int ret = EXIT_FAILURE;

  if (open_mtd_dev(path, &mtd, &info) != EXIT_SUCCESS)
    {
      return EXIT_FAILURE;
    }

  if (!resolve_test_offset(&info, has_offset, req_offset, &offset))
    {
      printf("mtd_test rw: invalid offset 0x%" PRIX64
             " (erase_size=%" PRIu32 ", total=0x%" PRIX64 ")\n",
             req_offset, info.erase_size, info.total_bytes);
      goto cleanup;
    }

  sector_bytes = info.erase_size;
  tx_buf = (uint8_t *)malloc(sector_bytes);
  rx_buf = (uint8_t *)malloc(sector_bytes);
  if (tx_buf == NULL || rx_buf == NULL)
    {
      printf("mtd_test rw: out of memory (%" PRIu32 " B)\n", sector_bytes);
      goto cleanup;
    }

  printf("mtd_test rw (%s): offset=0x%08" PRIX64 " len=%" PRIu32 " B\n",
         path, offset, sector_bytes);

  /* 1. Erase sector & verify all 0xFF */
  t0 = os_typed_now_ns();
  res = os_mtd_erase(mtd, offset, sector_bytes, OS_DEADLINE_MS(5000));
  t_erase = (os_typed_now_ns() - t0) / UINT64_C(1000);
  if (res.code != OS_OK)
    {
      printf("  FAIL: erase failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  memset(rx_buf, 0, sector_bytes);
  res = os_mtd_read(mtd, offset, rx_buf, sector_bytes, OS_DEADLINE_MS(2000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: post-erase read failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  for (i = 0u; i < sector_bytes; i++)
    {
      if (rx_buf[i] != 0xFFu)
        {
          printf("  FAIL: post-erase non-0xFF at +0x%" PRIX32 " (got 0x%02X)\n",
                 i, (unsigned int)rx_buf[i]);
          goto cleanup;
        }
    }

  /* 2. Program pseudo-random pattern across all pages of the sector */
  fill_pattern(tx_buf, sector_bytes, offset);
  t0 = os_typed_now_ns();
  res = os_mtd_write(mtd, offset, tx_buf, sector_bytes, OS_DEADLINE_MS(5000));
  t_write = (os_typed_now_ns() - t0) / UINT64_C(1000);
  if (res.code != OS_OK)
    {
      printf("  FAIL: write failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  /* 3. Read back & compare byte-for-byte */
  memset(rx_buf, 0, sector_bytes);
  t0 = os_typed_now_ns();
  res = os_mtd_read(mtd, offset, rx_buf, sector_bytes, OS_DEADLINE_MS(2000));
  t_read = (os_typed_now_ns() - t0) / UINT64_C(1000);
  if (res.code != OS_OK)
    {
      printf("  FAIL: verify read failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  for (i = 0u; i < sector_bytes; i++)
    {
      if (rx_buf[i] != tx_buf[i])
        {
          printf("  FAIL: mismatch at +0x%" PRIX32
                 " (exp=0x%02X got=0x%02X)\n",
                 i, (unsigned int)tx_buf[i], (unsigned int)rx_buf[i]);
          goto cleanup;
        }
    }

  printf("  PASS: %" PRIu32 " B verified at 0x%08" PRIX64
         " (erase=%" PRIu64 " us, write=%" PRIu64 " us, read=%" PRIu64 " us)\n",
         sector_bytes, offset, t_erase, t_write, t_read);
  ret = EXIT_SUCCESS;

cleanup:
  free(rx_buf);
  free(tx_buf);
  (void)os_mtd_close(mtd, OS_DEADLINE_MS(2000));
  return ret;
}

static int run_unaligned_slice(os_mtd mtd,
                               uint64_t sector_base,
                               uint32_t sector_bytes,
                               uint32_t rel_off,
                               uint32_t slice_len,
                               uint8_t *tx_buf,
                               uint8_t *rx_buf)
{
  const uint8_t left_sentinel  = 0xA5u;
  const uint8_t right_sentinel = 0x5Au;
  uint32_t i;
  os_result res;

  if (rel_off == 0u || slice_len == 0u ||
      rel_off + slice_len + 1u > sector_bytes)
    {
      printf("  FAIL: internal slice bounds error (off=%" PRIu32
             " len=%" PRIu32 " sector=%" PRIu32 ")\n",
             rel_off, slice_len, sector_bytes);
      return EXIT_FAILURE;
    }

  res = os_mtd_erase(mtd, sector_base, sector_bytes, OS_DEADLINE_MS(5000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: erase failed for +%" PRIu32 "/%" PRIu32 "B (code=%u)\n",
             rel_off, slice_len, (unsigned int)res.code);
      return EXIT_FAILURE;
    }

  /* Write adjacent sentinel bytes before writing the unaligned slice to verify
   * Dual-Flash 0xFF padding never corrupts neighboring programmed bytes.
   */
  res = os_mtd_write(mtd, sector_base + (uint64_t)(rel_off - 1u),
                     &left_sentinel, 1u, OS_DEADLINE_MS(2000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: left sentinel write failed (code=%u)\n",
             (unsigned int)res.code);
      return EXIT_FAILURE;
    }

  res = os_mtd_write(mtd, sector_base + (uint64_t)(rel_off + slice_len),
                     &right_sentinel, 1u, OS_DEADLINE_MS(2000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: right sentinel write failed (code=%u)\n",
             (unsigned int)res.code);
      return EXIT_FAILURE;
    }

  fill_pattern(tx_buf, slice_len,
               sector_base ^ ((uint64_t)rel_off << 16) ^ slice_len);
  res = os_mtd_write(mtd, sector_base + (uint64_t)rel_off,
                     tx_buf, slice_len, OS_DEADLINE_MS(5000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: unaligned write +%" PRIu32 "/%" PRIu32 "B failed (code=%u)\n",
             rel_off, slice_len, (unsigned int)res.code);
      return EXIT_FAILURE;
    }

  /* 1. Direct unaligned readback of exact slice */
  memset(rx_buf, 0xEE, slice_len);
  res = os_mtd_read(mtd, sector_base + (uint64_t)rel_off,
                    rx_buf, slice_len, OS_DEADLINE_MS(2000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: unaligned read +%" PRIu32 "/%" PRIu32 "B failed (code=%u)\n",
             rel_off, slice_len, (unsigned int)res.code);
      return EXIT_FAILURE;
    }

  for (i = 0u; i < slice_len; i++)
    {
      if (rx_buf[i] != tx_buf[i])
        {
          printf("  FAIL: unaligned slice +%" PRIu32 "/%" PRIu32
                 "B mismatch at +%" PRIu32 " (exp=0x%02X got=0x%02X)\n",
                 rel_off, slice_len, i,
                 (unsigned int)tx_buf[i], (unsigned int)rx_buf[i]);
          return EXIT_FAILURE;
        }
    }

  /* 2. Full-sector readback verifying adjacent sentinels and untouched 0xFF */
  memset(rx_buf, 0, sector_bytes);
  res = os_mtd_read(mtd, sector_base, rx_buf, sector_bytes, OS_DEADLINE_MS(2000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: full-sector verify read failed (code=%u)\n",
             (unsigned int)res.code);
      return EXIT_FAILURE;
    }

  if (rx_buf[rel_off - 1u] != left_sentinel)
    {
      printf("  FAIL: left neighbor clobbered at +%" PRIu32
             " (exp=0x%02X got=0x%02X)\n",
             rel_off - 1u, (unsigned int)left_sentinel,
             (unsigned int)rx_buf[rel_off - 1u]);
      return EXIT_FAILURE;
    }

  if (rx_buf[rel_off + slice_len] != right_sentinel)
    {
      printf("  FAIL: right neighbor clobbered at +%" PRIu32
             " (exp=0x%02X got=0x%02X)\n",
             rel_off + slice_len, (unsigned int)right_sentinel,
             (unsigned int)rx_buf[rel_off + slice_len]);
      return EXIT_FAILURE;
    }

  if (memcmp(rx_buf + rel_off, tx_buf, slice_len) != 0)
    {
      printf("  FAIL: full-sector payload mismatch for +%" PRIu32 "/%" PRIu32 "B\n",
             rel_off, slice_len);
      return EXIT_FAILURE;
    }

  return EXIT_SUCCESS;
}

static int cmd_unaligned(const char *path, bool has_offset, uint64_t req_offset)
{
  os_mtd mtd;
  os_mtd_info info;
  uint64_t offset = 0u;
  uint8_t *tx_buf = NULL;
  uint8_t *rx_buf = NULL;
  uint32_t sector_bytes;
  uint32_t page_bytes;
  int ret = EXIT_FAILURE;

  if (open_mtd_dev(path, &mtd, &info) != EXIT_SUCCESS)
    {
      return EXIT_FAILURE;
    }

  if (!resolve_test_offset(&info, has_offset, req_offset, &offset))
    {
      printf("mtd_test unaligned: invalid offset 0x%" PRIX64 "\n", req_offset);
      goto cleanup;
    }

  sector_bytes = info.erase_size;
  page_bytes   = info.page_size;
  if (page_bytes == 0u || sector_bytes < page_bytes * 2u)
    {
      printf("mtd_test unaligned: unsupported geometry (erase=%" PRIu32
             " page=%" PRIu32 ")\n", sector_bytes, page_bytes);
      goto cleanup;
    }

  tx_buf = (uint8_t *)malloc(sector_bytes);
  rx_buf = (uint8_t *)malloc(sector_bytes);
  if (tx_buf == NULL || rx_buf == NULL)
    {
      printf("mtd_test unaligned: out of memory\n");
      goto cleanup;
    }

  printf("mtd_test unaligned (%s): base=0x%08" PRIX64
         " erase=%" PRIu32 " B page=%" PRIu32 " B\n",
         path, offset, sector_bytes, page_bytes);

  /* Test odd/odd (+1 / 1 B), odd/cross-page (+3 / page+3 B, e.g. 515 B),
   * and even/odd cross-page (+2 / page+1 B, e.g. 513 B) with adjacent sentinels.
   */
  if (run_unaligned_slice(mtd, offset, sector_bytes,
                          1u, 1u, tx_buf, rx_buf) != EXIT_SUCCESS)
    {
      goto cleanup;
    }

  if (run_unaligned_slice(mtd, offset, sector_bytes,
                          3u, page_bytes + 3u, tx_buf, rx_buf) != EXIT_SUCCESS)
    {
      goto cleanup;
    }

  if (run_unaligned_slice(mtd, offset, sector_bytes,
                          2u, page_bytes + 1u, tx_buf, rx_buf) != EXIT_SUCCESS)
    {
      goto cleanup;
    }

  printf("  PASS: unaligned +1/1B, +3/%" PRIu32 "B, +2/%" PRIu32
         "B & neighbor preservation verified.\n",
         page_bytes + 3u, page_bytes + 1u);
  ret = EXIT_SUCCESS;

cleanup:
  free(rx_buf);
  free(tx_buf);
  (void)os_mtd_close(mtd, OS_DEADLINE_MS(2000));
  return ret;
}

static int cmd_xip(const char *path, bool has_offset, uint64_t req_offset)
{
  os_mtd mtd;
  os_mtd_info info;
  os_mtd_xip_view view;
  uint64_t offset = 0u;
  uint8_t *baseline = NULL;
  uint8_t *verify = NULL;
  uint8_t probe_buf[16];
  uint32_t sector_bytes;
  uint32_t i;
  bool in_xip = false;
  os_result res;
  int ret = EXIT_FAILURE;

  if (open_mtd_dev(path, &mtd, &info) != EXIT_SUCCESS)
    {
      return EXIT_FAILURE;
    }

  if ((info.caps & OS_MTD_CAP_XIP) == 0u)
    {
      printf("mtd_test xip: device does not advertise OS_MTD_CAP_XIP\n");
      goto cleanup;
    }

  if (!resolve_test_offset(&info, has_offset, req_offset, &offset))
    {
      printf("mtd_test xip: invalid offset 0x%" PRIX64 "\n", req_offset);
      goto cleanup;
    }

  sector_bytes = info.erase_size;
  baseline = (uint8_t *)malloc(sector_bytes);
  verify   = (uint8_t *)malloc(sector_bytes);
  if (baseline == NULL || verify == NULL)
    {
      printf("mtd_test xip: out of memory\n");
      goto cleanup;
    }

  /* 1. Write known pattern and capture Indirect baseline */
  fill_pattern(verify, sector_bytes, offset ^ UINT64_C(0x55AA));
  res = os_mtd_erase(mtd, offset, sector_bytes, OS_DEADLINE_MS(5000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: setup erase failed (code=%u)\n", (unsigned int)res.code);
      goto cleanup;
    }

  res = os_mtd_write(mtd, offset, verify, sector_bytes, OS_DEADLINE_MS(5000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: setup write failed (code=%u)\n", (unsigned int)res.code);
      goto cleanup;
    }

  memset(baseline, 0, sector_bytes);
  res = os_mtd_read(mtd, offset, baseline, sector_bytes, OS_DEADLINE_MS(2000));
  if (res.code != OS_OK || memcmp(baseline, verify, sector_bytes) != 0)
    {
      printf("  FAIL: indirect baseline mismatch (code=%u)\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  /* 2. Enter XIP mode */
  memset(&view, 0, sizeof(view));
  res = os_mtd_xip_enter(mtd, &view, OS_DEADLINE_MS(2000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: os_mtd_xip_enter failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }
  in_xip = true;

  printf("mtd_test xip (%s): entered XIP base=%p bus=0x%08" PRIXPTR
         " size=%" PRIu64 " exec=%s test_off=0x%08" PRIX64 "\n",
         path,
         (const void *)view.base,
         view.bus_addr,
         view.size_bytes,
         view.executable ? "yes" : "no",
         offset);

  if (view.base == NULL || offset + sector_bytes > view.size_bytes)
    {
      printf("  FAIL: invalid XIP view bounds\n");
      goto cleanup;
    }

  /* 3. Verify Indirect read/write/erase immediately reject with OS_BUSY */
  res = os_mtd_read(mtd, offset, probe_buf, sizeof(probe_buf),
                    OS_DEADLINE_MS(200));
  if (res.code != OS_BUSY)
    {
      printf("  FAIL: expected OS_BUSY from os_mtd_read in XIP, got %u\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  res = os_mtd_write(mtd, offset, probe_buf, sizeof(probe_buf),
                     OS_DEADLINE_MS(200));
  if (res.code != OS_BUSY)
    {
      printf("  FAIL: expected OS_BUSY from os_mtd_write in XIP, got %u\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  res = os_mtd_erase(mtd, offset, sector_bytes, OS_DEADLINE_MS(200));
  if (res.code != OS_BUSY)
    {
      printf("  FAIL: expected OS_BUSY from os_mtd_erase in XIP, got %u\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  /* 4. Direct XIP read byte-for-byte comparison (covers last byte on default offset) */
  {
    const uint8_t *xip_ptr = view.base + (size_t)offset;

    for (i = 0u; i < sector_bytes; i++)
      {
        uint8_t got = xip_ptr[i];
        if (got != baseline[i])
          {
            printf("  FAIL: XIP direct-read mismatch at +0x%" PRIX32
                   " (exp=0x%02X got=0x%02X)\n",
                   i, (unsigned int)baseline[i], (unsigned int)got);
            goto cleanup;
          }
      }
  }

  /* 5. Sequential 1 MB direct-read throughput benchmark */
  {
    uint32_t bench_bytes = MTD_TEST_BENCH_BYTES;
    const volatile uint32_t *words;
    uint32_t word_count;
    uint32_t acc = 0u;
    uint64_t t0;
    uint64_t dt_us;
    uint64_t kbps;

    if ((uint64_t)bench_bytes > view.size_bytes)
      {
        bench_bytes = (uint32_t)view.size_bytes;
      }

    words = (const volatile uint32_t *)(uintptr_t)view.base;
    word_count = bench_bytes / 4u;
    t0 = os_typed_now_ns();
    for (i = 0u; i < word_count; i++)
      {
        acc ^= words[i];
      }
    dt_us = (os_typed_now_ns() - t0) / UINT64_C(1000);
    if (dt_us == 0u)
      {
        dt_us = 1u;
      }

    kbps = ((uint64_t)bench_bytes * UINT64_C(100)) / dt_us;
    printf("  XIP 1MB seq read: %" PRIu32 " B in %" PRIu64 " us "
           "(%" PRIu64 ".%02" PRIu64 " MB/s, xor=0x%08" PRIX32 ")\n",
           bench_bytes,
           dt_us,
           kbps / UINT64_C(100),
           kbps % UINT64_C(100),
           acc);
  }

  /* 6. Exit XIP mode */
  res = os_mtd_xip_exit(mtd);
  in_xip = false;
  if (res.code != OS_OK)
    {
      printf("  FAIL: os_mtd_xip_exit failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  /* 7. Empty-read XIP enter/exit regression (tests HAL_QSPI_Abort SR.BUSY==0 FMODE exit) */
  memset(&view, 0, sizeof(view));
  res = os_mtd_xip_enter(mtd, &view, OS_DEADLINE_MS(2000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: empty-read os_mtd_xip_enter failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }
  in_xip = true;

  res = os_mtd_xip_exit(mtd);
  in_xip = false;
  if (res.code != OS_OK)
    {
      printf("  FAIL: empty-read os_mtd_xip_exit failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  /* 8. Confirm Indirect os_mtd_read recovers immediately */
  memset(verify, 0, sector_bytes);
  res = os_mtd_read(mtd, offset, verify, sector_bytes, OS_DEADLINE_MS(2000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: post-XIP indirect read failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  if (memcmp(verify, baseline, sector_bytes) != 0)
    {
      printf("  FAIL: post-XIP indirect read data mismatch\n");
      goto cleanup;
    }

  printf("  PASS: XIP arbitration (OS_BUSY), direct-read 100%% match, "
         "empty-read exit, and post-XIP indirect recovery verified.\n");
  ret = EXIT_SUCCESS;

cleanup:
  if (in_xip)
    {
      (void)os_mtd_xip_exit(mtd);
    }
  free(verify);
  free(baseline);
  (void)os_mtd_close(mtd, OS_DEADLINE_MS(2000));
  return ret;
}

static void print_usage(void)
{
  printf("Usage:\n");
  printf("  mtd_test [-d <alias-or-path>] info\n");
  printf("  mtd_test [-d <alias-or-path>] rw        [offset]\n");
  printf("  mtd_test [-d <alias-or-path>] unaligned [offset]\n");
  printf("  mtd_test [-d <alias-or-path>] xip       [offset]\n");
  printf("Default device: %s; default offset: last erase sector.\n",
         MTD_TEST_DEFAULT_PATH);
}

#endif /* CONFIG_OS_MTD */

int main(int argc, char *argv[])
{
#ifndef CONFIG_OS_MTD
  (void)argc;
  (void)argv;
  printf("mtd_test: CONFIG_OS_MTD is not enabled in this build.\n");
  return EXIT_FAILURE;
#else
  char dev_path[MTD_TEST_PATH_MAX];
  const char *dev_spec = MTD_TEST_DEFAULT_PATH;
  const char *cmd = NULL;
  bool has_offset = false;
  uint64_t offset = 0u;
  int i;

  for (i = 1; i < argc; i++)
    {
      if (strcmp(argv[i], "-d") == 0)
        {
          if (i + 1 >= argc)
            {
              printf("mtd_test: -d requires an alias or device path\n");
              print_usage();
              return EXIT_FAILURE;
            }
          dev_spec = argv[++i];
        }
      else if (cmd == NULL)
        {
          cmd = argv[i];
        }
      else if (!has_offset)
        {
          if (!parse_offset_arg(argv[i], &offset))
            {
              printf("mtd_test: invalid offset '%s'\n", argv[i]);
              return EXIT_FAILURE;
            }
          has_offset = true;
        }
      else
        {
          print_usage();
          return EXIT_FAILURE;
        }
    }

  if (cmd == NULL)
    {
      print_usage();
      return EXIT_FAILURE;
    }

  if (!resolve_dev_path(dev_spec, dev_path, sizeof(dev_path)))
    {
      printf("mtd_test: device path '%s' is too long\n", dev_spec);
      return EXIT_FAILURE;
    }

  if (strcmp(cmd, "info") == 0)
    {
      return cmd_info(dev_path);
    }

  if (strcmp(cmd, "rw") == 0)
    {
      return cmd_rw(dev_path, has_offset, offset);
    }

  if (strcmp(cmd, "unaligned") == 0)
    {
      return cmd_unaligned(dev_path, has_offset, offset);
    }

  if (strcmp(cmd, "xip") == 0)
    {
      return cmd_xip(dev_path, has_offset, offset);
    }

  print_usage();
  return EXIT_FAILURE;
#endif
}
