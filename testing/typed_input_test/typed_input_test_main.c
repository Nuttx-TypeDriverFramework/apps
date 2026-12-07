/* NSH built-in verification utility for OS_FAMILY_INPUT (input_test):
 *   - info              : print controller IDs, caps, resolution, transform, and state
 *   - monitor [seconds] : stream live input events (DOWN/MOVE/UP/CANCEL/FRAME_END)
 *   - snap [samples]    : sample os_input_get_touch_state() at 50 Hz and verify invariants
 *   - draw [seconds]    : 60 FPS 5-finger multi-touch canvas on DISPLAY (+ GFX2D or CPU)
 *
 * Strictly zero vendor HAL headers, zero parent-relative includes, zero bare
 * void* interfaces, and zero large stack temporaries.
 */
#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/dma.h>
#include <nuttx/typed/platform.h>
#include <nuttx/typed/types.h>
#ifdef CONFIG_OS_INPUT
#  include <nuttx/typed/input.h>
#endif
#ifdef CONFIG_OS_DISPLAY
#  include <nuttx/typed/display.h>
#  include <nuttx/typed/surface.h>
#endif
#ifdef CONFIG_OS_GFX2D
#  include <nuttx/typed/gfx2d.h>
#endif

#include <inttypes.h>
#include <signal.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <unistd.h>

#ifdef CONFIG_OS_INPUT

#define INPUT_TEST_DEADLINE_MS         500u
#define INPUT_TEST_MONITOR_POLL_MS     100u
#define INPUT_TEST_MONITOR_DEFAULT_S   10u
#define INPUT_TEST_MONITOR_MAX_S       3600u
#define INPUT_TEST_SNAP_DEFAULT_N      150u
#define INPUT_TEST_SNAP_MAX_N          60000u
#define INPUT_TEST_SNAP_PERIOD_US      20000u
#define INPUT_TEST_EV_BATCH_CAP        16u

#if defined(CONFIG_OS_DISPLAY) && defined(OS_ALIAS_DISPLAY)
#  define INPUT_TEST_SDRAM_PREFIX      "FMC_SDRAM"
#  define INPUT_TEST_SDRAM_HEAP        "sdram_heap"
#  define INPUT_TEST_DRAW_DEFAULT_S    30u
#  define INPUT_TEST_DRAW_MAX_S        3600u
#  define INPUT_TEST_DRAW_TOOLBAR_H    48u
#  define INPUT_TEST_DRAW_DIVIDER_H    2u
#  define INPUT_TEST_DRAW_CLEAR_X      12u
#  define INPUT_TEST_DRAW_CLEAR_Y      8u
#  define INPUT_TEST_DRAW_CLEAR_W      108u
#  define INPUT_TEST_DRAW_CLEAR_H      32u
#  define INPUT_TEST_DRAW_BRUSH_SZ     8u
#  define INPUT_TEST_DRAW_STEP_PX      3
#  define INPUT_TEST_DRAW_MAX_STAMPS   128u
#  define INPUT_TEST_DRAW_RECT_CAP     64u
#  define INPUT_TEST_DRAW_SLOTS        16u
#endif

static volatile sig_atomic_t g_stop_requested;
static os_input_event        g_monitor_batch[INPUT_TEST_EV_BATCH_CAP];

static void on_sigint(int signo)
{
  (void)signo;
  g_stop_requested = 1;
}

static bool install_sigint(struct sigaction *old_sa)
{
  struct sigaction sa;

  g_stop_requested = 0;
  memset(&sa, 0, sizeof(sa));
  sa.sa_handler = on_sigint;
  sigemptyset(&sa.sa_mask);
  return sigaction(SIGINT, &sa, old_sa) == 0;
}

static void restore_sigint(const struct sigaction *old_sa)
{
  (void)sigaction(SIGINT, old_sa, NULL);
}

static bool parse_u32_range(const char *arg,
                            uint32_t lo,
                            uint32_t hi,
                            uint32_t *out)
{
  char *endp = NULL;
  unsigned long val;

  if (arg == NULL || arg[0] == '\0' || out == NULL)
    {
      return false;
    }

  val = strtoul(arg, &endp, 10);
  if (endp == arg || *endp != '\0' ||
      val < (unsigned long)lo || val > (unsigned long)hi)
    {
      return false;
    }

  *out = (uint32_t)val;
  return true;
}

static void print_input_fail(const char *op_name, os_result res)
{
  printf("[FAIL] %s failed (code=%u domain=%u detail=%u)\n",
         op_name,
         (unsigned int)res.code,
         (unsigned int)res.domain,
         (unsigned int)os_input_result_detail(res));
}

static os_result open_touch(os_input *out, const char **out_label)
{
#ifdef OS_ALIAS_TOUCH
  if (out_label != NULL)
    {
      *out_label = "OS_ALIAS_TOUCH";
    }
  return os_input_open(OS_ALIAS_TOUCH, out);
#else
  if (out_label != NULL)
    {
      *out_label = "/dev/typed/touch0";
    }
  return os_input_open_path("/dev/typed/touch0", out);
#endif
}

static const char *kind_short(uint8_t kind)
{
  switch ((os_input_kind)kind)
    {
      case OS_INPUT_KIND_TOUCH:    return "T";
      case OS_INPUT_KIND_KEY:      return "K";
      case OS_INPUT_KIND_RELATIVE: return "R";
      default:                     return "?";
    }
}

static const char *action_label(uint8_t action)
{
  switch ((os_input_action)action)
    {
      case OS_INPUT_ACTION_DOWN:   return "DOWN  ";
      case OS_INPUT_ACTION_MOVE:   return "MOVE  ";
      case OS_INPUT_ACTION_UP:     return "UP    ";
      case OS_INPUT_ACTION_CANCEL: return "CANCEL";
      case OS_INPUT_ACTION_REPEAT: return "REPEAT";
      case OS_INPUT_ACTION_DELTA:  return "DELTA ";
      default:                     return "NONE  ";
    }
}

static const char *power_label(uint8_t pwr)
{
  switch ((os_input_power_state)pwr)
    {
      case OS_INPUT_POWER_OFF:    return "OFF";
      case OS_INPUT_POWER_ACTIVE: return "ACTIVE";
      case OS_INPUT_POWER_SLEEP:  return "SLEEP";
      default:                    return "UNKNOWN";
    }
}

static void print_caps(uint32_t caps)
{
  static const struct
  {
    uint32_t    bit;
    const char *name;
  } k_caps[] =
  {
    { OS_INPUT_CAP_TOUCH,       "TOUCH" },
    { OS_INPUT_CAP_MULTI_TOUCH, "MULTI_TOUCH" },
    { OS_INPUT_CAP_PRESSURE,    "PRESSURE" },
    { OS_INPUT_CAP_AREA,        "AREA" },
    { OS_INPUT_CAP_KEY,         "KEY" },
    { OS_INPUT_CAP_RELATIVE,    "RELATIVE" },
    { OS_INPUT_CAP_IRQ_DRIVEN,  "IRQ_DRIVEN" },
    { OS_INPUT_CAP_SLEEP,       "SLEEP" },
    { OS_INPUT_CAP_HW_RESET,    "HW_RESET" }
  };
  bool first = true;
  size_t i;

  for (i = 0u; i < (sizeof(k_caps) / sizeof(k_caps[0])); i++)
    {
      if ((caps & k_caps[i].bit) != 0u)
        {
          printf("%s%s", first ? "" : "|", k_caps[i].name);
          first = false;
        }
    }

  if (first)
    {
      printf("NONE");
    }
}

static void print_kinds(uint32_t kinds)
{
  static const struct
  {
    uint32_t    bit;
    const char *name;
  } k_kinds[] =
  {
    { OS_INPUT_KIND_BIT(OS_INPUT_KIND_TOUCH),    "TOUCH" },
    { OS_INPUT_KIND_BIT(OS_INPUT_KIND_KEY),      "KEY" },
    { OS_INPUT_KIND_BIT(OS_INPUT_KIND_RELATIVE), "RELATIVE" }
  };
  bool first = true;
  size_t i;

  for (i = 0u; i < (sizeof(k_kinds) / sizeof(k_kinds[0])); i++)
    {
      if ((kinds & k_kinds[i].bit) != 0u)
        {
          printf("%s%s", first ? "" : "|", k_kinds[i].name);
          first = false;
        }
    }

  if (first)
    {
      printf("NONE");
    }
}

static void print_transform_flags(uint8_t flags)
{
  bool first = true;

  if ((flags & OS_INPUT_XFORM_SWAP_XY) != 0u)
    {
      printf("%sSWAP_XY", first ? "" : "|");
      first = false;
    }
  if ((flags & OS_INPUT_XFORM_INVERT_X) != 0u)
    {
      printf("%sINVERT_X", first ? "" : "|");
      first = false;
    }
  if ((flags & OS_INPUT_XFORM_INVERT_Y) != 0u)
    {
      printf("%sINVERT_Y", first ? "" : "|");
      first = false;
    }
  if (first)
    {
      printf("NONE");
    }
}

/* ---- Subcommand: info ---- */

static int cmd_info(void)
{
  os_input touch = OS_INPUT_INVALID;
  os_input_info info;
  os_input_state st;
  os_input_transform xform;
  const char *label = NULL;
  os_result res;

  res = open_touch(&touch, &label);
  if (res.code != OS_OK)
    {
      printf("[FAIL] open_touch(%s) failed (code=%u domain=%u detail=%u)\n",
             label != NULL ? label : "?",
             (unsigned int)res.code,
             (unsigned int)res.domain,
             (unsigned int)os_input_result_detail(res));
      return 1;
    }

  memset(&info, 0, sizeof(info));
  memset(&st, 0, sizeof(st));
  memset(&xform, 0, sizeof(xform));

  res = os_input_get_info(touch, &info);
  if (res.code != OS_OK)
    {
      print_input_fail("os_input_get_info", res);
      (void)os_input_close(touch, OS_DEADLINE_MS(INPUT_TEST_DEADLINE_MS));
      return 1;
    }

  res = os_input_get_state(touch, &st);
  if (res.code != OS_OK)
    {
      print_input_fail("os_input_get_state", res);
      (void)os_input_close(touch, OS_DEADLINE_MS(INPUT_TEST_DEADLINE_MS));
      return 1;
    }

  res = os_input_get_transform(touch, &xform);
  if (res.code != OS_OK)
    {
      print_input_fail("os_input_get_transform", res);
      (void)os_input_close(touch, OS_DEADLINE_MS(INPUT_TEST_DEADLINE_MS));
      return 1;
    }

  printf("=== Typed Input Info (%s) ===\n", label);
  printf("  Controller ID  : vendor=0x%04x product=0x%04x fw=0x%08" PRIx32 "\n",
         (unsigned int)info.vendor_id,
         (unsigned int)info.product_id,
         info.firmware_version);
  printf("  Capabilities   : 0x%08" PRIx32 " (", info.caps);
  print_caps(info.caps);
  printf(")\n");
  printf("  Event Kinds    : 0x%08" PRIx32 " (", info.kinds);
  print_kinds(info.kinds);
  printf(")\n");
  printf("  Resolution     : raw=%ux%u  logical=%ux%u  max_contacts=%u\n",
         (unsigned int)info.raw_width,
         (unsigned int)info.raw_height,
         (unsigned int)st.logical_width,
         (unsigned int)st.logical_height,
         (unsigned int)info.max_contacts);
  printf("  Queue Capacity : %" PRIu32 " events (%" PRIu32 " queued)\n",
         info.event_queue_capacity,
         st.queued_events);
  printf("  Transform      : default=");
  print_transform_flags(info.default_transform_flags);
  printf("  active=");
  print_transform_flags(st.transform_flags);
  printf(" (swap=%u inv_x=%u inv_y=%u)\n",
         xform.swap_xy ? 1u : 0u,
         xform.invert_x ? 1u : 0u,
         xform.invert_y ? 1u : 0u);
  printf("  State          : power=%s  active_contacts=%u  faulted=%s\n",
         power_label(st.power_state),
         (unsigned int)st.active_contacts,
         st.faulted ? "yes" : "no");
  printf("  Counters       : events=%" PRIu64 " frames=%" PRIu64
         " drops=%" PRIu32 " errors=%" PRIu32 " recoveries=%" PRIu32 "\n",
         st.event_count,
         st.frame_count,
         st.overflow_count,
         st.error_count,
         st.recovery_count);

  res = os_input_close(touch, OS_DEADLINE_MS(INPUT_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_input_fail("os_input_close", res);
      return 1;
    }

  printf("[PASS] input_test info\n");
  return 0;
}

/* ---- Subcommand: monitor [seconds] ---- */

static int cmd_monitor(uint32_t seconds)
{
  os_input touch = OS_INPUT_INVALID;
  os_input_info info;
  os_input_state st_before;
  os_input_state st_after;
  struct sigaction old_sa;
  bool sig_installed;
  const char *label = NULL;
  uint64_t t0_ns;
  uint64_t end_ns;
  uint64_t dt_ms;
  uint64_t rx_events = 0u;
  uint64_t rx_frames = 0u;
  os_result res;
  int ret = 0;

  res = open_touch(&touch, &label);
  if (res.code != OS_OK)
    {
      print_input_fail("open_touch", res);
      return 1;
    }

  memset(&info, 0, sizeof(info));
  memset(&st_before, 0, sizeof(st_before));
  memset(&st_after, 0, sizeof(st_after));
  (void)os_input_get_info(touch, &info);
  (void)os_input_get_state(touch, &st_before);

  printf("=== Input Monitor (%s, %" PRIu32 " s, %ux%u, max=%u pt, Ctrl-C to stop) ===\n",
         label,
         seconds,
         (unsigned int)st_before.logical_width,
         (unsigned int)st_before.logical_height,
         (unsigned int)info.max_contacts);

  sig_installed = install_sigint(&old_sa);
  t0_ns = os_typed_now_ns();
  end_ns = t0_ns + ((uint64_t)seconds * UINT64_C(1000000000));

  while (!g_stop_requested)
    {
      uint64_t now_ns = os_typed_now_ns();
      uint64_t rem_ms;
      uint32_t wait_ms;
      uint32_t n = 0u;

      if (now_ns >= end_ns)
        {
          break;
        }

      rem_ms = (end_ns - now_ns + UINT64_C(999999)) / UINT64_C(1000000);
      wait_ms = (rem_ms < (uint64_t)INPUT_TEST_MONITOR_POLL_MS)
                  ? (uint32_t)rem_ms
                  : INPUT_TEST_MONITOR_POLL_MS;
      if (wait_ms == 0u)
        {
          wait_ms = 1u;
        }

      res = os_input_read(touch,
                          g_monitor_batch,
                          INPUT_TEST_EV_BATCH_CAP,
                          &n,
                          OS_DEADLINE_MS(wait_ms));
      if (res.code == OS_TIMEOUT)
        {
          continue;
        }
      if (res.code == OS_CANCELLED)
        {
          break;
        }
      if (res.code != OS_OK)
        {
          print_input_fail("os_input_read", res);
          ret = 1;
          break;
        }

      for (uint32_t i = 0u; i < n; i++)
        {
          const os_input_event *ev = &g_monitor_batch[i];
          uint64_t ts_ms = ev->ts_us / UINT64_C(1000);
          bool is_end = (ev->flags & OS_INPUT_EV_FLAG_FRAME_END) != 0u;
          bool is_ovf = (ev->flags & OS_INPUT_EV_FLAG_OVERFLOW) != 0u;

          rx_events++;
          if (is_end)
            {
              rx_frames++;
            }

          printf("[%7" PRIu64 " ms] f=#%-6" PRIu32 " %s id=%-2u %s x=%4d y=%4d p=%3u a=%3u%s%s\n",
                 ts_ms,
                 ev->frame_seq,
                 kind_short(ev->kind),
                 (unsigned int)ev->code,
                 action_label(ev->action),
                 (int)ev->x,
                 (int)ev->y,
                 (unsigned int)ev->pressure,
                 (unsigned int)ev->area,
                 is_end ? " FRAME_END" : "",
                 is_ovf ? " OVERFLOW" : "");
        }
    }

  if (sig_installed)
    {
      restore_sigint(&old_sa);
    }

  dt_ms = (os_typed_now_ns() - t0_ns) / UINT64_C(1000000);
  if (dt_ms == 0u)
    {
      dt_ms = 1u;
    }

  (void)os_input_get_state(touch, &st_after);
  res = os_input_close(touch, OS_DEADLINE_MS(INPUT_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_input_fail("os_input_close", res);
      ret = 1;
    }

  {
    uint64_t hz_x10 = (rx_frames * UINT64_C(10000)) / dt_ms;
    uint32_t d_drops = st_after.overflow_count - st_before.overflow_count;
    uint32_t d_errs  = st_after.error_count - st_before.error_count;
    uint32_t d_recov = st_after.recovery_count - st_before.recovery_count;

    printf("[%s] input_test monitor (%" PRIu64 " ms): "
           "events=%" PRIu64 " frames=%" PRIu64 " rate=%" PRIu64 ".%" PRIu64 " Hz "
           "drops=%" PRIu32 " errors=%" PRIu32 " recov=%" PRIu32 " faulted=%s\n",
           (ret == 0 && !st_after.faulted) ? "PASS" : "FAIL",
           dt_ms,
           rx_events,
           rx_frames,
           hz_x10 / 10u,
           hz_x10 % 10u,
           d_drops,
           d_errs,
           d_recov,
           st_after.faulted ? "yes" : "no");
  }

  return (ret == 0 && !st_after.faulted) ? 0 : 1;
}

/* ---- Subcommand: snap [samples] ---- */

static bool verify_snapshot_invariants(const os_input_touch_snapshot *snap,
                                       uint8_t max_contacts)
{
  uint8_t i;

  if (snap->count > max_contacts || snap->count > OS_INPUT_MAX_TOUCH_POINTS)
    {
      return false;
    }

  for (i = 0u; i < snap->count; i++)
    {
      if (snap->points[i].active != 1u)
        {
          return false;
        }
      if (i > 0u && snap->points[i].slot_id <= snap->points[i - 1u].slot_id)
        {
          return false;
        }
    }

  for (i = snap->count; i < OS_INPUT_MAX_TOUCH_POINTS; i++)
    {
      const os_input_touch_point *pt = &snap->points[i];
      if (pt->x != 0 || pt->y != 0 || pt->slot_id != 0u ||
          pt->pressure != 0u || pt->area != 0u || pt->active != 0u)
        {
          return false;
        }
    }

  return true;
}

static void print_snapshot_line(uint32_t sample_idx,
                                const os_input_touch_snapshot *snap)
{
  uint8_t i;

  printf("  [#%-5" PRIu32 "] f=#%-6" PRIu32 " ts=%" PRIu64 " ms  contacts=%u:",
         sample_idx,
         snap->frame_seq,
         snap->ts_us / UINT64_C(1000),
         (unsigned int)snap->count);

  if (snap->count == 0u)
    {
      printf(" (none)\n");
      return;
    }

  for (i = 0u; i < snap->count; i++)
    {
      const os_input_touch_point *pt = &snap->points[i];
      printf(" [id=%u (%d,%d) p=%u a=%u]",
             (unsigned int)pt->slot_id,
             (int)pt->x,
             (int)pt->y,
             (unsigned int)pt->pressure,
             (unsigned int)pt->area);
    }

  printf("\n");
}

static int cmd_snap(uint32_t samples)
{
  os_input touch = OS_INPUT_INVALID;
  os_input_info info;
  os_input_touch_snapshot snap;
  struct sigaction old_sa;
  bool sig_installed;
  const char *label = NULL;
  uint32_t taken = 0u;
  uint32_t unique_frames = 0u;
  uint32_t last_frame_seq = 0u;
  uint32_t violations = 0u;
  uint8_t max_seen = 0u;
  bool have_prev = false;
  os_result res;
  int ret = 0;

  res = open_touch(&touch, &label);
  if (res.code != OS_OK)
    {
      print_input_fail("open_touch", res);
      return 1;
    }

  memset(&info, 0, sizeof(info));
  res = os_input_get_info(touch, &info);
  if (res.code != OS_OK)
    {
      print_input_fail("os_input_get_info", res);
      (void)os_input_close(touch, OS_DEADLINE_MS(INPUT_TEST_DEADLINE_MS));
      return 1;
    }

  if ((info.caps & OS_INPUT_CAP_TOUCH) == 0u)
    {
      printf("[FAIL] %s does not advertise OS_INPUT_CAP_TOUCH\n", label);
      (void)os_input_close(touch, OS_DEADLINE_MS(INPUT_TEST_DEADLINE_MS));
      return 1;
    }

  printf("=== Input Touch Snapshot (%s, %" PRIu32 " samples @ 50 Hz, Ctrl-C to stop) ===\n",
         label,
         samples);

  sig_installed = install_sigint(&old_sa);

  for (uint32_t i = 0u; i < samples && !g_stop_requested; i++)
    {
      memset(&snap, 0, sizeof(snap));
      res = os_input_get_touch_state(touch, &snap);
      if (res.code != OS_OK)
        {
          print_input_fail("os_input_get_touch_state", res);
          ret = 1;
          break;
        }

      taken++;
      if (!verify_snapshot_invariants(&snap, info.max_contacts))
        {
          violations++;
          printf("[FAIL] snapshot invariant violation at sample %" PRIu32
                 " (count=%u frame=%" PRIu32 ")\n",
                 i,
                 (unsigned int)snap.count,
                 snap.frame_seq);
        }

      if (snap.count > max_seen)
        {
          max_seen = snap.count;
        }

      if (!have_prev || snap.frame_seq != last_frame_seq)
        {
          if (have_prev)
            {
              unique_frames++;
            }
          print_snapshot_line(i, &snap);
          last_frame_seq = snap.frame_seq;
          have_prev = true;
        }

      if ((i + 1u) < samples && !g_stop_requested)
        {
          usleep(INPUT_TEST_SNAP_PERIOD_US);
        }
    }

  if (sig_installed)
    {
      restore_sigint(&old_sa);
    }

  res = os_input_close(touch, OS_DEADLINE_MS(INPUT_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_input_fail("os_input_close", res);
      ret = 1;
    }

  printf("[%s] input_test snap: samples=%" PRIu32 " updates=%" PRIu32
         " max_contacts_seen=%u violations=%" PRIu32 "\n",
         (ret == 0 && violations == 0u) ? "PASS" : "FAIL",
         taken,
         unique_frames,
         (unsigned int)max_seen,
         violations);

  return (ret == 0 && violations == 0u) ? 0 : 1;
}

/* ---- Subcommand: draw [seconds] ---- */

#if defined(CONFIG_OS_DISPLAY) && defined(OS_ALIAS_DISPLAY)

typedef struct draw_rect_op
{
  os_rect  rect;
  uint32_t color;
} draw_rect_op;

typedef struct draw_ctx
{
  os_surface              fbs[2];
  bool                    fb_alloced[2];
  os_input_event          ev_batch[INPUT_TEST_EV_BATCH_CAP];
  os_input_state          in_st;
  os_input_touch_snapshot snap;
  os_display_state        disp_st_before;
  os_display_state        disp_st_after;
  draw_rect_op            prev_stamps[INPUT_TEST_DRAW_MAX_STAMPS];
  draw_rect_op            cur_stamps[INPUT_TEST_DRAW_MAX_STAMPS];
  uint32_t                prev_stamp_count;
  uint32_t                cur_stamp_count;
  draw_rect_op            rect_ops[INPUT_TEST_DRAW_RECT_CAP];
  uint32_t                rect_op_count;
#ifdef CONFIG_OS_GFX2D
  os_gfx2d_cmd            gfx_cmds[INPUT_TEST_DRAW_RECT_CAP];
  os_gfx2d                gfx;
#endif
  bool                    has_gfx2d;
  int16_t                 prev_x[INPUT_TEST_DRAW_SLOTS];
  int16_t                 prev_y[INPUT_TEST_DRAW_SLOTS];
  bool                    prev_valid[INPUT_TEST_DRAW_SLOTS];
  uint16_t                fb_w;
  uint16_t                fb_h;
  uint16_t                in_w;
  uint16_t                in_h;
  uint32_t                draw_errors;
  int16_t                 last_x;
  int16_t                 last_y;
  bool                    have_last_xy;
  uint8_t                 selected_color;
} draw_ctx;

static bool g_sdram_heap_owned;

static const uint32_t k_finger_colors[5] =
{
  UINT32_C(0xFFEF4444), /* Slot 0: Red     */
  UINT32_C(0xFF22C55E), /* Slot 1: Green   */
  UINT32_C(0xFF3B82F6), /* Slot 2: Blue    */
  UINT32_C(0xFFFACC15), /* Slot 3: Yellow  */
  UINT32_C(0xFFE879F9)  /* Slot 4: Magenta */
};

/* Minimal 5x7 uppercase bitmap font (row bits [4..0] left->right) */
static const uint8_t *lookup_glyph_5x7(char c)
{
  static const uint8_t k_space[7] = { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
  static const uint8_t k_colon[7] = { 0x00, 0x04, 0x04, 0x00, 0x04, 0x04, 0x00 };
  static const uint8_t k_dash[7]  = { 0x00, 0x00, 0x00, 0x1F, 0x00, 0x00, 0x00 };
  static const uint8_t k_digits[10][7] =
  {
    { 0x0E, 0x11, 0x13, 0x15, 0x19, 0x11, 0x0E }, /* 0 */
    { 0x04, 0x0C, 0x04, 0x04, 0x04, 0x04, 0x0E }, /* 1 */
    { 0x0E, 0x11, 0x01, 0x02, 0x04, 0x08, 0x1F }, /* 2 */
    { 0x1E, 0x01, 0x01, 0x0E, 0x01, 0x01, 0x1E }, /* 3 */
    { 0x02, 0x06, 0x0A, 0x12, 0x1F, 0x02, 0x02 }, /* 4 */
    { 0x1F, 0x10, 0x1E, 0x01, 0x01, 0x11, 0x0E }, /* 5 */
    { 0x06, 0x08, 0x10, 0x1E, 0x11, 0x11, 0x0E }, /* 6 */
    { 0x1F, 0x01, 0x02, 0x04, 0x08, 0x08, 0x08 }, /* 7 */
    { 0x0E, 0x11, 0x11, 0x0E, 0x11, 0x11, 0x0E }, /* 8 */
    { 0x0E, 0x11, 0x11, 0x0F, 0x01, 0x02, 0x0C }  /* 9 */
  };
  static const uint8_t k_letters[26][7] =
  {
    { 0x0E, 0x11, 0x11, 0x1F, 0x11, 0x11, 0x11 }, /* A */
    { 0x1E, 0x11, 0x11, 0x1E, 0x11, 0x11, 0x1E }, /* B */
    { 0x0E, 0x11, 0x10, 0x10, 0x10, 0x11, 0x0E }, /* C */
    { 0x1C, 0x12, 0x11, 0x11, 0x11, 0x12, 0x1C }, /* D */
    { 0x1F, 0x10, 0x10, 0x1E, 0x10, 0x10, 0x1F }, /* E */
    { 0x1F, 0x10, 0x10, 0x1E, 0x10, 0x10, 0x10 }, /* F */
    { 0x0E, 0x11, 0x10, 0x17, 0x11, 0x11, 0x0F }, /* G */
    { 0x11, 0x11, 0x11, 0x1F, 0x11, 0x11, 0x11 }, /* H */
    { 0x0E, 0x04, 0x04, 0x04, 0x04, 0x04, 0x0E }, /* I */
    { 0x07, 0x02, 0x02, 0x02, 0x02, 0x12, 0x0C }, /* J */
    { 0x11, 0x12, 0x14, 0x18, 0x14, 0x12, 0x11 }, /* K */
    { 0x10, 0x10, 0x10, 0x10, 0x10, 0x10, 0x1F }, /* L */
    { 0x11, 0x1B, 0x15, 0x15, 0x11, 0x11, 0x11 }, /* M */
    { 0x11, 0x19, 0x15, 0x13, 0x11, 0x11, 0x11 }, /* N */
    { 0x0E, 0x11, 0x11, 0x11, 0x11, 0x11, 0x0E }, /* O */
    { 0x1E, 0x11, 0x11, 0x1E, 0x10, 0x10, 0x10 }, /* P */
    { 0x0E, 0x11, 0x11, 0x11, 0x15, 0x12, 0x0D }, /* Q */
    { 0x1E, 0x11, 0x11, 0x1E, 0x14, 0x12, 0x11 }, /* R */
    { 0x0F, 0x10, 0x10, 0x0E, 0x01, 0x01, 0x1E }, /* S */
    { 0x1F, 0x04, 0x04, 0x04, 0x04, 0x04, 0x04 }, /* T */
    { 0x11, 0x11, 0x11, 0x11, 0x11, 0x11, 0x0E }, /* U */
    { 0x11, 0x11, 0x11, 0x11, 0x11, 0x0A, 0x04 }, /* V */
    { 0x11, 0x11, 0x11, 0x15, 0x15, 0x1B, 0x11 }, /* W */
    { 0x11, 0x11, 0x0A, 0x04, 0x0A, 0x11, 0x11 }, /* X */
    { 0x11, 0x11, 0x0A, 0x04, 0x04, 0x04, 0x04 }, /* Y */
    { 0x1F, 0x01, 0x02, 0x04, 0x08, 0x10, 0x1F }  /* Z */
  };

  if (c >= '0' && c <= '9')
    {
      return k_digits[c - '0'];
    }
  if (c >= 'A' && c <= 'Z')
    {
      return k_letters[c - 'A'];
    }
  if (c >= 'a' && c <= 'z')
    {
      return k_letters[c - 'a'];
    }
  if (c == ':')
    {
      return k_colon;
    }
  if (c == '-')
    {
      return k_dash;
    }

  return k_space;
}

static const os_memory_window *find_sdram_window(void)
{
  const os_memory_topology *topo = os_dma_get_memory_topology();
  const os_memory_window *windows = NULL;
  uint32_t count = 0u;
  uint32_t i;

  if (topo != NULL && topo->windows != NULL && topo->window_count > 0u)
    {
      windows = topo->windows;
      count = topo->window_count;
    }
  else
    {
      windows = os_platform_memory_windows(&count);
    }

  if (windows == NULL)
    {
      return NULL;
    }

  for (i = 0u; i < count; i++)
    {
      const os_memory_window *w = &windows[i];

      if (w->name != NULL && w->size > 0u &&
          strncmp(w->name, INPUT_TEST_SDRAM_PREFIX,
                  sizeof(INPUT_TEST_SDRAM_PREFIX) - 1u) == 0)
        {
          return w;
        }
    }

  return NULL;
}

static bool has_external_bulk_heap(void)
{
  uint32_t count = os_dma_heap_count();
  uint32_t i;

  for (i = 0u; i < count; i++)
    {
      os_dma_heap_info hinfo;

      memset(&hinfo, 0, sizeof(hinfo));
      if (os_dma_get_heap_info(i, &hinfo, NULL, 0u).code == OS_OK &&
          hinfo.preference == (uint8_t)OS_DMA_HEAP_EXTERNAL_BULK &&
          hinfo.total_bytes > 0u)
        {
          return true;
        }
    }

  return false;
}

static void ensure_sdram_heap(void)
{
  const os_memory_window *win;
  os_dma_heap_desc desc;
  uint64_t primary_mask = 0u;
  uint32_t heap_count;
  uint32_t i;

  if (has_external_bulk_heap())
    {
      return;
    }

  win = find_sdram_window();
  if (win == NULL || (win->access & OS_MEMORY_ACCESS_RW) != OS_MEMORY_ACCESS_RW)
    {
      return;
    }

  heap_count = os_dma_heap_count();
  for (i = 0u; i < heap_count; i++)
    {
      os_dma_heap_info hinfo;

      memset(&hinfo, 0, sizeof(hinfo));
      if (os_dma_get_heap_info(i, &hinfo, NULL, 0u).code == OS_OK &&
          hinfo.preference == (uint8_t)OS_DMA_HEAP_ONCHIP_FAST &&
          hinfo.master_mask != 0u)
        {
          primary_mask |= hinfo.master_mask;
        }
    }

  memset(&desc, 0, sizeof(desc));
  desc.name         = INPUT_TEST_SDRAM_HEAP;
  desc.cpu_base     = win->cpu_base;
  desc.dma_base     = win->dma_base;
  desc.size         = win->size;
  desc.master_mask  = (primary_mask != 0u && (win->master_mask & primary_mask) != 0u)
                        ? (win->master_mask & primary_mask)
                        : win->master_mask;
  desc.preference   = (uint8_t)OS_DMA_HEAP_EXTERNAL_BULK;
  desc.use_krn_heap = false;

  if (os_dma_register_heap(&desc).code == OS_OK)
    {
      g_sdram_heap_owned = true;
    }
}

static void release_owned_sdram_heap(void)
{
  os_result res;

  if (!g_sdram_heap_owned)
    {
      return;
    }

  res = os_dma_unregister_heap(INPUT_TEST_SDRAM_HEAP);
  if (res.code == OS_OK || res.code == OS_NOT_FOUND)
    {
      g_sdram_heap_owned = false;
    }
}

static void encode_color_bytes(os_pixel_format fmt,
                               uint32_t argb,
                               uint8_t out[4])
{
  uint8_t a = (uint8_t)(argb >> 24u);
  uint8_t r = (uint8_t)(argb >> 16u);
  uint8_t g = (uint8_t)(argb >> 8u);
  uint8_t b = (uint8_t)(argb & 0xFFu);

  out[0] = 0u;
  out[1] = 0u;
  out[2] = 0u;
  out[3] = 0u;

  switch (fmt)
    {
      case OS_PIXEL_FMT_RGB565:
        {
          uint16_t px = (uint16_t)((((uint16_t)r & 0xF8u) << 8u) |
                                   (((uint16_t)g & 0xFCu) << 3u) |
                                   (((uint16_t)b & 0xF8u) >> 3u));
          out[0] = (uint8_t)(px & 0xFFu);
          out[1] = (uint8_t)(px >> 8u);
        }
        break;

      case OS_PIXEL_FMT_RGB888:
        out[0] = b;
        out[1] = g;
        out[2] = r;
        break;

      case OS_PIXEL_FMT_BGR888:
        out[0] = r;
        out[1] = g;
        out[2] = b;
        break;

      case OS_PIXEL_FMT_XRGB8888:
      case OS_PIXEL_FMT_ARGB8888:
        out[0] = b;
        out[1] = g;
        out[2] = r;
        out[3] = (fmt == OS_PIXEL_FMT_XRGB8888) ? 0xFFu : a;
        break;

      case OS_PIXEL_FMT_XBGR8888:
      case OS_PIXEL_FMT_ABGR8888:
        out[0] = r;
        out[1] = g;
        out[2] = b;
        out[3] = (fmt == OS_PIXEL_FMT_XBGR8888) ? 0xFFu : a;
        break;

      default:
        out[0] = b;
        out[1] = g;
        out[2] = r;
        out[3] = a;
        break;
    }
}

static void cpu_fill_rects(os_surface *fb,
                           const draw_rect_op *ops,
                           uint32_t count,
                           uint32_t *errors)
{
  uint16_t min_y = fb->height;
  uint16_t max_y = 0u;
  uint8_t *base = NULL;
  uint32_t bpp = os_pixel_format_bpp(fb->format);
  uint32_t i;
  os_rect band;
  os_result res;

  if (count == 0u || bpp == 0u)
    {
      return;
    }

  for (i = 0u; i < count; i++)
    {
      uint16_t y0 = ops[i].rect.y;
      uint16_t y1 = (uint16_t)(y0 + ops[i].rect.height);
      if (y0 < min_y)
        {
          min_y = y0;
        }
      if (y1 > max_y)
        {
          max_y = y1;
        }
    }

  if (min_y >= max_y || max_y > fb->height)
    {
      return;
    }

  band.x      = 0u;
  band.y      = min_y;
  band.width  = fb->width;
  band.height = (uint16_t)(max_y - min_y);

  res = os_surface_map_cpu_rect(fb, band, &base);
  if (res.code != OS_OK || base == NULL)
    {
      (*errors)++;
      return;
    }

  for (i = 0u; i < count; i++)
    {
      const os_rect *r = &ops[i].rect;
      uint8_t px[4];
      uint16_t row;

      encode_color_bytes(fb->format, ops[i].color, px);
      for (row = 0u; row < r->height; row++)
        {
          uint8_t *dst = base + ((size_t)(r->y + row) * fb->stride_bytes) +
                         ((size_t)r->x * bpp);
          uint16_t col;

          if (bpp == 3u)
            {
              for (col = 0u; col < r->width; col++)
                {
                  dst[0] = px[0];
                  dst[1] = px[1];
                  dst[2] = px[2];
                  dst += 3u;
                }
            }
          else if (bpp == 2u)
            {
              for (col = 0u; col < r->width; col++)
                {
                  dst[0] = px[0];
                  dst[1] = px[1];
                  dst += 2u;
                }
            }
          else
            {
              for (col = 0u; col < r->width; col++)
                {
                  memcpy(dst, px, bpp);
                  dst += bpp;
                }
            }
        }
    }

  (void)os_surface_unmap_cpu(fb);
}

static void flush_rect_ops(draw_ctx *ctx, os_surface *fb)
{
  if (ctx->rect_op_count == 0u)
    {
      return;
    }

#ifdef CONFIG_OS_GFX2D
  if (ctx->has_gfx2d)
    {
      uint32_t i;
      uint32_t done = 0u;
      os_result res;

      for (i = 0u; i < ctx->rect_op_count; i++)
        {
          ctx->gfx_cmds[i].op                   = OS_GFX2D_OP_FILL;
          ctx->gfx_cmds[i].dst                  = fb;
          ctx->gfx_cmds[i].rect                 = ctx->rect_ops[i].rect;
          ctx->gfx_cmds[i].u.fill.color_argb8888 = ctx->rect_ops[i].color;
        }

      res = os_gfx2d_submit_batch(ctx->gfx,
                                  ctx->gfx_cmds,
                                  ctx->rect_op_count,
                                  &done,
                                  OS_DEADLINE_MS(INPUT_TEST_DEADLINE_MS));
      if (res.code != OS_OK || done != ctx->rect_op_count)
        {
          ctx->draw_errors++;
        }

      ctx->rect_op_count = 0u;
      return;
    }
#endif

  cpu_fill_rects(fb, ctx->rect_ops, ctx->rect_op_count, &ctx->draw_errors);
  ctx->rect_op_count = 0u;
}

static void queue_rect(draw_ctx *ctx,
                       os_surface *fb,
                       int32_t x,
                       int32_t y,
                       int32_t w,
                       int32_t h,
                       uint32_t color)
{
  int32_t x0 = x;
  int32_t y0 = y;
  int32_t x1 = x + w;
  int32_t y1 = y + h;

  if (x0 < 0)
    {
      x0 = 0;
    }
  if (y0 < 0)
    {
      y0 = 0;
    }
  if (x1 > (int32_t)ctx->fb_w)
    {
      x1 = (int32_t)ctx->fb_w;
    }
  if (y1 > (int32_t)ctx->fb_h)
    {
      y1 = (int32_t)ctx->fb_h;
    }
  if (x0 >= x1 || y0 >= y1)
    {
      return;
    }

  if (ctx->rect_op_count >= INPUT_TEST_DRAW_RECT_CAP)
    {
      flush_rect_ops(ctx, fb);
    }

  ctx->rect_ops[ctx->rect_op_count].rect.x      = (uint16_t)x0;
  ctx->rect_ops[ctx->rect_op_count].rect.y      = (uint16_t)y0;
  ctx->rect_ops[ctx->rect_op_count].rect.width  = (uint16_t)(x1 - x0);
  ctx->rect_ops[ctx->rect_op_count].rect.height = (uint16_t)(y1 - y0);
  ctx->rect_ops[ctx->rect_op_count].color       = color;
  ctx->rect_op_count++;
}

static void queue_text(draw_ctx *ctx,
                       os_surface *fb,
                       int32_t x,
                       int32_t y,
                       int32_t scale,
                       uint32_t color,
                       const char *text)
{
  int32_t cursor_x = x;

  for (; *text != '\0'; text++)
    {
      const uint8_t *rows = lookup_glyph_5x7(*text);
      int32_t row;

      for (row = 0; row < 7; row++)
        {
          uint8_t bits = rows[row];
          int32_t col = 0;

          while (col < 5)
            {
              int32_t run_start;
              while (col < 5 && ((bits & (uint8_t)(1u << (4 - col))) == 0u))
                {
                  col++;
                }
              run_start = col;
              while (col < 5 && ((bits & (uint8_t)(1u << (4 - col))) != 0u))
                {
                  col++;
                }
              if (col > run_start)
                {
                  queue_rect(ctx,
                             fb,
                             cursor_x + run_start * scale,
                             y + row * scale,
                             (col - run_start) * scale,
                             scale,
                             color);
                }
            }
        }

      cursor_x += 6 * scale;
    }
}

static void add_brush_stamp(draw_ctx *ctx, int16_t cx, int16_t cy, uint32_t color)
{
  const int32_t canvas_y0 = (int32_t)(INPUT_TEST_DRAW_TOOLBAR_H +
                                      INPUT_TEST_DRAW_DIVIDER_H);
  const int32_t half = (int32_t)(INPUT_TEST_DRAW_BRUSH_SZ / 2u);
  int32_t x0 = (int32_t)cx - half;
  int32_t y0 = (int32_t)cy - half;
  int32_t x1 = x0 + (int32_t)INPUT_TEST_DRAW_BRUSH_SZ;
  int32_t y1 = y0 + (int32_t)INPUT_TEST_DRAW_BRUSH_SZ;

  if (ctx->cur_stamp_count >= INPUT_TEST_DRAW_MAX_STAMPS)
    {
      return;
    }

  if (x0 < 0)
    {
      x0 = 0;
    }
  if (y0 < canvas_y0)
    {
      y0 = canvas_y0;
    }
  if (x1 > (int32_t)ctx->fb_w)
    {
      x1 = (int32_t)ctx->fb_w;
    }
  if (y1 > (int32_t)ctx->fb_h)
    {
      y1 = (int32_t)ctx->fb_h;
    }
  if (x0 >= x1 || y0 >= y1)
    {
      return;
    }

  ctx->cur_stamps[ctx->cur_stamp_count].rect.x      = (uint16_t)x0;
  ctx->cur_stamps[ctx->cur_stamp_count].rect.y      = (uint16_t)y0;
  ctx->cur_stamps[ctx->cur_stamp_count].rect.width  = (uint16_t)(x1 - x0);
  ctx->cur_stamps[ctx->cur_stamp_count].rect.height = (uint16_t)(y1 - y0);
  ctx->cur_stamps[ctx->cur_stamp_count].color       = color;
  ctx->cur_stamp_count++;
}

static void add_brush_stroke(draw_ctx *ctx,
                             int16_t x0,
                             int16_t y0,
                             int16_t x1,
                             int16_t y1,
                             uint32_t color)
{
  int32_t dx = (int32_t)x1 - (int32_t)x0;
  int32_t dy = (int32_t)y1 - (int32_t)y0;
  int32_t adx = (dx < 0) ? -dx : dx;
  int32_t ady = (dy < 0) ? -dy : dy;
  int32_t sx = (dx >= 0) ? 1 : -1;
  int32_t sy = (dy >= 0) ? 1 : -1;
  int32_t err = adx - ady;
  int32_t px = (int32_t)x0;
  int32_t py = (int32_t)y0;
  int32_t step = 0;

  for (;;)
    {
      if ((step % INPUT_TEST_DRAW_STEP_PX) == 0 ||
          (px == (int32_t)x1 && py == (int32_t)y1))
        {
          add_brush_stamp(ctx, (int16_t)px, (int16_t)py, color);
          if (ctx->cur_stamp_count >= INPUT_TEST_DRAW_MAX_STAMPS)
            {
              break;
            }
        }

      if (px == (int32_t)x1 && py == (int32_t)y1)
        {
          break;
        }

      {
        int32_t e2 = 2 * err;
        if (e2 > -ady)
          {
            err -= ady;
            px += sx;
          }
        if (e2 < adx)
          {
            err += adx;
            py += sy;
          }
      }

      step++;
    }
}

static int16_t map_coord(int16_t raw, uint16_t in_ext, uint16_t fb_ext)
{
  int32_t v = (int32_t)raw;

  if (v < 0)
    {
      return 0;
    }
  if (in_ext > 1u && fb_ext > 1u && in_ext != fb_ext)
    {
      v = (v * (int32_t)(fb_ext - 1u)) / (int32_t)(in_ext - 1u);
    }
  if (v >= (int32_t)fb_ext)
    {
      v = (int32_t)fb_ext - 1;
    }

  return (int16_t)v;
}

static bool hit_clear_button(int16_t x, int16_t y)
{
  return x >= (int16_t)INPUT_TEST_DRAW_CLEAR_X &&
         x < (int16_t)(INPUT_TEST_DRAW_CLEAR_X + INPUT_TEST_DRAW_CLEAR_W) &&
         y >= (int16_t)INPUT_TEST_DRAW_CLEAR_Y &&
         y < (int16_t)(INPUT_TEST_DRAW_CLEAR_Y + INPUT_TEST_DRAW_CLEAR_H);
}

static bool hit_color_swatch(int16_t x, int16_t y, uint8_t *out_idx)
{
  uint32_t i;

  if (y < 4 || y >= (int16_t)INPUT_TEST_DRAW_TOOLBAR_H)
    {
      return false;
    }

  for (i = 0u; i < 5u; i++)
    {
      int32_t bx = 140 + (int32_t)(i * 42u);
      if (x >= (int16_t)(bx - 3) && x < (int16_t)(bx + 35))
        {
          *out_idx = (uint8_t)i;
          return true;
        }
    }

  return false;
}

static void clear_canvas_area(draw_ctx *ctx, os_surface *fb)
{
  const uint16_t canvas_y0 = INPUT_TEST_DRAW_TOOLBAR_H + INPUT_TEST_DRAW_DIVIDER_H;
  if (ctx->fb_h > canvas_y0)
    {
      queue_rect(ctx,
                 fb,
                 0,
                 (int32_t)canvas_y0,
                 (int32_t)ctx->fb_w,
                 (int32_t)(ctx->fb_h - canvas_y0),
                 UINT32_C(0xFF0F172A));
      flush_rect_ops(ctx, fb);
    }
}

static void render_toolbar(draw_ctx *ctx,
                           os_surface *fb,
                           uint32_t fps,
                           uint8_t active_count,
                           uint32_t active_slot_mask)
{
  char hud[48];
  uint32_t i;

  /* Toolbar background + divider */
  queue_rect(ctx, fb, 0, 0, (int32_t)ctx->fb_w,
             (int32_t)INPUT_TEST_DRAW_TOOLBAR_H, UINT32_C(0xFF1E293B));
  queue_rect(ctx, fb, 0, (int32_t)INPUT_TEST_DRAW_TOOLBAR_H,
             (int32_t)ctx->fb_w, (int32_t)INPUT_TEST_DRAW_DIVIDER_H,
             UINT32_C(0xFF475569));

  /* [CLEAR] button */
  queue_rect(ctx, fb,
             (int32_t)INPUT_TEST_DRAW_CLEAR_X,
             (int32_t)INPUT_TEST_DRAW_CLEAR_Y,
             (int32_t)INPUT_TEST_DRAW_CLEAR_W,
             (int32_t)INPUT_TEST_DRAW_CLEAR_H,
             UINT32_C(0xFFDC2626));
  queue_text(ctx, fb,
             (int32_t)INPUT_TEST_DRAW_CLEAR_X + 24,
             (int32_t)INPUT_TEST_DRAW_CLEAR_Y + 9,
             2,
             UINT32_C(0xFFFFFFFF),
             "CLEAR");

  /* 5 clickable palette swatches (white frame = selected, inner dot = active finger) */
  for (i = 0u; i < 5u; i++)
    {
      int32_t bx = 140 + (int32_t)(i * 42u);
      bool selected = (ctx->selected_color == (uint8_t)i);
      bool lit = (active_slot_mask & (UINT32_C(1) << i)) != 0u;

      if (selected)
        {
          queue_rect(ctx, fb, bx - 3, 7, 38, 34, UINT32_C(0xFFFFFFFF));
        }
      queue_rect(ctx, fb, bx, 10, 32, 28, k_finger_colors[i]);
      if (lit)
        {
          queue_rect(ctx, fb, bx + 12, 20, 8, 8, UINT32_C(0xFFFFFFFF));
        }
    }

  /* Coordinate / FPS / mode HUD */
  if (ctx->have_last_xy)
    {
      snprintf(hud, sizeof(hud), "FPS:%02" PRIu32 " PTS:%u X:%04d Y:%04d %s",
               fps > 99u ? 99u : fps,
               (unsigned int)active_count,
               (int)ctx->last_x,
               (int)ctx->last_y,
               ctx->has_gfx2d ? "GFX2D" : "CPU");
    }
  else
    {
      snprintf(hud, sizeof(hud), "FPS:%02" PRIu32 " PTS:%u X:---- Y:---- %s",
               fps > 99u ? 99u : fps,
               (unsigned int)active_count,
               ctx->has_gfx2d ? "GFX2D" : "CPU");
    }

  {
    int32_t text_w = (int32_t)strlen(hud) * 12;
    int32_t tx = (int32_t)ctx->fb_w - text_w - 16;
    if (tx < 360)
      {
        tx = 360;
      }
    queue_text(ctx, fb, tx, 17, 2, UINT32_C(0xFFE2E8F0), hud);
  }

  flush_rect_ops(ctx, fb);
}

static void apply_stamps(draw_ctx *ctx,
                         os_surface *fb,
                         const draw_rect_op *stamps,
                         uint32_t count)
{
  uint32_t i;

  for (i = 0u; i < count; i++)
    {
      queue_rect(ctx,
                 fb,
                 (int32_t)stamps[i].rect.x,
                 (int32_t)stamps[i].rect.y,
                 (int32_t)stamps[i].rect.width,
                 (int32_t)stamps[i].rect.height,
                 stamps[i].color);
    }

  flush_rect_ops(ctx, fb);
}

static int cmd_draw(uint32_t seconds)
{
  draw_ctx *ctx = NULL;
  os_input touch = OS_INPUT_INVALID;
  os_display disp = OS_DISPLAY_INVALID;
  struct sigaction old_sa;
  bool sig_installed = false;
  bool disp_on = false;
  bool clear_other_fb = false;
  const char *touch_label = NULL;
  uint32_t back_idx = 1u;
  uint64_t t0_ns;
  uint64_t end_ns;
  uint64_t fps_t0_ns;
  uint64_t total_frames = 0u;
  uint64_t total_events = 0u;
  uint32_t fps_frames = 0u;
  uint32_t live_fps = 60u;
  uint32_t i;
  os_result res;
  int ret = 1;

  ctx = (draw_ctx *)calloc(1u, sizeof(*ctx));
  if (ctx == NULL)
    {
      printf("[FAIL] input_test draw: out of memory\n");
      return 1;
    }

#ifdef CONFIG_OS_GFX2D
  ctx->gfx = OS_GFX2D_INVALID;
#endif

  ensure_sdram_heap();

  res = open_touch(&touch, &touch_label);
  if (res.code != OS_OK)
    {
      print_input_fail("open_touch", res);
      goto cleanup;
    }

  memset(&ctx->in_st, 0, sizeof(ctx->in_st));
  (void)os_input_get_state(touch, &ctx->in_st);
  ctx->in_w = ctx->in_st.logical_width;
  ctx->in_h = ctx->in_st.logical_height;

  res = os_display_open(OS_ALIAS_DISPLAY, &disp);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_open(OS_ALIAS_DISPLAY) failed (code=%u)\n",
             (unsigned int)res.code);
      goto cleanup;
    }

#ifdef CONFIG_OS_GFX2D
#  ifdef OS_ALIAS_GFX2D
  if (os_gfx2d_open(OS_ALIAS_GFX2D, &ctx->gfx).code == OS_OK)
    {
      ctx->has_gfx2d = true;
    }
#  else
  if (os_gfx2d_open_path("/dev/typed/gfx0", &ctx->gfx).code == OS_OK)
    {
      ctx->has_gfx2d = true;
    }
#  endif
#endif

  (void)os_display_set_power(disp, OS_DISPLAY_POWER_OFF,
                             OS_DEADLINE_MS(INPUT_TEST_DEADLINE_MS));

  for (i = 0u; i < 2u; i++)
    {
      res = os_display_fb_alloc(disp, NULL, &ctx->fbs[i]);
      if (res.code != OS_OK)
        {
          printf("[FAIL] os_display_fb_alloc[%" PRIu32 "] failed (code=%u)\n",
                 i, (unsigned int)res.code);
          goto cleanup;
        }
      ctx->fb_alloced[i] = true;
    }

  ctx->fb_w = ctx->fbs[0].width;
  ctx->fb_h = ctx->fbs[0].height;

  /* Initialize both framebuffers with dark canvas + toolbar */
  for (i = 0u; i < 2u; i++)
    {
      clear_canvas_area(ctx, &ctx->fbs[i]);
      render_toolbar(ctx, &ctx->fbs[i], 60u, 0u, 0u);
    }

  res = os_display_present(disp, &ctx->fbs[0], NULL, 0u,
                           OS_DISPLAY_PRESENT_SYNC,
                           OS_DEADLINE_MS(INPUT_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("[FAIL] initial os_display_present failed (code=%u)\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  res = os_display_set_power(disp, OS_DISPLAY_POWER_ON,
                             OS_DEADLINE_MS(INPUT_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_set_power(ON) failed (code=%u)\n",
             (unsigned int)res.code);
      goto cleanup;
    }
  disp_on = true;

  memset(&ctx->disp_st_before, 0, sizeof(ctx->disp_st_before));
  (void)os_display_get_state(disp, &ctx->disp_st_before);

  printf("=== Input Draw Canvas (%s -> %ux%u, backend=%s, %" PRIu32 " s, tap CLEAR or Ctrl-C) ===\n",
         touch_label,
         (unsigned int)ctx->fb_w,
         (unsigned int)ctx->fb_h,
         ctx->has_gfx2d ? "GFX2D" : "CPU",
         seconds);

  sig_installed = install_sigint(&old_sa);
  t0_ns = os_typed_now_ns();
  fps_t0_ns = t0_ns;
  end_ns = t0_ns + ((uint64_t)seconds * UINT64_C(1000000000));

  while (!g_stop_requested && os_typed_now_ns() < end_ns)
    {
      bool clear_now = false;
      uint32_t active_mask = 0u;
      uint32_t drain_loops;
      os_surface *back_fb = &ctx->fbs[back_idx];

      ctx->cur_stamp_count = 0u;

      /* Drain all pending touch events non-blockingly for this frame */
      for (drain_loops = 0u; drain_loops < 8u; drain_loops++)
        {
          uint32_t n = 0u;

          res = os_input_read(touch,
                              ctx->ev_batch,
                              INPUT_TEST_EV_BATCH_CAP,
                              &n,
                              OS_DEADLINE_IMMEDIATE);
          if (res.code != OS_OK)
            {
              if (res.code != OS_TIMEOUT)
                {
                  ctx->draw_errors++;
                }

              break;
            }

          if (n == 0u)
            {
              break;
            }

          total_events += n;
          for (i = 0u; i < n; i++)
            {
              const os_input_event *ev = &ctx->ev_batch[i];
              uint16_t slot = ev->code;

              if (ev->kind != (uint8_t)OS_INPUT_KIND_TOUCH ||
                  slot >= INPUT_TEST_DRAW_SLOTS)
                {
                  continue;
                }

              if (ev->action == (uint8_t)OS_INPUT_ACTION_UP ||
                  ev->action == (uint8_t)OS_INPUT_ACTION_CANCEL)
                {
                  ctx->prev_valid[slot] = false;
                  continue;
                }

              if (ev->action == (uint8_t)OS_INPUT_ACTION_DOWN ||
                  ev->action == (uint8_t)OS_INPUT_ACTION_MOVE)
                {
                  int16_t sx = map_coord(ev->x, ctx->in_w, ctx->fb_w);
                  int16_t sy = map_coord(ev->y, ctx->in_h, ctx->fb_h);
                  uint32_t col = k_finger_colors[((uint32_t)ctx->selected_color + slot) % 5u];
                  uint8_t picked = 0u;

                  ctx->last_x = sx;
                  ctx->last_y = sy;
                  ctx->have_last_xy = true;

                  if (ev->action == (uint8_t)OS_INPUT_ACTION_DOWN &&
                      hit_clear_button(sx, sy))
                    {
                      clear_now = true;
                      ctx->prev_valid[slot] = false;
                      continue;
                    }

                  if (ev->action == (uint8_t)OS_INPUT_ACTION_DOWN &&
                      hit_color_swatch(sx, sy, &picked))
                    {
                      ctx->selected_color = picked;
                      ctx->prev_valid[slot] = false;
                      continue;
                    }

                  if (sy >= (int16_t)(INPUT_TEST_DRAW_TOOLBAR_H +
                                      INPUT_TEST_DRAW_DIVIDER_H))
                    {
                      if (ev->action == (uint8_t)OS_INPUT_ACTION_MOVE &&
                          ctx->prev_valid[slot])
                        {
                          add_brush_stroke(ctx,
                                           ctx->prev_x[slot],
                                           ctx->prev_y[slot],
                                           sx,
                                           sy,
                                           col);
                        }
                      else
                        {
                          add_brush_stamp(ctx, sx, sy, col);
                        }

                      ctx->prev_x[slot] = sx;
                      ctx->prev_y[slot] = sy;
                      ctx->prev_valid[slot] = true;
                    }
                  else
                    {
                      ctx->prev_valid[slot] = false;
                    }
                }
            }
        }

      /* Query atomic snapshot for active finger badges */
      memset(&ctx->snap, 0, sizeof(ctx->snap));
      if (os_input_get_touch_state(touch, &ctx->snap).code == OS_OK)
        {
          for (i = 0u; i < ctx->snap.count; i++)
            {
              uint8_t s = ctx->snap.points[i].slot_id;
              if (s < 5u)
                {
                  active_mask |= (UINT32_C(1) << s);
                }
            }
        }

      /* Apply clear or previous+current strokes to back_fb */
      if (clear_now)
        {
          clear_canvas_area(ctx, back_fb);
          ctx->prev_stamp_count = 0u;
          ctx->cur_stamp_count  = 0u;
          clear_other_fb = true;
        }
      else
        {
          if (clear_other_fb)
            {
              clear_canvas_area(ctx, back_fb);
              clear_other_fb = false;
            }

          if (ctx->prev_stamp_count > 0u)
            {
              apply_stamps(ctx, back_fb, ctx->prev_stamps, ctx->prev_stamp_count);
            }
          if (ctx->cur_stamp_count > 0u)
            {
              apply_stamps(ctx, back_fb, ctx->cur_stamps, ctx->cur_stamp_count);
            }
        }

      /* Save current frame stamps for replay onto the other buffer next frame */
      if (ctx->cur_stamp_count > 0u)
        {
          memcpy(ctx->prev_stamps,
                 ctx->cur_stamps,
                 ctx->cur_stamp_count * sizeof(draw_rect_op));
        }
      ctx->prev_stamp_count = ctx->cur_stamp_count;

      /* Update toolbar HUD */
      render_toolbar(ctx, back_fb, live_fps, ctx->snap.count, active_mask);

      /* VSync-locked tear-free present */
      res = os_display_present(disp, back_fb, NULL, 0u,
                               OS_DISPLAY_PRESENT_SYNC,
                               OS_DEADLINE_MS(INPUT_TEST_DEADLINE_MS));
      if (res.code != OS_OK)
        {
          ctx->draw_errors++;
          break;
        }

      back_idx ^= 1u;
      total_frames++;
      fps_frames++;

      {
        uint64_t now_ns = os_typed_now_ns();
        uint64_t fps_dt = now_ns - fps_t0_ns;
        if (fps_dt >= UINT64_C(500000000))
          {
            live_fps = (uint32_t)((fps_frames * UINT64_C(1000000000)) / fps_dt);
            fps_frames = 0u;
            fps_t0_ns = now_ns;
          }
      }
    }

  if (sig_installed)
    {
      restore_sigint(&old_sa);
      sig_installed = false;
    }

  memset(&ctx->disp_st_after, 0, sizeof(ctx->disp_st_after));
  (void)os_display_get_state(disp, &ctx->disp_st_after);

  {
    uint64_t dt_ms = (os_typed_now_ns() - t0_ns) / UINT64_C(1000000);
    uint64_t avg_x10 = (dt_ms > 0u) ? ((total_frames * UINT64_C(10000)) / dt_ms) : 0u;
    uint32_t d_underrun = ctx->disp_st_after.underrun_count - ctx->disp_st_before.underrun_count;
    uint32_t d_txerr    = ctx->disp_st_after.tx_error_count - ctx->disp_st_before.tx_error_count;
    bool ok = (ctx->draw_errors == 0u && d_underrun == 0u && d_txerr == 0u);

    printf("[%s] input_test draw (%" PRIu64 " ms, %s): "
           "frames=%" PRIu64 " avg=%" PRIu64 ".%" PRIu64 " FPS "
           "events=%" PRIu64 " underrun=%" PRIu32 " tx_err=%" PRIu32
           " draw_err=%" PRIu32 "\n",
           ok ? "PASS" : "FAIL",
           dt_ms,
           ctx->has_gfx2d ? "GFX2D" : "CPU",
           total_frames,
           avg_x10 / 10u,
           avg_x10 % 10u,
           total_events,
           d_underrun,
           d_txerr,
           ctx->draw_errors);
    ret = ok ? 0 : 1;
  }

cleanup:
  if (sig_installed)
    {
      restore_sigint(&old_sa);
    }
  if (disp_on)
    {
      (void)os_display_set_power(disp, OS_DISPLAY_POWER_OFF,
                                 OS_DEADLINE_MS(INPUT_TEST_DEADLINE_MS));
    }
  if (disp.v != 0u)
    {
      for (i = 0u; i < 2u; i++)
        {
          if (ctx->fb_alloced[i])
            {
              (void)os_display_fb_free(disp, &ctx->fbs[i]);
              ctx->fb_alloced[i] = false;
            }
        }
      (void)os_display_close(disp, OS_DEADLINE_MS(INPUT_TEST_DEADLINE_MS));
    }
#ifdef CONFIG_OS_GFX2D
  if (ctx->gfx.v != 0u)
    {
      (void)os_gfx2d_close(ctx->gfx, OS_DEADLINE_MS(INPUT_TEST_DEADLINE_MS));
      ctx->gfx = OS_GFX2D_INVALID;
    }
#endif
  if (touch.v != 0u)
    {
      (void)os_input_close(touch, OS_DEADLINE_MS(INPUT_TEST_DEADLINE_MS));
    }
  free(ctx);
  release_owned_sdram_heap();
  return ret;
}

#else /* !(CONFIG_OS_DISPLAY && OS_ALIAS_DISPLAY) */

static int cmd_draw(uint32_t seconds)
{
  (void)seconds;
  printf("[SKIP] input_test draw requires CONFIG_OS_DISPLAY and OS_ALIAS_DISPLAY\n");
  return 1;
}

#endif /* CONFIG_OS_DISPLAY && OS_ALIAS_DISPLAY */

static void print_usage(void)
{
  printf("Usage:\n");
  printf("  input_test info\n");
  printf("  input_test monitor [seconds]   (default %u, range 1..%u)\n",
         (unsigned int)INPUT_TEST_MONITOR_DEFAULT_S,
         (unsigned int)INPUT_TEST_MONITOR_MAX_S);
  printf("  input_test snap [samples]      (default %u @ 50 Hz, range 1..%u)\n",
         (unsigned int)INPUT_TEST_SNAP_DEFAULT_N,
         (unsigned int)INPUT_TEST_SNAP_MAX_N);
  printf("  input_test draw [seconds]      (default 30, 60 FPS 5-finger canvas)\n");
}

int main(int argc, char *argv[])
{
  if (argc < 2)
    {
      print_usage();
      return 1;
    }

  if (strcmp(argv[1], "info") == 0 && argc == 2)
    {
      return cmd_info();
    }

  if (strcmp(argv[1], "monitor") == 0 && argc <= 3)
    {
      uint32_t secs = INPUT_TEST_MONITOR_DEFAULT_S;

      if (argc == 3 &&
          !parse_u32_range(argv[2], 1u, INPUT_TEST_MONITOR_MAX_S, &secs))
        {
          printf("[FAIL] invalid monitor seconds: %s\n", argv[2]);
          return 1;
        }

      return cmd_monitor(secs);
    }

  if (strcmp(argv[1], "snap") == 0 && argc <= 3)
    {
      uint32_t samples = INPUT_TEST_SNAP_DEFAULT_N;

      if (argc == 3 &&
          !parse_u32_range(argv[2], 1u, INPUT_TEST_SNAP_MAX_N, &samples))
        {
          printf("[FAIL] invalid snap samples: %s\n", argv[2]);
          return 1;
        }

      return cmd_snap(samples);
    }

  if (strcmp(argv[1], "draw") == 0 && argc <= 3)
    {
      uint32_t secs = 30u;

      if (argc == 3 && !parse_u32_range(argv[2], 1u, 3600u, &secs))
        {
          printf("[FAIL] invalid draw seconds: %s\n", argv[2]);
          return 1;
        }

      return cmd_draw(secs);
    }

  print_usage();
  return 1;
}

#else /* !CONFIG_OS_INPUT */

int main(int argc, char *argv[])
{
  (void)argc;
  (void)argv;
  printf("[SKIP] CONFIG_OS_INPUT is not enabled on this board.\n");
  return 1;
}

#endif /* CONFIG_OS_INPUT */
