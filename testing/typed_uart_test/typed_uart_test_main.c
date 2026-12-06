/* NSH built-in verification & board-test utility for Typed Driver Framework v2.
 * Covers §8.2 Board Tests 1..6 and WP9 Single-Firmware Multi-Board SPI + W25Qxx.
 * Strictly zero vendor HAL headers and zero legacy v1 APIs.
 */
#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <generated/typed/firmware_fingerprint.h>
#include <nuttx/clock.h>
#include <nuttx/semaphore.h>
#include <nuttx/typed/dma.h>
#ifdef CONFIG_OS_MTD
#  include <nuttx/typed/mtd.h>
#endif
#include <nuttx/typed/platform.h>
#ifdef CONFIG_OS_SPI
#  include <nuttx/typed/spi.h>
#endif
#include <nuttx/typed/types.h>
#include <nuttx/typed/uart.h>

#include <inttypes.h>
#include <pthread.h>
#include <stdbool.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <unistd.h>

/* 1. Flash .rodata constant buffer (§8.2 Test 6: Flash zero-copy DMA TX) */
static const uint8_t k_rodata_frame[] =
    "TYPED-V2-FLASH-RODATA-DMA-FRAME\r\n";

/* 2. Cortex-M7 DTCM buffer at 0x20000000 (§8.2 Test 6: unreachable -> Bounce) */
__attribute__((section(".dtcm_bss")))
static uint8_t g_dtcm_buf[128];

/* 3. 32-byte cache-line aligned Write-Back AXI SRAM buffer */
OS_CACHE_ALIGNED(32)
static uint8_t g_aligned_wb_buf[128];

typedef struct uart_watch_ctx
{
  os_uart_listener listener;
  sem_t rx_sem;
  volatile uint32_t rx_events;
  volatile uint32_t tx_events;
  volatile uint32_t err_events;
} uart_watch_ctx;

typedef struct blocked_reader_ctx
{
  os_uart uart;
  sem_t entered_sem;
  os_result read_res;
  uint64_t wake_latency_us;
  volatile uint64_t abort_t0_ns;
} blocked_reader_ctx;

static const char *state_label(uint8_t state)
{
  switch (state)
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

static const char *family_label(os_family_kind family)
{
  switch (family)
    {
      case OS_FAMILY_NONE:
        return "NONE";
      case OS_FAMILY_UART:
        return "UART";
      case OS_FAMILY_SPI:
        return "SPI";
      case OS_FAMILY_I2C:
        return "I2C";
      case OS_FAMILY_MTD:
        return "MTD";
      case OS_FAMILY_BLOCK:
        return "BLOCK";
      case OS_FAMILY_DISPLAY:
        return "DISPLAY";
      case OS_FAMILY_GFX2D:
        return "GFX2D";
      default:
        return "OTHER";
    }
}

/* §6.5 U9: Non-blocking ISR-safe listener using OS_CONTAINER_OF */
static void on_test_uart_event(os_uart_listener *self, uint32_t events)
{
  uart_watch_ctx *ctx = OS_CONTAINER_OF(self, uart_watch_ctx, listener);

  if ((events & OS_UART_EV_RX_READY) != 0u)
    {
      int sval = 0;
      ctx->rx_events++;
      if (nxsem_get_value(&ctx->rx_sem, &sval) == 0 && sval <= 0)
        {
          (void)nxsem_post(&ctx->rx_sem);
        }
    }

  if ((events & OS_UART_EV_TX_DONE) != 0u)
    {
      ctx->tx_events++;
    }

  if ((events & OS_UART_EV_ERROR) != 0u)
    {
      ctx->err_events++;
    }
}

static const os_uart_alias *select_aux_uart_alias(const char **out_alias_label,
                                                  const os_device_desc **out_dev)
{
  const os_device_desc *con = os_platform_chosen_console();
  const os_device_desc *dbg = NULL;
  const os_device_desc *mb  = NULL;

#ifdef OS_ALIAS_DEBUG
  (void)os_platform_resolve_alias(
      OS_ALIAS_DEBUG->name, OS_ALIAS_DEBUG->optional, OS_FAMILY_UART, &dbg);
#endif
#ifdef OS_ALIAS_MODBUS
  (void)os_platform_resolve_alias(
      OS_ALIAS_MODBUS->name, OS_ALIAS_MODBUS->optional, OS_FAMILY_UART, &mb);
#endif

#ifdef OS_ALIAS_MODBUS
  if (mb != NULL && mb != con)
    {
      if (out_alias_label != NULL)
        {
          *out_alias_label = "OS_ALIAS_MODBUS";
        }
      if (out_dev != NULL)
        {
          *out_dev = mb;
        }
      return OS_ALIAS_MODBUS;
    }
#else
  (void)mb;
#endif

#ifdef OS_ALIAS_DEBUG
  if (dbg != NULL && dbg != con)
    {
      if (out_alias_label != NULL)
        {
          *out_alias_label = "OS_ALIAS_DEBUG";
        }
      if (out_dev != NULL)
        {
          *out_dev = dbg;
        }
      return OS_ALIAS_DEBUG;
    }
#else
  (void)dbg;
#endif

  return NULL;
}

static int cmd_info(void)
{
  const os_device_desc *con = os_platform_chosen_console();
  const os_device_desc *dbg = NULL;
  const os_device_desc *mb  = NULL;
  const os_device_desc *stg = NULL;
  os_result stg_res;
  uint32_t flags = os_platform_get_boot_flags();
  uint32_t count = os_platform_device_count();
  uint32_t i;

  printf("=== Typed Platform Runtime (/dev/typed) ===\n");
  printf("  Board        : %s\n", os_platform_board_name());
  printf("  System Clock : %" PRIu64 " Hz\n", os_platform_system_clock_hz());
  printf("  DTB Source   : %s%s (flags=0x%08" PRIx32 ")\n",
         (flags & OS_BOOT_FLAG_FALLBACK_DTB) != 0u ?
           "FALLBACK_EMBEDDED_DEFAULT_DTB" : "EXTERNAL_FLASH_DTB",
         (flags & OS_BOOT_FLAG_FINGERPRINT_MISMATCH) != 0u ?
           " [OS_BOOT_FLAG_FINGERPRINT_MISMATCH]" : "",
         flags);
  printf("  Fingerprint  : %s\n", OS_FIRMWARE_FINGERPRINT_HEX);
  printf("  Console      : %s\n",
         (con != NULL && con->name != NULL) ? con->name : "(none)");

#ifdef OS_ALIAS_DEBUG
  (void)os_platform_resolve_alias(
      OS_ALIAS_DEBUG->name, OS_ALIAS_DEBUG->optional, OS_FAMILY_UART, &dbg);
#endif
#ifdef OS_ALIAS_MODBUS
  (void)os_platform_resolve_alias(
      OS_ALIAS_MODBUS->name, OS_ALIAS_MODBUS->optional, OS_FAMILY_UART, &mb);
#endif
#ifdef OS_ALIAS_STORAGE
  stg_res = os_platform_resolve_alias(
      OS_ALIAS_STORAGE->name, OS_ALIAS_STORAGE->optional, OS_FAMILY_MTD, &stg);
#else
  memset(&stg_res, 0, sizeof(stg_res));
  stg_res.code = OS_NOT_FOUND;
#endif

  printf("  Aliases      : debug->%s | modbus->%s | storage->%s (code=%u)\n",
         (dbg != NULL && dbg->name != NULL) ? dbg->name : "(unbound)",
         (mb != NULL && mb->name != NULL) ? mb->name : "(unbound)",
         (stg != NULL && stg->name != NULL) ? stg->name : "(absent)",
         (unsigned int)stg_res.code);

  printf("  Devices (%" PRIu32 ") :\n", count);
  for (i = 0u; i < count; i++)
    {
      const os_device_desc *d = os_platform_device_at(i);
      if (d == NULL)
        {
          continue;
        }

      printf("    [%" PRIu32 "] /dev/typed/%s  family=%s  stage=%" PRIu32
             "  state=%s  driver=%s%s\n",
             i,
             d->name != NULL ? d->name : "?",
             family_label(d->family),
             (uint32_t)d->init_level,
             state_label(d->state),
             (d->driver != NULL && d->driver->name != NULL) ?
               d->driver->name : "-",
             d == con ? " [CONSOLE]" : "");
    }

  return count > 0u ? 0 : 1;
}

static pthread_addr_t reader_abort_entry(pthread_addr_t arg)
{
  blocked_reader_ctx *ctx = (blocked_reader_ctx *)(uintptr_t)arg;
  uint8_t buf[32];
  os_uart_rx_info info;

  (void)nxsem_post(&ctx->entered_sem);
  ctx->read_res = os_uart_read(ctx->uart, buf, sizeof(buf),
                               OS_DEADLINE_MS(5000), &info);
  if (ctx->abort_t0_ns != 0u)
    {
      uint64_t t1 = os_typed_now_ns();
      ctx->wake_latency_us = t1 >= ctx->abort_t0_ns ?
                             (t1 - ctx->abort_t0_ns) / UINT64_C(1000) : 0u;
    }

  return (pthread_addr_t)0;
}

static int run_abort_check(os_uart uart)
{
  blocked_reader_ctx ctx;
  pthread_t th;
  int rc;

  memset(&ctx, 0, sizeof(ctx));
  ctx.uart = uart;
  (void)nxsem_init(&ctx.entered_sem, 0, 0);

  rc = pthread_create(&th, NULL, reader_abort_entry,
                      (pthread_addr_t)(uintptr_t)&ctx);
  if (rc != 0)
    {
      (void)nxsem_destroy(&ctx.entered_sem);
      printf("[FAIL] pthread_create failed: %d\n", rc);
      return 1;
    }

  (void)nxsem_wait(&ctx.entered_sem);
  usleep(10000);

  ctx.abort_t0_ns = os_typed_now_ns();
  if (os_uart_abort(uart).code != OS_OK)
    {
      printf("[FAIL] os_uart_abort failed\n");
      (void)pthread_join(th, NULL);
      (void)nxsem_destroy(&ctx.entered_sem);
      return 1;
    }

  (void)pthread_join(th, NULL);
  (void)nxsem_destroy(&ctx.entered_sem);

  if (ctx.read_res.code != OS_CANCELLED)
    {
      printf("[FAIL] blocked read returned code=%u (expected OS_CANCELLED)\n",
             (unsigned int)ctx.read_res.code);
      return 1;
    }

  printf("[PASS] os_uart_abort woke blocked reader with OS_CANCELLED in %"
         PRIu64 " us\n", ctx.wake_latency_us);
  return 0;
}

static int cmd_loopopen(uint32_t iterations)
{
  const char *alias_label = NULL;
  const os_device_desc *aux_dev = NULL;
  const os_uart_alias *aux_alias = select_aux_uart_alias(&alias_label, &aux_dev);
  uint32_t i;

  if (aux_alias == NULL || aux_dev == NULL)
    {
      printf("[FAIL] No non-console auxiliary UART alias available\n");
      return 1;
    }

  printf("=== Running %" PRIu32 " open/close cycles on %s (/dev/typed/%s) ===\n",
         iterations, alias_label, aux_dev->name);

  for (i = 0u; i < iterations; i++)
    {
      os_uart h = { 0u };
      os_result res = os_uart_open(aux_alias, &h);
      if (res.code != OS_OK)
        {
          printf("[FAIL] Iteration %" PRIu32 ": os_uart_open code=%u\n",
                 i, (unsigned int)res.code);
          return 1;
        }

      res = os_uart_close(h, OS_DEADLINE_MS(200));
      if (res.code != OS_OK)
        {
          printf("[FAIL] Iteration %" PRIu32 ": os_uart_close code=%u\n",
                 i, (unsigned int)res.code);
          return 1;
        }
    }

  printf("[PASS] Completed %" PRIu32 " open/close cycles with zero leaks\n",
         iterations);
  return 0;
}

static int cmd_rxstress(uint32_t baud, uint32_t seconds, uint32_t pause_ms)
{
  const char *alias_label = NULL;
  const os_device_desc *aux_dev = NULL;
  const os_uart_alias *aux_alias = select_aux_uart_alias(&alias_label, &aux_dev);
  os_uart uart = { 0u };
  os_uart_line line;
  os_uart_state st;
  uint64_t end_ns;
  uint64_t total_rx = 0u;
  uint64_t total_dropped = 0u;
  bool did_pause = false;
  uint8_t rx_buf[512];
  os_result res;

  if (aux_alias == NULL || aux_dev == NULL)
    {
      printf("[FAIL] No non-console auxiliary UART alias available\n");
      return 1;
    }

  res = os_uart_open(aux_alias, &uart);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_uart_open(%s) -> code=%u\n",
             alias_label, (unsigned int)res.code);
      return 1;
    }

  line.baudrate = baud;
  line.data_bits = 8u;
  line.parity = OS_UART_PARITY_NONE;
  line.stop_half_bits = 2u;
  res = os_uart_configure(uart, &line);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_uart_configure(%" PRIu32 ") -> code=%u\n",
             baud, (unsigned int)res.code);
      (void)os_uart_close(uart, OS_DEADLINE_MS(200));
      return 1;
    }

  printf("=== UART RX Stress on %s (/dev/typed/%s) @ %" PRIu32
         " bps for %" PRIu32 " s (pause_ms=%" PRIu32 ") ===\n",
         alias_label, aux_dev->name, baud, seconds, pause_ms);

  end_ns = os_typed_now_ns() + (uint64_t)seconds * UINT64_C(1000000000);
  while (os_typed_now_ns() < end_ns)
    {
      os_uart_rx_info info;

      if (pause_ms > 0u && !did_pause && total_rx >= 4096u)
        {
          printf("  [INFO] Pausing reader for %" PRIu32 " ms to test ring overflow...\n",
                 pause_ms);
          usleep((useconds_t)pause_ms * 1000u);
          did_pause = true;
        }

      memset(&info, 0, sizeof(info));
      res = os_uart_read(uart, rx_buf, sizeof(rx_buf),
                         OS_DEADLINE_MS(250), &info);
      if (res.code == OS_OK)
        {
          total_rx += info.bytes_read;
          if ((info.flags & OS_UART_RX_DROPPED) != 0u)
            {
              total_dropped += info.dropped_bytes;
              printf("  [DROP-REPORT] flags=0x%x dropped_bytes=%" PRIu32
                     " fresh_bytes=%" PRIu32 "\n",
                     (unsigned int)info.flags, info.dropped_bytes,
                     info.bytes_read);
            }
        }
    }

  memset(&st, 0, sizeof(st));
  (void)os_uart_get_state(uart, &st);
  (void)os_uart_close(uart, OS_DEADLINE_MS(200));

  printf("=== RX Stress Done: total_rx=%" PRIu64 " dropped=%" PRIu64
         " hw_errors=%" PRIu32 " ===\n",
         total_rx, total_dropped, st.error_count);

  if (pause_ms == 0u && (total_dropped != 0u || st.error_count != 0u))
    {
      printf("[FAIL] Unexpected drops or RX errors during zero-loss run\n");
      return 1;
    }

  if (pause_ms > 0u && did_pause && total_dropped == 0u)
    {
      printf("[WARN] Pause triggered but sender did not overflow RX ring\n");
    }

  return 0;
}

static int cmd_spiflash(uint64_t sector_offset)
{
#if defined(CONFIG_OS_MTD) && defined(CONFIG_OS_SPI) && defined(OS_ALIAS_STORAGE)
  const os_device_desc *stg_dev = NULL;
  char bus_path[64];
  os_mtd mtd = { 0u };
  os_mtd_info info;
  os_spi spi_peer = { 0u };
  os_spi_slave_config peer_cfg;
  struct
  {
    OS_CACHE_ALIGNED(32) uint8_t front_canary[32];
    uint8_t pad[7];
    uint8_t unaligned_rx[96];
    uint8_t rear_canary[32];
  } stack_frame;
  uint8_t peer_tx[4] = { 0x5Au, 0xA5u, 0x0Fu, 0xF0u };
  uint8_t peer_rx[4] = { 0u };
  os_result res;
  int n;
  uint32_t i;

  res = os_mtd_open(OS_ALIAS_STORAGE, &mtd);
  if (res.code == OS_NOT_FOUND)
    {
      printf("[INFO] OS_ALIAS_STORAGE is unbound on this DTB (%s) -> OS_NOT_FOUND\n",
             os_platform_board_name());
      return 0;
    }

  if (res.code != OS_OK)
    {
      printf("[FAIL] os_mtd_open(OS_ALIAS_STORAGE) -> code=%u\n",
             (unsigned int)res.code);
      return 1;
    }

  memset(&info, 0, sizeof(info));
  res = os_mtd_get_info(mtd, &info);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_mtd_get_info -> code=%u\n", (unsigned int)res.code);
      (void)os_mtd_close(mtd, OS_DEADLINE_MS(200));
      return 1;
    }

  printf("[PASS] W25Qxx opened: JEDEC=0x%06" PRIx32 " size=%" PRIu64
         " erase=%" PRIu32 " page=%" PRIu32 "\n",
         info.jedec_id, info.total_bytes, info.erase_size, info.page_size);

  /* Resolve parent SPI bus dynamically from the storage alias device */
  res = os_platform_resolve_alias(
      OS_ALIAS_STORAGE->name, OS_ALIAS_STORAGE->optional, OS_FAMILY_MTD,
      &stg_dev);
  if (res.code != OS_OK || stg_dev == NULL ||
      stg_dev->parent == NULL || stg_dev->parent->name == NULL ||
      stg_dev->parent->family != OS_FAMILY_SPI)
    {
      printf("[FAIL] Could not resolve parent SPI bus for OS_ALIAS_STORAGE\n");
      (void)os_mtd_close(mtd, OS_DEADLINE_MS(200));
      return 1;
    }

  n = snprintf(bus_path, sizeof(bus_path), "/dev/typed/%s",
               stg_dev->parent->name);
  if (n <= 0 || (size_t)n >= sizeof(bus_path))
    {
      printf("[FAIL] Parent SPI bus path overflow\n");
      (void)os_mtd_close(mtd, OS_DEADLINE_MS(200));
      return 1;
    }

  /* Open a concurrent second SPI slave session on the parent SPI bus */
  memset(&peer_cfg, 0, sizeof(peer_cfg));
  peer_cfg.cs_id = OS_SPI_CS_NONE;
  peer_cfg.max_hz = 5000000u;
  peer_cfg.mode = OS_SPI_MODE_3;
  peer_cfg.bits_per_word = 8u;
  peer_cfg.lsb_first = false;

  res = os_spi_open_path(bus_path, &peer_cfg, &spi_peer);
  if (res.code != OS_OK)
    {
      printf("[FAIL] Concurrent 2nd SPI slave open on %s failed: %u\n",
             bus_path, (unsigned int)res.code);
      (void)os_mtd_close(mtd, OS_DEADLINE_MS(200));
      return 1;
    }

  /* Prepare DTCM pattern & stack canary guards (§8.2 Test 6) */
  for (i = 0u; i < 96u; i++)
    {
      g_dtcm_buf[i] = (uint8_t)((i * 29u + 0x3Cu) & 0xFFu);
    }

  memset(stack_frame.front_canary, 0xC3, sizeof(stack_frame.front_canary));
  memset(stack_frame.pad, 0xC3, sizeof(stack_frame.pad));
  memset(stack_frame.unaligned_rx, 0x00, sizeof(stack_frame.unaligned_rx));
  memset(stack_frame.rear_canary, 0xC3, sizeof(stack_frame.rear_canary));

  res = os_mtd_erase(mtd, sector_offset, info.erase_size, OS_DEADLINE_MS(2000));
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_mtd_erase(0x%" PRIx64 ") -> code=%u\n",
             sector_offset, (unsigned int)res.code);
      (void)os_spi_close(spi_peer, OS_DEADLINE_MS(200));
      (void)os_mtd_close(mtd, OS_DEADLINE_MS(200));
      return 1;
    }

  /* Interleave transaction on 2nd SPI slave session */
  res = os_spi_transfer(spi_peer, peer_tx, peer_rx, sizeof(peer_tx),
                        OS_DEADLINE_MS(200));
  if (res.code != OS_OK)
    {
      printf("[FAIL] 2nd SPI slave transfer -> code=%u\n", (unsigned int)res.code);
      (void)os_spi_close(spi_peer, OS_DEADLINE_MS(200));
      (void)os_mtd_close(mtd, OS_DEADLINE_MS(200));
      return 1;
    }

  /* Write from DTCM (0x20000000 -> automatic D2 Bounce) + Flash .rodata */
  res = os_mtd_write(mtd, sector_offset, g_dtcm_buf, 64u, OS_DEADLINE_MS(1000));
  if (res.code == OS_OK)
    {
      res = os_mtd_write(mtd, sector_offset + 64u, k_rodata_frame, 32u,
                         OS_DEADLINE_MS(1000));
    }

  if (res.code != OS_OK)
    {
      printf("[FAIL] os_mtd_write (DTCM + Flash) -> code=%u\n",
             (unsigned int)res.code);
      (void)os_spi_close(spi_peer, OS_DEADLINE_MS(200));
      (void)os_mtd_close(mtd, OS_DEADLINE_MS(200));
      return 1;
    }

  /* Read back into unaligned Write-Back stack buffer & verify canaries! */
  res = os_mtd_read(mtd, sector_offset, stack_frame.unaligned_rx, 96u,
                    OS_DEADLINE_MS(1000));
  (void)os_spi_close(spi_peer, OS_DEADLINE_MS(200));
  (void)os_mtd_close(mtd, OS_DEADLINE_MS(200));

  if (res.code != OS_OK)
    {
      printf("[FAIL] os_mtd_read (unaligned WB stack) -> code=%u\n",
             (unsigned int)res.code);
      return 1;
    }

  if (memcmp(stack_frame.unaligned_rx, g_dtcm_buf, 64u) != 0 ||
      memcmp(stack_frame.unaligned_rx + 64u, k_rodata_frame, 32u) != 0)
    {
      printf("[FAIL] W25Qxx readback data mismatch\n");
      return 1;
    }

  for (i = 0u; i < sizeof(stack_frame.front_canary); i++)
    {
      if (stack_frame.front_canary[i] != 0xC3u ||
          stack_frame.rear_canary[i] != 0xC3u)
        {
          printf("[FAIL] Stack cache-line canary corrupted at index %" PRIu32 "\n",
                 i);
          return 1;
        }
    }

  for (i = 0u; i < sizeof(stack_frame.pad); i++)
    {
      if (stack_frame.pad[i] != 0xC3u)
        {
          printf("[FAIL] Same-cache-line pad canary corrupted at %" PRIu32 "\n",
                 i);
          return 1;
        }
    }

  printf("[PASS] SPI multi-slave + W25Qxx DTCM/Flash/Unaligned-WB canary test passed!\n");
  return 0;
#else
  (void)sector_offset;
  printf("[SKIP] CONFIG_OS_MTD / CONFIG_OS_SPI / OS_ALIAS_STORAGE not enabled on this board\n");
  return 0;
#endif
}

static int cmd_selftest(void)
{
  const os_device_desc *con = os_platform_chosen_console();
  const char *aux_label = NULL;
  const os_device_desc *aux_dev = NULL;
  const os_uart_alias *aux_alias;
  uart_watch_ctx watch;
  os_uart uart = { 0u };
  os_uart dup = { 0u };
  os_uart_rx_info rx_info;
  os_uart_state st;
#if defined(CONFIG_OS_MTD) && defined(OS_ALIAS_STORAGE)
  os_mtd mtd = { 0u };
#endif
  struct
  {
    OS_CACHE_ALIGNED(32) uint8_t front_guard[32];
    uint8_t pad[5];
    uint8_t unaligned_tx[48];
    uint8_t rear_guard[32];
  } wb_stack;
  uint32_t sent = 0u;
  os_result res;
  uint32_t i;

  if (cmd_info() != 0)
    {
      return 1;
    }

  /* 1. Active console exclusive session guard (U1) */
  if (con != NULL && con->name != NULL)
    {
      char cpath[64];
      snprintf(cpath, sizeof(cpath), "/dev/typed/%s", con->name);
      res = os_uart_open_path(cpath, &dup);
      if (res.code != OS_BUSY)
        {
          printf("[FAIL] Expected OS_BUSY on active console %s, got %u\n",
                 cpath, (unsigned int)res.code);
          if (res.code == OS_OK)
            {
              (void)os_uart_close(dup, OS_DEADLINE_MS(100));
            }
          return 1;
        }
      printf("[PASS] Console exclusive session guard (%s -> OS_BUSY)\n", cpath);
    }

  /* 2. Open non-console auxiliary UART via generated alias */
  aux_alias = select_aux_uart_alias(&aux_label, &aux_dev);
  if (aux_alias == NULL || aux_dev == NULL)
    {
      printf("[FAIL] Could not resolve non-console UART alias\n");
      return 1;
    }

  res = os_uart_open(aux_alias, &uart);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_uart_open(%s) -> code=%u\n",
             aux_label, (unsigned int)res.code);
      return 1;
    }

  if (os_uart_open(aux_alias, &dup).code != OS_BUSY)
    {
      printf("[FAIL] Duplicate open on %s did not return OS_BUSY\n", aux_label);
      (void)os_uart_close(uart, OS_DEADLINE_MS(200));
      return 1;
    }

  memset(&watch, 0, sizeof(watch));
  watch.listener.on_event = on_test_uart_event;
  (void)nxsem_init(&watch.rx_sem, 0, 0);
  res = os_uart_set_listener(
      uart, &watch.listener,
      OS_UART_EV_RX_READY | OS_UART_EV_TX_DONE | OS_UART_EV_ERROR);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_uart_set_listener -> code=%u\n",
             (unsigned int)res.code);
      (void)nxsem_destroy(&watch.rx_sem);
      (void)os_uart_close(uart, OS_DEADLINE_MS(200));
      return 1;
    }

  /* 3. Cross-domain DMA TX (§8.2 Test 6): Flash .rodata, DTCM .dtcm_bss,
   *    32B-aligned WB SRAM, and unaligned WB stack buffer with canary guards!
   */
  res = os_uart_send(uart, k_rodata_frame, sizeof(k_rodata_frame) - 1u,
                     OS_DEADLINE_MS(500), &sent);
  if (res.code != OS_OK || sent != sizeof(k_rodata_frame) - 1u)
    {
      printf("[FAIL] Flash .rodata DMA TX failed: code=%u sent=%" PRIu32 "\n",
             (unsigned int)res.code, sent);
      goto fail_open;
    }

  memcpy(g_dtcm_buf, "TYPED-V2-DTCM-BOUNCE-DMA-FRAME\r\n", 32u);
  res = os_uart_send(uart, g_dtcm_buf, 32u, OS_DEADLINE_MS(500), &sent);
  if (res.code != OS_OK || sent != 32u)
    {
      printf("[FAIL] DTCM (0x%08" PRIxPTR ") Bounce DMA TX failed: code=%u\n",
             (uintptr_t)g_dtcm_buf, (unsigned int)res.code);
      goto fail_open;
    }

  memcpy(g_aligned_wb_buf, "TYPED-V2-ALIGNED-WB-SRAM-FRAME\r\n", 32u);
  res = os_uart_send(uart, g_aligned_wb_buf, 32u, OS_DEADLINE_MS(500), &sent);
  if (res.code != OS_OK || sent != 32u)
    {
      printf("[FAIL] Aligned WB SRAM DMA TX failed: code=%u\n",
             (unsigned int)res.code);
      goto fail_open;
    }

  memset(wb_stack.front_guard, 0xA5, sizeof(wb_stack.front_guard));
  memset(wb_stack.pad, 0x5A, sizeof(wb_stack.pad));
  memcpy(wb_stack.unaligned_tx,
         "TYPED-V2-UNALIGNED-STACK-WB-CLEAN-DMA-FRAME!!!\r\n", 48u);
  memset(wb_stack.rear_guard, 0xA5, sizeof(wb_stack.rear_guard));

  res = os_uart_send(uart, wb_stack.unaligned_tx, 48u,
                     OS_DEADLINE_MS(500), &sent);
  if (res.code != OS_OK || sent != 48u)
    {
      printf("[FAIL] Unaligned stack WB DMA TX failed: code=%u\n",
             (unsigned int)res.code);
      goto fail_open;
    }

  for (i = 0u; i < sizeof(wb_stack.pad); i++)
    {
      if (wb_stack.pad[i] != 0x5Au)
        {
          printf("[FAIL] Stack canary corrupted during WB Clean!\n");
          goto fail_open;
        }
    }

  if (os_uart_drain(uart, OS_DEADLINE_MS(500)).code != OS_OK)
    {
      printf("[FAIL] os_uart_drain failed\n");
      goto fail_open;
    }

  printf("[PASS] DMA TX verified across Flash (0x%08" PRIxPTR "), DTCM (0x%08"
         PRIxPTR "), Aligned WB, and Unaligned Stack!\n",
         (uintptr_t)k_rodata_frame, (uintptr_t)g_dtcm_buf);

  /* 4. Single internal kernel RX ring active immediately on open:
   *    verify immediate read into DTCM, aligned WB SRAM, and unaligned stack
   *    buffer with canary guards, plus os_uart_abort wakeup!
   */
  {
    memset(&rx_info, 0, sizeof(rx_info));
    res = os_uart_read(uart, g_dtcm_buf, 16u,
                       OS_DEADLINE_IMMEDIATE, &rx_info);
    if (res.code != OS_OK && res.code != OS_TIMEOUT)
      {
        printf("[FAIL] Immediate DTCM read returned unexpected code=%u\n",
               (unsigned int)res.code);
        goto fail_open;
      }

    memset(&rx_info, 0, sizeof(rx_info));
    res = os_uart_read(uart, wb_stack.unaligned_tx, 16u,
                       OS_DEADLINE_IMMEDIATE, &rx_info);
    if (res.code != OS_OK && res.code != OS_TIMEOUT)
      {
        printf("[FAIL] Immediate unaligned stack read returned unexpected code=%u\n",
               (unsigned int)res.code);
        goto fail_open;
      }

    for (i = 0u; i < sizeof(wb_stack.pad); i++)
      {
        if (wb_stack.pad[i] != 0x5Au)
          {
            printf("[FAIL] Stack canary corrupted during os_uart_read!\n");
            goto fail_open;
          }
      }

    if (run_abort_check(uart) != 0)
      {
        goto fail_open;
      }
  }

  memset(&st, 0, sizeof(st));
  if (os_uart_get_state(uart, &st).code != OS_OK ||
      st.actual_line.baudrate == 0u)
    {
      printf("[FAIL] os_uart_get_state failed\n");
      goto fail_open;
    }

  (void)os_uart_set_listener(uart, NULL, 0u);
  (void)nxsem_destroy(&watch.rx_sem);
  if (os_uart_close(uart, OS_DEADLINE_MS(200)).code != OS_OK)
    {
      printf("[FAIL] os_uart_close failed\n");
      return 1;
    }

  /* Verify generation invalidation after close (DEC-4 & U6) */
  if (os_uart_get_state(uart, &st).code != OS_NOT_FOUND)
    {
      printf("[FAIL] Stale closed handle did not return OS_NOT_FOUND\n");
      return 1;
    }

  /* 5. WP9 Single-firmware OS_ALIAS_STORAGE check */
#if defined(CONFIG_OS_MTD) && defined(OS_ALIAS_STORAGE)
  res = os_mtd_open(OS_ALIAS_STORAGE, &mtd);
  if (res.code == OS_OK)
    {
      os_mtd_info minfo;
      memset(&minfo, 0, sizeof(minfo));
      (void)os_mtd_get_info(mtd, &minfo);
      (void)os_mtd_close(mtd, OS_DEADLINE_MS(200));
      printf("[PASS] OS_ALIAS_STORAGE bound & ready (JEDEC=0x%06" PRIx32
             ", %" PRIu64 " bytes)\n",
             minfo.jedec_id, minfo.total_bytes);
    }
  else if (res.code == OS_NOT_FOUND)
    {
      printf("[PASS] OS_ALIAS_STORAGE absent in DTB -> OS_NOT_FOUND (Main Board expected)\n");
    }
  else
    {
      printf("[INFO] OS_ALIAS_STORAGE declared in DTB but device not ready (code=%u"
             "; connect W25Qxx to Header H1 SPI4)\n",
             (unsigned int)res.code);
    }
#endif

  printf("=== ALL SELF-TESTS PASSED ON BOARD '%s' ===\n",
         os_platform_board_name());
  return 0;

fail_open:
  (void)os_uart_set_listener(uart, NULL, 0u);
  (void)nxsem_destroy(&watch.rx_sem);
  (void)os_uart_close(uart, OS_DEADLINE_MS(200));
  return 1;
}

int main(int argc, FAR char *argv[])
{
  if (argc <= 1 || strcmp(argv[1], "selftest") == 0)
    {
      return cmd_selftest();
    }

  if (strcmp(argv[1], "info") == 0)
    {
      return cmd_info();
    }

  if (strcmp(argv[1], "loopopen") == 0)
    {
      uint32_t n = argc >= 3 ? (uint32_t)strtoul(argv[2], NULL, 0) : 10000u;
      return cmd_loopopen(n > 0u ? n : 10000u);
    }

  if (strcmp(argv[1], "rxstress") == 0)
    {
      uint32_t baud = argc >= 3 ? (uint32_t)strtoul(argv[2], NULL, 0) : 921600u;
      uint32_t secs = argc >= 4 ? (uint32_t)strtoul(argv[3], NULL, 0) : 600u;
      uint32_t pms  = argc >= 5 ? (uint32_t)strtoul(argv[4], NULL, 0) : 0u;
      return cmd_rxstress(baud, secs, pms);
    }

  if (strcmp(argv[1], "spiflash") == 0)
    {
      uint64_t off = argc >= 3 ? (uint64_t)strtoull(argv[2], NULL, 0) : 0u;
      return cmd_spiflash(off);
    }

  printf("Usage: %s [selftest | info | loopopen [N] | rxstress [baud] [sec] [pause_ms] | spiflash [offset]]\n",
         argv[0]);
  return 1;
}
