/* NSH built-in verification utility for OS_FAMILY_WDT (wdt_test):
 *   - info [alias]
 *       Read-only introspection (never arms hardware); prints os_wdt_info
 *       and os_wdt_state including caused_last_reset.
 *   - feed <timeout_ms> <count> [window_ms] [--confirm] [alias]
 *       Arms watchdog, feeds <count> times, and verifies safe detach/re-open
 *       handoff. Non-stoppable hardware requires --confirm.
 *   - ewi <timeout_ms> [--confirm] [alias]
 *       Installs pre-timeout listener (default alias: wwdt), arms with
 *       pretimeout_us=1, verifies ISR callback and reentrant feed().
 *       Non-stoppable hardware requires --confirm.
 *   - reset <timeout_ms> --confirm [alias]
 *       Requires --confirm; arms watchdog and withholds feed to verify
 *       hardware reset and post-reset caused_last_reset attribution.
 *
 * Strictly zero vendor HAL headers, zero parent-relative includes, zero bare
 * void* interfaces.
 */
#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/platform.h>
#include <nuttx/typed/types.h>
#ifdef CONFIG_OS_WDT
#  include <nuttx/typed/wdt.h>
#endif

#include <errno.h>
#include <inttypes.h>
#include <limits.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#ifdef CONFIG_OS_WDT

#define WDT_TEST_CLOSE_DEADLINE_MS 500u

typedef struct wdt_ewi_ctx
{
  os_wdt_pretimeout_listener base;
  os_wdt                     handle;
  volatile uint32_t          fired_count;
  volatile uint32_t          last_seq;
  volatile uint32_t          last_remaining_us;
  volatile uint16_t          last_feed_code;
} wdt_ewi_ctx;

static void wdt_test_usage(void)
{
  printf("Usage:\n");
  printf("  wdt_test info [alias]\n");
  printf("  wdt_test feed <timeout_ms> <count> [window_ms] [--confirm] [alias]\n");
  printf("  wdt_test ewi <timeout_ms> [--confirm] [alias]\n");
  printf("  wdt_test reset <timeout_ms> --confirm [alias]\n");
}

static bool parse_u32_strict(const char *s, uint32_t *out)
{
  char *end = NULL;
  unsigned long val;

  if (s == NULL || s[0] == '\0' || s[0] == '-' || out == NULL)
    {
      return false;
    }

  errno = 0;
  val = strtoul(s, &end, 10);
  if (errno != 0 || end == s || *end != '\0' || val > (unsigned long)UINT32_MAX)
    {
      return false;
    }

  *out = (uint32_t)val;
  return true;
}

static os_result open_target_wdt(const char *target, os_wdt *out)
{
  os_wdt_alias alias;
  os_result res;

  if (target == NULL || target[0] == '\0')
    {
      target = "wdt";
    }

  if (target[0] == '/')
    {
      return os_wdt_open_path(target, out);
    }

  alias.name = target;
  alias.optional = true;
  res = os_wdt_open(&alias, out);
  if (res.code == OS_NOT_FOUND)
    {
      char path[64];
      int n = snprintf(path, sizeof(path), "/dev/typed/%s", target);
      if (n > 0 && (size_t)n < sizeof(path))
        {
          res = os_wdt_open_path(path, out);
        }
    }

  return res;
}

static void print_caps(uint32_t caps)
{
  printf("0x%08" PRIx32 " [", caps);
  if (caps == 0u)
    {
      printf("NONE");
    }
  else
    {
      bool first = true;
      if ((caps & OS_WDT_CAP_WINDOW) != 0u)
        {
          printf("%sWINDOW", first ? "" : "|");
          first = false;
        }
      if ((caps & OS_WDT_CAP_PRETIMEOUT_IRQ) != 0u)
        {
          printf("%sPRETIMEOUT_IRQ", first ? "" : "|");
          first = false;
        }
      if ((caps & OS_WDT_CAP_STOPPABLE) != 0u)
        {
          printf("%sSTOPPABLE", first ? "" : "|");
          first = false;
        }
      if ((caps & OS_WDT_CAP_RECONFIGURE_RUNNING) != 0u)
        {
          printf("%sRECONFIG", first ? "" : "|");
          first = false;
        }
      if ((caps & OS_WDT_CAP_DEBUG_FREEZE) != 0u)
        {
          printf("%sDEBUG_FREEZE", first ? "" : "|");
          first = false;
        }
      if ((caps & OS_WDT_CAP_RESET_CAUSE) != 0u)
        {
          printf("%sRESET_CAUSE", first ? "" : "|");
        }
    }
  printf("]");
}

static int cmd_info(const char *target)
{
  os_wdt wdt = OS_WDT_INVALID;
  os_wdt_info info;
  os_wdt_state state;
  os_result res;

  res = open_target_wdt(target, &wdt);
  if (res.code != OS_OK)
    {
      printf("wdt_test info: open('%s') failed (code=%u detail=%u)\n",
             target != NULL ? target : "wdt",
             (unsigned)res.code, (unsigned)res.detail);
      return 1;
    }

  res = os_wdt_get_info(wdt, &info);
  if (res.code != OS_OK)
    {
      printf("wdt_test info: get_info failed (code=%u)\n", (unsigned)res.code);
      (void)os_wdt_close(wdt, OS_DEADLINE_MS(WDT_TEST_CLOSE_DEADLINE_MS));
      return 1;
    }

  res = os_wdt_get_state(wdt, &state);
  if (res.code != OS_OK)
    {
      printf("wdt_test info: get_state failed (code=%u)\n", (unsigned)res.code);
      (void)os_wdt_close(wdt, OS_DEADLINE_MS(WDT_TEST_CLOSE_DEADLINE_MS));
      return 1;
    }

  printf("WDT '%s' info:\n", target != NULL ? target : "wdt");
  printf("  timeout_range_us   : %" PRIu32 " .. %" PRIu32 "\n",
         info.min_timeout_us, info.max_timeout_us);
  printf("  clock_hz           : %" PRIu32 " (tolerance %" PRIu32 " ppm)\n",
         info.clock_hz, info.clock_tolerance_ppm);
  printf("  caps               : ");
  print_caps(info.caps);
  printf("\n");
  printf("  caused_last_reset  : %s\n", info.caused_last_reset ? "true" : "false");
  printf("  debug_freeze       : %s\n", info.debug_freeze_enabled ? "true" : "false");
  printf("WDT '%s' state:\n", target != NULL ? target : "wdt");
  printf("  running            : %s\n", state.running ? "true" : "false");
  printf("  timeout_us         : %" PRIu32 "\n", state.timeout_us);
  printf("  window_min_us      : %" PRIu32 "\n", state.window_min_us);
  printf("  pretimeout_us      : %" PRIu32 "\n", state.pretimeout_us);
  printf("  feed_count         : %" PRIu64 "\n", state.feed_count);
  printf("  pretimeout_count   : %" PRIu32 "\n", state.pretimeout_count);
  printf("  last_feed_us       : %" PRIu64 "\n", state.last_feed_us);

  res = os_wdt_close(wdt, OS_DEADLINE_MS(WDT_TEST_CLOSE_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("wdt_test info: close failed (code=%u detail=%u)\n",
             (unsigned)res.code, (unsigned)res.detail);
      return 1;
    }

  return 0;
}

static int cmd_feed(int argc, char *argv[])
{
  uint32_t timeout_ms = 0u;
  uint32_t count = 0u;
  uint32_t window_ms = 0u;
  bool has_window = false;
  bool confirm = false;
  const char *target = "wdt";
  os_wdt wdt = OS_WDT_INVALID;
  os_wdt_info info;
  os_wdt_state state;
  os_wdt_config cfg;
  uint32_t sleep_us;
  uint32_t i;
  os_result res;
  int argi;

  if (argc < 4 ||
      !parse_u32_strict(argv[2], &timeout_ms) ||
      !parse_u32_strict(argv[3], &count) ||
      timeout_ms == 0u || count == 0u)
    {
      wdt_test_usage();
      return 1;
    }

  for (argi = 4; argi < argc; argi++)
    {
      if (strcmp(argv[argi], "--confirm") == 0)
        {
          confirm = true;
        }
      else if (!has_window && parse_u32_strict(argv[argi], &window_ms))
        {
          has_window = true;
        }
      else
        {
          target = argv[argi];
        }
    }

  if (timeout_ms > (UINT32_MAX / 1000u) || window_ms > (UINT32_MAX / 1000u))
    {
      printf("wdt_test feed: timeout/window overflow\n");
      return 1;
    }

  res = open_target_wdt(target, &wdt);
  if (res.code != OS_OK)
    {
      printf("wdt_test feed: open('%s') failed (code=%u detail=%u)\n",
             target, (unsigned)res.code, (unsigned)res.detail);
      return 1;
    }

  if (os_wdt_get_info(wdt, &info).code != OS_OK ||
      os_wdt_get_state(wdt, &state).code != OS_OK)
    {
      printf("wdt_test feed: failed to read info/state\n");
      (void)os_wdt_close(wdt, OS_DEADLINE_MS(WDT_TEST_CLOSE_DEADLINE_MS));
      return 1;
    }

  if ((info.caps & OS_WDT_CAP_STOPPABLE) == 0u && !confirm)
    {
      printf("wdt_test feed: REFUSED — '%s' is non-stoppable (nowayout).\n",
             target);
      printf("  Once armed, hardware will reset if not fed continuously.\n");
      printf("  Re-run with --confirm to proceed.\n");
      (void)os_wdt_close(wdt, OS_DEADLINE_MS(WDT_TEST_CLOSE_DEADLINE_MS));
      return 1;
    }

  cfg.timeout_us = timeout_ms * 1000u;
  cfg.window_min_us = window_ms * 1000u;
  cfg.pretimeout_us = 0u;

  if (!state.running || (info.caps & OS_WDT_CAP_RECONFIGURE_RUNNING) != 0u)
    {
      res = os_wdt_start(wdt, &cfg);
      if (res.code != OS_OK)
        {
          printf("wdt_test feed: start failed (code=%u detail=%u)\n",
                 (unsigned)res.code, (unsigned)res.detail);
          (void)os_wdt_close(wdt, OS_DEADLINE_MS(WDT_TEST_CLOSE_DEADLINE_MS));
          return 1;
        }
    }

  (void)os_wdt_get_state(wdt, &state);
  if (state.window_min_us > 0u)
    {
      sleep_us = state.window_min_us +
                 ((state.timeout_us - state.window_min_us) / 2u);
    }
  else
    {
      sleep_us = state.timeout_us / 3u;
    }
  if (sleep_us == 0u)
    {
      sleep_us = 1000u;
    }

  printf("wdt_test feed: armed '%s' actual_timeout=%" PRIu32
         " us window=%" PRIu32 " us, feeding %" PRIu32 "x (interval=%" PRIu32
         " us)\n",
         target, state.timeout_us, state.window_min_us, count, sleep_us);

  for (i = 0u; i < count; i++)
    {
      os_typed_sleep_us(sleep_us);
      res = os_wdt_feed(wdt);
      if (res.code != OS_OK)
        {
          printf("wdt_test feed: feed #%" PRIu32 " failed (code=%u detail=%u)\n",
                 i + 1u, (unsigned)res.code, (unsigned)res.detail);
          return 1;
        }

      /* On non-stoppable hardware, test safe detach + supervisor handoff mid-run */
      if ((info.caps & OS_WDT_CAP_STOPPABLE) == 0u &&
          count >= 2u && i == (count / 2u) - 1u)
        {
          os_wdt_state before_st;
          os_wdt_state after_st;

          (void)os_wdt_get_state(wdt, &before_st);
          res = os_wdt_close(wdt, OS_DEADLINE_MS(WDT_TEST_CLOSE_DEADLINE_MS));
          if (res.code != OS_OK)
            {
              printf("wdt_test feed: safe detach failed (code=%u)\n",
                     (unsigned)res.code);
              return 1;
            }
          wdt = OS_WDT_INVALID;

          res = open_target_wdt(target, &wdt);
          if (res.code != OS_OK)
            {
              printf("wdt_test feed: handoff reopen failed (code=%u)\n",
                     (unsigned)res.code);
              return 1;
            }

          (void)os_wdt_get_state(wdt, &after_st);
          if (!after_st.running || after_st.feed_count < before_st.feed_count)
            {
              printf("wdt_test feed: handoff state mismatch!\n");
              return 1;
            }
          printf("  handoff OK (running=true, feed_count=%" PRIu64 ")\n",
                 after_st.feed_count);
        }
    }

  (void)os_wdt_get_state(wdt, &state);
  printf("wdt_test feed: PASS (feed_count=%" PRIu64 ", last_feed_us=%" PRIu64 ")\n",
         state.feed_count, state.last_feed_us);

  if ((info.caps & OS_WDT_CAP_STOPPABLE) != 0u)
    {
      res = os_wdt_stop(wdt);
      if (res.code != OS_OK)
        {
          printf("wdt_test feed: stop failed (code=%u detail=%u)\n",
                 (unsigned)res.code, (unsigned)res.detail);
          return 1;
        }
    }
  else
    {
      printf("  note: '%s' is non-stoppable and remains armed after detach.\n",
             target);
    }

  res = os_wdt_close(wdt, OS_DEADLINE_MS(WDT_TEST_CLOSE_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("wdt_test feed: close failed (code=%u detail=%u)\n",
             (unsigned)res.code, (unsigned)res.detail);
      return 1;
    }

  return 0;
}

static void ewi_test_callback(os_wdt_pretimeout_listener *self,
                              const os_wdt_pretimeout_event *ev)
{
  wdt_ewi_ctx *ctx = OS_CONTAINER_OF(self, wdt_ewi_ctx, base);
  os_result fres;

  ctx->fired_count++;
  ctx->last_seq = ev->seq;
  ctx->last_remaining_us = ev->remaining_us;

  /* Reentrant ISR feed keeps the watchdog alive during the EWI test */
  fres = os_wdt_feed(ctx->handle);
  ctx->last_feed_code = fres.code;
}

static int cmd_ewi(int argc, char *argv[])
{
  uint32_t timeout_ms = 0u;
  bool confirm = false;
  const char *target = "wwdt";
  os_wdt wdt = OS_WDT_INVALID;
  os_wdt_info info;
  os_wdt_state state;
  os_wdt_config cfg;
  wdt_ewi_ctx ctx;
  uint32_t wait_us;
  uint32_t elapsed_us = 0u;
  os_result res;
  int argi;

  if (argc < 3 || !parse_u32_strict(argv[2], &timeout_ms) || timeout_ms == 0u)
    {
      wdt_test_usage();
      return 1;
    }

  for (argi = 3; argi < argc; argi++)
    {
      if (strcmp(argv[argi], "--confirm") == 0)
        {
          confirm = true;
        }
      else
        {
          target = argv[argi];
        }
    }

  if (timeout_ms > (UINT32_MAX / 1000u))
    {
      printf("wdt_test ewi: timeout overflow\n");
      return 1;
    }

  res = open_target_wdt(target, &wdt);
  if (res.code != OS_OK)
    {
      printf("wdt_test ewi: open('%s') failed (code=%u detail=%u)\n",
             target, (unsigned)res.code, (unsigned)res.detail);
      return 1;
    }

  if (os_wdt_get_info(wdt, &info).code != OS_OK)
    {
      printf("wdt_test ewi: get_info failed\n");
      (void)os_wdt_close(wdt, OS_DEADLINE_MS(WDT_TEST_CLOSE_DEADLINE_MS));
      return 1;
    }

  if ((info.caps & OS_WDT_CAP_PRETIMEOUT_IRQ) == 0u)
    {
      printf("wdt_test ewi: '%s' does not support OS_WDT_CAP_PRETIMEOUT_IRQ\n",
             target);
      (void)os_wdt_close(wdt, OS_DEADLINE_MS(WDT_TEST_CLOSE_DEADLINE_MS));
      return 1;
    }

  if ((info.caps & OS_WDT_CAP_STOPPABLE) == 0u && !confirm)
    {
      printf("wdt_test ewi: REFUSED — '%s' is non-stoppable (nowayout).\n",
             target);
      printf("  Re-run with --confirm to proceed.\n");
      (void)os_wdt_close(wdt, OS_DEADLINE_MS(WDT_TEST_CLOSE_DEADLINE_MS));
      return 1;
    }

  memset(&ctx, 0, sizeof(ctx));
  ctx.base.on_pretimeout = ewi_test_callback;
  ctx.handle = wdt;

  res = os_wdt_set_pretimeout_listener(wdt, &ctx.base);
  if (res.code != OS_OK)
    {
      printf("wdt_test ewi: set_pretimeout_listener failed (code=%u)\n",
             (unsigned)res.code);
      (void)os_wdt_close(wdt, OS_DEADLINE_MS(WDT_TEST_CLOSE_DEADLINE_MS));
      return 1;
    }

  cfg.timeout_us = timeout_ms * 1000u;
  cfg.window_min_us = 0u;
  cfg.pretimeout_us = 1u; /* Hardware minimum pre-timeout margin */

  res = os_wdt_start(wdt, &cfg);
  if (res.code != OS_OK)
    {
      printf("wdt_test ewi: start failed (code=%u detail=%u)\n",
             (unsigned)res.code, (unsigned)res.detail);
      (void)os_wdt_set_pretimeout_listener(wdt, NULL);
      (void)os_wdt_close(wdt, OS_DEADLINE_MS(WDT_TEST_CLOSE_DEADLINE_MS));
      return 1;
    }

  wait_us = cfg.timeout_us * 3u;
  while (ctx.fired_count == 0u && elapsed_us < wait_us)
    {
      os_typed_sleep_us(2000u);
      elapsed_us += 2000u;
    }

  (void)os_wdt_get_state(wdt, &state);
  printf("wdt_test ewi: %s (fired=%" PRIu32 " seq=%" PRIu32
         " remaining=%" PRIu32 " us feed_code=%u total_pretimeout=%" PRIu32
         " total_feeds=%" PRIu64 ")\n",
         (ctx.fired_count >= 1u && ctx.last_feed_code == OS_OK) ? "PASS" : "FAIL",
         ctx.fired_count, ctx.last_seq, ctx.last_remaining_us,
         (unsigned)ctx.last_feed_code,
         state.pretimeout_count, state.feed_count);

  if ((info.caps & OS_WDT_CAP_STOPPABLE) != 0u)
    {
      (void)os_wdt_stop(wdt);
    }

  (void)os_wdt_set_pretimeout_listener(wdt, NULL);
  (void)os_wdt_close(wdt, OS_DEADLINE_MS(WDT_TEST_CLOSE_DEADLINE_MS));
  return (ctx.fired_count >= 1u && ctx.last_feed_code == OS_OK) ? 0 : 1;
}

static int cmd_reset(int argc, char *argv[])
{
  uint32_t timeout_ms = 0u;
  bool confirm = false;
  const char *target = "wdt";
  os_wdt wdt = OS_WDT_INVALID;
  os_wdt_config cfg;
  os_result res;
  int argi;

  if (argc < 3 || !parse_u32_strict(argv[2], &timeout_ms) || timeout_ms == 0u)
    {
      wdt_test_usage();
      return 1;
    }

  for (argi = 3; argi < argc; argi++)
    {
      if (strcmp(argv[argi], "--confirm") == 0)
        {
          confirm = true;
        }
      else
        {
          target = argv[argi];
        }
    }

  if (!confirm)
    {
      printf("wdt_test reset: REFUSED — --confirm is mandatory to trigger a hardware reset.\n");
      return 1;
    }

  if (timeout_ms > (UINT32_MAX / 1000u))
    {
      printf("wdt_test reset: timeout overflow\n");
      return 1;
    }

  res = open_target_wdt(target, &wdt);
  if (res.code != OS_OK)
    {
      printf("wdt_test reset: open('%s') failed (code=%u detail=%u)\n",
             target, (unsigned)res.code, (unsigned)res.detail);
      return 1;
    }

  cfg.timeout_us = timeout_ms * 1000u;
  cfg.window_min_us = 0u;
  cfg.pretimeout_us = 0u;

  printf("wdt_test reset: arming '%s' for %" PRIu32 " ms and withholding feed...\n",
         target, timeout_ms);
  fflush(stdout);

  res = os_wdt_start(wdt, &cfg);
  if (res.code != OS_OK)
    {
      printf("wdt_test reset: start failed (code=%u detail=%u)\n",
             (unsigned)res.code, (unsigned)res.detail);
      (void)os_wdt_close(wdt, OS_DEADLINE_MS(WDT_TEST_CLOSE_DEADLINE_MS));
      return 1;
    }

  /* Wait for hardware reset; exit with error if still alive after 3x timeout */
  os_typed_sleep_us(cfg.timeout_us * 3u);
  printf("wdt_test reset: FAIL — board did not reset within 3x timeout\n");
  (void)os_wdt_close(wdt, OS_DEADLINE_MS(WDT_TEST_CLOSE_DEADLINE_MS));
  return 1;
}

#endif /* CONFIG_OS_WDT */

int main(int argc, char *argv[])
{
#ifndef CONFIG_OS_WDT
  (void)argc;
  (void)argv;
  printf("wdt_test: CONFIG_OS_WDT is not enabled\n");
  return 1;
#else
  if (argc < 2)
    {
      wdt_test_usage();
      return 1;
    }

  if (strcmp(argv[1], "info") == 0)
    {
      return cmd_info(argc >= 3 ? argv[2] : "wdt");
    }

  if (strcmp(argv[1], "feed") == 0)
    {
      return cmd_feed(argc, argv);
    }

  if (strcmp(argv[1], "ewi") == 0)
    {
      return cmd_ewi(argc, argv);
    }

  if (strcmp(argv[1], "reset") == 0)
    {
      return cmd_reset(argc, argv);
    }

  wdt_test_usage();
  return 1;
#endif
}
