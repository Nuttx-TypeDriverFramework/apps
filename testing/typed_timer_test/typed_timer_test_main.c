/* NSH built-in verification utility for OS_FAMILY_TIMER (timer_test):
 *   - info [alias]
 *   - periodic [alias]
 *   - oneshot [alias]
 *   - encoder [alias]
 *   - capture [alias]
 *   - all
 *
 * Strictly zero vendor HAL headers, zero parent-relative includes, zero bare
 * void* interfaces.
 */
#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/types.h>
#ifdef CONFIG_OS_TIMER
#  include <nuttx/typed/timer.h>
#endif

#include <inttypes.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <string.h>

#ifdef CONFIG_OS_TIMER

#define TIMER_TEST_CLOSE_MS 500u

typedef struct timer_isr_ctx
{
  os_timer_listener base;
  volatile uint32_t count;
  volatile uint32_t last_seq;
  volatile uint32_t last_events;
} timer_isr_ctx;

static void timer_test_on_event(os_timer_listener *self,
                                const os_timer_event *ev)
{
  timer_isr_ctx *ctx = OS_CONTAINER_OF(self, timer_isr_ctx, base);
  ctx->count++;
  ctx->last_seq = ev->seq;
  ctx->last_events = ev->events;
}

static void timer_test_usage(void)
{
  printf("Usage:\n");
  printf("  timer_test info [alias]\n");
  printf("  timer_test periodic [alias]\n");
  printf("  timer_test oneshot [alias]\n");
  printf("  timer_test encoder [alias]\n");
  printf("  timer_test capture [alias]\n");
  printf("  timer_test all\n");
}

static const char *mode_name(os_timer_mode m)
{
  switch (m)
    {
      case OS_TIMER_MODE_PERIODIC: return "PERIODIC";
      case OS_TIMER_MODE_ONESHOT:  return "ONESHOT";
      case OS_TIMER_MODE_ENCODER:  return "ENCODER";
      case OS_TIMER_MODE_CAPTURE:  return "CAPTURE";
      default:                     return "UNKNOWN";
    }
}

static const char *cap_mode_name(os_timer_capture_mode m)
{
  switch (m)
    {
      case OS_TIMER_CAPTURE_EDGE:        return "EDGE";
      case OS_TIMER_CAPTURE_PULSE_WIDTH: return "PULSE_WIDTH";
      case OS_TIMER_CAPTURE_PWM_INPUT:   return "PWM_INPUT";
      case OS_TIMER_CAPTURE_NONE:
      default:                           return "NONE";
    }
}

static os_result open_target_timer(const char *target,
                                   const char *fallback_alias,
                                   os_timer *out)
{
  os_timer_alias alias;
  os_result res;

  if (target == NULL || target[0] == '\0')
    {
      target = fallback_alias;
    }

  if (target[0] == '/')
    {
      return os_timer_open_path(target, out);
    }

  alias.name = target;
  alias.optional = true;
  res = os_timer_open(&alias, out);
  if (res.code == OS_NOT_FOUND)
    {
      char path[64];
      int n = snprintf(path, sizeof(path), "/dev/typed/%s", target);
      if (n > 0 && (size_t)n < sizeof(path))
        {
          res = os_timer_open_path(path, out);
        }
    }

  return res;
}

static int cmd_info(const char *target)
{
  os_timer t = OS_TIMER_INVALID;
  os_timer_info info;
  os_timer_state state;
  os_result res;

  res = open_target_timer(target, "timer", &t);
  if (res.code != OS_OK)
    {
      printf("timer_test info: open('%s') failed (code=%u detail=%u)\n",
             target != NULL ? target : "timer", res.code, res.detail);
      return 1;
    }

  res = os_timer_get_info(t, &info);
  if (res.code == OS_OK)
    {
      res = os_timer_get_state(t, &state);
    }

  if (res.code != OS_OK)
    {
      printf("timer_test info: query failed (code=%u detail=%u)\n",
             res.code, res.detail);
      (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
      return 1;
    }

  printf("timer '%s': mode=%s bits=%" PRIu32 " clk=%" PRIu32 " Hz tick=%" PRIu32 " Hz caps=0x%08" PRIx32 "\n",
         target != NULL ? target : "timer",
         mode_name(info.default_mode),
         info.counter_bits,
         info.timer_clk_hz,
         info.tick_hz,
         info.caps);
  printf("  mutable=%s trgo=%u enc_scale=%u cap_mode=%s ch=%u filter=%u presc=%u\n",
         info.period_mutable ? "yes" : "no",
         (unsigned)info.trgo,
         (unsigned)info.encoder_scale,
         cap_mode_name(info.capture_mode),
         (unsigned)info.capture_channel,
         (unsigned)info.input_filter,
         (unsigned)info.input_prescaler);
  printf("  state: active=%s running=%s desired=%" PRIu64 " ns actual=%" PRIu64 " ns events=%" PRIu64 " ovf=%" PRIu32 " ovrcap=%" PRIu32 " err=%" PRIu32 "\n",
         mode_name(state.active_mode),
         state.running ? "yes" : "no",
         state.desired_period_ns,
         state.actual_period_ns,
         state.event_count,
         state.overflow_count,
         state.overcapture_count,
         state.error_count);

  (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
  return 0;
}

static int cmd_periodic(const char *target)
{
  os_timer t = OS_TIMER_INVALID;
  os_timer_info info;
  os_timer_event ev;
  timer_isr_ctx lctx;
  os_result res;
  uint64_t t0_ns;
  uint64_t elapsed_ns;
  uint32_t i;

  res = open_target_timer(target, "timer", &t);
  if (res.code != OS_OK)
    {
      printf("timer_test periodic: open failed (code=%u)\n", res.code);
      return 1;
    }

  res = os_timer_get_info(t, &info);
  if (res.code != OS_OK)
    {
      (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
      return 1;
    }

  memset(&lctx, 0, sizeof(lctx));
  lctx.base.on_event = timer_test_on_event;
  res = os_timer_set_listener(t, &lctx.base, OS_TIMER_EV_EXPIRE);
  if (res.code != OS_OK)
    {
      printf("timer_test periodic: set_listener failed (code=%u detail=%u)\n",
             res.code, res.detail);
      (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
      return 1;
    }

  t0_ns = os_typed_now_ns();
  res = info.period_mutable
          ? os_timer_start_periodic(t, UINT64_C(10000000))
          : os_timer_start(t);
  if (res.code != OS_OK)
    {
      printf("timer_test periodic: start failed (code=%u detail=%u)\n",
             res.code, res.detail);
      (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
      return 1;
    }

  for (i = 0u; i < 10u; i++)
    {
      res = os_timer_wait(t, &ev, OS_DEADLINE_MS(500));
      if (res.code != OS_OK)
        {
          printf("timer_test periodic: wait[%u] failed (code=%u)\n",
                 (unsigned)i, res.code);
          (void)os_timer_stop(t);
          (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
          return 1;
        }
    }

  elapsed_ns = os_typed_now_ns() - t0_ns;
  printf("timer_test periodic: 10 ticks elapsed=%" PRIu64 " us isr_count=%" PRIu32 "\n",
         elapsed_ns / UINT64_C(1000), lctx.count);

  if (info.period_mutable)
    {
      t0_ns = os_typed_now_ns();
      res = os_timer_set_period_ns(t, UINT64_C(5000000));
      if (res.code != OS_OK)
        {
          printf("timer_test periodic: live set_period_ns(5ms) failed (code=%u)\n",
                 res.code);
          (void)os_timer_stop(t);
          (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
          return 1;
        }

      for (i = 0u; i < 5u; i++)
        {
          res = os_timer_wait(t, &ev, OS_DEADLINE_MS(500));
          if (res.code != OS_OK)
            {
              printf("timer_test periodic: 5ms wait[%u] failed (code=%u)\n",
                     (unsigned)i, res.code);
              (void)os_timer_stop(t);
              (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
              return 1;
            }
        }

      elapsed_ns = os_typed_now_ns() - t0_ns;
      printf("timer_test periodic: live 5ms x 5 elapsed=%" PRIu64 " us isr_count=%" PRIu32 "\n",
             elapsed_ns / UINT64_C(1000), lctx.count);
    }

  (void)os_timer_stop(t);
  (void)os_timer_set_listener(t, NULL, 0u);
  (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
  printf("PASS: timer_test periodic\n");
  return 0;
}

static int cmd_oneshot(const char *target)
{
  os_timer t = OS_TIMER_INVALID;
  os_timer_info info;
  os_timer_state state;
  os_timer_event ev;
  os_result res;
  uint64_t t0_ns;
  uint64_t elapsed_ns;

  res = open_target_timer(target, "timer", &t);
  if (res.code != OS_OK)
    {
      printf("timer_test oneshot: open failed (code=%u)\n", res.code);
      return 1;
    }

  res = os_timer_get_info(t, &info);
  if (res.code != OS_OK)
    {
      (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
      return 1;
    }

  t0_ns = os_typed_now_ns();
  res = info.period_mutable
          ? os_timer_start_oneshot(t, UINT64_C(20000000))
          : os_timer_start(t);
  if (res.code != OS_OK)
    {
      printf("timer_test oneshot: start failed (code=%u detail=%u)\n",
             res.code, res.detail);
      (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
      return 1;
    }

  res = os_timer_wait(t, &ev, OS_DEADLINE_MS(500));
  if (res.code != OS_OK)
    {
      printf("timer_test oneshot: wait #1 failed (code=%u)\n", res.code);
      (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
      return 1;
    }
  elapsed_ns = os_typed_now_ns() - t0_ns;

  res = os_timer_get_state(t, &state);
  if (res.code != OS_OK || state.running)
    {
      printf("timer_test oneshot: expected running==false after expiry (running=%u)\n",
             (unsigned)state.running);
      (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
      return 1;
    }

  printf("timer_test oneshot: shot #1 elapsed=%" PRIu64 " us running=no\n",
         elapsed_ns / UINT64_C(1000));

  /* Re-trigger via os_timer_start() */
  t0_ns = os_typed_now_ns();
  res = os_timer_start(t);
  if (res.code != OS_OK)
    {
      printf("timer_test oneshot: re-trigger start failed (code=%u)\n", res.code);
      (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
      return 1;
    }

  res = os_timer_wait(t, &ev, OS_DEADLINE_MS(500));
  if (res.code != OS_OK)
    {
      printf("timer_test oneshot: wait #2 failed (code=%u)\n", res.code);
      (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
      return 1;
    }
  elapsed_ns = os_typed_now_ns() - t0_ns;
  printf("timer_test oneshot: shot #2 elapsed=%" PRIu64 " us\n",
         elapsed_ns / UINT64_C(1000));

  (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
  printf("PASS: timer_test oneshot\n");
  return 0;
}

static int cmd_encoder(const char *target)
{
  os_timer t = OS_TIMER_INVALID;
  os_timer_encoder_sample smp;
  os_result res;

  res = open_target_timer(target, "enc0", &t);
  if (res.code != OS_OK)
    {
      printf("timer_test encoder: open('%s') failed (code=%u)\n",
             target != NULL ? target : "enc0", res.code);
      return 1;
    }

  res = os_timer_start(t);
  if (res.code != OS_OK)
    {
      printf("timer_test encoder: start failed (code=%u detail=%u)\n",
             res.code, res.detail);
      (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
      return 1;
    }

  res = os_timer_encoder_read(t, &smp);
  if (res.code != OS_OK)
    {
      printf("timer_test encoder: read failed (code=%u detail=%u)\n",
             res.code, res.detail);
      (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
      return 1;
    }

  printf("timer_test encoder: initial pos=%" PRId64 " raw=%" PRIu32 " dir=%s wraps=%" PRId32 " ovf_irqs=%" PRIu32 "\n",
         smp.position, smp.raw_counter,
         smp.direction == OS_TIMER_DIR_DOWN ? "DOWN" : "UP",
         smp.wraps, smp.overflow_irqs);

  res = os_timer_encoder_reset(t, INT64_C(1000));
  if (res.code == OS_OK)
    {
      res = os_timer_encoder_read(t, &smp);
    }
  if (res.code != OS_OK || smp.position != INT64_C(1000))
    {
      printf("timer_test encoder: reset(+1000) verify failed (code=%u pos=%" PRId64 ")\n",
             res.code, smp.position);
      (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
      return 1;
    }

  res = os_timer_encoder_reset(t, INT64_C(-500));
  if (res.code == OS_OK)
    {
      res = os_timer_encoder_read(t, &smp);
    }
  if (res.code != OS_OK || smp.position != INT64_C(-500))
    {
      printf("timer_test encoder: reset(-500) verify failed (code=%u pos=%" PRId64 ")\n",
             res.code, smp.position);
      (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
      return 1;
    }

  (void)os_timer_stop(t);
  (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
  printf("PASS: timer_test encoder\n");
  return 0;
}

static int cmd_capture(const char *target)
{
  os_timer t = OS_TIMER_INVALID;
  os_timer_capture_sample smp;
  os_result res;
  uint32_t i;

  res = open_target_timer(target, "cap0", &t);
  if (res.code != OS_OK)
    {
      printf("timer_test capture: open('%s') failed (code=%u)\n",
             target != NULL ? target : "cap0", res.code);
      return 1;
    }

  res = os_timer_start(t);
  if (res.code != OS_OK)
    {
      printf("timer_test capture: start failed (code=%u detail=%u)\n",
             res.code, res.detail);
      (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
      return 1;
    }

  for (i = 0u; i < 3u; i++)
    {
      res = os_timer_capture_wait(t, &smp, OS_DEADLINE_MS(1500));
      if (res.code == OS_TIMEOUT)
        {
          printf("timer_test capture: no input signal within 1500 ms (OS_TIMEOUT, clean exit)\n");
          break;
        }
      if (res.code != OS_OK)
        {
          printf("timer_test capture: wait failed (code=%u detail=%u)\n",
                 res.code, res.detail);
          (void)os_timer_stop(t);
          (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
          return 1;
        }

      printf("timer_test capture[%u]: seq=%" PRIu32 " period=%" PRIu64 " ns pulse=%" PRIu64 " ns duty=%" PRIu32 " ppm ts=%" PRIu64 " ns ovf=%" PRIu32 " ovrcap=%" PRIu32 "\n",
             (unsigned)i, smp.seq, smp.period_ns, smp.pulse_ns,
             smp.duty_ppm, smp.timestamp_ns, smp.overflow_count,
             smp.overcapture_count);
    }

  (void)os_timer_stop(t);
  (void)os_timer_close(t, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
  printf("PASS: timer_test capture\n");
  return 0;
}

static int cmd_all(void)
{
  os_timer probe = OS_TIMER_INVALID;
  int rc = 0;

  rc |= cmd_info("timer");
  rc |= cmd_periodic("timer");
  rc |= cmd_oneshot("timer");

  if (open_target_timer("enc0", "enc0", &probe).code == OS_OK)
    {
      (void)os_timer_close(probe, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
      rc |= cmd_encoder("enc0");
    }
  else
    {
      printf("timer_test all: optional alias 'enc0' not present, skipped\n");
    }

  if (open_target_timer("cap0", "cap0", &probe).code == OS_OK)
    {
      (void)os_timer_close(probe, OS_DEADLINE_MS(TIMER_TEST_CLOSE_MS));
      rc |= cmd_capture("cap0");
    }
  else
    {
      printf("timer_test all: optional alias 'cap0' not present, skipped\n");
    }

  return rc;
}

int main(int argc, char *argv[])
{
  const char *cmd;
  const char *alias;

  if (argc < 2)
    {
      timer_test_usage();
      return 1;
    }

  cmd = argv[1];
  alias = (argc >= 3) ? argv[2] : NULL;

  if (strcmp(cmd, "info") == 0)
    {
      return cmd_info(alias);
    }
  if (strcmp(cmd, "periodic") == 0)
    {
      return cmd_periodic(alias);
    }
  if (strcmp(cmd, "oneshot") == 0)
    {
      return cmd_oneshot(alias);
    }
  if (strcmp(cmd, "encoder") == 0)
    {
      return cmd_encoder(alias);
    }
  if (strcmp(cmd, "capture") == 0)
    {
      return cmd_capture(alias);
    }
  if (strcmp(cmd, "all") == 0)
    {
      return cmd_all();
    }

  timer_test_usage();
  return 1;
}

#else

int main(int argc, char *argv[])
{
  (void)argc;
  (void)argv;
  printf("timer_test: CONFIG_OS_TIMER is not enabled in this firmware.\n");
  return 1;
}

#endif /* CONFIG_OS_TIMER */
