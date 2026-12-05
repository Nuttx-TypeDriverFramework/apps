/* NSH built-in board verification utility for OS_FAMILY_CAN:
 *   - info [alias]                 : static capability + runtime error/counter state
 *   - loopback [alias]             : internal loopback Classic 11/29-bit + FD 64B BRS + HW filter test
 *   - send <alias> <id_hex> [fd] [len] : send one Classic or CAN-FD+BRS frame and drain
 *   - rx <alias> [count] [timeout_ms]  : receive frames via batch read and print payload
 *   - pairtest [frames]            : V1.3 dual-bus can0 <-> can1 Classic + FD 5 Mbps BRS + filter test
 *   - recover <alias>              : explicit Bus-Off recovery sequence + state report
 *
 * Strictly zero vendor HAL headers, zero parent-relative includes, zero bare
 * void* interfaces, zero floating point, and zero large stack buffers.
 */
#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/can.h>
#include <nuttx/typed/types.h>

#include <inttypes.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#define CAN_TEST_RX_BATCH_SIZE     4u
#define CAN_TEST_DEFAULT_PAIR_N    100u
#define CAN_TEST_DEFAULT_RX_COUNT  10u
#define CAN_TEST_DEFAULT_RX_TO_MS  2000u

#ifdef CONFIG_OS_CAN

typedef struct can_named_alias
{
  const char         *label;
  const os_can_alias *alias;
} can_named_alias;

static const can_named_alias g_board_cans[] =
{
#ifdef OS_ALIAS_CAN0
  { "can0", OS_ALIAS_CAN0 },
#endif
#ifdef OS_ALIAS_CAN1
  { "can1", OS_ALIAS_CAN1 },
#endif
  { NULL, NULL }
};

/* Static staging buffers (zero 88B os_can_frame arrays on thread stack) */
static os_can_frame g_tx_frame;
static os_can_frame g_rx_frame;
static os_can_frame g_rx_batch[CAN_TEST_RX_BATCH_SIZE];

static const char *bus_state_label(os_can_bus_state st)
{
  switch (st)
    {
      case OS_CAN_STATE_STOPPED:       return "STOPPED";
      case OS_CAN_STATE_ERROR_ACTIVE:  return "ERR_ACTIVE";
      case OS_CAN_STATE_ERROR_WARNING: return "ERR_WARNING";
      case OS_CAN_STATE_ERROR_PASSIVE: return "ERR_PASSIVE";
      case OS_CAN_STATE_BUS_OFF:       return "BUS_OFF";
      default:                         return "UNKNOWN";
    }
}

static const char *mode_label(os_can_mode mode)
{
  switch (mode)
    {
      case OS_CAN_MODE_NORMAL:            return "NORMAL";
      case OS_CAN_MODE_LISTEN_ONLY:       return "LISTEN_ONLY";
      case OS_CAN_MODE_INTERNAL_LOOPBACK: return "INT_LOOPBACK";
      case OS_CAN_MODE_EXTERNAL_LOOPBACK: return "EXT_LOOPBACK";
      default:                            return "UNKNOWN";
    }
}

static const char *lec_label(os_can_lec lec)
{
  switch (lec)
    {
      case OS_CAN_LEC_NONE:  return "NONE";
      case OS_CAN_LEC_STUFF: return "STUFF";
      case OS_CAN_LEC_FORM:  return "FORM";
      case OS_CAN_LEC_ACK:   return "ACK";
      case OS_CAN_LEC_BIT1:  return "BIT1";
      case OS_CAN_LEC_BIT0:  return "BIT0";
      case OS_CAN_LEC_CRC:   return "CRC";
      default:               return "?";
    }
}

static os_result open_can_target(const char *target, os_can *out)
{
  size_t i;

  if (target == NULL || out == NULL)
    {
      return (os_result){ OS_INVALID_ARGUMENT, OS_DOMAIN_CAN, 0u, 0u };
    }

  if (target[0] == '/')
    {
      return os_can_open_path(target, out);
    }

  for (i = 0u; g_board_cans[i].label != NULL; i++)
    {
      if (strcmp(g_board_cans[i].label, target) == 0)
        {
          return os_can_open(g_board_cans[i].alias, out);
        }
    }

  return os_can_open_path(target, out);
}

static void print_frame(uint32_t seq, const os_can_frame *f)
{
  uint8_t i;

  printf("#%-4" PRIu32 " id=0x%0*" PRIX32 " %s%s%s%s%s len=%-2u flt=%-3u hw_ts=0x%04X data:",
         seq,
         (f->flags & OS_CAN_FRAME_EXT) != 0u ? 8 : 3,
         f->id,
         (f->flags & OS_CAN_FRAME_EXT) != 0u ? "EXT" : "STD",
         (f->flags & OS_CAN_FRAME_RTR) != 0u ? " RTR" : "",
         (f->flags & OS_CAN_FRAME_FD)  != 0u ? " FD"  : "",
         (f->flags & OS_CAN_FRAME_BRS) != 0u ? " BRS" : "",
         (f->flags & OS_CAN_FRAME_ESI) != 0u ? " ESI" : "",
         (unsigned)f->len,
         (unsigned)f->filter_idx,
         (unsigned)f->hw_timestamp);

  for (i = 0u; i < f->len && i < OS_CAN_MAX_DATA_LEN; i++)
    {
      printf(" %02X", (unsigned)f->data[i]);
    }
  printf("\n");
}

static void print_can_info_and_state(const char *label,
                                     const os_can_info *info,
                                     const os_can_state *st)
{
  printf("[%s] nom=%" PRIu32 " bps data=%" PRIu32 " bps fd=%s brs=%s max_len=%u "
         "filt(std=%u ext=%u)\n",
         label,
         info->nominal_bps,
         info->data_bps,
         info->fd_enabled ? "YES" : "NO",
         info->brs_enabled ? "YES" : "NO",
         (unsigned)info->max_payload_bytes,
         (unsigned)info->std_filter_capacity,
         (unsigned)info->ext_filter_capacity);
  printf("       state=%s mode=%s TEC=%u REC=%u LEC=%s DLEC=%s TDC=%u\n",
         bus_state_label(st->bus_state),
         mode_label(st->mode),
         (unsigned)st->tec,
         (unsigned)st->rec,
         lec_label(st->last_error_code),
         lec_label(st->data_last_error),
         (unsigned)st->tdc_value);
  printf("       tx=%" PRIu64 " rx=%" PRIu64 " hw_ovr=%" PRIu32 " sw_drop=%" PRIu32
         " tx_abort=%" PRIu32 " warn=%" PRIu32 " passive=%" PRIu32 " bus_off=%" PRIu32 "\n",
         st->tx_frames,
         st->rx_frames,
         st->rx_hw_overrun_count,
         st->rx_sw_drop_count,
         st->tx_abort_count,
         st->error_warning_count,
         st->error_passive_count,
         st->bus_off_count);
}

static void fill_pattern_frame(os_can_frame *f,
                               uint32_t id,
                               uint32_t flags,
                               uint8_t len,
                               uint8_t seed)
{
  uint8_t i;

  memset(f, 0, sizeof(*f));
  f->id    = id;
  f->flags = flags;
  f->len   = len;
  for (i = 0u; i < len && i < OS_CAN_MAX_DATA_LEN; i++)
    {
      f->data[i] = (uint8_t)((seed + (uint8_t)(i * 7u)) ^ 0xA5u);
    }
}

static bool frames_match(const os_can_frame *tx, const os_can_frame *rx)
{
  uint32_t mask = OS_CAN_FRAME_EXT | OS_CAN_FRAME_RTR |
                  OS_CAN_FRAME_FD  | OS_CAN_FRAME_BRS;

  if (tx->id != rx->id ||
      (tx->flags & mask) != (rx->flags & mask) ||
      tx->len != rx->len)
    {
      return false;
    }

  if (tx->len > 0u && memcmp(tx->data, rx->data, tx->len) != 0)
    {
      return false;
    }

  return true;
}

static void drain_stale_rx(os_can h)
{
  uint32_t got = 0u;
  uint32_t guard;

  for (guard = 0u; guard < 32u; guard++)
    {
      os_result rc = os_can_read_batch(h, g_rx_batch, CAN_TEST_RX_BATCH_SIZE,
                                       OS_DEADLINE_IMMEDIATE, &got);
      if (rc.code != OS_OK || got == 0u)
        {
          break;
        }
    }
}

static int cmd_info(const char *target)
{
  size_t i;
  int found = 0;

  if (target != NULL)
    {
      os_can h = OS_CAN_INVALID;
      os_can_info info;
      os_can_state st;
      os_result rc = open_can_target(target, &h);

      if (rc.code != OS_OK)
        {
          printf("typed_can_test info: open '%s' failed (code=%u detail=%u)\n",
                 target, (unsigned)rc.code, (unsigned)rc.detail);
          return 1;
        }

      rc = os_can_get_info(h, &info);
      if (rc.code == OS_OK)
        {
          rc = os_can_get_state(h, &st);
        }

      if (rc.code == OS_OK)
        {
          print_can_info_and_state(target, &info, &st);
        }
      else
        {
          printf("typed_can_test info: query '%s' failed (code=%u)\n",
                 target, (unsigned)rc.code);
        }

      (void)os_can_close(h, OS_DEADLINE_MS(100));
      return rc.code == OS_OK ? 0 : 1;
    }

  printf("=== OS_FAMILY_CAN Devices ===\n");
  for (i = 0u; g_board_cans[i].label != NULL; i++)
    {
      os_can h = OS_CAN_INVALID;
      os_can_info info;
      os_can_state st;
      os_result rc = os_can_open(g_board_cans[i].alias, &h);

      if (rc.code == OS_NOT_FOUND)
        {
          printf("[%s] <not present on this DTB>\n", g_board_cans[i].label);
          continue;
        }
      if (rc.code != OS_OK)
        {
          printf("[%s] [FAIL] open code=%u detail=%u\n",
                 g_board_cans[i].label, (unsigned)rc.code, (unsigned)rc.detail);
          continue;
        }

      found++;
      if (os_can_get_info(h, &info).code == OS_OK &&
          os_can_get_state(h, &st).code == OS_OK)
        {
          print_can_info_and_state(g_board_cans[i].label, &info, &st);
        }
      else
        {
          printf("[%s] [FAIL] query failed\n", g_board_cans[i].label);
        }

      (void)os_can_close(h, OS_DEADLINE_MS(100));
    }

  if (found == 0)
    {
      printf("No CAN aliases found on this DTB.\n");
    }

  return 0;
}

static int run_loopback_round(os_can h,
                              const char *tag,
                              uint32_t id,
                              uint32_t flags,
                              uint8_t len,
                              uint8_t seed)
{
  os_result rc;

  fill_pattern_frame(&g_tx_frame, id, flags, len, seed);
  rc = os_can_send(h, &g_tx_frame, OS_DEADLINE_MS(200));
  if (rc.code != OS_OK)
    {
      printf("  [FAIL] %s send code=%u detail=%u\n",
             tag, (unsigned)rc.code, (unsigned)rc.detail);
      return 1;
    }

  rc = os_can_read(h, &g_rx_frame, OS_DEADLINE_MS(200));
  if (rc.code != OS_OK)
    {
      printf("  [FAIL] %s read code=%u detail=%u\n",
             tag, (unsigned)rc.code, (unsigned)rc.detail);
      return 1;
    }

  if (!frames_match(&g_tx_frame, &g_rx_frame))
    {
      printf("  [FAIL] %s payload/header mismatch (rx id=0x%" PRIX32 " len=%u flags=0x%" PRIX32 ")\n",
             tag, g_rx_frame.id, (unsigned)g_rx_frame.len, g_rx_frame.flags);
      return 1;
    }

  printf("  [PASS] %s id=0x%" PRIX32 " len=%u\n", tag, id, (unsigned)len);
  return 0;
}

static int cmd_loopback(const char *target)
{
  os_can h = OS_CAN_INVALID;
  os_can_info info;
  os_can_state st;
  os_can_global_filter accept_all =
  {
    .non_matching_std  = OS_CAN_NON_MATCH_ACCEPT,
    .non_matching_ext  = OS_CAN_NON_MATCH_ACCEPT,
    .reject_remote_std = false,
    .reject_remote_ext = false
  };
  os_can_global_filter reject_all =
  {
    .non_matching_std  = OS_CAN_NON_MATCH_REJECT,
    .non_matching_ext  = OS_CAN_NON_MATCH_REJECT,
    .reject_remote_std = true,
    .reject_remote_ext = true
  };
  os_can_filter flt =
  {
    .id_type = OS_CAN_ID_STD,
    .kind    = OS_CAN_FILTER_MASK,
    .action  = OS_CAN_FILTER_ACCEPT,
    .id1     = 0x300u,
    .id2     = 0x7F0u
  };
  os_result rc;
  int failures = 0;

  printf("=== CAN Internal Loopback Test (%s) ===\n", target);
  rc = open_can_target(target, &h);
  if (rc.code != OS_OK)
    {
      printf("[FAIL] open '%s' code=%u detail=%u\n",
             target, (unsigned)rc.code, (unsigned)rc.detail);
      return 1;
    }

  rc = os_can_get_info(h, &info);
  if (rc.code != OS_OK)
    {
      printf("[FAIL] get_info code=%u\n", (unsigned)rc.code);
      (void)os_can_close(h, OS_DEADLINE_MS(100));
      return 1;
    }

  rc = os_can_set_mode(h, OS_CAN_MODE_INTERNAL_LOOPBACK);
  if (rc.code != OS_OK)
    {
      printf("[FAIL] set_mode(INTERNAL_LOOPBACK) code=%u\n", (unsigned)rc.code);
      (void)os_can_close(h, OS_DEADLINE_MS(100));
      return 1;
    }

  rc = os_can_set_filters(h, NULL, 0u, &accept_all);
  if (rc.code != OS_OK)
    {
      printf("[FAIL] set_filters(accept_all) code=%u\n", (unsigned)rc.code);
      failures++;
    }

  drain_stale_rx(h);

  failures += run_loopback_round(h, "Classic STD 8B", 0x123u,
                                 OS_CAN_FRAME_NONE, 8u, 0x11u);
  failures += run_loopback_round(h, "Classic EXT 8B", 0x1ABCDEF0u,
                                 OS_CAN_FRAME_EXT, 8u, 0x22u);

  if (info.fd_enabled)
    {
      uint8_t fd_len = info.max_payload_bytes >= 64u ? 64u : info.max_payload_bytes;
      uint32_t fd_flags = OS_CAN_FRAME_FD | (info.brs_enabled ? OS_CAN_FRAME_BRS : 0u);
      failures += run_loopback_round(h,
                                     info.brs_enabled ? "CAN-FD+BRS" : "CAN-FD",
                                     0x246u, fd_flags, fd_len, 0x33u);
    }

  /* Hardware filter accept/reject verification */
  if (info.std_filter_capacity >= 1u)
    {
      rc = os_can_set_filters(h, &flt, 1u, &reject_all);
      if (rc.code != OS_OK)
        {
          printf("  [FAIL] set_filters(mask) code=%u\n", (unsigned)rc.code);
          failures++;
        }
      else
        {
          drain_stale_rx(h);

          /* 0x355 must be rejected by HW filter; 0x30A must be accepted on flt 0 */
          fill_pattern_frame(&g_tx_frame, 0x355u, OS_CAN_FRAME_NONE, 4u, 0x44u);
          (void)os_can_send(h, &g_tx_frame, OS_DEADLINE_MS(200));

          fill_pattern_frame(&g_tx_frame, 0x30Au, OS_CAN_FRAME_NONE, 4u, 0x55u);
          rc = os_can_send(h, &g_tx_frame, OS_DEADLINE_MS(200));
          if (rc.code == OS_OK)
            {
              rc = os_can_read(h, &g_rx_frame, OS_DEADLINE_MS(200));
            }

          if (rc.code != OS_OK)
            {
              printf("  [FAIL] HW filter read failed code=%u\n", (unsigned)rc.code);
              failures++;
            }
          else if (g_rx_frame.id != 0x30Au || g_rx_frame.filter_idx != 0u ||
                   !frames_match(&g_tx_frame, &g_rx_frame))
            {
              printf("  [FAIL] HW filter mismatch (got id=0x%" PRIX32 " flt=%u)\n",
                     g_rx_frame.id, (unsigned)g_rx_frame.filter_idx);
              failures++;
            }
          else
            {
              printf("  [PASS] HW filter rejected 0x355, accepted 0x30A (flt=%u)\n",
                     (unsigned)g_rx_frame.filter_idx);
            }
        }
    }

  if (os_can_get_state(h, &st).code == OS_OK)
    {
      print_can_info_and_state(target, &info, &st);
    }

  /* Restore normal mode & accept-all before close */
  (void)os_can_set_filters(h, NULL, 0u, &accept_all);
  (void)os_can_set_mode(h, OS_CAN_MODE_NORMAL);
  (void)os_can_close(h, OS_DEADLINE_MS(100));

  printf("Loopback result: %s (%d failures)\n",
         failures == 0 ? "PASS" : "FAIL", failures);
  return failures == 0 ? 0 : 1;
}

static int cmd_send(int argc, char *argv[])
{
  const char *target;
  unsigned long id_ul;
  bool is_fd = false;
  bool is_brs = false;
  uint8_t len;
  uint8_t dlc = 0u;
  int arg_idx = 4;
  os_can h = OS_CAN_INVALID;
  os_can_info info;
  os_result rc;

  if (argc < 4)
    {
      printf("Usage: typed_can_test send <alias> <id_hex> [fd] [len]\n");
      return 1;
    }

  target = argv[2];
  id_ul = strtoul(argv[3], NULL, 16);

  if (arg_idx < argc &&
      (strcmp(argv[arg_idx], "fd") == 0 || strcmp(argv[arg_idx], "brs") == 0))
    {
      is_fd = true;
      is_brs = true;
      arg_idx++;
    }

  if (arg_idx < argc)
    {
      unsigned long len_ul = strtoul(argv[arg_idx], NULL, 0);
      len = len_ul > OS_CAN_MAX_DATA_LEN ? OS_CAN_MAX_DATA_LEN : (uint8_t)len_ul;
    }
  else
    {
      len = is_fd ? 64u : 8u;
    }

  if (!os_can_len_to_dlc(len, is_fd, &dlc))
    {
      printf("[FAIL] invalid payload len=%u for %s\n",
             (unsigned)len, is_fd ? "CAN-FD" : "Classic CAN");
      return 1;
    }

  rc = open_can_target(target, &h);
  if (rc.code != OS_OK)
    {
      printf("[FAIL] open '%s' code=%u detail=%u\n",
             target, (unsigned)rc.code, (unsigned)rc.detail);
      return 1;
    }

  if (os_can_get_info(h, &info).code == OS_OK && !info.brs_enabled)
    {
      is_brs = false;
    }

  fill_pattern_frame(&g_tx_frame,
                     (uint32_t)id_ul,
                     ((id_ul > OS_CAN_STD_ID_MAX) ? OS_CAN_FRAME_EXT : 0u) |
                     (is_fd ? OS_CAN_FRAME_FD : 0u) |
                     (is_brs ? OS_CAN_FRAME_BRS : 0u),
                     len,
                     0x5Au);

  rc = os_can_send(h, &g_tx_frame, OS_DEADLINE_MS(500));
  if (rc.code == OS_OK)
    {
      rc = os_can_drain(h, OS_DEADLINE_MS(500));
    }

  (void)os_can_close(h, OS_DEADLINE_MS(100));

  if (rc.code != OS_OK)
    {
      printf("[FAIL] send/drain code=%u detail=%u\n",
             (unsigned)rc.code, (unsigned)rc.detail);
      return 1;
    }

  printf("[OK] sent on %s: ", target);
  print_frame(0u, &g_tx_frame);
  return 0;
}

static int cmd_rx(int argc, char *argv[])
{
  const char *target;
  uint32_t want = CAN_TEST_DEFAULT_RX_COUNT;
  uint32_t timeout_ms = CAN_TEST_DEFAULT_RX_TO_MS;
  uint32_t received = 0u;
  os_can h = OS_CAN_INVALID;
  os_result rc;

  if (argc < 3)
    {
      printf("Usage: typed_can_test rx <alias> [count] [timeout_ms]\n");
      return 1;
    }

  target = argv[2];
  if (argc >= 4)
    {
      want = (uint32_t)strtoul(argv[3], NULL, 0);
      if (want == 0u)
        {
          want = 1u;
        }
    }
  if (argc >= 5)
    {
      timeout_ms = (uint32_t)strtoul(argv[4], NULL, 0);
    }

  rc = open_can_target(target, &h);
  if (rc.code != OS_OK)
    {
      printf("[FAIL] open '%s' code=%u detail=%u\n",
             target, (unsigned)rc.code, (unsigned)rc.detail);
      return 1;
    }

  printf("Listening on %s for up to %" PRIu32 " frame(s) (timeout=%" PRIu32 " ms)...\n",
         target, want, timeout_ms);

  while (received < want)
    {
      uint32_t remain = want - received;
      uint32_t req = remain < CAN_TEST_RX_BATCH_SIZE ? remain : CAN_TEST_RX_BATCH_SIZE;
      uint32_t got = 0u;
      uint32_t i;

      rc = os_can_read_batch(h, g_rx_batch, req, OS_DEADLINE_MS(timeout_ms), &got);
      if (rc.code == OS_TIMEOUT)
        {
          printf("Timeout after %" PRIu32 " frame(s).\n", received);
          break;
        }
      if (rc.code != OS_OK)
        {
          printf("[FAIL] read_batch code=%u detail=%u\n",
                 (unsigned)rc.code, (unsigned)rc.detail);
          break;
        }

      for (i = 0u; i < got; i++)
        {
          print_frame(received, &g_rx_batch[i]);
          received++;
        }
    }

  (void)os_can_close(h, OS_DEADLINE_MS(100));
  return 0;
}

static int pair_exchange(os_can tx_h,
                         os_can rx_h,
                         uint32_t id,
                         uint32_t flags,
                         uint8_t len,
                         uint8_t seed)
{
  os_result rc;

  fill_pattern_frame(&g_tx_frame, id, flags, len, seed);
  rc = os_can_send(tx_h, &g_tx_frame, OS_DEADLINE_MS(500));
  if (rc.code != OS_OK)
    {
      return 1;
    }

  rc = os_can_read(rx_h, &g_rx_frame, OS_DEADLINE_MS(500));
  if (rc.code != OS_OK)
    {
      return 1;
    }

  return frames_match(&g_tx_frame, &g_rx_frame) ? 0 : 1;
}

static int cmd_pairtest(int argc, char *argv[])
{
  uint32_t frames = CAN_TEST_DEFAULT_PAIR_N;
  os_can c0 = OS_CAN_INVALID;
  os_can c1 = OS_CAN_INVALID;
  os_can_info i0;
  os_can_info i1;
  os_can_state s0;
  os_can_state s1;
  os_can_global_filter accept_all =
  {
    .non_matching_std  = OS_CAN_NON_MATCH_ACCEPT,
    .non_matching_ext  = OS_CAN_NON_MATCH_ACCEPT,
    .reject_remote_std = false,
    .reject_remote_ext = false
  };
  os_can_global_filter reject_all =
  {
    .non_matching_std  = OS_CAN_NON_MATCH_REJECT,
    .non_matching_ext  = OS_CAN_NON_MATCH_REJECT,
    .reject_remote_std = true,
    .reject_remote_ext = true
  };
  os_can_filter flt =
  {
    .id_type = OS_CAN_ID_STD,
    .kind    = OS_CAN_FILTER_DUAL,
    .action  = OS_CAN_FILTER_ACCEPT,
    .id1     = 0x420u,
    .id2     = 0x420u
  };
  os_result rc;
  uint32_t mismatches = 0u;
  uint32_t k;
  uint64_t t_start;
  uint64_t t_elapsed_ns;
  uint64_t total_fd_frames;
  uint64_t fps = 0u;
  uint64_t payload_kbps = 0u;

  if (argc >= 3)
    {
      frames = (uint32_t)strtoul(argv[2], NULL, 0);
      if (frames == 0u)
        {
          frames = 1u;
        }
    }

  printf("=== V1.3 Dual-Bus CAN-FD Pair Test (can0 <-> can1, N=%" PRIu32 ") ===\n",
         frames);

  rc = open_can_target("can0", &c0);
  if (rc.code != OS_OK)
    {
      printf("[FAIL] open can0 code=%u detail=%u\n",
             (unsigned)rc.code, (unsigned)rc.detail);
      return 1;
    }

  rc = open_can_target("can1", &c1);
  if (rc.code != OS_OK)
    {
      printf("[FAIL] open can1 code=%u detail=%u\n",
             (unsigned)rc.code, (unsigned)rc.detail);
      (void)os_can_close(c0, OS_DEADLINE_MS(100));
      return 1;
    }

  (void)os_can_get_info(c0, &i0);
  (void)os_can_get_info(c1, &i1);
  (void)os_can_set_mode(c0, OS_CAN_MODE_NORMAL);
  (void)os_can_set_mode(c1, OS_CAN_MODE_NORMAL);
  (void)os_can_set_filters(c0, NULL, 0u, &accept_all);
  (void)os_can_set_filters(c1, NULL, 0u, &accept_all);
  drain_stale_rx(c0);
  drain_stale_rx(c1);

  /* Phase A: Bidirectional Classic 11-bit & 29-bit */
  if (pair_exchange(c0, c1, 0x101u, OS_CAN_FRAME_NONE, 8u, 0x10u) != 0)
    {
      printf("  [FAIL] Classic STD can0 -> can1\n");
      mismatches++;
    }
  if (pair_exchange(c1, c0, 0x102u, OS_CAN_FRAME_NONE, 8u, 0x20u) != 0)
    {
      printf("  [FAIL] Classic STD can1 -> can0\n");
      mismatches++;
    }
  if (pair_exchange(c0, c1, 0x12345678u, OS_CAN_FRAME_EXT, 8u, 0x30u) != 0)
    {
      printf("  [FAIL] Classic EXT can0 -> can1\n");
      mismatches++;
    }
  if (pair_exchange(c1, c0, 0x18765432u, OS_CAN_FRAME_EXT, 8u, 0x40u) != 0)
    {
      printf("  [FAIL] Classic EXT can1 -> can0\n");
      mismatches++;
    }

  /* Phase B: Bidirectional CAN-FD 64B BRS stress test */
  {
    uint32_t fd_flags = (i0.fd_enabled && i1.fd_enabled) ?
                        (OS_CAN_FRAME_FD |
                         ((i0.brs_enabled && i1.brs_enabled) ? OS_CAN_FRAME_BRS : 0u)) :
                        OS_CAN_FRAME_NONE;
    uint8_t max_shared_len = i0.max_payload_bytes < i1.max_payload_bytes ?
                             i0.max_payload_bytes : i1.max_payload_bytes;
    uint8_t payload_len = (fd_flags & OS_CAN_FRAME_FD) != 0u ? max_shared_len : 8u;

    t_start = os_typed_now_ns();
    for (k = 0u; k < frames; k++)
      {
        if (pair_exchange(c0, c1, 0x200u + (k & 0xFFu), fd_flags,
                          payload_len, (uint8_t)k) != 0)
          {
            mismatches++;
          }
        if (pair_exchange(c1, c0, 0x300u + (k & 0xFFu), fd_flags,
                          payload_len, (uint8_t)(k ^ 0x55u)) != 0)
          {
            mismatches++;
          }
      }
    t_elapsed_ns = os_typed_now_ns() - t_start;
    total_fd_frames = (uint64_t)frames * 2u;
    if (t_elapsed_ns > 0u)
      {
        fps = (total_fd_frames * UINT64_C(1000000000)) / t_elapsed_ns;
        payload_kbps = (total_fd_frames * (uint64_t)payload_len * 8u *
                        UINT64_C(1000000)) / t_elapsed_ns;
      }
  }

  /* Phase C: Hardware filter pair verification (can0 -> can1) */
  if (os_can_set_filters(c1, &flt, 1u, &reject_all).code == OS_OK)
    {
      drain_stale_rx(c1);
      fill_pattern_frame(&g_tx_frame, 0x421u, OS_CAN_FRAME_NONE, 4u, 0xAAu);
      (void)os_can_send(c0, &g_tx_frame, OS_DEADLINE_MS(200));

      fill_pattern_frame(&g_tx_frame, 0x420u, OS_CAN_FRAME_NONE, 4u, 0xBBu);
      rc = os_can_send(c0, &g_tx_frame, OS_DEADLINE_MS(200));
      if (rc.code == OS_OK)
        {
          rc = os_can_read(c1, &g_rx_frame, OS_DEADLINE_MS(500));
        }

      if (rc.code != OS_OK || g_rx_frame.id != 0x420u ||
          g_rx_frame.filter_idx != 0u || !frames_match(&g_tx_frame, &g_rx_frame))
        {
          printf("  [FAIL] HW filter pair test failed (rc=%u id=0x%" PRIX32 " flt=%u)\n",
                 (unsigned)rc.code, g_rx_frame.id, (unsigned)g_rx_frame.filter_idx);
          mismatches++;
        }
      else
        {
          printf("  [PASS] HW filter pair test (0x421 rejected, 0x420 accepted flt=0)\n");
        }
    }

  if (os_can_get_state(c0, &s0).code == OS_OK)
    {
      print_can_info_and_state("can0", &i0, &s0);
    }
  if (os_can_get_state(c1, &s1).code == OS_OK)
    {
      print_can_info_and_state("can1", &i1, &s1);
    }

  printf("Pair test throughput: %" PRIu64 " frames in %" PRIu64 " ms "
         "(%" PRIu64 " fps, %" PRIu64 " kbps payload), mismatches=%" PRIu32 "\n",
         total_fd_frames,
         t_elapsed_ns / UINT64_C(1000000),
         fps,
         payload_kbps,
         mismatches);

  (void)os_can_set_filters(c1, NULL, 0u, &accept_all);
  (void)os_can_close(c0, OS_DEADLINE_MS(100));
  (void)os_can_close(c1, OS_DEADLINE_MS(100));

  printf("Pairtest result: %s\n", mismatches == 0u ? "PASS" : "FAIL");
  return mismatches == 0u ? 0 : 1;
}

static int cmd_recover(const char *target)
{
  os_can h = OS_CAN_INVALID;
  os_can_info info;
  os_can_state st;
  os_result rc;

  rc = open_can_target(target, &h);
  if (rc.code != OS_OK)
    {
      printf("[FAIL] open '%s' code=%u detail=%u\n",
             target, (unsigned)rc.code, (unsigned)rc.detail);
      return 1;
    }

  rc = os_can_recover_bus_off(h, OS_DEADLINE_MS(2000));
  printf("recover_bus_off(%s): code=%u detail=%u\n",
         target, (unsigned)rc.code, (unsigned)rc.detail);

  if (os_can_get_info(h, &info).code == OS_OK &&
      os_can_get_state(h, &st).code == OS_OK)
    {
      print_can_info_and_state(target, &info, &st);
    }

  (void)os_can_close(h, OS_DEADLINE_MS(100));
  return rc.code == OS_OK ? 0 : 1;
}

#endif /* CONFIG_OS_CAN */

static void print_usage(void)
{
  printf("Usage:\n");
  printf("  typed_can_test info [alias]\n");
  printf("  typed_can_test loopback [alias]\n");
  printf("  typed_can_test send <alias> <id_hex> [fd] [len]\n");
  printf("  typed_can_test rx <alias> [count] [timeout_ms]\n");
  printf("  typed_can_test pairtest [frames]\n");
  printf("  typed_can_test recover <alias>\n");
}

int main(int argc, char *argv[])
{
#ifndef CONFIG_OS_CAN
  (void)argc;
  (void)argv;
  printf("CONFIG_OS_CAN is not enabled on this firmware.\n");
  return 1;
#else
  if (argc < 2)
    {
      print_usage();
      return 1;
    }

  if (strcmp(argv[1], "info") == 0)
    {
      return cmd_info(argc >= 3 ? argv[2] : NULL);
    }
  if (strcmp(argv[1], "loopback") == 0)
    {
      return cmd_loopback(argc >= 3 ? argv[2] : "can0");
    }
  if (strcmp(argv[1], "send") == 0)
    {
      return cmd_send(argc, argv);
    }
  if (strcmp(argv[1], "rx") == 0)
    {
      return cmd_rx(argc, argv);
    }
  if (strcmp(argv[1], "pairtest") == 0)
    {
      return cmd_pairtest(argc, argv);
    }
  if (strcmp(argv[1], "recover") == 0)
    {
      if (argc < 3)
        {
          printf("Usage: typed_can_test recover <alias>\n");
          return 1;
        }
      return cmd_recover(argv[2]);
    }

  print_usage();
  return 1;
#endif
}
