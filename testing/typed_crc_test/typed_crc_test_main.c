/* NSH built-in verification utility for OS_FAMILY_CRC (crc_test):
 *   - info            : print CRC hardware capabilities, widths, clock & counters
 *   - vectors         : verify all 8 standard presets + CRC-16/A ("123456789" & "")
 *   - stream          : odd/unaligned chunked streaming + dual-pthread interleaved
 *                       CRC-32/IEEE & CRC-16/MODBUS REV_OUT invariant stress test
 *   - bench [bytes]   : 64 KB hardware vs software CRC-32/IEEE bit-exact check & MB/s
 *   - all             : run info, vectors, stream, and bench sequentially
 *
 * Strictly zero vendor HAL headers, zero parent-relative includes, zero bare
 * void* typed API calls, and zero large stack temporaries.
 */
#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/types.h>
#ifdef CONFIG_OS_CRC
#  include <nuttx/typed/crc.h>
#endif

#include <inttypes.h>
#include <pthread.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#ifdef CONFIG_OS_CRC

#define CRC_TEST_DEADLINE_MS      5000u
#define CRC_TEST_BENCH_DEF_BYTES  65536u
#define CRC_TEST_BENCH_MIN_BYTES  4096u
#define CRC_TEST_BENCH_MAX_BYTES  262144u
#define CRC_TEST_BENCH_HW_ITERS   64u
#define CRC_TEST_BENCH_SW_ITERS   4u
#define CRC_TEST_STREAM_BYTES     16384u
#define CRC_TEST_PTHREAD_STACK    2048u

static void print_res_fail(const char *op_name, os_result res)
{
  printf("[FAIL] %s failed (code=%u domain=%u detail=%u)\n",
         op_name,
         (unsigned int)res.code,
         (unsigned int)res.domain,
         (unsigned int)os_crc_result_detail(res));
}

static os_result open_crc_dev(os_crc *out, const char **out_label)
{
#ifdef OS_ALIAS_CRC
  if (out_label != NULL)
    {
      *out_label = "OS_ALIAS_CRC";
    }
  return os_crc_open(OS_ALIAS_CRC, out);
#else
  if (out_label != NULL)
    {
      *out_label = "/dev/typed/crc0";
    }
  return os_crc_open_path("/dev/typed/crc0", out);
#endif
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

static uint32_t sw_crc32_ieee(const uint8_t *data, size_t len)
{
  uint32_t crc = UINT32_C(0xFFFFFFFF);
  size_t i;

  for (i = 0u; i < len; i++)
    {
      uint32_t b;
      crc ^= (uint32_t)data[i];
      for (b = 0u; b < 8u; b++)
        {
          uint32_t mask = (uint32_t)(-(int32_t)(crc & 1u));
          crc = (crc >> 1u) ^ (UINT32_C(0xEDB88320) & mask);
        }
    }

  return crc ^ UINT32_C(0xFFFFFFFF);
}

static void print_widths(uint32_t width_mask)
{
  bool first = true;
  uint32_t w;

  for (w = 1u; w <= 32u; w++)
    {
      if ((width_mask & OS_CRC_WIDTH_BIT(w)) != 0u)
        {
          printf("%s%" PRIu32, first ? "" : ",", w);
          first = false;
        }
    }

  if (first)
    {
      printf("none");
    }
}

static void print_caps(uint32_t caps)
{
  bool first = true;

  if ((caps & OS_CRC_CAP_CUSTOM_POLY) != 0u)
    {
      printf("CUSTOM_POLY");
      first = false;
    }
  if ((caps & OS_CRC_CAP_CUSTOM_INIT) != 0u)
    {
      printf("%sCUSTOM_INIT", first ? "" : "|");
      first = false;
    }
  if ((caps & OS_CRC_CAP_REFLECT_IN) != 0u)
    {
      printf("%sREFLECT_IN", first ? "" : "|");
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
  os_crc h = OS_CRC_INVALID;
  const char *label = NULL;
  os_crc_info info;
  os_crc_state state;
  os_result res;

  res = open_crc_dev(&h, &label);
  if (res.code != OS_OK)
    {
      print_res_fail("open_crc_dev", res);
      return 1;
    }

  res = os_crc_get_info(h, &info);
  if (res.code != OS_OK)
    {
      print_res_fail("os_crc_get_info", res);
      (void)os_crc_close(h, OS_DEADLINE_MS(CRC_TEST_DEADLINE_MS));
      return 1;
    }

  res = os_crc_get_state(h, &state);
  if (res.code != OS_OK)
    {
      print_res_fail("os_crc_get_state", res);
      (void)os_crc_close(h, OS_DEADLINE_MS(CRC_TEST_DEADLINE_MS));
      return 1;
    }

  printf("[INFO] CRC device=%s clock=%" PRIu32 " Hz slice=%" PRIu32 " B\n",
         label != NULL ? label : "?",
         info.clock_hz,
         info.slice_bytes);
  printf("       widths=[");
  print_widths(info.width_mask);
  printf("] caps=[");
  print_caps(info.caps);
  printf("] default_poly=0x%08" PRIX32 " default_init=0x%08" PRIX32 "\n",
         info.default_poly,
         info.default_init);
  printf("       state: sessions=%" PRIu32 " ops=%" PRIu64 " slices=%" PRIu64
         " bytes=%" PRIu64 " err=%" PRIu32 " cancel=%" PRIu32
         " timeout=%" PRIu32 "\n",
         state.open_sessions,
         state.op_count,
         state.slice_count,
         state.total_bytes,
         state.error_count,
         state.cancel_count,
         state.timeout_count);

  (void)os_crc_close(h, OS_DEADLINE_MS(CRC_TEST_DEADLINE_MS));
  printf("[PASS] crc info\n");
  return 0;
}

/* ---- Subcommand: vectors ---- */

static int cmd_vectors(void)
{
  static const uint8_t k_check[9] =
  {
    '1', '2', '3', '4', '5', '6', '7', '8', '9'
  };
  static const struct
  {
    os_crc_preset preset;
    const char   *name;
    uint32_t      expected_check;
    uint32_t      expected_empty;
  } k_cases[8] =
  {
    { OS_CRC_PRESET_CRC32_IEEE,        "CRC-32/IEEE",        UINT32_C(0xCBF43926), UINT32_C(0x00000000) },
    { OS_CRC_PRESET_CRC32C_CASTAGNOLI, "CRC-32C/CASTAGNOLI", UINT32_C(0xE3069283), UINT32_C(0x00000000) },
    { OS_CRC_PRESET_CRC32_MPEG2,       "CRC-32/MPEG-2",      UINT32_C(0x0376E6E7), UINT32_C(0xFFFFFFFF) },
    { OS_CRC_PRESET_CRC16_MODBUS,      "CRC-16/MODBUS",      UINT32_C(0x4B37),     UINT32_C(0xFFFF) },
    { OS_CRC_PRESET_CRC16_CCITT_FALSE, "CRC-16/CCITT-FALSE", UINT32_C(0x29B1),     UINT32_C(0xFFFF) },
    { OS_CRC_PRESET_CRC16_XMODEM,      "CRC-16/XMODEM",      UINT32_C(0x31C3),     UINT32_C(0x0000) },
    { OS_CRC_PRESET_CRC8_SMBUS,        "CRC-8/SMBUS",        UINT32_C(0xF4),       UINT32_C(0x00) },
    { OS_CRC_PRESET_CRC7_MMC,          "CRC-7/MMC",          UINT32_C(0x75),       UINT32_C(0x00) }
  };

  os_crc h = OS_CRC_INVALID;
  os_crc_config cfg;
  os_crc_stream st;
  uint32_t got = 0u;
  uint32_t failed = 0u;
  os_result res;
  size_t i;

  res = open_crc_dev(&h, NULL);
  if (res.code != OS_OK)
    {
      print_res_fail("open_crc_dev", res);
      return 1;
    }

  for (i = 0u; i < 8u; i++)
    {
      res = os_crc_config_from_preset(k_cases[i].preset, &cfg);
      if (res.code != OS_OK)
        {
          print_res_fail(k_cases[i].name, res);
          failed++;
          continue;
        }

      res = os_crc_compute(h, &cfg, k_check, sizeof(k_check), &got);
      if (res.code != OS_OK || got != k_cases[i].expected_check)
        {
          printf("[FAIL] %s(\"123456789\"): got=0x%" PRIX32
                 " exp=0x%" PRIX32 " (code=%u)\n",
                 k_cases[i].name, got, k_cases[i].expected_check,
                 (unsigned int)res.code);
          failed++;
          continue;
        }

      res = os_crc_compute(h, &cfg, NULL, 0u, &got);
      if (res.code != OS_OK || got != k_cases[i].expected_empty)
        {
          printf("[FAIL] %s(\"\"): got=0x%" PRIX32
                 " exp=0x%" PRIX32 " (code=%u)\n",
                 k_cases[i].name, got, k_cases[i].expected_empty,
                 (unsigned int)res.code);
          failed++;
          continue;
        }

      /* Split stream ("1234" + "56789") verification */
      res = os_crc_stream_init(&st, &cfg);
      if (res.code == OS_OK)
        {
          res = os_crc_stream_update(h, &st, k_check, 4u);
        }
      if (res.code == OS_OK)
        {
          res = os_crc_stream_update(h, &st, k_check + 4u, 5u);
        }
      if (res.code == OS_OK)
        {
          res = os_crc_stream_finish(&st, &got);
        }
      if (res.code != OS_OK || got != k_cases[i].expected_check)
        {
          printf("[FAIL] %s split(\"1234\"+\"56789\"): got=0x%" PRIX32
                 " exp=0x%" PRIX32 " (code=%u)\n",
                 k_cases[i].name, got, k_cases[i].expected_check,
                 (unsigned int)res.code);
          failed++;
        }
    }

  /* Custom non-palindromic init CRC-16/A (ISO/IEC 14443-3 Type A) */
  memset(&cfg, 0, sizeof(cfg));
  cfg.width_bits  = 16u;
  cfg.poly        = UINT32_C(0x1021);
  cfg.init        = UINT32_C(0xC6C6);
  cfg.xor_out     = UINT32_C(0x0000);
  cfg.reflect_in  = true;
  cfg.reflect_out = true;

  res = os_crc_compute(h, &cfg, k_check, sizeof(k_check), &got);
  if (res.code != OS_OK || got != UINT32_C(0xBF05))
    {
      printf("[FAIL] CRC-16/A(\"123456789\"): got=0x%" PRIX32
             " exp=0xBF05 (code=%u)\n", got, (unsigned int)res.code);
      failed++;
    }

  res = os_crc_compute(h, &cfg, NULL, 0u, &got);
  if (res.code != OS_OK || got != UINT32_C(0x6363))
    {
      printf("[FAIL] CRC-16/A(\"\"): got=0x%" PRIX32
             " exp=0x6363 (code=%u)\n", got, (unsigned int)res.code);
      failed++;
    }

  (void)os_crc_close(h, OS_DEADLINE_MS(CRC_TEST_DEADLINE_MS));

  if (failed != 0u)
    {
      printf("[FAIL] crc vectors: %" PRIu32 " check(s) failed\n", failed);
      return 1;
    }

  printf("[PASS] crc vectors (8 presets + CRC-16/A + empty + split)\n");
  return 0;
}

/* ---- Subcommand: stream (odd/unaligned + dual-pthread interleave) ---- */

typedef struct crc_thread_arg
{
  os_crc         handle;
  os_crc_config  cfg;
  const uint8_t *buf;
  size_t         len;
  size_t         chunk_len;
  uint32_t       rounds;
  uint32_t       expected;
  uint32_t       last_got;
  bool           ok;
} crc_thread_arg;

static void *crc_interleave_thread(void *arg)
{
  crc_thread_arg *a = (crc_thread_arg *)arg;
  uint32_t r;

  a->ok = true;
  for (r = 0u; r < a->rounds; r++)
    {
      os_crc_stream st;
      size_t off = 0u;
      uint32_t got = 0u;

      if (os_crc_stream_init(&st, &a->cfg).code != OS_OK)
        {
          a->ok = false;
          break;
        }

      while (off < a->len)
        {
          size_t step = a->len - off;
          if (step > a->chunk_len)
            {
              step = a->chunk_len;
            }
          if (os_crc_stream_update(a->handle, &st, a->buf + off, step).code != OS_OK)
            {
              a->ok = false;
              break;
            }
          off += step;
        }

      if (!a->ok || os_crc_stream_finish(&st, &got).code != OS_OK)
        {
          a->ok = false;
          break;
        }

      a->last_got = got;
      if (got != a->expected)
        {
          a->ok = false;
          break;
        }
    }

  return NULL;
}

static int cmd_stream(void)
{
  static const size_t k_odd_lens[] =
  {
    1u, 2u, 3u, 5u, 7u, 13u, 4095u, 4096u, 4097u, 8205u
  };
  static const size_t k_steps[] = { 1u, 2u, 3u, 5u, 7u, 19u, 513u, 4095u };

  uint8_t *buf = NULL;
  os_crc ha = OS_CRC_INVALID;
  os_crc hb = OS_CRC_INVALID;
  os_crc_config cfg_ieee;
  os_crc_config cfg_modbus;
  crc_thread_arg arg_a;
  crc_thread_arg arg_b;
  pthread_attr_t attr;
  pthread_t ta;
  pthread_t tb;
  bool ta_started = false;
  bool tb_started = false;
  uint32_t exp_ieee = 0u;
  uint32_t exp_modbus = 0u;
  os_result res;
  size_t i;
  int ret = 1;

  buf = (uint8_t *)malloc(CRC_TEST_STREAM_BYTES + 4u);
  if (buf == NULL)
    {
      printf("[FAIL] crc stream: out of memory\n");
      return 1;
    }

  for (i = 0u; i < CRC_TEST_STREAM_BYTES + 4u; i++)
    {
      buf[i] = (uint8_t)((i * 97u + 29u) & 0xFFu);
    }

  res = open_crc_dev(&ha, NULL);
  if (res.code != OS_OK)
    {
      print_res_fail("open_crc_dev(A)", res);
      goto cleanup;
    }

  res = open_crc_dev(&hb, NULL);
  if (res.code != OS_OK)
    {
      print_res_fail("open_crc_dev(B)", res);
      goto cleanup;
    }

  (void)os_crc_config_from_preset(OS_CRC_PRESET_CRC32_IEEE, &cfg_ieee);
  (void)os_crc_config_from_preset(OS_CRC_PRESET_CRC16_MODBUS, &cfg_modbus);

  /* 1. Odd lengths + unaligned offsets + irregular chunking */
  for (i = 0u; i < sizeof(k_odd_lens) / sizeof(k_odd_lens[0]); i++)
    {
      size_t len = k_odd_lens[i];
      uint32_t ref = sw_crc32_ieee(buf, len);
      uint32_t got = 0u;
      size_t align_off;

      res = os_crc_compute(ha, &cfg_ieee, buf, len, &got);
      if (res.code != OS_OK || got != ref)
        {
          printf("[FAIL] crc stream compute len=%zu: got=0x%08" PRIX32
                 " ref=0x%08" PRIX32 "\n", len, got, ref);
          goto cleanup;
        }

      for (align_off = 1u; align_off <= 3u; align_off++)
        {
          uint32_t u_ref = sw_crc32_ieee(buf + align_off, len);
          uint32_t u_got = 0u;
          res = os_crc_compute(ha, &cfg_ieee, buf + align_off, len, &u_got);
          if (res.code != OS_OK || u_got != u_ref)
            {
              printf("[FAIL] crc stream unaligned+%zu len=%zu: got=0x%08" PRIX32
                     " ref=0x%08" PRIX32 "\n", align_off, len, u_got, u_ref);
              goto cleanup;
            }
        }

      {
        os_crc_stream st;
        size_t pos = 0u;
        size_t sidx = 0u;
        uint32_t snap = 0u;

        (void)os_crc_stream_init(&st, &cfg_ieee);
        while (pos < len)
          {
            size_t step = k_steps[sidx % (sizeof(k_steps) / sizeof(k_steps[0]))];
            if (step > len - pos)
              {
                step = len - pos;
              }
            res = os_crc_stream_update(ha, &st, buf + pos, step);
            if (res.code != OS_OK)
              {
                print_res_fail("os_crc_stream_update", res);
                goto cleanup;
              }
            /* Non-destructive mid-stream snapshot check */
            (void)os_crc_stream_finish(&st, &snap);
            pos += step;
            sidx++;
          }
        (void)os_crc_stream_finish(&st, &got);
        if (got != ref)
          {
            printf("[FAIL] crc stream chunked len=%zu: got=0x%08" PRIX32
                   " ref=0x%08" PRIX32 "\n", len, got, ref);
            goto cleanup;
          }
      }
    }

  /* 2. Dual-pthread concurrent interleaved stress (CRC-32/IEEE + CRC-16/MODBUS) */
  exp_ieee = sw_crc32_ieee(buf, CRC_TEST_STREAM_BYTES);
  res = os_crc_compute(hb, &cfg_modbus, buf + 1u, CRC_TEST_STREAM_BYTES, &exp_modbus);
  if (res.code != OS_OK)
    {
      print_res_fail("os_crc_compute(modbus ref)", res);
      goto cleanup;
    }

  memset(&arg_a, 0, sizeof(arg_a));
  arg_a.handle    = ha;
  arg_a.cfg       = cfg_ieee;
  arg_a.buf       = buf;
  arg_a.len       = CRC_TEST_STREAM_BYTES;
  arg_a.chunk_len = 251u;
  arg_a.rounds    = 16u;
  arg_a.expected  = exp_ieee;

  memset(&arg_b, 0, sizeof(arg_b));
  arg_b.handle    = hb;
  arg_b.cfg       = cfg_modbus;
  arg_b.buf       = buf + 1u;
  arg_b.len       = CRC_TEST_STREAM_BYTES;
  arg_b.chunk_len = 197u;
  arg_b.rounds    = 16u;
  arg_b.expected  = exp_modbus;

  (void)pthread_attr_init(&attr);
  (void)pthread_attr_setstacksize(&attr, CRC_TEST_PTHREAD_STACK);
  if (pthread_create(&ta, &attr, crc_interleave_thread, &arg_a) != 0)
    {
      (void)pthread_attr_destroy(&attr);
      printf("[FAIL] crc stream: pthread_create(A) failed\n");
      goto cleanup;
    }
  ta_started = true;

  if (pthread_create(&tb, &attr, crc_interleave_thread, &arg_b) != 0)
    {
      (void)pthread_attr_destroy(&attr);
      printf("[FAIL] crc stream: pthread_create(B) failed\n");
      goto cleanup;
    }
  tb_started = true;
  (void)pthread_attr_destroy(&attr);

  (void)pthread_join(ta, NULL);
  ta_started = false;
  (void)pthread_join(tb, NULL);
  tb_started = false;

  if (!arg_a.ok || !arg_b.ok)
    {
      printf("[FAIL] crc stream interleave: A(ok=%u got=0x%08" PRIX32
             " exp=0x%08" PRIX32 ") B(ok=%u got=0x%04" PRIX32
             " exp=0x%04" PRIX32 ")\n",
             (unsigned int)arg_a.ok, arg_a.last_got, arg_a.expected,
             (unsigned int)arg_b.ok, arg_b.last_got, arg_b.expected);
      goto cleanup;
    }

  printf("[PASS] crc stream (odd/unaligned/chunked + dual-pthread IEEE+MODBUS)\n");
  ret = 0;

cleanup:
  if (ta_started)
    {
      (void)pthread_join(ta, NULL);
    }
  if (tb_started)
    {
      (void)pthread_join(tb, NULL);
    }
  if (ha.v != 0u)
    {
      (void)os_crc_close(ha, OS_DEADLINE_MS(CRC_TEST_DEADLINE_MS));
    }
  if (hb.v != 0u)
    {
      (void)os_crc_close(hb, OS_DEADLINE_MS(CRC_TEST_DEADLINE_MS));
    }
  free(buf);
  return ret;
}

/* ---- Subcommand: bench ---- */

static int cmd_bench(int argc, char *argv[])
{
  uint32_t buf_bytes = CRC_TEST_BENCH_DEF_BYTES;
  uint8_t *buf = NULL;
  os_crc h = OS_CRC_INVALID;
  os_crc_config cfg;
  uint32_t hw_crc = 0u;
  uint32_t sw_crc = 0u;
  uint64_t t0;
  uint64_t hw_ns;
  uint64_t sw_ns;
  uint64_t hw_mbps_x100 = 0u;
  uint64_t sw_mbps_x100 = 0u;
  uint64_t speedup_x100 = 0u;
  uint32_t i;
  os_result res;
  int ret = 1;

  if (argc >= 3)
    {
      if (!parse_u32_range(argv[2], CRC_TEST_BENCH_MIN_BYTES,
                           CRC_TEST_BENCH_MAX_BYTES, &buf_bytes))
        {
          printf("[FAIL] crc bench: bytes must be in [%u..%u]\n",
                 CRC_TEST_BENCH_MIN_BYTES, CRC_TEST_BENCH_MAX_BYTES);
          return 1;
        }
    }

  buf = (uint8_t *)malloc(buf_bytes);
  if (buf == NULL)
    {
      printf("[FAIL] crc bench: malloc(%" PRIu32 ") failed\n", buf_bytes);
      return 1;
    }

  for (i = 0u; i < buf_bytes; i++)
    {
      buf[i] = (uint8_t)((i * 131u + 17u) & 0xFFu);
    }

  res = open_crc_dev(&h, NULL);
  if (res.code != OS_OK)
    {
      print_res_fail("open_crc_dev", res);
      goto cleanup;
    }

  (void)os_crc_config_from_preset(OS_CRC_PRESET_CRC32_IEEE, &cfg);

  /* Hardware benchmark */
  t0 = os_typed_now_ns();
  for (i = 0u; i < CRC_TEST_BENCH_HW_ITERS; i++)
    {
      res = os_crc_compute(h, &cfg, buf, buf_bytes, &hw_crc);
      if (res.code != OS_OK)
        {
          print_res_fail("os_crc_compute", res);
          goto cleanup;
        }
    }
  hw_ns = os_typed_now_ns() - t0;

  /* Software reference benchmark */
  t0 = os_typed_now_ns();
  for (i = 0u; i < CRC_TEST_BENCH_SW_ITERS; i++)
    {
      sw_crc = sw_crc32_ieee(buf, buf_bytes);
    }
  sw_ns = os_typed_now_ns() - t0;

  if (hw_crc != sw_crc)
    {
      printf("[FAIL] crc bench mismatch: hw=0x%08" PRIX32 " sw=0x%08" PRIX32 "\n",
             hw_crc, sw_crc);
      goto cleanup;
    }

  /* MB/s * 100 = (total_bytes * 100 * 1e9) / (ns * 1048576)
   *            = (total_bytes * 95367) / ns  (approx, exact: bytes*100000/(ns*1.048576))
   * Using exact integer arithmetic without overflow:
   *   bytes_x100 = total_bytes * 100000 (<= 262144 * 64 * 100000 = 1.67e12)
   *   MB/s * 100 = (total_bytes * 100000000000ULL / 1048576ULL) / ns
   */
  if (hw_ns > 0u)
    {
      uint64_t hw_bytes = (uint64_t)buf_bytes * (uint64_t)CRC_TEST_BENCH_HW_ITERS;
      hw_mbps_x100 = ((hw_bytes * UINT64_C(100000)) / hw_ns) * UINT64_C(1000000) /
                     UINT64_C(1048576);
    }

  if (sw_ns > 0u)
    {
      uint64_t sw_bytes = (uint64_t)buf_bytes * (uint64_t)CRC_TEST_BENCH_SW_ITERS;
      sw_mbps_x100 = ((sw_bytes * UINT64_C(100000)) / sw_ns) * UINT64_C(1000000) /
                     UINT64_C(1048576);
    }

  if (sw_mbps_x100 > 0u)
    {
      speedup_x100 = (hw_mbps_x100 * UINT64_C(100)) / sw_mbps_x100;
    }

  printf("[PASS] crc bench (%" PRIu32 " B, CRC32=0x%08" PRIX32 "): "
         "hw=%" PRIu64 ".%02" PRIu64 " MB/s (%" PRIu64 " us/iter), "
         "sw=%" PRIu64 ".%02" PRIu64 " MB/s (%" PRIu64 " us/iter), "
         "speedup=%" PRIu64 ".%02" PRIu64 "x\n",
         buf_bytes,
         hw_crc,
         hw_mbps_x100 / 100u, hw_mbps_x100 % 100u,
         (hw_ns / (uint64_t)CRC_TEST_BENCH_HW_ITERS) / 1000u,
         sw_mbps_x100 / 100u, sw_mbps_x100 % 100u,
         (sw_ns / (uint64_t)CRC_TEST_BENCH_SW_ITERS) / 1000u,
         speedup_x100 / 100u, speedup_x100 % 100u);
  ret = 0;

cleanup:
  if (h.v != 0u)
    {
      (void)os_crc_close(h, OS_DEADLINE_MS(CRC_TEST_DEADLINE_MS));
    }
  free(buf);
  return ret;
}

/* ---- Subcommand: all ---- */

static int cmd_all(void)
{
  char *bench_argv[2];
  uint32_t failed = 0u;

  bench_argv[0] = "crc_test";
  bench_argv[1] = "bench";

  if (cmd_info() != 0)
    {
      failed++;
    }
  if (cmd_vectors() != 0)
    {
      failed++;
    }
  if (cmd_stream() != 0)
    {
      failed++;
    }
  if (cmd_bench(2, bench_argv) != 0)
    {
      failed++;
    }

  if (failed != 0u)
    {
      printf("[FAIL] crc all: %" PRIu32 "/4 suites failed\n", failed);
      return 1;
    }

  printf("[PASS] crc all: 4/4 suites passed\n");
  return 0;
}

static void print_usage(void)
{
  printf("Usage:\n");
  printf("  crc_test info\n");
  printf("  crc_test vectors\n");
  printf("  crc_test stream\n");
  printf("  crc_test bench [bytes]\n");
  printf("  crc_test all\n");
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
  if (strcmp(argv[1], "vectors") == 0)
    {
      return cmd_vectors();
    }
  if (strcmp(argv[1], "stream") == 0)
    {
      return cmd_stream();
    }
  if (strcmp(argv[1], "bench") == 0)
    {
      return cmd_bench(argc, argv);
    }
  if (strcmp(argv[1], "all") == 0)
    {
      return cmd_all();
    }

  print_usage();
  return 1;
}

#else

int main(int argc, char *argv[])
{
  (void)argc;
  (void)argv;
  printf("crc_test: CONFIG_OS_CRC not enabled on this board.\n");
  return 1;
}

#endif
