/* NSH built-in verification & diagnostic utility for Local-COM Typed UART.
 * Strictly zero vendor HAL headers and zero ioctl hardware calls.
 */
#include <nuttx/config.h>
#include <nuttx/compiler.h>
#include <nuttx/typed/device.h>
#include <nuttx/typed/platform.h>
#include <nuttx/typed/request.h>
#include <nuttx/typed/types.h>
#include <nuttx/typed/uart.h>

#include <inttypes.h>
#include <stdbool.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <unistd.h>

/* 1. Flash .rodata constant buffer (verifies AXI Flash zero-copy DMA TX) */
static const uint8_t k_rodata_frame[] =
  "TYPED-UART-RODATA-FLASH-ZERO-COPY\r\n";

/* 2. 32-byte cache-line aligned AXI SRAM buffer (zero-copy DMA TX + Clean) */
static uint8_t g_aligned_sram_buf[64] aligned_data(32);

struct test_event_stats
{
  volatile uint32_t state_events;
  volatile uint32_t rx_events;
  volatile uint32_t error_events;
};

static const char *state_label(uint16_t state)
{
  switch (state)
    {
      case OS_DEVICE_STATE_REGISTERED:
        return "REGISTERED";
      case OS_DEVICE_STATE_INITIALIZING:
        return "INITIALIZING";
      case OS_DEVICE_STATE_READY:
        return "READY";
      case OS_DEVICE_STATE_FAILED:
        return "FAILED";
      default:
        return "UNKNOWN";
    }
}

static const char *family_label(os_family_id family_id)
{
  switch (family_id)
    {
      case OS_FAMILY_NONE:
        return "NONE";
      case OS_FAMILY_UART:
        return "UART";
      case OS_FAMILY_SPI:
        return "SPI";
      case OS_FAMILY_I2C:
        return "I2C";
      case OS_FAMILY_CAN:
        return "CAN";
      case OS_FAMILY_MTD:
        return "MTD";
      default:
        return "OTHER";
    }
}

static void on_uart_event(void *context, const os_uart_event *event)
{
  struct test_event_stats *stats = context;
  if (stats == NULL || event == NULL)
    {
      return;
    }

  if (event->kind == OS_UART_EVENT_STATE)
    {
      stats->state_events++;
    }
  else if (event->kind == OS_UART_EVENT_RX_AVAILABLE ||
           event->kind == OS_UART_EVENT_RX_IDLE ||
           event->kind == OS_UART_EVENT_RX_PACKET)
    {
      stats->rx_events++;
    }
  else if (event->kind == OS_UART_EVENT_RX_ERROR ||
           event->kind == OS_UART_EVENT_RX_OVERFLOW)
    {
      stats->error_events++;
    }
}

static int cmd_info(char *out_aux_path, size_t aux_cap,
                    char *out_console_path, size_t console_cap)
{
  const os_platform_boot_desc *boot = os_platform_boot_current();
  os_namespace_enum *cursor = NULL;
  os_namespace_entry entry;
  os_result res;
  uint32_t count = 0u;

  if (out_aux_path != NULL && aux_cap > 0u)
    {
      out_aux_path[0] = '\0';
    }

  if (out_console_path != NULL && console_cap > 0u)
    {
      out_console_path[0] = '\0';
    }

  printf("=== Typed Device Namespace (/dev) ===\n");
  if (boot != NULL)
    {
      printf("Board: %s | console_device_id=%" PRIu64 " | declared=%" PRIu32 "\n",
             boot->board_name != NULL ? boot->board_name : "(null)",
             (uint64_t)boot->console_device_id,
             boot->device_count);
    }

  res = os_namespace_open_enum("/dev", &cursor);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_namespace_open_enum('/dev') -> code=%" PRIu32 "\n",
             res.code);
      return -1;
    }

  for (;;)
    {
      char full_path[OS_DEVICE_PATH_MAX + 8u];
      os_device_info info;

      memset(&entry, 0, sizeof(entry));
      res = os_namespace_read_next(cursor, &entry);
      if (res.code == OS_NOT_FOUND)
        {
          break;
        }

      if (res.code != OS_OK)
        {
          (void)os_namespace_close_enum(cursor);
          printf("[FAIL] os_namespace_read_next -> code=%" PRIu32 "\n",
                 res.code);
          return -1;
        }

      snprintf(full_path, sizeof(full_path), "/dev/%s", entry.name);
      memset(&info, 0, sizeof(info));
      (void)os_device_get_info(entry.device_id, &info);
      printf("  [%u] id=%" PRIu64 " path=%s family=%s state=%s compat=%s%s\n",
             (unsigned int)count,
             (uint64_t)entry.device_id,
             full_path,
             family_label(entry.family_id),
             state_label(entry.state),
             info.compatible != NULL ? info.compatible : "-",
             (boot != NULL && entry.device_id == boot->console_device_id) ?
               " [CONSOLE]" : "");

      if (entry.family_id == OS_FAMILY_UART &&
          entry.state == OS_DEVICE_STATE_READY)
        {
          if (boot != NULL && entry.device_id == boot->console_device_id)
            {
              if (out_console_path != NULL && out_console_path[0] == '\0')
                {
                  snprintf(out_console_path, console_cap, "%s", full_path);
                }
            }
          else if (out_aux_path != NULL && out_aux_path[0] == '\0')
            {
              snprintf(out_aux_path, aux_cap, "%s", full_path);
            }
        }

      count++;
    }

  (void)os_namespace_close_enum(cursor);
  return count > 0u ? (int)count : -1;
}

static int run_self_test(void)
{
  char aux_path[OS_DEVICE_PATH_MAX + 8u];
  char console_path[OS_DEVICE_PATH_MAX + 8u];
  os_unknown *unk = NULL;
  os_uart_session *uart = NULL;
  os_subscription *sub = NULL;
  struct test_event_stats stats;
  os_uart_config cfg;
  os_uart_state st;
  os_uart_progress prog;
  os_submit_options sub_opts;
  os_request *req = NULL;
  os_request_result req_res;
  os_uart_rx_lease *rx_lease = NULL;
  uint8_t stack_buf[48];
  os_result res;
  int dev_count;

  memset(&stats, 0, sizeof(stats));

  /* Step 1: Streaming /dev namespace enumeration */
  dev_count = cmd_info(aux_path, sizeof(aux_path),
                       console_path, sizeof(console_path));
  if (dev_count <= 0)
    {
      printf("[FAIL] Step 1: /dev namespace enumeration found 0 devices\n");
      return 1;
    }

  printf("[PASS] Step 1: /dev streaming enumeration (%d typed devices)\n",
         dev_count);

  /* Step 2: Console exclusive session ownership guard */
  if (console_path[0] != '\0')
    {
      os_device_info cinfo;
      os_uart_session *dup = NULL;

      memset(&cinfo, 0, sizeof(cinfo));
      res = os_device_lookup(console_path, &cinfo);
      if (res.code != OS_OK || cinfo.state != OS_DEVICE_STATE_READY)
        {
          printf("[FAIL] Step 2: os_device_lookup(%s) code=%" PRIu32 "\n",
                 console_path, res.code);
          return 1;
        }

      res = os_uart_open(console_path, NULL, &dup);
      if (res.code != OS_BUSY || dup != NULL)
        {
          if (dup != NULL)
            {
              (void)os_uart_close(dup, OS_DEADLINE_MS(100));
              (void)os_uart_release(dup);
            }

          printf("[FAIL] Step 2: expected OS_BUSY on active console %s, "
                 "got code=%" PRIu32 "\n", console_path, res.code);
          return 1;
        }

      printf("[PASS] Step 2: console %s exclusive ownership verified "
             "(active session rejected duplicate open with OS_BUSY)\n",
             console_path);
    }
  else
    {
      printf("[SKIP] Step 2: no typed UART console configured\n");
    }

  if (aux_path[0] == '\0')
    {
      printf("[SKIP] Steps 3-5: no auxiliary UART declared in board.cs\n");
      return 0;
    }

  /* Step 3: Local-COM QueryInterface + event subscription + live configure */
  res = os_device_open(aux_path, NULL, &unk);
  if (res.code != OS_OK || unk == NULL)
    {
      printf("[FAIL] Step 3: os_device_open(%s) -> code=%" PRIu32 "\n",
             aux_path, res.code);
      return 1;
    }

  res = os_unknown_query_uart(unk, &uart);
  (void)os_unknown_release(unk);
  unk = NULL;
  if (res.code != OS_OK || uart == NULL)
    {
      printf("[FAIL] Step 3: os_unknown_query_uart(%s) -> code=%" PRIu32 "\n",
             aux_path, res.code);
      return 1;
    }

  res = os_uart_subscribe(uart,
                          OS_UART_EVENT_BIT(OS_UART_EVENT_STATE) |
                          OS_UART_EVENT_BIT(OS_UART_EVENT_RX_AVAILABLE) |
                          OS_UART_EVENT_BIT(OS_UART_EVENT_RX_IDLE) |
                          OS_UART_EVENT_BIT(OS_UART_EVENT_RX_ERROR),
                          on_uart_event, &stats, &sub);
  if (res.code != OS_OK || sub == NULL)
    {
      printf("[FAIL] Step 3: os_uart_subscribe -> code=%" PRIu32 "\n",
             res.code);
      goto fail;
    }

  memset(&cfg, 0, sizeof(cfg));
  cfg.baudrate = 115200u;
  cfg.data_bits = 8u;
  cfg.parity = OS_UART_PARITY_NONE;
  cfg.stop_half_bits = 2u;
  cfg.flow_control = OS_UART_FLOW_NONE;
  cfg.rs485_mode = OS_UART_RS485_OFF;
  res = os_uart_configure(uart, &cfg);
  if (res.code != OS_OK)
    {
      printf("[FAIL] Step 3: configure 115200 -> code=%" PRIu32 "\n",
             res.code);
      goto fail;
    }

  cfg.baudrate = 460800u;
  res = os_uart_configure(uart, &cfg);
  if (res.code != OS_OK)
    {
      printf("[FAIL] Step 3: configure 460800 -> code=%" PRIu32 "\n",
             res.code);
      goto fail;
    }

  memset(&st, 0, sizeof(st));
  res = os_uart_get_state(uart, &st);
  if (res.code != OS_OK || st.actual_baudrate == 0u ||
      st.config_generation < 2u)
    {
      printf("[FAIL] Step 3: unexpected state (code=%" PRIu32
             " baud=%" PRIu32 " gen=%" PRIu32 ")\n",
             res.code, st.actual_baudrate, st.config_generation);
      goto fail;
    }

  printf("[PASS] Step 3: %s Local-COM QueryInterface + reconfigure "
         "(actual_baud=%" PRIu32 ", gen=%" PRIu32 ")\n",
         aux_path, st.actual_baudrate, st.config_generation);

  /* Step 4: Flash .rodata, aligned AXI-SRAM, unaligned stack TX + RX timeout */
  memset(&prog, 0, sizeof(prog));
  res = os_uart_send(uart, k_rodata_frame,
                     (uint32_t)(sizeof(k_rodata_frame) - 1u),
                     OS_DEADLINE_MS(500), &prog);
  if (res.code != OS_OK || prog.bytes_on_wire != sizeof(k_rodata_frame) - 1u)
    {
      printf("[FAIL] Step 4a (.rodata TX): code=%" PRIu32 " wire=%" PRIu32 "\n",
             res.code, prog.bytes_on_wire);
      goto fail;
    }

  snprintf((char *)g_aligned_sram_buf, sizeof(g_aligned_sram_buf),
           "TYPED-UART-ALIGNED32-SRAM-DMA\r\n");
  memset(&prog, 0, sizeof(prog));
  res = os_uart_send(uart, g_aligned_sram_buf, 31u,
                     OS_DEADLINE_MS(500), &prog);
  if (res.code != OS_OK || prog.bytes_on_wire != 31u)
    {
      printf("[FAIL] Step 4b (32B-aligned SRAM TX): code=%" PRIu32 "\n",
             res.code);
      goto fail;
    }

  memset(stack_buf, 0xa5, sizeof(stack_buf));
  memcpy(stack_buf + 1u, "UNALIGNED-STACK-19\n", 19u);
  memset(&prog, 0, sizeof(prog));
  res = os_uart_send(uart, stack_buf + 1u, 19u,
                     OS_DEADLINE_MS(500), &prog);
  if (res.code != OS_OK || prog.bytes_on_wire != 19u)
    {
      printf("[FAIL] Step 4c (unaligned stack TX): code=%" PRIu32 "\n",
             res.code);
      goto fail;
    }

  memset(&sub_opts, 0, sizeof(sub_opts));
  sub_opts.deadline = OS_DEADLINE_MS(500);
  res = os_uart_submit(uart, k_rodata_frame,
                       (uint32_t)(sizeof(k_rodata_frame) - 1u),
                       &sub_opts, NULL, NULL, &req);
  if (res.code != OS_OK || req == NULL)
    {
      printf("[FAIL] Step 4d (os_uart_submit): code=%" PRIu32 "\n", res.code);
      goto fail;
    }

  memset(&req_res, 0, sizeof(req_res));
  res = os_request_wait(req, OS_DEADLINE_MS(500), &req_res);
  if (res.code != OS_OK)
    {
      (void)os_request_cancel(req);
      (void)os_request_wait(req, OS_DEADLINE_MS(500u), &req_res);
      if (os_request_release(req).code == OS_OK)
        {
          req = NULL;
        }

      printf("[FAIL] Step 4d (os_request_wait): wait=%" PRIu32 "\n",
             res.code);
      goto fail;
    }

  memset(&prog, 0, sizeof(prog));
  (void)os_uart_request_get_result(req, &prog);
  if (os_request_release(req).code == OS_OK)
    {
      req = NULL;
    }

  if (req_res.completion.result.code != OS_OK || prog.line_complete == 0u)
    {
      printf("[FAIL] Step 4d (os_request_wait): status=%" PRIu32
             " line_complete=%" PRIu32 "\n",
             req_res.completion.result.code, prog.line_complete);
      goto fail;
    }

  res = os_uart_drain(uart, OS_DEADLINE_MS(500));
  if (res.code != OS_OK)
    {
      printf("[FAIL] Step 4d (os_uart_drain): code=%" PRIu32 "\n", res.code);
      goto fail;
    }

  res = os_uart_receive(uart, OS_DEADLINE_MS(20), &rx_lease);
  if (res.code == OS_OK && rx_lease != NULL)
    {
      os_uart_rx_view view;
      memset(&view, 0, sizeof(view));
      (void)os_uart_rx_get_view(rx_lease, &view);
      printf("  [Loopback detected on %s: received %" PRIu32 " bytes]\n",
             aux_path, view.length);
      (void)os_uart_release_rx(rx_lease);
      rx_lease = NULL;
      while (os_uart_try_receive(uart, &rx_lease).code == OS_OK &&
             rx_lease != NULL)
        {
          (void)os_uart_release_rx(rx_lease);
          rx_lease = NULL;
        }
    }
  else if (res.code != OS_TIMEOUT)
    {
      printf("[FAIL] Step 4e (os_uart_receive 20ms): unexpected code=%"
             PRIu32 "\n", res.code);
      goto fail;
    }

  printf("[PASS] Step 4: Flash / 32B-SRAM / unaligned-stack TX + async wait + "
         "20ms RX deadline passed\n");

  /* Step 5: Synchronous draining close + immediate reopen idempotency */
  {
    uint32_t wait_ms;
    for (wait_ms = 0u; wait_ms < 100u && stats.state_events < 2u; wait_ms++)
      {
        usleep(1000);
      }
  }

  res = os_subscription_close(sub, OS_DEADLINE_MS(200));
  (void)os_subscription_release(sub);
  sub = NULL;
  if (res.code != OS_OK)
    {
      printf("[FAIL] Step 5a (os_subscription_close): code=%" PRIu32 "\n",
             res.code);
      goto fail;
    }

  if (stats.state_events < 2u)
    {
      printf("[FAIL] Step 5a (STATE events): expected >= 2, got %" PRIu32 "\n",
             stats.state_events);
      goto fail;
    }

  res = os_uart_close(uart, OS_DEADLINE_MS(500));
  (void)os_uart_release(uart);
  uart = NULL;
  if (res.code != OS_OK)
    {
      printf("[FAIL] Step 5a (os_uart_close): code=%" PRIu32 "\n", res.code);
      return 1;
    }

  res = os_uart_open(aux_path, NULL, &uart);
  if (res.code != OS_OK || uart == NULL)
    {
      printf("[FAIL] Step 5b (reopen %s): code=%" PRIu32 "\n",
             aux_path, res.code);
      return 1;
    }

  res = os_uart_send(uart, (const uint8_t *)"REOPEN-OK\r\n", 11u,
                     OS_DEADLINE_MS(500), NULL);
  if (res.code != OS_OK)
    {
      printf("[FAIL] Step 5b (reopen send): code=%" PRIu32 "\n", res.code);
      goto fail;
    }

  res = os_uart_close(uart, OS_DEADLINE_MS(500));
  (void)os_uart_release(uart);
  uart = NULL;
  if (res.code != OS_OK)
    {
      printf("[FAIL] Step 5b (second close): code=%" PRIu32 "\n", res.code);
      return 1;
    }

  printf("[PASS] Step 5: synchronous draining close & reopen idempotency\n");
  printf("=== ALL 5 TYPED UART CHECKS PASSED ===\n");
  return 0;

fail:
  if (sub != NULL)
    {
      (void)os_subscription_close(sub, OS_DEADLINE_MS(200));
      (void)os_subscription_release(sub);
    }

  if (uart != NULL)
    {
      (void)os_uart_close(uart, OS_DEADLINE_MS(500));
      (void)os_uart_release(uart);
    }

  if (req != NULL)
    {
      (void)os_request_release(req);
      req = NULL;
    }

  return 1;
}

static int cmd_send(const char *path, const char *msg)
{
  os_uart_session *uart = NULL;
  os_uart_progress prog;
  size_t len = strlen(msg);
  os_result res;

  res = os_uart_open(path, NULL, &uart);
  if (res.code != OS_OK || uart == NULL)
    {
      printf("os_uart_open(%s) failed: code=%" PRIu32 "\n", path, res.code);
      return 1;
    }

  memset(&prog, 0, sizeof(prog));
  res = os_uart_send(uart, (const uint8_t *)msg, (uint32_t)len,
                     OS_DEADLINE_MS(1000), &prog);
  if (res.code == OS_OK)
    {
      (void)os_uart_send(uart, (const uint8_t *)"\r\n", 2u,
                         OS_DEADLINE_MS(500), NULL);
      printf("Sent %" PRIu32 " bytes (+CRLF) on %s\n", prog.bytes_on_wire, path);
    }
  else
    {
      printf("os_uart_send failed: code=%" PRIu32 "\n", res.code);
    }

  (void)os_uart_close(uart, OS_DEADLINE_MS(500));
  (void)os_uart_release(uart);
  return res.code == OS_OK ? 0 : 1;
}

static int cmd_echo(const char *path, uint32_t timeout_ms)
{
  os_uart_session *uart = NULL;
  os_uart_rx_lease *lease = NULL;
  os_uart_rx_view view;
  os_result res;

  res = os_uart_open(path, NULL, &uart);
  if (res.code != OS_OK || uart == NULL)
    {
      printf("os_uart_open(%s) failed: code=%" PRIu32 "\n", path, res.code);
      return 1;
    }

  printf("Waiting up to %" PRIu32 " ms for RX frame on %s...\n",
         timeout_ms, path);
  res = os_uart_receive(uart, OS_DEADLINE_MS(timeout_ms), &lease);
  if (res.code == OS_OK && lease != NULL)
    {
      memset(&view, 0, sizeof(view));
      if (os_uart_rx_get_view(lease, &view).code == OS_OK &&
          view.bytes != NULL && view.length > 0u)
        {
          printf("Echoing %" PRIu32 " bytes back on %s\n", view.length, path);
          (void)os_uart_send(uart, view.bytes, view.length,
                             OS_DEADLINE_MS(1000), NULL);
        }

      (void)os_uart_release_rx(lease);
    }
  else
    {
      printf("RX ended with code=%" PRIu32 "\n", res.code);
    }

  (void)os_uart_close(uart, OS_DEADLINE_MS(500));
  (void)os_uart_release(uart);
  return (res.code == OS_OK || res.code == OS_TIMEOUT) ? 0 : 1;
}

int main(int argc, FAR char *argv[])
{
  if (argc <= 1)
    {
      return run_self_test();
    }

  if (strcmp(argv[1], "info") == 0)
    {
      return cmd_info(NULL, 0u, NULL, 0u) >= 0 ? 0 : 1;
    }

  if (strcmp(argv[1], "send") == 0 && argc >= 4)
    {
      return cmd_send(argv[2], argv[3]);
    }

  if (strcmp(argv[1], "echo") == 0 && argc >= 3)
    {
      unsigned long ms = argc >= 4 ? strtoul(argv[3], NULL, 10) : 5000ul;
      return cmd_echo(argv[2], ms > 0ul ? (uint32_t)ms : 5000u);
    }

  printf("Usage:\n"
         "  %s                         Run 5-step automated verification\n"
         "  %s info                    List /dev typed devices\n"
         "  %s send <path> <msg>       Send message on auxiliary UART\n"
         "  %s echo <path> [timeout]   Receive & echo back on auxiliary UART\n",
         argv[0], argv[0], argv[0], argv[0]);
  return 1;
}
