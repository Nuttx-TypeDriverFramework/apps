/****************************************************************************
 * apps/testing/typed_mtd_test/typed_mtd_test_main.c
 *
 * Controller-agnostic on-board verification utility for OS_FAMILY_MTD
 * devices (STM32H7 QUADSPI Dual-Flash, OCTOSPI, SPI NOR, Internal Flash,
 * I2C 24Cxx EEPROM, etc.) via the typed MTD API (<nuttx/typed/mtd.h>).
 ****************************************************************************/

#include <nuttx/config.h>

#include <inttypes.h>
#include <stdbool.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#ifdef CONFIG_OS_MTD
#  include <nuttx/cache.h>
#  include <nuttx/typed/mtd.h>
#  include <nuttx/typed/types.h>
#endif

#ifdef CONFIG_OS_MTD

#define MTD_TEST_DEFAULT_PATH     "/dev/typed/storage"
#define MTD_TEST_PATH_PREFIX      "/dev/typed/"
#define MTD_TEST_PATH_MAX         64u
#define MTD_TEST_CHUNK_BYTES      UINT32_C(4096)    /* 4 KB streaming window */
#define MTD_TEST_ERASE_TIMEOUT_MS 10000u
#define MTD_TEST_BENCH_BYTES      UINT32_C(1048576) /* 1 MB sequential XIP read */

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

static uint32_t mtd_stream_chunk_size(uint32_t span_bytes, uint32_t page_size)
{
  uint32_t chunk = (span_bytes < MTD_TEST_CHUNK_BYTES) ? span_bytes :
                                                         MTD_TEST_CHUNK_BYTES;

  if (page_size > 1u && page_size <= span_bytes)
    {
      if (chunk < page_size)
        {
          chunk = page_size;
        }
      else if ((chunk % page_size) != 0u)
        {
          chunk -= (chunk % page_size);
        }
    }

  return chunk;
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
                                uint32_t window_bytes,
                                bool has_explicit,
                                uint64_t explicit_offset,
                                uint64_t *out_offset)
{
  uint64_t offset;

  if (info->erase_size == 0u ||
      window_bytes == 0u ||
      (window_bytes % info->erase_size) != 0u ||
      info->total_bytes < (uint64_t)window_bytes)
    {
      return false;
    }

  offset = has_explicit ? explicit_offset :
                          (info->total_bytes - (uint64_t)window_bytes);
  if (offset >= info->total_bytes ||
      (offset % info->erase_size) != 0u ||
      (uint64_t)window_bytes > info->total_bytes - offset)
    {
      return false;
    }

  *out_offset = offset;
  return true;
}

static int verify_sector_erased(os_mtd mtd,
                                uint64_t offset,
                                uint32_t sector_bytes,
                                uint8_t *rx_buf,
                                uint32_t chunk_bytes,
                                const char *stage)
{
  uint32_t pos = 0u;

  while (pos < sector_bytes)
    {
      uint32_t step = sector_bytes - pos;
      os_result res;
      uint32_t i;

      if (step > chunk_bytes)
        {
          step = chunk_bytes;
        }

      memset(rx_buf, 0, step);
      res = os_mtd_read(mtd, offset + (uint64_t)pos, rx_buf, step,
                        OS_DEADLINE_MS(2000));
      if (res.code != OS_OK)
        {
          printf("  FAIL: %s read failed at +0x%" PRIX32
                 " (code=%u detail=%lu)\n",
                 stage, pos, (unsigned int)res.code, (unsigned long)res.detail);
          return EXIT_FAILURE;
        }

      for (i = 0u; i < step; i++)
        {
          if (rx_buf[i] != 0xFFu)
            {
              printf("  FAIL: %s non-0xFF at +0x%" PRIX32 " (got 0x%02X)\n",
                     stage, pos + i, (unsigned int)rx_buf[i]);
              return EXIT_FAILURE;
            }
        }

      pos += step;
    }

  return EXIT_SUCCESS;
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
  if (info.total_bytes >= UINT64_C(1048576) &&
      (info.total_bytes % UINT64_C(1048576)) == 0u)
    {
      printf("  total_bytes : %" PRIu64 " (%" PRIu64 " MB)\n",
             info.total_bytes,
             info.total_bytes >> 20);
    }
  else if (info.total_bytes >= UINT64_C(1024))
    {
      printf("  total_bytes : %" PRIu64 " (%" PRIu64 " KB)\n",
             info.total_bytes,
             info.total_bytes >> 10);
    }
  else
    {
      printf("  total_bytes : %" PRIu64 " (%" PRIu64 " B)\n",
             info.total_bytes,
             info.total_bytes);
    }

  printf("  erase_size  : %" PRIu32 " B\n", info.erase_size);
  printf("  page_size   : %" PRIu32 " B\n", info.page_size);
  printf("  jedec_id    : 0x%06" PRIX32 "\n", info.jedec_id);
  printf("  xip_base    : 0x%08" PRIXPTR "\n", info.xip_base);
  printf("  caps        : 0x%08" PRIX32 " (XIP=%s, NO_ERASE=%s)\n",
         info.caps,
         (info.caps & OS_MTD_CAP_XIP) != 0u ? "yes" : "no",
         (info.caps & OS_MTD_CAP_NO_ERASE) != 0u ? "yes" : "no");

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
  uint32_t chunk_bytes;
  uint32_t pos;
  uint32_t i;
  uint64_t t0;
  uint64_t t_erase;
  uint64_t t_write = 0u;
  uint64_t t_read = 0u;
  os_result res;
  int ret = EXIT_FAILURE;

  if (open_mtd_dev(path, &mtd, &info) != EXIT_SUCCESS)
    {
      return EXIT_FAILURE;
    }

  if (!resolve_test_offset(&info, info.erase_size, has_offset, req_offset, &offset))
    {
      printf("mtd_test rw: invalid offset 0x%" PRIX64
             " (erase_size=%" PRIu32 ", total=0x%" PRIX64 ")\n",
             req_offset, info.erase_size, info.total_bytes);
      goto cleanup;
    }

  sector_bytes = info.erase_size;
  chunk_bytes  = mtd_stream_chunk_size(sector_bytes, info.page_size);
  tx_buf = (uint8_t *)malloc(chunk_bytes);
  rx_buf = (uint8_t *)malloc(chunk_bytes);
  if (tx_buf == NULL || rx_buf == NULL)
    {
      printf("mtd_test rw: out of memory (%" PRIu32 " B)\n", chunk_bytes);
      goto cleanup;
    }

  printf("mtd_test rw (%s): offset=0x%08" PRIX64 " len=%" PRIu32
         " B (chunk=%" PRIu32 " B)\n",
         path, offset, sector_bytes, chunk_bytes);

  /* 1. Erase sector & verify all 0xFF (4 KB streaming) */
  t0 = os_typed_now_ns();
  res = os_mtd_erase(mtd, offset, sector_bytes,
                     OS_DEADLINE_MS(MTD_TEST_ERASE_TIMEOUT_MS));
  t_erase = (os_typed_now_ns() - t0) / UINT64_C(1000);
  if (res.code != OS_OK)
    {
      printf("  FAIL: erase failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  if (verify_sector_erased(mtd, offset, sector_bytes, rx_buf, chunk_bytes,
                           "post-erase") != EXIT_SUCCESS)
    {
      goto cleanup;
    }

  /* 2. Program chunk-offset-seeded pseudo-random stream across entire sector */
  pos = 0u;
  while (pos < sector_bytes)
    {
      uint32_t step = sector_bytes - pos;

      if (step > chunk_bytes)
        {
          step = chunk_bytes;
        }

      fill_pattern(tx_buf, step, offset ^ (offset + (uint64_t)pos));
      t0 = os_typed_now_ns();
      res = os_mtd_write(mtd, offset + (uint64_t)pos, tx_buf, step,
                         OS_DEADLINE_MS(5000));
      t_write += (os_typed_now_ns() - t0) / UINT64_C(1000);
      if (res.code != OS_OK)
        {
          printf("  FAIL: write failed at +0x%" PRIX32
                 " (code=%u detail=%lu)\n",
                 pos, (unsigned int)res.code, (unsigned long)res.detail);
          goto cleanup;
        }

      pos += step;
    }

  /* 3. Stream read back & compare byte-for-byte */
  pos = 0u;
  while (pos < sector_bytes)
    {
      uint32_t step = sector_bytes - pos;

      if (step > chunk_bytes)
        {
          step = chunk_bytes;
        }

      fill_pattern(tx_buf, step, offset ^ (offset + (uint64_t)pos));
      memset(rx_buf, 0, step);
      t0 = os_typed_now_ns();
      res = os_mtd_read(mtd, offset + (uint64_t)pos, rx_buf, step,
                        OS_DEADLINE_MS(2000));
      t_read += (os_typed_now_ns() - t0) / UINT64_C(1000);
      if (res.code != OS_OK)
        {
          printf("  FAIL: verify read failed at +0x%" PRIX32
                 " (code=%u detail=%lu)\n",
                 pos, (unsigned int)res.code, (unsigned long)res.detail);
          goto cleanup;
        }

      for (i = 0u; i < step; i++)
        {
          if (rx_buf[i] != tx_buf[i])
            {
              printf("  FAIL: mismatch at +0x%" PRIX32
                     " (exp=0x%02X got=0x%02X)\n",
                     pos + i, (unsigned int)tx_buf[i], (unsigned int)rx_buf[i]);
              goto cleanup;
            }
        }

      pos += step;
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

static int run_aligned_only_check(os_mtd mtd,
                                  uint64_t sector_base,
                                  uint32_t page_bytes,
                                  uint8_t *tx_buf,
                                  uint8_t *rx_buf)
{
  const uint8_t probe = 0xA5u;
  uint32_t read_off;
  uint32_t read_len;
  os_result res;

  /* 1. Verify (offset = sector_base + 1, len = 1) also rejects with OS_ALIGNMENT_ERROR */
  res = os_mtd_write(mtd, sector_base + UINT64_C(1), &probe, 1u,
                     OS_DEADLINE_MS(2000));
  if (res.code != OS_ALIGNMENT_ERROR)
    {
      printf("  FAIL: expected OS_ALIGNMENT_ERROR for +1/1B write, got code=%u\n",
             (unsigned int)res.code);
      return EXIT_FAILURE;
    }

  /* 2. Aligned page_size write must succeed */
  fill_pattern(tx_buf, page_bytes, sector_base ^ UINT64_C(0xA116));
  res = os_mtd_write(mtd, sector_base, tx_buf, page_bytes, OS_DEADLINE_MS(5000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: aligned %" PRIu32 " B write failed (code=%u detail=%lu)\n",
             page_bytes, (unsigned int)res.code, (unsigned long)res.detail);
      return EXIT_FAILURE;
    }

  /* 3. Unaligned readback from inside the programmed page must succeed */
  if (page_bytes >= 3u)
    {
      read_off = 1u;
      read_len = page_bytes - 2u;
    }
  else
    {
      read_off = 0u;
      read_len = page_bytes;
    }

  memset(rx_buf, 0xEE, read_len);
  res = os_mtd_read(mtd, sector_base + (uint64_t)read_off, rx_buf, read_len,
                    OS_DEADLINE_MS(2000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: unaligned readback +%" PRIu32 "/%" PRIu32
             "B failed (code=%u detail=%lu)\n",
             read_off, read_len,
             (unsigned int)res.code, (unsigned long)res.detail);
      return EXIT_FAILURE;
    }

  if (memcmp(rx_buf, tx_buf + read_off, read_len) != 0)
    {
      printf("  FAIL: unaligned readback data mismatch\n");
      return EXIT_FAILURE;
    }

  printf("  PASS: device enforces %" PRIu32
         " B write alignment (OS_ALIGNMENT_ERROR on +0/1B & +1/1B; "
         "aligned write + unaligned readback verified).\n",
         page_bytes);
  return EXIT_SUCCESS;
}

static int run_unaligned_slice(os_mtd mtd,
                               uint64_t sector_base,
                               uint32_t window_bytes,
                               uint32_t chunk_bytes,
                               uint32_t rel_off,
                               uint32_t slice_len,
                               uint8_t *tx_buf,
                               uint8_t *rx_buf,
                               bool *out_align_enforced)
{
  const uint8_t left_sentinel  = 0xA5u;
  const uint8_t right_sentinel = 0x5Au;
  uint32_t pos;
  uint32_t i;
  os_result res;

  if (out_align_enforced != NULL)
    {
      *out_align_enforced = false;
    }

  if (rel_off == 0u || slice_len == 0u ||
      rel_off + slice_len + 1u > window_bytes)
    {
      printf("  FAIL: internal slice bounds error (off=%" PRIu32
             " len=%" PRIu32 " window=%" PRIu32 ")\n",
             rel_off, slice_len, window_bytes);
      return EXIT_FAILURE;
    }

  res = os_mtd_erase(mtd, sector_base, window_bytes,
                     OS_DEADLINE_MS(MTD_TEST_ERASE_TIMEOUT_MS));
  if (res.code != OS_OK)
    {
      printf("  FAIL: erase failed for +%" PRIu32 "/%" PRIu32 "B (code=%u)\n",
             rel_off, slice_len, (unsigned int)res.code);
      return EXIT_FAILURE;
    }

  /* Write adjacent sentinel bytes before writing the unaligned slice to verify
   * Dual-Flash 0xFF padding never corrupts neighboring programmed bytes.
   * For the first slice (rel_off == 1), this writes (offset = sector_base + 0, len = 1).
   */
  res = os_mtd_write(mtd, sector_base + (uint64_t)(rel_off - 1u),
                     &left_sentinel, 1u, OS_DEADLINE_MS(2000));
  if (res.code == OS_ALIGNMENT_ERROR && out_align_enforced != NULL)
    {
      *out_align_enforced = true;
      return EXIT_SUCCESS;
    }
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

  /* 2. Streaming full-window readback verifying adjacent sentinels and payload */
  pos = 0u;
  while (pos < window_bytes)
    {
      uint32_t step = window_bytes - pos;

      if (step > chunk_bytes)
        {
          step = chunk_bytes;
        }

      memset(rx_buf, 0, step);
      res = os_mtd_read(mtd, sector_base + (uint64_t)pos, rx_buf, step,
                        OS_DEADLINE_MS(2000));
      if (res.code != OS_OK)
        {
          printf("  FAIL: full-window verify read failed at +0x%" PRIX32
                 " (code=%u)\n",
                 pos, (unsigned int)res.code);
          return EXIT_FAILURE;
        }

      for (i = 0u; i < step; i++)
        {
          uint32_t cur = pos + i;
          uint8_t exp;

          if (cur == rel_off - 1u)
            {
              exp = left_sentinel;
            }
          else if (cur == rel_off + slice_len)
            {
              exp = right_sentinel;
            }
          else if (cur >= rel_off && cur < rel_off + slice_len)
            {
              exp = tx_buf[cur - rel_off];
            }
          else
            {
              exp = 0xFFu;
            }

          if (rx_buf[i] != exp)
            {
              printf("  FAIL: full-window verify mismatch at +%" PRIu32
                     " (exp=0x%02X got=0x%02X)\n",
                     cur, (unsigned int)exp, (unsigned int)rx_buf[i]);
              return EXIT_FAILURE;
            }
        }

      pos += step;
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
  uint32_t window_bytes;
  uint32_t page_bytes;
  uint32_t chunk_bytes;
  uint32_t buf_bytes;
  bool align_enforced = false;
  int ret = EXIT_FAILURE;

  if (open_mtd_dev(path, &mtd, &info) != EXIT_SUCCESS)
    {
      return EXIT_FAILURE;
    }

  page_bytes = info.page_size;
  if (info.erase_size == 0u || page_bytes == 0u || page_bytes > UINT32_MAX / 2u)
    {
      printf("mtd_test unaligned: unsupported geometry (erase=%" PRIu32
             " page=%" PRIu32 ")\n", info.erase_size, page_bytes);
      goto cleanup;
    }

  {
    uint32_t min_window = page_bytes * 2u;

    if (info.erase_size >= min_window)
      {
        window_bytes = info.erase_size;
      }
    else
      {
        uint32_t sectors = (min_window + info.erase_size - 1u) / info.erase_size;
        window_bytes = sectors * info.erase_size;
      }
  }

  if (!resolve_test_offset(&info, window_bytes, has_offset, req_offset, &offset))
    {
      printf("mtd_test unaligned: invalid offset 0x%" PRIX64
             " (window=%" PRIu32 ", total=0x%" PRIX64 ")\n",
             req_offset, window_bytes, info.total_bytes);
      goto cleanup;
    }

  chunk_bytes = (window_bytes < MTD_TEST_CHUNK_BYTES) ? window_bytes :
                                                        MTD_TEST_CHUNK_BYTES;
  buf_bytes = (page_bytes + 4u > chunk_bytes) ? (page_bytes + 4u) : chunk_bytes;

  tx_buf = (uint8_t *)malloc(buf_bytes);
  rx_buf = (uint8_t *)malloc(buf_bytes);
  if (tx_buf == NULL || rx_buf == NULL)
    {
      printf("mtd_test unaligned: out of memory (%" PRIu32 " B)\n", buf_bytes);
      goto cleanup;
    }

  printf("mtd_test unaligned (%s): base=0x%08" PRIX64
         " window=%" PRIu32 " B erase=%" PRIu32 " B page=%" PRIu32 " B\n",
         path, offset, window_bytes, info.erase_size, page_bytes);

  /* Test odd/odd (+1 / 1 B, sentinel at +0/1B), odd/cross-page (+3 / page+3 B),
   * and even/odd cross-page (+2 / page+1 B) with adjacent sentinels.
   */
  if (run_unaligned_slice(mtd, offset, window_bytes, chunk_bytes,
                          1u, 1u, tx_buf, rx_buf,
                          &align_enforced) != EXIT_SUCCESS)
    {
      goto cleanup;
    }

  if (align_enforced)
    {
      ret = run_aligned_only_check(mtd, offset, page_bytes, tx_buf, rx_buf);
      goto cleanup;
    }

  if (run_unaligned_slice(mtd, offset, window_bytes, chunk_bytes,
                          3u, page_bytes + 3u, tx_buf, rx_buf,
                          NULL) != EXIT_SUCCESS)
    {
      goto cleanup;
    }

  if (run_unaligned_slice(mtd, offset, window_bytes, chunk_bytes,
                          2u, page_bytes + 1u, tx_buf, rx_buf,
                          NULL) != EXIT_SUCCESS)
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

static int cmd_overwrite(const char *path, bool has_offset, uint64_t req_offset)
{
  os_mtd mtd;
  os_mtd_info info;
  uint64_t offset = 0u;
  uint32_t page_bytes;
  uint32_t len;
  uint8_t *pat_a = NULL;
  uint8_t *pat_b = NULL;
  uint8_t *rx_buf = NULL;
  uint32_t i;
  uint64_t t0;
  uint64_t t_write_a;
  uint64_t t_write_b;
  os_result res;
  int ret = EXIT_FAILURE;

  if (open_mtd_dev(path, &mtd, &info) != EXIT_SUCCESS)
    {
      return EXIT_FAILURE;
    }

  if ((info.caps & OS_MTD_CAP_NO_ERASE) == 0u)
    {
      printf("mtd_test overwrite: device does not advertise OS_MTD_CAP_NO_ERASE\n");
      goto cleanup;
    }

  page_bytes = (info.page_size != 0u) ? info.page_size : 16u;
  if (info.total_bytes == 0u)
    {
      printf("mtd_test overwrite: device has 0 total_bytes\n");
      goto cleanup;
    }

  len = (info.total_bytes >= (uint64_t)page_bytes * 2u)
            ? (page_bytes * 2u)
            : (uint32_t)info.total_bytes;

  if (has_offset)
    {
      offset = req_offset;
      if (offset >= info.total_bytes ||
          (uint64_t)len > info.total_bytes - offset)
        {
          printf("mtd_test overwrite: invalid offset 0x%" PRIX64
                 " (len=%" PRIu32 ", total=0x%" PRIX64 ")\n",
                 req_offset, len, info.total_bytes);
          goto cleanup;
        }
    }
  else if (info.total_bytes >= UINT64_C(256) + (uint64_t)len)
    {
      offset = info.total_bytes - UINT64_C(256) - (uint64_t)page_bytes;
    }
  else
    {
      offset = info.total_bytes - (uint64_t)len;
    }

  pat_a  = (uint8_t *)malloc(len);
  pat_b  = (uint8_t *)malloc(len);
  rx_buf = (uint8_t *)malloc(len);
  if (pat_a == NULL || pat_b == NULL || rx_buf == NULL)
    {
      printf("mtd_test overwrite: out of memory (%" PRIu32 " B)\n", len);
      goto cleanup;
    }

  fill_pattern(pat_a, len, offset ^ UINT64_C(0x13579BDF));
  for (i = 0u; i < len; i++)
    {
      pat_b[i] = (uint8_t)(~pat_a[i]);
    }

  printf("mtd_test overwrite (%s): offset=0x%08" PRIX64 " len=%" PRIu32 " B\n",
         path, offset, len);

  /* 1. Write Pattern A directly (no prior erase) & verify */
  t0 = os_typed_now_ns();
  res = os_mtd_write(mtd, offset, pat_a, len, OS_DEADLINE_MS(5000));
  t_write_a = (os_typed_now_ns() - t0) / UINT64_C(1000);
  if (res.code != OS_OK)
    {
      printf("  FAIL: pattern A write failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  memset(rx_buf, 0, len);
  res = os_mtd_read(mtd, offset, rx_buf, len, OS_DEADLINE_MS(2000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: pattern A readback failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  for (i = 0u; i < len; i++)
    {
      if (rx_buf[i] != pat_a[i])
        {
          printf("  FAIL: pattern A mismatch at +0x%" PRIX32
                 " (exp=0x%02X got=0x%02X)\n",
                 i, (unsigned int)pat_a[i], (unsigned int)rx_buf[i]);
          goto cleanup;
        }
    }

  /* 2. Directly overwrite in-place with bitwise-inverted Pattern B (no erase!) */
  t0 = os_typed_now_ns();
  res = os_mtd_write(mtd, offset, pat_b, len, OS_DEADLINE_MS(5000));
  t_write_b = (os_typed_now_ns() - t0) / UINT64_C(1000);
  if (res.code != OS_OK)
    {
      printf("  FAIL: pattern B in-place overwrite failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  memset(rx_buf, 0, len);
  res = os_mtd_read(mtd, offset, rx_buf, len, OS_DEADLINE_MS(2000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: pattern B readback failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  for (i = 0u; i < len; i++)
    {
      if (rx_buf[i] != pat_b[i])
        {
          printf("  FAIL: pattern B mismatch at +0x%" PRIX32
                 " (exp=0x%02X got=0x%02X)\n",
                 i, (unsigned int)pat_b[i], (unsigned int)rx_buf[i]);
          goto cleanup;
        }
    }

  printf("  PASS: %" PRIu32 " B direct in-place overwrite verified at 0x%08"
         PRIX64 " without prior erase (write_a=%" PRIu64 " us, overwrite_b=%"
         PRIu64 " us)\n",
         len, offset, t_write_a, t_write_b);
  ret = EXIT_SUCCESS;

cleanup:
  free(rx_buf);
  free(pat_b);
  free(pat_a);
  (void)os_mtd_close(mtd, OS_DEADLINE_MS(2000));
  return ret;
}

#if defined(__arm__) && defined(__thumb__)
/* Position-independent ARMv7E-M Thumb-2 XIP test payload (32 B = 1 I-Cache line).
 * Verified with arm-none-eabi-gcc -mcpu=cortex-m7 -mthumb & arm-none-eabi-objdump:
 *
 * 0x00 <add_pair>: uint32_t add_pair(uint32_t a, uint32_t b)
 *   00: 1840  adds  r0, r0, r1
 *   02: 4770  bx    lr
 *   04..0e:   bf00 (6x nop padding to +16)
 *
 * 0x10 <sum_n>: uint32_t sum_n(uint32_t n) -> 1 + 2 + ... + n
 *   10: 2100  movs  r1, #0
 *   12: b110  cbz   r0, 1a
 *   14: 1809  adds  r1, r1, r0
 *   16: 3801  subs  r0, #1
 *   18: d1fc  bne.n 14
 *   1a: 4608  mov   r0, r1
 *   1c: 4770  bx    lr
 *   1e: bf00  nop
 */
static const uint8_t k_thumb_xip_payload[32] =
{
  /* +0x00: add_pair(a, b) */
  0x40u, 0x18u, 0x70u, 0x47u, 0x00u, 0xBFu, 0x00u, 0xBFu,
  0x00u, 0xBFu, 0x00u, 0xBFu, 0x00u, 0xBFu, 0x00u, 0xBFu,
  /* +0x10: sum_n(n) */
  0x00u, 0x21u, 0x10u, 0xB1u, 0x09u, 0x18u, 0x01u, 0x38u,
  0xFCu, 0xD1u, 0x08u, 0x46u, 0x70u, 0x47u, 0x00u, 0xBFu
};

#  define MTD_TEST_XIP_ADD_OFFSET  0u
#  define MTD_TEST_XIP_SUM_OFFSET  16u

typedef uint32_t (*mtd_xip_add_fn)(uint32_t, uint32_t);
typedef uint32_t (*mtd_xip_sum_fn)(uint32_t);
#endif

static int run_xip_exec_test(os_mtd mtd,
                             const os_mtd_info *info,
                             uint64_t offset)
{
#if !defined(__arm__) || !defined(__thumb__)
  (void)mtd;
  (void)info;
  (void)offset;
  printf("  [SKIP] XIP code execution requires ARM Thumb target\n");
  return EXIT_SUCCESS;
#else
  os_mtd_xip_view view;
  uint8_t *rx_buf = NULL;
  uint32_t sector_bytes;
  uint32_t chunk_bytes;
  uintptr_t exec_base;
  mtd_xip_add_fn fn_add;
  mtd_xip_sum_fn fn_sum;
  uint32_t r_add;
  uint32_t r_sum;
  uint32_t r_zero;
  bool in_xip = false;
  os_result res;
  int ret = EXIT_FAILURE;

  if ((info->caps & OS_MTD_CAP_XIP) == 0u)
    {
      printf("  FAIL: device does not advertise OS_MTD_CAP_XIP\n");
      return EXIT_FAILURE;
    }

  sector_bytes = info->erase_size;
  if (sector_bytes < sizeof(k_thumb_xip_payload))
    {
      printf("  FAIL: erase_size (%" PRIu32 ") smaller than payload (%zu)\n",
             sector_bytes, sizeof(k_thumb_xip_payload));
      return EXIT_FAILURE;
    }

  chunk_bytes = mtd_stream_chunk_size(sector_bytes, info->page_size);
  if (chunk_bytes < sizeof(k_thumb_xip_payload))
    {
      chunk_bytes = (uint32_t)sizeof(k_thumb_xip_payload);
    }

  rx_buf = (uint8_t *)malloc(chunk_bytes);
  if (rx_buf == NULL)
    {
      printf("  FAIL: out of memory (%" PRIu32 " B)\n", chunk_bytes);
      return EXIT_FAILURE;
    }

  /* 1. Erase target sector and verify all 0xFF (4 KB streaming) */
  res = os_mtd_erase(mtd, offset, sector_bytes,
                     OS_DEADLINE_MS(MTD_TEST_ERASE_TIMEOUT_MS));
  if (res.code != OS_OK)
    {
      printf("  FAIL: exec setup erase failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  if (verify_sector_erased(mtd, offset, sector_bytes, rx_buf, chunk_bytes,
                           "exec pre-program") != EXIT_SUCCESS)
    {
      goto cleanup;
    }

  /* 2. Program Thumb-2 payload and verify 100% via Indirect read */
  res = os_mtd_write(mtd, offset, k_thumb_xip_payload,
                     (uint32_t)sizeof(k_thumb_xip_payload),
                     OS_DEADLINE_MS(5000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: exec payload write failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  memset(rx_buf, 0, sizeof(k_thumb_xip_payload));
  res = os_mtd_read(mtd, offset, rx_buf,
                    (uint32_t)sizeof(k_thumb_xip_payload),
                    OS_DEADLINE_MS(2000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: exec payload verify read failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  if (memcmp(rx_buf, k_thumb_xip_payload, sizeof(k_thumb_xip_payload)) != 0)
    {
      printf("  FAIL: exec payload indirect readback mismatch\n");
      goto cleanup;
    }

  /* 3. Enter XIP mode and confirm executable mapping */
  memset(&view, 0, sizeof(view));
  res = os_mtd_xip_enter(mtd, &view, OS_DEADLINE_MS(2000));
  if (res.code != OS_OK)
    {
      printf("  FAIL: os_mtd_xip_enter failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }
  in_xip = true;

  if (!view.executable || view.base == NULL ||
      offset + sizeof(k_thumb_xip_payload) > view.size_bytes)
    {
      printf("  FAIL: XIP view not executable or out of bounds (exec=%u)\n",
             view.executable ? 1u : 0u);
      goto cleanup;
    }

  exec_base = (uintptr_t)(view.base + (size_t)offset);
  if ((exec_base & (uintptr_t)1u) != 0u)
    {
      printf("  FAIL: XIP exec address 0x%08" PRIXPTR " is not halfword-aligned\n",
             exec_base);
      goto cleanup;
    }

  /* 4. Invalidate I-Cache and synchronize instruction stream before branching */
  up_invalidate_icache_all();
  __asm__ volatile ("dsb sy\n\tisb sy" ::: "memory");

  /* 5. Call Thumb-2 functions directly from XIP Flash (LSB=1 for Thumb state) */
  fn_add = (mtd_xip_add_fn)((exec_base + MTD_TEST_XIP_ADD_OFFSET) |
                            (uintptr_t)1u);
  fn_sum = (mtd_xip_sum_fn)((exec_base + MTD_TEST_XIP_SUM_OFFSET) |
                            (uintptr_t)1u);

  r_add  = fn_add(19u, 23u);
  r_sum  = fn_sum(100u);
  r_zero = fn_sum(0u);
  if (r_add != 42u || r_sum != 5050u || r_zero != 0u)
    {
      printf("  FAIL: XIP exec @ 0x%08" PRIXPTR
             ": add(19,23)=%" PRIu32 " (exp 42), sum(100)=%" PRIu32
             " (exp 5050), sum(0)=%" PRIu32 " (exp 0)\n",
             exec_base, r_add, r_sum, r_zero);
      goto cleanup;
    }

  printf("  XIP exec @ 0x%08" PRIXPTR ": add(19,23)=%" PRIu32
         ", sum(1..100)=%" PRIu32 " [PASS]\n",
         exec_base, r_add, r_sum);

  /* 6. Exit XIP and erase the test sector back to 0xFF (leave Flash clean) */
  res = os_mtd_xip_exit(mtd);
  in_xip = false;
  if (res.code != OS_OK)
    {
      printf("  FAIL: post-exec os_mtd_xip_exit failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  res = os_mtd_erase(mtd, offset, sector_bytes,
                     OS_DEADLINE_MS(MTD_TEST_ERASE_TIMEOUT_MS));
  if (res.code != OS_OK)
    {
      printf("  FAIL: post-exec cleanup erase failed (code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  if (verify_sector_erased(mtd, offset, sector_bytes, rx_buf, chunk_bytes,
                           "exec post-cleanup") != EXIT_SUCCESS)
    {
      goto cleanup;
    }

  ret = EXIT_SUCCESS;

cleanup:
  if (in_xip)
    {
      (void)os_mtd_xip_exit(mtd);
    }
  free(rx_buf);
  return ret;
#endif
}

static int cmd_exec(const char *path, bool has_offset, uint64_t req_offset)
{
  os_mtd mtd;
  os_mtd_info info;
  uint64_t offset = 0u;
  int ret = EXIT_FAILURE;

  if (open_mtd_dev(path, &mtd, &info) != EXIT_SUCCESS)
    {
      return EXIT_FAILURE;
    }

  if (!resolve_test_offset(&info, info.erase_size, has_offset, req_offset, &offset))
    {
      printf("mtd_test exec: invalid offset 0x%" PRIX64 "\n", req_offset);
      goto cleanup;
    }

  printf("mtd_test exec (%s): offset=0x%08" PRIX64 " erase=%" PRIu32 " B\n",
         path, offset, info.erase_size);
  ret = run_xip_exec_test(mtd, &info, offset);

cleanup:
  (void)os_mtd_close(mtd, OS_DEADLINE_MS(2000));
  return ret;
}

static int cmd_xip(const char *path, bool has_offset, uint64_t req_offset)
{
  os_mtd mtd;
  os_mtd_info info;
  os_mtd_xip_view view;
  uint64_t offset = 0u;
  uint64_t base_seed;
  uint8_t *tx_buf = NULL;
  uint8_t *rx_buf = NULL;
  uint8_t probe_buf[16];
  uint32_t sector_bytes;
  uint32_t chunk_bytes;
  uint32_t pos;
  uint32_t i;
  bool in_xip = false;
  bool xip_executable = false;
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

  if (!resolve_test_offset(&info, info.erase_size, has_offset, req_offset, &offset))
    {
      printf("mtd_test xip: invalid offset 0x%" PRIX64 "\n", req_offset);
      goto cleanup;
    }

  sector_bytes = info.erase_size;
  chunk_bytes  = mtd_stream_chunk_size(sector_bytes, info.page_size);
  tx_buf = (uint8_t *)malloc(chunk_bytes);
  rx_buf = (uint8_t *)malloc(chunk_bytes);
  if (tx_buf == NULL || rx_buf == NULL)
    {
      printf("mtd_test xip: out of memory (%" PRIu32 " B)\n", chunk_bytes);
      goto cleanup;
    }

  base_seed = offset ^ UINT64_C(0x55AA);

  /* 1. Erase & stream-write chunk-offset-seeded pattern and verify Indirect baseline */
  res = os_mtd_erase(mtd, offset, sector_bytes,
                     OS_DEADLINE_MS(MTD_TEST_ERASE_TIMEOUT_MS));
  if (res.code != OS_OK)
    {
      printf("  FAIL: setup erase failed (code=%u)\n", (unsigned int)res.code);
      goto cleanup;
    }

  pos = 0u;
  while (pos < sector_bytes)
    {
      uint32_t step = sector_bytes - pos;

      if (step > chunk_bytes)
        {
          step = chunk_bytes;
        }

      fill_pattern(tx_buf, step, base_seed ^ (offset + (uint64_t)pos));
      res = os_mtd_write(mtd, offset + (uint64_t)pos, tx_buf, step,
                         OS_DEADLINE_MS(5000));
      if (res.code != OS_OK)
        {
          printf("  FAIL: setup write failed at +0x%" PRIX32 " (code=%u)\n",
                 pos, (unsigned int)res.code);
          goto cleanup;
        }

      memset(rx_buf, 0, step);
      res = os_mtd_read(mtd, offset + (uint64_t)pos, rx_buf, step,
                        OS_DEADLINE_MS(2000));
      if (res.code != OS_OK || memcmp(rx_buf, tx_buf, step) != 0)
        {
          printf("  FAIL: indirect baseline mismatch at +0x%" PRIX32
                 " (code=%u)\n",
                 pos, (unsigned int)res.code);
          goto cleanup;
        }

      pos += step;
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
  xip_executable = view.executable;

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

  /* 4. Streaming direct XIP read byte-for-byte comparison */
  {
    const uint8_t *xip_ptr = view.base + (size_t)offset;

    pos = 0u;
    while (pos < sector_bytes)
      {
        uint32_t step = sector_bytes - pos;

        if (step > chunk_bytes)
          {
            step = chunk_bytes;
          }

        fill_pattern(tx_buf, step, base_seed ^ (offset + (uint64_t)pos));
        for (i = 0u; i < step; i++)
          {
            uint8_t got = xip_ptr[pos + i];
            if (got != tx_buf[i])
              {
                printf("  FAIL: XIP direct-read mismatch at +0x%" PRIX32
                       " (exp=0x%02X got=0x%02X)\n",
                       pos + i, (unsigned int)tx_buf[i], (unsigned int)got);
                goto cleanup;
              }
          }

        pos += step;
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
    printf("  XIP seq read: %" PRIu32 " B in %" PRIu64 " us "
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

  /* 8. Confirm Indirect os_mtd_read recovers immediately (4 KB streaming) */
  pos = 0u;
  while (pos < sector_bytes)
    {
      uint32_t step = sector_bytes - pos;

      if (step > chunk_bytes)
        {
          step = chunk_bytes;
        }

      fill_pattern(tx_buf, step, base_seed ^ (offset + (uint64_t)pos));
      memset(rx_buf, 0, step);
      res = os_mtd_read(mtd, offset + (uint64_t)pos, rx_buf, step,
                        OS_DEADLINE_MS(2000));
      if (res.code != OS_OK)
        {
          printf("  FAIL: post-XIP indirect read failed at +0x%" PRIX32
                 " (code=%u detail=%lu)\n",
                 pos, (unsigned int)res.code, (unsigned long)res.detail);
          goto cleanup;
        }

      if (memcmp(rx_buf, tx_buf, step) != 0)
        {
          printf("  FAIL: post-XIP indirect read data mismatch at +0x%" PRIX32 "\n",
                 pos);
          goto cleanup;
        }

      pos += step;
    }

#if defined(__arm__) && defined(__thumb__)
  /* 9. Execute real Thumb-2 machine code directly from XIP Flash */
  if (xip_executable)
    {
      if (run_xip_exec_test(mtd, &info, offset) != EXIT_SUCCESS)
        {
          goto cleanup;
        }
    }
#else
  (void)xip_executable;
#endif

  printf("  PASS: XIP arbitration (OS_BUSY), direct-read 100%% match, "
         "empty-read exit, and post-XIP indirect recovery verified.\n");
  ret = EXIT_SUCCESS;

cleanup:
  if (in_xip)
    {
      (void)os_mtd_xip_exit(mtd);
    }
  free(rx_buf);
  free(tx_buf);
  (void)os_mtd_close(mtd, OS_DEADLINE_MS(2000));
  return ret;
}

static void print_usage(void)
{
  printf("Usage:\n");
  printf("  mtd_test [-d <alias-or-path>] info\n");
  printf("  mtd_test [-d <alias-or-path>] rw        [offset]\n");
  printf("  mtd_test [-d <alias-or-path>] unaligned [offset]\n");
  printf("  mtd_test [-d <alias-or-path>] overwrite [offset]\n");
  printf("  mtd_test [-d <alias-or-path>] xip       [offset]\n");
  printf("  mtd_test [-d <alias-or-path>] exec      [offset]\n");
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

  if (strcmp(cmd, "overwrite") == 0)
    {
      return cmd_overwrite(dev_path, has_offset, offset);
    }

  if (strcmp(cmd, "xip") == 0)
    {
      return cmd_xip(dev_path, has_offset, offset);
    }

  if (strcmp(cmd, "exec") == 0)
    {
      return cmd_exec(dev_path, has_offset, offset);
    }

  print_usage();
  return EXIT_FAILURE;
#endif
}
