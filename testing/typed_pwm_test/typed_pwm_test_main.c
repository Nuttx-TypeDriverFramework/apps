/* NSH built-in board verification utility for OS_FAMILY_PWM:
 *   - info                             : inspect static info & runtime state
 *   - run <alias> <duty_ppm> [freq_hz] : start/update PWM channel output
 *   - sweep <alias>                    : step 0..100% duty (+ freq if mutable)
 *   - stop <alias|all>                 : clamp output to idle_level & close
 *
 * Strictly zero vendor HAL headers, zero parent-relative includes, zero bare
 * void* interfaces, and zero floating point.
 */
#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/pwm.h>
#include <nuttx/typed/types.h>

#include <inttypes.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <unistd.h>

typedef struct pwm_named_slot
{
  const char         *label;
  const os_pwm_alias *alias;
  os_pwm              handle;
} pwm_named_slot;

static pwm_named_slot g_board_pwms[] =
{
#ifdef OS_ALIAS_PWM0
  { "pwm0", OS_ALIAS_PWM0, OS_PWM_INVALID },
#endif
#ifdef OS_ALIAS_PWM1
  { "pwm1", OS_ALIAS_PWM1, OS_PWM_INVALID },
#endif
#ifdef OS_ALIAS_PWM2
  { "pwm2", OS_ALIAS_PWM2, OS_PWM_INVALID },
#endif
#ifdef OS_ALIAS_BL0
  { "bl0", OS_ALIAS_BL0, OS_PWM_INVALID },
#endif
};

#define BOARD_PWM_COUNT (sizeof(g_board_pwms) / sizeof(g_board_pwms[0]))

static const char *pol_label(os_pwm_polarity pol)
{
  return pol == OS_PWM_POLARITY_ACTIVE_LOW ? "ACT_LOW" : "ACT_HIGH";
}

static const char *idle_label(os_pwm_idle_level idle)
{
  return idle == OS_PWM_IDLE_HIGH ? "HIGH" : "LOW";
}

static pwm_named_slot *find_slot(const char *name)
{
  size_t i;

  if (name == NULL)
    {
      return NULL;
    }

  for (i = 0u; i < BOARD_PWM_COUNT; i++)
    {
      if (strcmp(g_board_pwms[i].label, name) == 0)
        {
          return &g_board_pwms[i];
        }
    }

  return NULL;
}

static void print_usage(void)
{
  printf("Usage:\n");
  printf("  typed_pwm_test info\n");
  printf("  typed_pwm_test run <alias> <duty_ppm> [freq_hz]\n");
  printf("  typed_pwm_test sweep <alias>\n");
  printf("  typed_pwm_test stop <alias|all>\n");
}

static int cmd_info(void)
{
  size_t i;
  int found = 0;

  printf("%-8s %-10s %-8s %-4s %-3s %-10s %-10s %-8s %-7s %-3s\n",
         "ALIAS", "CLK_HZ", "POL", "IDLE", "MUT",
         "PER_NS", "PULSE_NS", "DUTY_PPM", "STEPS", "RUN");

  for (i = 0u; i < BOARD_PWM_COUNT; i++)
    {
      pwm_named_slot *slot = &g_board_pwms[i];
      os_pwm h = slot->handle;
      bool temp_open = false;
      os_pwm_info info;
      os_pwm_state st;
      os_result res;

      if (h.v == 0u)
        {
          res = os_pwm_open(slot->alias, &h);
          if (res.code == OS_NOT_FOUND)
            {
              printf("%-8s <not present on this DTB>\n", slot->label);
              continue;
            }
          if (res.code != OS_OK)
            {
              printf("%-8s [FAIL] open err=%u\n",
                     slot->label, (unsigned)res.code);
              continue;
            }
          temp_open = true;
        }

      found++;
      memset(&info, 0, sizeof(info));
      memset(&st, 0, sizeof(st));

      res = os_pwm_get_info(h, &info);
      if (res.code == OS_OK)
        {
          res = os_pwm_get_state(h, &st);
        }

      if (res.code == OS_OK)
        {
          printf("%-8s %-10" PRIu32 " %-8s %-4s %-3s %-10" PRIu64
                 " %-10" PRIu64 " %-8" PRIu32 " %-7" PRIu32 " %-3s\n",
                 slot->label,
                 info.timer_clk_hz,
                 pol_label(info.polarity),
                 idle_label(info.idle_level),
                 info.period_mutable ? "yes" : "no",
                 st.actual_period_ns,
                 st.actual_pulse_ns,
                 st.actual_duty_ppm,
                 st.resolution_steps,
                 st.running ? "yes" : "no");
        }
      else
        {
          printf("%-8s [FAIL] query err=%u\n",
                 slot->label, (unsigned)res.code);
        }

      if (temp_open)
        {
          (void)os_pwm_close(h, OS_DEADLINE_MS(500));
        }
    }

  printf("[INFO] %d PWM alias(es) active.\n", found);
  return 0;
}

static int cmd_run(const char *alias_name,
                   uint32_t duty_ppm,
                   bool has_freq,
                   uint32_t freq_hz)
{
  pwm_named_slot *slot = find_slot(alias_name);
  os_pwm_state st;
  os_result res;
  bool opened_here = false;

  if (slot == NULL)
    {
      printf("[FAIL] unknown PWM alias '%s'\n", alias_name);
      return 1;
    }

  if (duty_ppm > OS_PWM_DUTY_PPM_MAX)
    {
      printf("[FAIL] duty_ppm %" PRIu32 " exceeds %" PRIu32 "\n",
             duty_ppm, (uint32_t)OS_PWM_DUTY_PPM_MAX);
      return 1;
    }

  if (has_freq && freq_hz == 0u)
    {
      printf("[FAIL] freq_hz must be > 0\n");
      return 1;
    }

  if (slot->handle.v == 0u)
    {
      res = os_pwm_open(slot->alias, &slot->handle);
      if (res.code != OS_OK)
        {
          printf("[FAIL] open %s failed (code=%u)\n",
                 slot->label, (unsigned)res.code);
          return 1;
        }
      opened_here = true;
    }

  if (has_freq)
    {
      res = os_pwm_set_period_duty(slot->handle,
                                   os_typed_freq_hz_to_period_ns(freq_hz),
                                   duty_ppm);
    }
  else
    {
      res = os_pwm_set_duty_ppm(slot->handle, duty_ppm);
    }

  if (res.code != OS_OK)
    {
      printf("[FAIL] configure %s failed (code=%u)\n",
             slot->label, (unsigned)res.code);
      if (opened_here)
        {
          (void)os_pwm_close(slot->handle, OS_DEADLINE_MS(500));
          slot->handle = OS_PWM_INVALID;
        }
      return 1;
    }

  res = os_pwm_start(slot->handle);
  if (res.code != OS_OK)
    {
      printf("[FAIL] start %s failed (code=%u)\n",
             slot->label, (unsigned)res.code);
      if (opened_here)
        {
          (void)os_pwm_close(slot->handle, OS_DEADLINE_MS(500));
          slot->handle = OS_PWM_INVALID;
        }
      return 1;
    }

  memset(&st, 0, sizeof(st));
  (void)os_pwm_get_state(slot->handle, &st);
  printf("[RUN] %s running: period=%" PRIu64 " ns pulse=%" PRIu64
         " ns duty=%" PRIu32 " ppm steps=%" PRIu32 "\n",
         slot->label,
         st.actual_period_ns,
         st.actual_pulse_ns,
         st.actual_duty_ppm,
         st.resolution_steps);
  return 0;
}

static int cmd_sweep(const char *alias_name)
{
  static const uint32_t k_duties[] =
  {
    0u, 250000u, 500000u, 750000u, 1000000u, 500000u, 0u
  };
  static const uint32_t k_freqs[] =
  {
    500u, 1000u, 2000u, 5000u, 1000u
  };
  pwm_named_slot *slot = find_slot(alias_name);
  os_pwm h = OS_PWM_INVALID;
  os_pwm_info info;
  os_pwm_state st;
  os_result res;
  size_t i;
  int rc = 0;

  if (slot == NULL)
    {
      printf("[FAIL] unknown PWM alias '%s'\n", alias_name);
      return 1;
    }

  if (slot->handle.v != 0u)
    {
      (void)os_pwm_stop(slot->handle);
      (void)os_pwm_close(slot->handle, OS_DEADLINE_MS(500));
      slot->handle = OS_PWM_INVALID;
    }

  res = os_pwm_open(slot->alias, &h);
  if (res.code != OS_OK)
    {
      printf("[FAIL] open %s failed (code=%u)\n",
             slot->label, (unsigned)res.code);
      return 1;
    }

  memset(&info, 0, sizeof(info));
  res = os_pwm_get_info(h, &info);
  if (res.code != OS_OK)
    {
      printf("[FAIL] get_info %s failed (code=%u)\n",
             slot->label, (unsigned)res.code);
      (void)os_pwm_close(h, OS_DEADLINE_MS(500));
      return 1;
    }

  res = os_pwm_start(h);
  if (res.code != OS_OK)
    {
      printf("[FAIL] start %s failed (code=%u)\n",
             slot->label, (unsigned)res.code);
      (void)os_pwm_close(h, OS_DEADLINE_MS(500));
      return 1;
    }

  printf("[SWEEP] %s duty sweep (0%% -> 100%% -> 0%%)...\n", slot->label);
  for (i = 0u; i < sizeof(k_duties) / sizeof(k_duties[0]); i++)
    {
      res = os_pwm_set_duty_ppm(h, k_duties[i]);
      if (res.code != OS_OK)
        {
          printf("[FAIL] set_duty_ppm(%" PRIu32 ") err=%u\n",
                 k_duties[i], (unsigned)res.code);
          rc = 1;
          goto cleanup;
        }

      memset(&st, 0, sizeof(st));
      (void)os_pwm_get_state(h, &st);
      printf("  duty_req=%7" PRIu32 " ppm -> actual=%7" PRIu32
             " ppm (pulse=%" PRIu64 " / %" PRIu64 " ns)\n",
             k_duties[i], st.actual_duty_ppm,
             st.actual_pulse_ns, st.actual_period_ns);
      usleep(150000);
    }

  if (info.period_mutable)
    {
      printf("[SWEEP] %s atomic UDIS frequency sweep (50%% duty)...\n",
             slot->label);
      for (i = 0u; i < sizeof(k_freqs) / sizeof(k_freqs[0]); i++)
        {
          uint64_t period_ns = os_typed_freq_hz_to_period_ns(k_freqs[i]);

          res = os_pwm_set_period_duty(h, period_ns, 500000u);
          if (res.code != OS_OK)
            {
              printf("[FAIL] set_period_duty(%" PRIu32 " Hz) err=%u\n",
                     k_freqs[i], (unsigned)res.code);
              rc = 1;
              goto cleanup;
            }

          memset(&st, 0, sizeof(st));
          (void)os_pwm_get_state(h, &st);
          printf("  freq_req=%5" PRIu32 " Hz -> period=%" PRIu64
                 " ns duty=%" PRIu32 " ppm steps=%" PRIu32 "\n",
                 k_freqs[i], st.actual_period_ns,
                 st.actual_duty_ppm, st.resolution_steps);
          usleep(200000);
        }
    }
  else
    {
      res = os_pwm_set_period_duty(h, os_typed_freq_hz_to_period_ns(2000u), 500000u);
      if (res.code != OS_PERMISSION_DENIED)
        {
          printf("[FAIL] fixed-period %s unexpectedly allowed set_period_duty (code=%u)\n",
                 slot->label, (unsigned)res.code);
          rc = 1;
          goto cleanup;
        }
      printf("[SWEEP] %s fixed-period guard verified (OS_PERMISSION_DENIED).\n",
             slot->label);
    }

  printf("[PASS] %s sweep completed.\n", slot->label);

cleanup:
  (void)os_pwm_stop(h);
  (void)os_pwm_close(h, OS_DEADLINE_MS(500));
  return rc;
}

static int stop_one_slot(pwm_named_slot *slot)
{
  os_result res;

  if (slot->handle.v != 0u)
    {
      res = os_pwm_stop(slot->handle);
      if (res.code != OS_OK)
        {
          printf("[FAIL] stop %s failed (code=%u)\n",
                 slot->label, (unsigned)res.code);
          return 1;
        }
      res = os_pwm_close(slot->handle, OS_DEADLINE_MS(500));
      slot->handle = OS_PWM_INVALID;
      if (res.code != OS_OK)
        {
          printf("[FAIL] close %s failed (code=%u)\n",
                 slot->label, (unsigned)res.code);
          return 1;
        }
      printf("[STOP] %s stopped, clamped to idle, and closed.\n", slot->label);
      return 0;
    }

  /* Not held open: open -> stop -> close to confirm idle clamp */
  os_pwm h = OS_PWM_INVALID;
  res = os_pwm_open(slot->alias, &h);
  if (res.code == OS_NOT_FOUND)
    {
      printf("[STOP] %s <not present on this DTB>\n", slot->label);
      return 0;
    }
  if (res.code != OS_OK)
    {
      printf("[FAIL] open %s for stop failed (code=%u)\n",
             slot->label, (unsigned)res.code);
      return 1;
    }

  (void)os_pwm_stop(h);
  (void)os_pwm_close(h, OS_DEADLINE_MS(500));
  printf("[STOP] %s clamped to idle.\n", slot->label);
  return 0;
}

static int cmd_stop(const char *alias_name)
{
  size_t i;
  int rc = 0;

  if (strcmp(alias_name, "all") == 0)
    {
      for (i = 0u; i < BOARD_PWM_COUNT; i++)
        {
          if (stop_one_slot(&g_board_pwms[i]) != 0)
            {
              rc = 1;
            }
        }
      return rc;
    }

  pwm_named_slot *slot = find_slot(alias_name);
  if (slot == NULL)
    {
      printf("[FAIL] unknown PWM alias '%s'\n", alias_name);
      return 1;
    }

  return stop_one_slot(slot);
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

  if (strcmp(argv[1], "run") == 0)
    {
      unsigned long duty;
      bool has_freq = false;
      uint32_t freq_hz = 0u;

      if (argc < 4)
        {
          print_usage();
          return 1;
        }

      duty = strtoul(argv[3], NULL, 0);
      if (duty > (unsigned long)OS_PWM_DUTY_PPM_MAX)
        {
          printf("[FAIL] invalid duty_ppm '%s'\n", argv[3]);
          return 1;
        }

      if (argc >= 5)
        {
          unsigned long freq = strtoul(argv[4], NULL, 0);
          if (freq == 0ul || freq > 10000000ul)
            {
              printf("[FAIL] invalid freq_hz '%s'\n", argv[4]);
              return 1;
            }
          has_freq = true;
          freq_hz = (uint32_t)freq;
        }

      return cmd_run(argv[2], (uint32_t)duty, has_freq, freq_hz);
    }

  if (strcmp(argv[1], "sweep") == 0)
    {
      if (argc < 3)
        {
          print_usage();
          return 1;
        }
      return cmd_sweep(argv[2]);
    }

  if (strcmp(argv[1], "stop") == 0)
    {
      if (argc < 3)
        {
          print_usage();
          return 1;
        }
      return cmd_stop(argv[2]);
    }

  print_usage();
  return 1;
}
