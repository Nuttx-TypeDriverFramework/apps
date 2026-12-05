/****************************************************************************
 * apps/testing/typed_ospi_test/typed_ospi_test_main.c
 *
 * On-board verification utility for STM32H7 OCTOSPI1 64 MB NOR Flash & XIP
 * through the typed OS_FAMILY_MTD API (<nuttx/typed/mtd.h>).
 ****************************************************************************/

#include <nuttx/config.h>

#include <inttypes.h>
#include <stdbool.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#ifdef CONFIG_OS_MTD
#  include <generated/typed/devices.h>
#  include <nuttx/typed/mtd.h>
#  include <nuttx/typed/types.h>
#endif

#ifdef CONFIG_OS_MTD

/* Default safe high-address test sector (last 64 KB of 64 MB W25Q512JV,
 * strictly above the 16 MB boundary to verify 4-Byte addressing).
 */
#define OSPI_TEST_DEFAULT_OFFSET UINT64_C(0x03FF0000)
#define OSPI_TEST_BENCH_BYTES    UINT32_C(1048576) /* 1 MB sequential XIP read */

static void fill_pattern(uint8_t *buf, uint32_t len, uint64_t offset)
{
  uint32_t state = (uint32_t)(offset ^ UINT64_C(0xA55A1357));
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

static int open_ospi(os_mtd *out_mtd, os_mtd_info *out_info)
{
  os_result res;

  *out_mtd = OS_MTD_INVALID;
  res = os_mtd_open(OS_ALIAS_OSPI0, out_mtd);
  if (res.code != OS_OK)
    {
      printf("typed_ospi_test: os_mtd_open(OS_ALIAS_OSPI0) failed "
             "(code=%u domain=%u detail=%lu)\n",
             (unsigned int)res.code,
             (unsigned int)res.domain,
             (unsigned long)res.detail);
      return EXIT_FAILURE;
    }

  memset(out_info, 0, sizeof(*out_info));
  res = os_mtd_get_info(*out_mtd, out_info);
  if (res.code != OS_OK)
    {
      printf("typed_ospi_test: os_mtd_get_info failed (code=%u detail=%lu)\n",
             (unsigned int)res.code,
             (unsigned long)res.detail);
      (void)os_mtd_close(*out_mtd, OS_DEADLINE_MS(2000));
      return EXIT_FAILURE;
    }

  return EXIT_SUCCESS;
}

static int cmd_info(void)
{
  os_mtd mtd;
  os_mtd_info info;

  if (open_ospi(&mtd, &info) != EXIT_SUCCESS)
    {
      return EXIT_FAILURE;
    }

  printf("OCTOSPI MTD info (alias=ospi0):\n");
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

static int cmd_rw(uint64_t offset)
{
  os_mtd mtd;
  os_mtd_info info;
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

  if (open_ospi(&mtd, &info) != EXIT_SUCCESS)
    {
      return EXIT_FAILURE;
    }

  sector_bytes = info.erase_size;
  if (sector_bytes == 0u ||
      offset >= info.total_bytes ||
      (offset % sector_bytes) != 0u ||
      (uint64_t)sector_bytes > info.total_bytes - offset)
    {
      printf("typed_ospi_test rw: invalid offset 0x%" PRIX64
             " (erase_size=%" PRIu32 ", total=0x%" PRIX64 ")\n",
             offset, sector_bytes, info.total_bytes);
      goto cleanup;
    }

  tx_buf = (uint8_t *)malloc(sector_bytes);
  rx_buf = (uint8_t *)malloc(sector_bytes);
  if (tx_buf == NULL || rx_buf == NULL)
    {
      printf("typed_ospi_test rw: out of memory (%lu B)\n",
             (unsigned long)sector_bytes);
      goto cleanup;
    }

  printf("typed_ospi_test rw: offset=0x%08" PRIX64 " len=%" PRIu32 " B\n",
         offset, sector_bytes);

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

static int cmd_xip(uint64_t offset)
{
  os_mtd mtd;
  os_mtd_info info;
  os_mtd_xip_view view;
  uint8_t *baseline = NULL;
  uint8_t *verify = NULL;
  uint8_t probe_buf[16];
  uint32_t sector_bytes;
  uint32_t i;
  bool in_xip = false;
  os_result res;
  int ret = EXIT_FAILURE;

  if (open_ospi(&mtd, &info) != EXIT_SUCCESS)
    {
      return EXIT_FAILURE;
    }

  if ((info.caps & OS_MTD_CAP_XIP) == 0u)
    {
      printf("typed_ospi_test xip: device does not advertise OS_MTD_CAP_XIP\n");
      goto cleanup;
    }

  sector_bytes = info.erase_size;
  if (sector_bytes == 0u ||
      offset >= info.total_bytes ||
      (offset % sector_bytes) != 0u ||
      (uint64_t)sector_bytes > info.total_bytes - offset)
    {
      printf("typed_ospi_test xip: invalid offset 0x%" PRIX64 "\n", offset);
      goto cleanup;
    }

  baseline = (uint8_t *)malloc(sector_bytes);
  verify = (uint8_t *)malloc(sector_bytes);
  if (baseline == NULL || verify == NULL)
    {
      printf("typed_ospi_test xip: out of memory\n");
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

  printf("typed_ospi_test xip: entered XIP base=%p bus=0x%08" PRIXPTR
         " size=%" PRIu64 " exec=%s\n",
         (const void *)view.base,
         view.bus_addr,
         view.size_bytes,
         view.executable ? "yes" : "no");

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

  /* 4. Direct XIP read byte-for-byte comparison against Indirect baseline */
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
    uint32_t bench_bytes = OSPI_TEST_BENCH_BYTES;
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

    /* MB/s = (bytes / 1e6) / (dt_us / 1e6) = bytes / dt_us; print with 2 decimals */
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

  /* 7. Confirm Indirect os_mtd_read recovers immediately */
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
         "and post-XIP indirect recovery verified.\n");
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
  printf("  typed_ospi_test info\n");
  printf("  typed_ospi_test rw  [offset]   (default 0x%08" PRIX64 ")\n",
         OSPI_TEST_DEFAULT_OFFSET);
  printf("  typed_ospi_test xip [offset]   (default 0x%08" PRIX64 ")\n",
         OSPI_TEST_DEFAULT_OFFSET);
}

#endif /* CONFIG_OS_MTD */

int main(int argc, char *argv[])
{
#ifndef CONFIG_OS_MTD
  (void)argc;
  (void)argv;
  printf("typed_ospi_test: CONFIG_OS_MTD is not enabled in this build.\n");
  return EXIT_FAILURE;
#else
  uint64_t offset = OSPI_TEST_DEFAULT_OFFSET;

  if (argc < 2)
    {
      print_usage();
      return EXIT_FAILURE;
    }

  if (strcmp(argv[1], "info") == 0)
    {
      return cmd_info();
    }

  if (argc >= 3 && !parse_offset_arg(argv[2], &offset))
    {
      printf("typed_ospi_test: invalid offset '%s'\n", argv[2]);
      return EXIT_FAILURE;
    }

  if (strcmp(argv[1], "rw") == 0)
    {
      return cmd_rw(offset);
    }

  if (strcmp(argv[1], "xip") == 0)
    {
      return cmd_xip(offset);
    }

  print_usage();
  return EXIT_FAILURE;
#endif
}
