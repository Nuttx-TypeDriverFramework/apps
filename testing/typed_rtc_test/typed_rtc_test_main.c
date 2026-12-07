/* NSH built-in verification utility for OS_FAMILY_RTC (rtc_test):
 *   - info                        : inspect RTC caps, clock source, state
 *   - get                         : read UTC calendar time & POSIX CLOCK_REALTIME
 *   - set <YYYY-MM-DD> <HH:MM:SS> : set UTC time and verify CLOCK_REALTIME sync
 *   - alarm [sec]                 : test ONCE_AT + watcher + wait_alarm + cancel
 *   - backup [idx] [val]          : read/write 32-bit battery-backed registers
 *   - calib [ppb]                 : get/set smooth frequency calibration (ppb)
 *   - drift [sec]                 : measure RTC drift vs CLOCK_MONOTONIC (ppm)
 */

#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/types.h>
#ifdef CONFIG_OS_RTC
#  include <nuttx/typed/rtc.h>
#endif

#include <errno.h>
#include <inttypes.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <time.h>
#include <unistd.h>

#ifdef CONFIG_OS_RTC

#define RTC_TEST_DEADLINE_MS 500u

static const char *clock_source_name(os_rtc_clock_source src)
{
  switch (src)
    {
      case OS_RTC_CLK_LSE:      return "LSE";
      case OS_RTC_CLK_LSI:      return "LSI";
      case OS_RTC_CLK_HSE_DIV:  return "HSE_DIV";
      case OS_RTC_CLK_EXTERNAL: return "EXTERNAL";
      default:                  return "UNKNOWN";
    }
}

static const char *weekday_name(uint8_t wd)
{
  static const char *const k_names[8] =
  {
    "---", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"
  };

  return (wd <= 7u) ? k_names[wd] : "???";
}

static os_result open_target_rtc(const char *dev_path, os_rtc *out)
{
  if (dev_path != NULL && dev_path[0] != '\0')
    {
      return os_rtc_open_path(dev_path, out);
    }

#ifdef OS_ALIAS_RTC
  return os_rtc_open(OS_ALIAS_RTC, out);
#else
  return os_rtc_open_path("/dev/typed/rtc0", out);
#endif
}

static void print_usage(void)
{
  printf("Usage: rtc_test [-d <path>] <command> [args]\n"
         "Commands:\n"
         "  info                        Show RTC info and runtime state\n"
         "  get                         Read UTC time and POSIX CLOCK_REALTIME\n"
         "  set <YYYY-MM-DD> <HH:MM:SS> Set UTC calendar time\n"
         "  alarm [sec]                 Test ONCE_AT + watcher + wait_alarm + cancel (default 2s)\n"
         "  backup [idx] [val]          Dump all or read/write 32-bit backup reg\n"
         "  calib [ppb]                 Get or set smooth calibration in ppb\n"
         "  drift [sec]                 Measure RTC drift vs CLOCK_MONOTONIC (default 5s)\n");
}

static int cmd_info(os_rtc h)
{
  os_rtc_info info;
  os_rtc_state st;
  os_result res;

  res = os_rtc_get_info(h, &info);
  if (res.code != OS_OK)
    {
      printf("rtc_test: get_info failed (code=%u detail=%u)\n",
             (unsigned int)res.code, (unsigned int)res.detail);
      return 1;
    }

  res = os_rtc_get_state(h, &st);
  if (res.code != OS_OK)
    {
      printf("rtc_test: get_state failed (code=%u detail=%u)\n",
             (unsigned int)res.code, (unsigned int)res.detail);
      return 1;
    }

  printf("RTC Info:\n"
         "  clock_source    : %s (%" PRIu32 " Hz)\n"
         "  subsec_res_ns   : %" PRIu32 " ns\n"
         "  year_range      : %u..%u\n"
         "  alarms          : %u\n"
         "  backup_regs     : %u x 32-bit\n"
         "  calib_ppb       : [%" PRId32 "..%" PRId32 "]\n"
         "  sync_wall_clock : %s\n"
         "  caps            : 0x%08" PRIx32 "\n",
         clock_source_name(info.clock_source),
         info.clock_hz,
         info.subsec_res_ns,
         (unsigned int)info.min_year,
         (unsigned int)info.max_year,
         (unsigned int)info.alarm_count,
         (unsigned int)info.backup_reg_count,
         info.min_calib_ppb,
         info.max_calib_ppb,
         info.sync_wall_clock ? "yes" : "no",
         info.caps);

  printf("RTC State:\n"
         "  calendar_valid  : %s\n"
         "  clock_fallback  : %s\n"
         "  open_sessions   : %u\n"
         "  alarm_armed     : 0x%" PRIx32 "\n"
         "  alarm_fired     : 0x%" PRIx32 "\n"
         "  alarm_fires     : %" PRIu32 " (seq=%" PRIu32 ")\n"
         "  set_time_count  : %" PRIu32 "\n"
         "  error_count     : %" PRIu32 "\n",
         st.calendar_valid ? "true" : "false",
         st.clock_fallback_active ? "true" : "false",
         (unsigned int)st.open_sessions,
         st.alarm_armed_mask,
         st.alarm_fired_mask,
         st.alarm_fire_count,
         st.alarm_seq,
         st.set_time_count,
         st.error_count);
  return 0;
}

static int cmd_get(os_rtc h)
{
  os_rtc_time t;
  int64_t unix_sec = 0;
  uint32_t nsec = 0u;
  struct timespec rt;
  os_result res;

  res = os_rtc_get_time(h, &t, OS_DEADLINE_MS(RTC_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("rtc_test: get_time failed (code=%u detail=%u)\n",
             (unsigned int)res.code, (unsigned int)os_rtc_result_detail(res));
      return 1;
    }

  (void)os_rtc_time_to_unix(&t, &unix_sec, &nsec);
  printf("RTC UTC : %04u-%02u-%02u %02u:%02u:%02u.%09" PRIu32 " (%s) unix=%" PRId64 "\n",
         (unsigned int)t.year, (unsigned int)t.month, (unsigned int)t.day,
         (unsigned int)t.hour, (unsigned int)t.minute, (unsigned int)t.second,
         t.subsec_ns, weekday_name(t.weekday), unix_sec);

  if (clock_gettime(CLOCK_REALTIME, &rt) == 0)
    {
      printf("POSIX RT: %" PRId64 ".%09ld\n",
             (int64_t)rt.tv_sec, rt.tv_nsec);
    }

  return 0;
}

static bool parse_date_time(const char *date_s,
                            const char *time_s,
                            os_rtc_time *out)
{
  unsigned int y = 0u;
  unsigned int m = 0u;
  unsigned int d = 0u;
  unsigned int hh = 0u;
  unsigned int mm = 0u;
  unsigned int ss = 0u;

  if (sscanf(date_s, "%u-%u-%u", &y, &m, &d) != 3 ||
      sscanf(time_s, "%u:%u:%u", &hh, &mm, &ss) != 3)
    {
      return false;
    }

  memset(out, 0, sizeof(*out));
  out->year = (uint16_t)y;
  out->month = (uint8_t)m;
  out->day = (uint8_t)d;
  out->hour = (uint8_t)hh;
  out->minute = (uint8_t)mm;
  out->second = (uint8_t)ss;
  return os_rtc_time_is_valid(out);
}

static int cmd_set(os_rtc h, const char *date_s, const char *time_s)
{
  os_rtc_time t;
  os_rtc_info info;
  int64_t expected_sec = 0;
  struct timespec rt;
  os_result res;

  if (!parse_date_time(date_s, time_s, &t))
    {
      printf("rtc_test: invalid UTC timestamp '%s %s'\n", date_s, time_s);
      return 1;
    }

  res = os_rtc_set_time(h, &t, OS_DEADLINE_MS(RTC_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("rtc_test: set_time failed (code=%u detail=%u)\n",
             (unsigned int)res.code, (unsigned int)os_rtc_result_detail(res));
      return 1;
    }

  (void)os_rtc_time_to_unix(&t, &expected_sec, NULL);
  printf("rtc_test: set UTC %04u-%02u-%02u %02u:%02u:%02u OK\n",
         (unsigned int)t.year, (unsigned int)t.month, (unsigned int)t.day,
         (unsigned int)t.hour, (unsigned int)t.minute, (unsigned int)t.second);

  if (os_rtc_get_info(h, &info).code == OS_OK && info.sync_wall_clock &&
      clock_gettime(CLOCK_REALTIME, &rt) == 0)
    {
      int64_t diff = (int64_t)rt.tv_sec - expected_sec;
      printf("rtc_test: CLOCK_REALTIME=%" PRId64 ".%09ld (delta=%" PRId64 " s)\n",
             (int64_t)rt.tv_sec, rt.tv_nsec, diff);
    }

  return 0;
}

typedef struct rtc_test_watcher_ctx
{
  os_rtc_watcher    watcher;
  volatile uint32_t fire_count;
  volatile uint32_t last_seq;
} rtc_test_watcher_ctx;

static void rtc_test_on_alarm(os_rtc_watcher *self,
                              const os_rtc_alarm_event *ev)
{
  rtc_test_watcher_ctx *ctx =
    OS_CONTAINER_OF(self, rtc_test_watcher_ctx, watcher);
  ctx->fire_count++;
  ctx->last_seq = ev->seq;
}

static int cmd_alarm(os_rtc h, uint32_t delay_sec)
{
  os_rtc_time now;
  os_rtc_time target;
  os_rtc_alarm_config cfg;
  os_rtc_alarm_event ev;
  rtc_test_watcher_ctx wctx;
  int64_t now_sec = 0;
  os_result res;

  if (delay_sec < 1u || delay_sec > 60u)
    {
      printf("rtc_test: alarm delay must be 1..60 seconds\n");
      return 1;
    }

  res = os_rtc_get_time(h, &now, OS_DEADLINE_MS(RTC_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("rtc_test: get_time failed (code=%u detail=%u); run 'rtc_test set' first\n",
             (unsigned int)res.code, (unsigned int)os_rtc_result_detail(res));
      return 1;
    }

  (void)os_rtc_time_to_unix(&now, &now_sec, NULL);
  res = os_rtc_unix_to_time(now_sec + (int64_t)delay_sec, 0u, &target);
  if (res.code != OS_OK)
    {
      printf("rtc_test: target time overflow\n");
      return 1;
    }

  memset(&wctx, 0, sizeof(wctx));
  wctx.watcher.on_alarm = rtc_test_on_alarm;

  res = os_rtc_add_watcher(h, &wctx.watcher, OS_RTC_EV_ALARM_0);
  if (res.code != OS_OK)
    {
      printf("rtc_test: add_watcher failed (code=%u)\n", (unsigned int)res.code);
      return 1;
    }

  /* Verify cancel_alarm works on a future alarm first */
  memset(&cfg, 0, sizeof(cfg));
  cfg.mode = OS_RTC_ALARM_ONCE_AT;
  (void)os_rtc_unix_to_time(now_sec + 30, 0u, &cfg.time);
  res = os_rtc_set_alarm(h, 0u, &cfg, OS_DEADLINE_MS(RTC_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("rtc_test: set_alarm(cancel-check) failed (code=%u detail=%u)\n",
             (unsigned int)res.code, (unsigned int)os_rtc_result_detail(res));
      (void)os_rtc_remove_watcher(h, &wctx.watcher);
      return 1;
    }

  res = os_rtc_cancel_alarm(h, 0u, OS_DEADLINE_MS(RTC_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("rtc_test: cancel_alarm failed (code=%u)\n", (unsigned int)res.code);
      (void)os_rtc_remove_watcher(h, &wctx.watcher);
      return 1;
    }

  /* Arm real ONCE_AT alarm and wait */
  cfg.time = target;
  printf("rtc_test: arming Alarm 0 for +%" PRIu32 " s (%02u:%02u:%02u)...\n",
         delay_sec,
         (unsigned int)target.hour,
         (unsigned int)target.minute,
         (unsigned int)target.second);

  res = os_rtc_set_alarm(h, 0u, &cfg, OS_DEADLINE_MS(RTC_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("rtc_test: set_alarm failed (code=%u detail=%u)\n",
             (unsigned int)res.code, (unsigned int)os_rtc_result_detail(res));
      (void)os_rtc_remove_watcher(h, &wctx.watcher);
      return 1;
    }

  res = os_rtc_wait_alarm(h, OS_RTC_EV_ALARM_0, &ev,
                          OS_DEADLINE_MS((delay_sec + 3u) * 1000u));
  (void)os_rtc_remove_watcher(h, &wctx.watcher);

  if (res.code != OS_OK)
    {
      printf("rtc_test: wait_alarm failed (code=%u)\n", (unsigned int)res.code);
      return 1;
    }

  printf("rtc_test: Alarm %u fired! seq=%" PRIu32 " watcher_hits=%" PRIu32 "\n",
         (unsigned int)ev.alarm_id, ev.seq, wctx.fire_count);
  return (wctx.fire_count >= 1u) ? 0 : 1;
}

static int cmd_backup(os_rtc h, int argc, char *argv[])
{
  os_rtc_info info;
  os_result res;

  res = os_rtc_get_info(h, &info);
  if (res.code != OS_OK)
    {
      printf("rtc_test: get_info failed (code=%u)\n", (unsigned int)res.code);
      return 1;
    }

  if ((info.caps & OS_RTC_CAP_BACKUP_REG) == 0u)
    {
      printf("rtc_test: RTC does not support backup registers\n");
      return 1;
    }

  if (argc == 0)
    {
      uint32_t i;
      for (i = 0u; i < info.backup_reg_count; i++)
        {
          uint32_t val = 0u;
          res = os_rtc_backup_read(h, i, &val,
                                   OS_DEADLINE_MS(RTC_TEST_DEADLINE_MS));
          if (res.code != OS_OK)
            {
              printf("rtc_test: backup_read(%" PRIu32 ") failed\n", i);
              return 1;
            }
          printf("BKP[%2" PRIu32 "] = 0x%08" PRIx32 "%s",
                 i, val, ((i % 4u) == 3u) ? "\n" : "  ");
        }
      if ((info.backup_reg_count % 4u) != 0u)
        {
          printf("\n");
        }
      return 0;
    }

  {
    unsigned long idx = strtoul(argv[0], NULL, 0);
    uint32_t val = 0u;

    if (argc >= 2)
      {
        uint32_t wr = (uint32_t)strtoul(argv[1], NULL, 0);
        res = os_rtc_backup_write(h, (uint32_t)idx, wr,
                                  OS_DEADLINE_MS(RTC_TEST_DEADLINE_MS));
        if (res.code != OS_OK)
          {
            printf("rtc_test: backup_write failed (code=%u detail=%u)\n",
                   (unsigned int)res.code, (unsigned int)os_rtc_result_detail(res));
            return 1;
          }
      }

    res = os_rtc_backup_read(h, (uint32_t)idx, &val,
                             OS_DEADLINE_MS(RTC_TEST_DEADLINE_MS));
    if (res.code != OS_OK)
      {
        printf("rtc_test: backup_read failed (code=%u detail=%u)\n",
               (unsigned int)res.code, (unsigned int)os_rtc_result_detail(res));
        return 1;
      }

    printf("BKP[%lu] = 0x%08" PRIx32 "\n", idx, val);
  }

  return 0;
}

static int cmd_calib(os_rtc h, int argc, char *argv[])
{
  int32_t ppb = 0;
  os_result res;

  if (argc >= 1)
    {
      long req = strtol(argv[0], NULL, 0);
      res = os_rtc_set_calibration_ppb(h, (int32_t)req,
                                       OS_DEADLINE_MS(RTC_TEST_DEADLINE_MS));
      if (res.code != OS_OK)
        {
          printf("rtc_test: set_calibration_ppb(%ld) failed (code=%u detail=%u)\n",
                 req, (unsigned int)res.code, (unsigned int)os_rtc_result_detail(res));
          return 1;
        }
    }

  res = os_rtc_get_calibration_ppb(h, &ppb,
                                   OS_DEADLINE_MS(RTC_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("rtc_test: get_calibration_ppb failed (code=%u detail=%u)\n",
             (unsigned int)res.code, (unsigned int)os_rtc_result_detail(res));
      return 1;
    }

  printf("RTC smooth calibration: %" PRId32 " ppb\n", ppb);
  return 0;
}

static int cmd_drift(os_rtc h, uint32_t seconds)
{
  os_rtc_time t0;
  os_rtc_time t1;
  int64_t sec0 = 0;
  int64_t sec1 = 0;
  uint32_t ns0 = 0u;
  uint32_t ns1 = 0u;
  uint64_t m0;
  uint64_t m1;
  int64_t rtc_ns;
  int64_t mono_ns;
  int64_t diff_ns;
  int64_t ppm_x10;
  os_result res;

  if (seconds < 1u || seconds > 60u)
    {
      printf("rtc_test: drift duration must be 1..60 seconds\n");
      return 1;
    }

  m0 = os_typed_now_ns();
  res = os_rtc_get_time(h, &t0, OS_DEADLINE_MS(RTC_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("rtc_test: get_time(0) failed (code=%u detail=%u)\n",
             (unsigned int)res.code, (unsigned int)os_rtc_result_detail(res));
      return 1;
    }

  sleep(seconds);

  m1 = os_typed_now_ns();
  res = os_rtc_get_time(h, &t1, OS_DEADLINE_MS(RTC_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("rtc_test: get_time(1) failed (code=%u detail=%u)\n",
             (unsigned int)res.code, (unsigned int)os_rtc_result_detail(res));
      return 1;
    }

  (void)os_rtc_time_to_unix(&t0, &sec0, &ns0);
  (void)os_rtc_time_to_unix(&t1, &sec1, &ns1);

  rtc_ns = (sec1 - sec0) * INT64_C(1000000000) +
           ((int64_t)ns1 - (int64_t)ns0);
  mono_ns = (int64_t)(m1 - m0);
  if (mono_ns <= 0)
    {
      printf("rtc_test: invalid monotonic interval\n");
      return 1;
    }

  diff_ns = rtc_ns - mono_ns;
  ppm_x10 = (diff_ns * INT64_C(10000000)) / mono_ns;
  printf("RTC elapsed : %" PRId64 " us\n"
         "Mono elapsed: %" PRId64 " us\n"
         "Drift       : %" PRId64 ".%" PRId64 " ppm\n",
         rtc_ns / 1000,
         mono_ns / 1000,
         ppm_x10 / 10,
         (ppm_x10 < 0 ? -ppm_x10 : ppm_x10) % 10);
  return 0;
}

#endif /* CONFIG_OS_RTC */

int main(int argc, char *argv[])
{
#ifndef CONFIG_OS_RTC
  (void)argc;
  (void)argv;
  printf("rtc_test: CONFIG_OS_RTC is not enabled in this firmware.\n");
  return 1;
#else
  const char *dev_path = NULL;
  int idx = 1;
  os_rtc h = OS_RTC_INVALID;
  os_result res;
  int rc = 0;

  if (argc >= 3 && strcmp(argv[1], "-d") == 0)
    {
      dev_path = argv[2];
      idx = 3;
    }

  if (idx >= argc)
    {
      print_usage();
      return 1;
    }

  res = open_target_rtc(dev_path, &h);
  if (res.code != OS_OK)
    {
      printf("rtc_test: open failed (code=%u detail=%u)\n",
             (unsigned int)res.code, (unsigned int)os_rtc_result_detail(res));
      return 1;
    }

  if (strcmp(argv[idx], "info") == 0)
    {
      rc = cmd_info(h);
    }
  else if (strcmp(argv[idx], "get") == 0)
    {
      rc = cmd_get(h);
    }
  else if (strcmp(argv[idx], "set") == 0)
    {
      if (idx + 2 >= argc)
        {
          print_usage();
          rc = 1;
        }
      else
        {
          rc = cmd_set(h, argv[idx + 1], argv[idx + 2]);
        }
    }
  else if (strcmp(argv[idx], "alarm") == 0)
    {
      uint32_t delay = (idx + 1 < argc)
                         ? (uint32_t)strtoul(argv[idx + 1], NULL, 0)
                         : 2u;
      rc = cmd_alarm(h, delay);
    }
  else if (strcmp(argv[idx], "backup") == 0)
    {
      rc = cmd_backup(h, argc - (idx + 1), &argv[idx + 1]);
    }
  else if (strcmp(argv[idx], "calib") == 0)
    {
      rc = cmd_calib(h, argc - (idx + 1), &argv[idx + 1]);
    }
  else if (strcmp(argv[idx], "drift") == 0)
    {
      uint32_t secs = (idx + 1 < argc)
                        ? (uint32_t)strtoul(argv[idx + 1], NULL, 0)
                        : 5u;
      rc = cmd_drift(h, secs);
    }
  else
    {
      print_usage();
      rc = 1;
    }

  (void)os_rtc_close(h, OS_DEADLINE_MS(RTC_TEST_DEADLINE_MS));
  return rc;
#endif
}
