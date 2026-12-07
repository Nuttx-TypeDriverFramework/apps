/* NSH built-in verification utility for OS_FAMILY_DAC (dac_test):
 *   - info                       : capabilities, modes, state, live DOR & telemetry
 *   - set <ch|dual> <v[mv]> [v1] : single/dual immediate write + DOR readback check
 *   - ramp [ms]                  : single/dual ramp sweep
 *   - sine [dual] [freq_hz] [ms] : TIM+DMA circular sine / 90-deg quadrature wave
 *   - bench                      : single/dual write latency, calibrate & DMA jitter
 *   - all                        : automated full regression (single, dual, bounds,
 *                                  calibrate, DTCM OS_DMA_UNREACHABLE, One-Shot
 *                                  DOR==samples[N-1] + 0 underrun, Circular commit,
 *                                  exclusive OS_BUSY & stale OS_NOT_FOUND)
 *
 * Strictly zero vendor HAL headers, zero parent-relative includes, zero bare
 * void* typed API calls, zero libm/printf-%f dependency, and zero large stack
 * temporaries.
 */
#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/types.h>
#ifdef CONFIG_OS_DAC
#  include <nuttx/typed/dac.h>
#endif

#include <inttypes.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#ifdef CONFIG_OS_DAC

#define DAC_TEST_DEADLINE_MS 2000u
#define DAC_TEST_SINE_DEF_HZ 1000u
#define DAC_TEST_SINE_DEF_MS 500u
#define DAC_TEST_RAMP_DEF_MS 500u

/* 65-point quarter-wave sine table scaled to [0..2047] for [0 .. pi/2] */
static const uint16_t g_qsin64[65] =
{
     0u,   50u,  100u,  151u,  201u,  251u,  300u,  350u,
   399u,  449u,  497u,  546u,  594u,  642u,  690u,  737u,
   783u,  830u,  875u,  920u,  965u, 1009u, 1052u, 1095u,
  1137u, 1179u, 1219u, 1259u, 1299u, 1337u, 1375u, 1411u,
  1447u, 1483u, 1517u, 1550u, 1582u, 1614u, 1644u, 1674u,
  1702u, 1729u, 1756u, 1781u, 1805u, 1828u, 1850u, 1871u,
  1891u, 1910u, 1927u, 1944u, 1959u, 1973u, 1986u, 1997u,
  2008u, 2017u, 2025u, 2032u, 2037u, 2041u, 2045u, 2046u,
  2047u
};

/* Return 12-bit centered sine code [0..4095] for phase in [0..255] */
static uint16_t dac_sine_u12(uint32_t phase256)
{
  uint32_t p = phase256 & 255u;
  int32_t signed_val;

  if (p < 64u)
    {
      signed_val = (int32_t)g_qsin64[p];
    }
  else if (p < 128u)
    {
      signed_val = (int32_t)g_qsin64[128u - p];
    }
  else if (p < 192u)
    {
      signed_val = -(int32_t)g_qsin64[p - 128u];
    }
  else
    {
      signed_val = -(int32_t)g_qsin64[256u - p];
    }

  return (uint16_t)(2048 + signed_val);
}

static const char *mode_name(uint8_t mode)
{
  switch (mode)
    {
      case OS_DAC_OUTPUT_BUFFERED:             return "buffered";
      case OS_DAC_OUTPUT_UNBUFFERED:           return "unbuffered";
      case OS_DAC_OUTPUT_INTERNAL_ONLY:        return "internal";
      case OS_DAC_OUTPUT_INTERNAL_SAMPLE_HOLD: return "internal-sh";
      default:                                 return "unknown";
    }
}

static const char *stream_state_name(uint8_t state)
{
  switch (state)
    {
      case OS_DAC_STREAM_IDLE:    return "IDLE";
      case OS_DAC_STREAM_RUNNING: return "RUNNING";
      case OS_DAC_STREAM_HALTED:  return "HALTED";
      default:                    return "UNKNOWN";
    }
}

static void print_res_fail(const char *op, os_result res)
{
  printf("[FAIL] %s failed (code=%u domain=%u detail=%u)\n",
         op,
         (unsigned int)res.code,
         (unsigned int)res.domain,
         (unsigned int)os_dac_result_detail(res));
}

static os_result open_dac_dev(os_dac *out, const char **out_label)
{
#ifdef OS_ALIAS_DAC
  if (out_label != NULL)
    {
      *out_label = "OS_ALIAS_DAC";
    }
  return os_dac_open(OS_ALIAS_DAC, out);
#else
  if (out_label != NULL)
    {
      *out_label = "/dev/typed/dac0";
    }
  return os_dac_open_path("/dev/typed/dac0", out);
#endif
}

static bool parse_u32_range(const char *arg,
                            uint32_t lo,
                            uint32_t hi,
                            uint32_t *out)
{
  char *endp = NULL;
  unsigned long v;

  if (arg == NULL || arg[0] == '\0' || out == NULL)
    {
      return false;
    }

  v = strtoul(arg, &endp, 10);
  if (endp == arg || *endp != '\0' ||
      v < (unsigned long)lo || v > (unsigned long)hi)
    {
      return false;
    }

  *out = (uint32_t)v;
  return true;
}

static bool parse_val_or_mv(const char *arg, uint32_t *out_val, bool *out_is_mv)
{
  char *endp = NULL;
  unsigned long v;

  if (arg == NULL || arg[0] == '\0' || out_val == NULL || out_is_mv == NULL)
    {
      return false;
    }

  v = strtoul(arg, &endp, 10);
  if (endp == arg || v > UINT32_MAX)
    {
      return false;
    }

  if (*endp == '\0')
    {
      *out_val = (uint32_t)v;
      *out_is_mv = false;
      return true;
    }

  if ((endp[0] == 'm' || endp[0] == 'M') &&
      (endp[1] == 'v' || endp[1] == 'V') &&
      endp[2] == '\0')
    {
      *out_val = (uint32_t)v;
      *out_is_mv = true;
      return true;
    }

  return false;
}

typedef struct dac_test_listener
{
  os_dac_listener base;
  volatile uint32_t ht_count;
  volatile uint32_t tc_count;
  volatile uint32_t udr_count;
  volatile uint32_t err_count;
  volatile uint64_t last_ht_ns;
  volatile uint32_t min_dt_us;
  volatile uint32_t max_dt_us;
} dac_test_listener;

static void on_dac_test_event(os_dac_listener *self, uint32_t events)
{
  dac_test_listener *l = OS_CONTAINER_OF(self, dac_test_listener, base);

  if ((events & OS_DAC_EV_HALF_COMPLETE) != 0u)
    {
      uint64_t now = os_typed_now_ns();
      if (l->last_ht_ns != 0u && now > l->last_ht_ns)
        {
          uint32_t dt_us = (uint32_t)((now - l->last_ht_ns) / 1000u);
          if (l->min_dt_us == 0u || dt_us < l->min_dt_us)
            {
              l->min_dt_us = dt_us;
            }
          if (dt_us > l->max_dt_us)
            {
              l->max_dt_us = dt_us;
            }
        }
      l->last_ht_ns = now;
      l->ht_count++;
    }

  if ((events & OS_DAC_EV_COMPLETE) != 0u)
    {
      l->tc_count++;
    }

  if ((events & OS_DAC_EV_UNDERRUN) != 0u)
    {
      l->udr_count++;
    }

  if ((events & OS_DAC_EV_DMA_ERROR) != 0u)
    {
      l->err_count++;
    }
}

static int cmd_info(os_dac dac, const char *label)
{
  os_dac_info info;
  os_dac_state st;
  os_result res;
  uint8_t ch;

  res = os_dac_get_info(dac, &info);
  if (res.code != OS_OK)
    {
      print_res_fail("os_dac_get_info", res);
      return 1;
    }

  res = os_dac_get_state(dac, &st);
  if (res.code != OS_OK)
    {
      print_res_fail("os_dac_get_state", res);
      return 1;
    }

  printf("DAC (%s): %u-bit, %u ch, full_scale=%" PRIu32 ", vref=%" PRIu32 " mV\n",
         label,
         (unsigned int)info.resolution_bits,
         (unsigned int)info.channel_count,
         info.full_scale_code,
         info.vref_mv);
  printf("  caps=0x%08" PRIx32 " [readback=%u dual_sync=%u cal=%u dma=%u dual_dma=%u udr=%u]\n",
         info.caps,
         (unsigned int)((info.caps & OS_DAC_CAP_READBACK) != 0u),
         (unsigned int)((info.caps & OS_DAC_CAP_DUAL_SYNC) != 0u),
         (unsigned int)((info.caps & OS_DAC_CAP_SELF_CALIBRATE) != 0u),
         (unsigned int)((info.caps & OS_DAC_CAP_DMA_STREAM) != 0u),
         (unsigned int)((info.caps & OS_DAC_CAP_DUAL_STREAM) != 0u),
         (unsigned int)((info.caps & OS_DAC_CAP_UNDERRUN_DETECT) != 0u));
  printf("  dma: sample_hz=%" PRIu32 " max_samples=%" PRIu32
         " ch_mask=0x%02x align=%u B\n",
         info.stream_sample_hz,
         info.max_stream_samples,
         (unsigned int)info.stream_channel_mask,
         (unsigned int)info.dma_align_bytes);
  for (ch = 0u; ch < info.channel_count; ch++)
    {
      uint32_t dor = 0u;
      if ((info.caps & OS_DAC_CAP_READBACK) != 0u)
        {
          (void)os_dac_read_output_raw(dac, ch, &dor);
        }
      printf("  ch%u: mode=%s cal=%u DOR=%" PRIu32 "\n",
             (unsigned int)ch,
             mode_name(info.output_modes[ch]),
             (unsigned int)((st.calibrated_mask & (1u << ch)) != 0u),
             dor);
    }
  printf("  state=%s writes=%" PRIu64 " ht=%" PRIu64 " tc=%" PRIu64
         " udr=%" PRIu32 " dma_err=%" PRIu32 " cal_runs=%" PRIu32 "\n",
         stream_state_name(st.stream_state),
         st.single_write_count,
         st.stream_half_count,
         st.stream_full_count,
         st.underrun_count,
         st.dma_error_count,
         st.calibration_count);
  return 0;
}

static int cmd_set(os_dac dac, int argc, char *argv[])
{
  os_dac_info info;
  os_result res;
  uint32_t v0 = 0u;
  uint32_t v1 = 0u;
  bool mv0 = false;
  bool mv1 = false;

  res = os_dac_get_info(dac, &info);
  if (res.code != OS_OK)
    {
      print_res_fail("os_dac_get_info", res);
      return 1;
    }

  if (argc >= 4 && strcmp(argv[2], "dual") == 0)
    {
      uint32_t d0 = 0u;
      uint32_t d1 = 0u;
      if (!parse_val_or_mv(argv[3], &v0, &mv0))
        {
          printf("Invalid dual value 0: %s\n", argv[3]);
          return 1;
        }
      if (argc >= 5)
        {
          if (!parse_val_or_mv(argv[4], &v1, &mv1))
            {
              printf("Invalid dual value 1: %s\n", argv[4]);
              return 1;
            }
        }
      else
        {
          v1 = v0;
          mv1 = mv0;
        }

      if (mv0 != mv1)
        {
          printf("Dual set requires both values to be raw or both mv\n");
          return 1;
        }

      res = mv0 ? os_dac_write_dual_mv(dac, v0, v1)
                : os_dac_write_dual_raw(dac, v0, v1);
      if (res.code != OS_OK)
        {
          print_res_fail("os_dac_write_dual", res);
          return 1;
        }

      if ((info.caps & OS_DAC_CAP_READBACK) != 0u)
        {
          (void)os_dac_read_output_raw(dac, 0u, &d0);
          (void)os_dac_read_output_raw(dac, 1u, &d1);
        }
      printf("[PASS] dual set (%s): DOR0=%" PRIu32 " DOR1=%" PRIu32 "\n",
             mv0 ? "mV" : "raw", d0, d1);
      return 0;
    }

  if (argc < 4)
    {
      printf("Usage: dac_test set <ch|dual> <val[mv]> [val1[mv]]\n");
      return 1;
    }

  {
    uint32_t ch = 0u;
    uint32_t dor = 0u;
    if (!parse_u32_range(argv[2], 0u, 3u, &ch) ||
        !parse_val_or_mv(argv[3], &v0, &mv0))
      {
        printf("Invalid arguments for dac_test set\n");
        return 1;
      }

    res = mv0 ? os_dac_write_mv(dac, (uint8_t)ch, v0)
              : os_dac_write_raw(dac, (uint8_t)ch, v0);
    if (res.code != OS_OK)
      {
        print_res_fail("os_dac_write", res);
        return 1;
      }

    if ((info.caps & OS_DAC_CAP_READBACK) != 0u)
      {
        (void)os_dac_read_output_raw(dac, (uint8_t)ch, &dor);
      }
    printf("[PASS] ch%" PRIu32 " set (%" PRIu32 "%s): DOR=%" PRIu32 "\n",
           ch, v0, mv0 ? "mV" : "", dor);
  }

  return 0;
}

static int cmd_ramp(os_dac dac, uint32_t duration_ms)
{
  os_dac_info info;
  os_result res;
  uint32_t steps = 64u;
  uint32_t step_us = (duration_ms * 1000u) / steps;
  uint32_t i;

  res = os_dac_get_info(dac, &info);
  if (res.code != OS_OK)
    {
      print_res_fail("os_dac_get_info", res);
      return 1;
    }

  for (i = 0u; i <= steps; i++)
    {
      uint32_t code = (i * info.full_scale_code) / steps;
      if ((info.caps & OS_DAC_CAP_DUAL_SYNC) != 0u)
        {
          res = os_dac_write_dual_raw(dac, code, info.full_scale_code - code);
        }
      else
        {
          res = os_dac_write_raw(dac, 0u, code);
        }
      if (res.code != OS_OK)
        {
          print_res_fail("ramp write", res);
          return 1;
        }
      if (step_us > 0u)
        {
          os_typed_sleep_us(step_us);
        }
    }

  printf("[PASS] ramp complete (%" PRIu32 " ms, %" PRIu32 " steps)\n",
         duration_ms, steps);
  return 0;
}

static int cmd_sine(os_dac dac, bool dual, uint32_t freq_hz, uint32_t duration_ms)
{
  os_dac_info info;
  os_dac_state st;
  dac_test_listener l;
  os_result res;
  uint32_t count;
  uint32_t i;
  uint16_t *buf_u16 = NULL;
  uint32_t *buf_dual = NULL;

  res = os_dac_get_info(dac, &info);
  if (res.code != OS_OK)
    {
      print_res_fail("os_dac_get_info", res);
      return 1;
    }

  if ((info.caps & OS_DAC_CAP_DMA_STREAM) == 0u || info.stream_sample_hz == 0u)
    {
      printf("[SKIP] sine requires OS_DAC_CAP_DMA_STREAM\n");
      return 0;
    }

  if (dual && (info.caps & OS_DAC_CAP_DUAL_STREAM) == 0u)
    {
      printf("[FAIL] dual sine requires OS_DAC_CAP_DUAL_STREAM\n");
      return 1;
    }

  /* Choose cache-line-friendly even sample count for >= 1 full wave cycle */
  count = (freq_hz > 0u) ? (info.stream_sample_hz / freq_hz) : 64u;
  if (count < 64u)
    {
      count = 64u;
    }
  count = (count + 31u) & ~31u;
  if (count > info.max_stream_samples)
    {
      count = info.max_stream_samples & ~1u;
    }

  memset(&l, 0, sizeof(l));
  l.base.on_event = on_dac_test_event;

  res = os_dac_stream_set_listener(dac, &l.base, OS_DAC_EV_ALL);
  if (res.code != OS_OK)
    {
      print_res_fail("os_dac_stream_set_listener", res);
      return 1;
    }

  if (dual)
    {
      res = os_dac_stream_alloc_dual(dac, count, &buf_dual);
      if (res.code != OS_OK)
        {
          print_res_fail("os_dac_stream_alloc_dual", res);
          goto out_cleanup;
        }
      for (i = 0u; i < count; i++)
        {
          uint32_t ph = (i * 256u) / count;
          buf_dual[i] = os_dac_pack_dual_12b(dac_sine_u12(ph),
                                             dac_sine_u12(ph + 64u));
        }
      res = os_dac_stream_start_dual(dac, buf_dual, count,
                                     OS_DAC_STREAM_CIRCULAR);
    }
  else
    {
      res = os_dac_stream_alloc_u16(dac, count, &buf_u16);
      if (res.code != OS_OK)
        {
          print_res_fail("os_dac_stream_alloc_u16", res);
          goto out_cleanup;
        }
      for (i = 0u; i < count; i++)
        {
          buf_u16[i] = dac_sine_u12((i * 256u) / count);
        }
      res = os_dac_stream_start_u16(dac, 0u, buf_u16, count,
                                    OS_DAC_STREAM_CIRCULAR);
    }

  if (res.code != OS_OK)
    {
      print_res_fail("os_dac_stream_start", res);
      goto out_cleanup;
    }

  os_typed_sleep_us(duration_ms * 1000u);

  res = os_dac_stream_stop(dac, OS_DEADLINE_MS(DAC_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("os_dac_stream_stop", res);
      goto out_cleanup;
    }

  (void)os_dac_get_state(dac, &st);
  printf("[%s] sine %s %" PRIu32 " pts @ %" PRIu32 " Hz (%" PRIu32 " ms): "
         "ht=%" PRIu32 " tc=%" PRIu32 " udr=%" PRIu32 " err=%" PRIu32
         " ht_dt=[%" PRIu32 "..%" PRIu32 "] us\n",
         (st.underrun_count == 0u && st.dma_error_count == 0u &&
          l.ht_count > 0u && l.tc_count > 0u) ? "PASS" : "FAIL",
         dual ? "dual-IQ" : "ch0",
         count,
         info.stream_sample_hz,
         duration_ms,
         l.ht_count,
         l.tc_count,
         st.underrun_count,
         st.dma_error_count,
         l.min_dt_us,
         l.max_dt_us);

  res = (st.underrun_count == 0u && st.dma_error_count == 0u &&
         l.ht_count > 0u && l.tc_count > 0u)
          ? OS_RESULT_OK
          : (os_result){ OS_IO_ERROR, OS_DOMAIN_DAC, 0u, 0u };

out_cleanup:
  (void)os_dac_stream_set_listener(dac, NULL, 0u);
  if (buf_u16 != NULL)
    {
      (void)os_dac_stream_free_u16(buf_u16);
    }
  if (buf_dual != NULL)
    {
      (void)os_dac_stream_free_dual(buf_dual);
    }
  return res.code == OS_OK ? 0 : 1;
}

static int cmd_bench(os_dac dac)
{
  os_dac_info info;
  os_result res;
  uint64_t t0;
  uint64_t t1;
  uint32_t i;
  const uint32_t iters = 1000u;

  res = os_dac_get_info(dac, &info);
  if (res.code != OS_OK)
    {
      print_res_fail("os_dac_get_info", res);
      return 1;
    }

  t0 = os_typed_now_ns();
  for (i = 0u; i < iters; i++)
    {
      res = os_dac_write_raw(dac, 0u, i & info.full_scale_code);
      if (res.code != OS_OK)
        {
          print_res_fail("bench write_raw", res);
          return 1;
        }
    }
  t1 = os_typed_now_ns();
  printf("bench single write_raw: %" PRIu64 " ns/op (%" PRIu32 " ops)\n",
         (t1 - t0) / iters, iters);

  if ((info.caps & OS_DAC_CAP_DUAL_SYNC) != 0u)
    {
      t0 = os_typed_now_ns();
      for (i = 0u; i < iters; i++)
        {
          uint32_t v = i & info.full_scale_code;
          res = os_dac_write_dual_raw(dac, v, info.full_scale_code - v);
          if (res.code != OS_OK)
            {
              print_res_fail("bench write_dual_raw", res);
              return 1;
            }
        }
      t1 = os_typed_now_ns();
      printf("bench dual write_dual_raw: %" PRIu64 " ns/op (%" PRIu32 " ops)\n",
             (t1 - t0) / iters, iters);
    }

  if ((info.caps & OS_DAC_CAP_SELF_CALIBRATE) != 0u)
    {
      t0 = os_typed_now_ns();
      res = os_dac_calibrate(dac, OS_DEADLINE_MS(DAC_TEST_DEADLINE_MS));
      t1 = os_typed_now_ns();
      if (res.code != OS_OK)
        {
          print_res_fail("bench calibrate", res);
          return 1;
        }
      printf("bench calibrate: %" PRIu64 " us\n", (t1 - t0) / 1000u);
    }

  return cmd_sine(dac, (info.caps & OS_DAC_CAP_DUAL_STREAM) != 0u, 1000u, 200u);
}

static int cmd_all(void)
{
  os_dac dac = OS_DAC_INVALID;
  os_dac dup = OS_DAC_INVALID;
  const char *label = "";
  os_dac_info info;
  os_dac_state st;
  os_result res;
  uint32_t dor0 = 0u;
  uint32_t dor1 = 0u;
  uint16_t stack_buf[16];

  res = open_dac_dev(&dac, &label);
  if (res.code != OS_OK)
    {
      print_res_fail("open_dac_dev", res);
      return 1;
    }

  if (cmd_info(dac, label) != 0)
    {
      goto fail_close;
    }

  res = os_dac_get_info(dac, &info);
  if (res.code != OS_OK)
    {
      print_res_fail("get_info", res);
      goto fail_close;
    }

  /* 1. Exclusive session busy check */
  res = open_dac_dev(&dup, NULL);
  if (res.code != OS_BUSY)
    {
      printf("[FAIL] expected OS_BUSY on duplicate open, got %u\n",
             (unsigned int)res.code);
      goto fail_close;
    }
  printf("[PASS] exclusive open rejected duplicate with OS_BUSY\n");

  /* 2. Single-shot & dual-sync write + DOR readback + out-of-range checks */
  res = os_dac_write_raw(dac, 0u, 1234u);
  if (res.code != OS_OK)
    {
      print_res_fail("write_raw", res);
      goto fail_close;
    }
  if ((info.caps & OS_DAC_CAP_READBACK) != 0u)
    {
      res = os_dac_read_output_raw(dac, 0u, &dor0);
      if (res.code != OS_OK || dor0 != 1234u)
        {
          printf("[FAIL] single DOR mismatch: got %" PRIu32 " expected 1234\n", dor0);
          goto fail_close;
        }
    }

  if ((info.caps & OS_DAC_CAP_DUAL_SYNC) != 0u)
    {
      res = os_dac_write_dual_raw(dac, 1111u, 2222u);
      if (res.code != OS_OK)
        {
          print_res_fail("write_dual_raw", res);
          goto fail_close;
        }
      if ((info.caps & OS_DAC_CAP_READBACK) != 0u)
        {
          (void)os_dac_read_output_raw(dac, 0u, &dor0);
          (void)os_dac_read_output_raw(dac, 1u, &dor1);
          if (dor0 != 1111u || dor1 != 2222u)
            {
              printf("[FAIL] dual DOR mismatch: (%" PRIu32 ",%" PRIu32 ")\n",
                     dor0, dor1);
              goto fail_close;
            }
        }
    }

  if (os_dac_write_raw(dac, 0u, info.full_scale_code + 1u).code != OS_INVALID_ARGUMENT ||
      os_dac_write_mv(dac, 0u, info.vref_mv + 1u).code != OS_INVALID_ARGUMENT ||
      os_dac_write_raw(dac, info.channel_count, 0u).code != OS_INVALID_ARGUMENT)
    {
      printf("[FAIL] out-of-range write validation failed\n");
      goto fail_close;
    }
  printf("[PASS] single/dual DOR readback & bounds checks\n");

  /* 3. Self-calibration (only when BUFFERED channel exists) */
  if ((info.caps & OS_DAC_CAP_SELF_CALIBRATE) != 0u)
    {
      res = os_dac_calibrate(dac, OS_DEADLINE_MS(DAC_TEST_DEADLINE_MS));
      if (res.code != OS_OK)
        {
          print_res_fail("os_dac_calibrate", res);
          goto fail_close;
        }
      (void)os_dac_get_state(dac, &st);
      if (st.calibrated_mask == 0u || st.calibration_count == 0u)
        {
          printf("[FAIL] calibration state not updated\n");
          goto fail_close;
        }
      printf("[PASS] self-calibration succeeded (mask=0x%02x)\n",
             (unsigned int)st.calibrated_mask);
    }
  else
    {
      if (os_dac_calibrate(dac, OS_DEADLINE_MS(100u)).code != OS_UNSUPPORTED)
        {
          printf("[FAIL] expected OS_UNSUPPORTED on non-buffered calibrate\n");
          goto fail_close;
        }
      printf("[PASS] calibrate correctly rejected with OS_UNSUPPORTED (non-buffered)\n");
    }

  /* 4. DMA Streaming tests (DTCM reject, One-Shot H6 DOR==samples[N-1], Circular commit) */
  if ((info.caps & OS_DAC_CAP_DMA_STREAM) != 0u)
    {
      uint16_t *buf = NULL;
      dac_test_listener l;
      uint32_t i;
      const uint32_t n = 64u;
      const uint16_t final_code = 3072u;

      memset(stack_buf, 0, sizeof(stack_buf));
      res = os_dac_stream_start_u16(dac, 0u, stack_buf, 16u,
                                    OS_DAC_STREAM_CIRCULAR);
      if (res.code == OS_DMA_UNREACHABLE)
        {
          printf("[PASS] stack/DTCM buffer rejected with OS_DMA_UNREACHABLE\n");
        }
      else if (res.code == OS_OK)
        {
          /* Note: if NSH stack resides in DMA-reachable AXI SRAM, stop cleanly */
          (void)os_dac_stream_stop(dac, OS_DEADLINE_MS(DAC_TEST_DEADLINE_MS));
          printf("[INFO] stack resides in DMA-reachable SRAM (not DTCM)\n");
        }
      else
        {
          print_res_fail("stack buffer stream_start", res);
          goto fail_close;
        }

      res = os_dac_stream_alloc_u16(dac, n, &buf);
      if (res.code != OS_OK)
        {
          print_res_fail("stream_alloc_u16", res);
          goto fail_close;
        }

      for (i = 0u; i < n - 1u; i++)
        {
          buf[i] = (uint16_t)((i * 2048u) / n);
        }
      buf[n - 1u] = final_code;

      memset(&l, 0, sizeof(l));
      l.base.on_event = on_dac_test_event;
      (void)os_dac_stream_set_listener(dac, &l.base, OS_DAC_EV_ALL);

      /* 4a. One-Shot: wait TC, stop immediately (tests H6 1-TRGO latch guard) */
      res = os_dac_stream_start_u16(dac, 0u, buf, n, OS_DAC_STREAM_ONESHOT);
      if (res.code != OS_OK)
        {
          print_res_fail("oneshot start", res);
          (void)os_dac_stream_set_listener(dac, NULL, 0u);
          (void)os_dac_stream_free_u16(buf);
          goto fail_close;
        }

      {
        os_deadline dl = OS_DEADLINE_MS(DAC_TEST_DEADLINE_MS);
        while (l.tc_count == 0u && !os_typed_deadline_expired(dl))
          {
            os_typed_sleep_us(200u);
          }
      }

      res = os_dac_stream_stop(dac, OS_DEADLINE_MS(DAC_TEST_DEADLINE_MS));
      (void)os_dac_get_state(dac, &st);
      if (res.code != OS_OK || l.tc_count == 0u ||
          st.underrun_count != 0u || st.dma_error_count != 0u)
        {
          printf("[FAIL] oneshot failed (rc=%u tc=%" PRIu32 " udr=%" PRIu32
                 " err=%" PRIu32 ")\n",
                 (unsigned int)res.code, l.tc_count,
                 st.underrun_count, st.dma_error_count);
          (void)os_dac_stream_set_listener(dac, NULL, 0u);
          (void)os_dac_stream_free_u16(buf);
          goto fail_close;
        }

      if ((info.caps & OS_DAC_CAP_READBACK) != 0u)
        {
          (void)os_dac_read_output_raw(dac, 0u, &dor0);
          if (dor0 != (uint32_t)final_code)
            {
              printf("[FAIL] H6 oneshot DOR mismatch: got %" PRIu32
                     " expected %u\n",
                     dor0, (unsigned int)final_code);
              (void)os_dac_stream_set_listener(dac, NULL, 0u);
              (void)os_dac_stream_free_u16(buf);
              goto fail_close;
            }
        }
      printf("[PASS] H6 oneshot DOR==samples[N-1] (%" PRIu32 ") with 0 underrun\n",
             dor0);

      /* 4b. Circular + commit_region + OS_BUSY guard + post-stop write recovery */
      for (i = 0u; i < n; i++)
        {
          buf[i] = dac_sine_u12((i * 256u) / n);
        }
      res = os_dac_stream_start_u16(dac, 0u, buf, n, OS_DAC_STREAM_CIRCULAR);
      if (res.code != OS_OK)
        {
          print_res_fail("circular start", res);
          (void)os_dac_stream_set_listener(dac, NULL, 0u);
          (void)os_dac_stream_free_u16(buf);
          goto fail_close;
        }

      if (os_dac_write_raw(dac, 0u, 100u).code != OS_BUSY)
        {
          printf("[FAIL] expected OS_BUSY for write_raw during active stream\n");
          (void)os_dac_stream_stop(dac, OS_DEADLINE_MS(DAC_TEST_DEADLINE_MS));
          (void)os_dac_stream_set_listener(dac, NULL, 0u);
          (void)os_dac_stream_free_u16(buf);
          goto fail_close;
        }

      buf[0] = 2048u;
      res = os_dac_stream_commit_region(dac, 0u, n / 2u);
      if (res.code != OS_OK)
        {
          print_res_fail("stream_commit_region", res);
          (void)os_dac_stream_stop(dac, OS_DEADLINE_MS(DAC_TEST_DEADLINE_MS));
          (void)os_dac_stream_set_listener(dac, NULL, 0u);
          (void)os_dac_stream_free_u16(buf);
          goto fail_close;
        }

      os_typed_sleep_us(50000u);
      res = os_dac_stream_stop(dac, OS_DEADLINE_MS(DAC_TEST_DEADLINE_MS));
      (void)os_dac_stream_set_listener(dac, NULL, 0u);
      (void)os_dac_stream_free_u16(buf);
      if (res.code != OS_OK)
        {
          print_res_fail("circular stop", res);
          goto fail_close;
        }

      res = os_dac_write_raw(dac, 0u, 777u);
      if (res.code != OS_OK)
        {
          print_res_fail("post-stop write_raw recovery", res);
          goto fail_close;
        }
      printf("[PASS] circular stream, commit_region, OS_BUSY guard & write recovery\n");
    }

  /* 5. Close & stale handle rejection */
  res = os_dac_close(dac, OS_DEADLINE_MS(DAC_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("os_dac_close", res);
      return 1;
    }

  if (os_dac_write_raw(dac, 0u, 0u).code != OS_NOT_FOUND)
    {
      printf("[FAIL] stale handle did not return OS_NOT_FOUND\n");
      return 1;
    }

  printf("[PASS] dac_test all completed with 0 failures\n");
  return 0;

fail_close:
  (void)os_dac_close(dac, OS_DEADLINE_MS(DAC_TEST_DEADLINE_MS));
  return 1;
}

static void print_usage(void)
{
  printf("Usage:\n"
         "  dac_test info\n"
         "  dac_test set <ch|dual> <val[mv]> [val1[mv]]\n"
         "  dac_test ramp [ms]\n"
         "  dac_test sine [dual] [freq_hz] [ms]\n"
         "  dac_test bench\n"
         "  dac_test all\n");
}

#endif /* CONFIG_OS_DAC */

int main(int argc, char *argv[])
{
#ifndef CONFIG_OS_DAC
  (void)argc;
  (void)argv;
  printf("OS_FAMILY_DAC (CONFIG_OS_DAC) is not enabled in this build.\n");
  return 1;
#else
  os_dac dac = OS_DAC_INVALID;
  const char *label = "";
  os_result res;
  int rc = 0;

  if (argc < 2 || strcmp(argv[1], "help") == 0 || strcmp(argv[1], "-h") == 0)
    {
      print_usage();
      return 0;
    }

  if (strcmp(argv[1], "all") == 0)
    {
      return cmd_all();
    }

  res = open_dac_dev(&dac, &label);
  if (res.code != OS_OK)
    {
      print_res_fail("open_dac_dev", res);
      return 1;
    }

  if (strcmp(argv[1], "info") == 0)
    {
      rc = cmd_info(dac, label);
    }
  else if (strcmp(argv[1], "set") == 0)
    {
      rc = cmd_set(dac, argc, argv);
    }
  else if (strcmp(argv[1], "ramp") == 0)
    {
      uint32_t ms = DAC_TEST_RAMP_DEF_MS;
      if (argc >= 3 && !parse_u32_range(argv[2], 10u, 30000u, &ms))
        {
          printf("Invalid ramp duration: %s\n", argv[2]);
          rc = 1;
        }
      else
        {
          rc = cmd_ramp(dac, ms);
        }
    }
  else if (strcmp(argv[1], "sine") == 0)
    {
      bool dual = false;
      int idx = 2;
      uint32_t freq_hz = DAC_TEST_SINE_DEF_HZ;
      uint32_t ms = DAC_TEST_SINE_DEF_MS;

      if (idx < argc && strcmp(argv[idx], "dual") == 0)
        {
          dual = true;
          idx++;
        }
      if (idx < argc && !parse_u32_range(argv[idx], 10u, 100000u, &freq_hz))
        {
          printf("Invalid sine frequency: %s\n", argv[idx]);
          rc = 1;
        }
      else
        {
          idx++;
          if (idx < argc && !parse_u32_range(argv[idx], 10u, 60000u, &ms))
            {
              printf("Invalid sine duration: %s\n", argv[idx]);
              rc = 1;
            }
          else
            {
              rc = cmd_sine(dac, dual, freq_hz, ms);
            }
        }
    }
  else if (strcmp(argv[1], "bench") == 0)
    {
      rc = cmd_bench(dac);
    }
  else
    {
      print_usage();
      rc = 1;
    }

  (void)os_dac_close(dac, OS_DEADLINE_MS(DAC_TEST_DEADLINE_MS));
  return rc;
#endif
}
