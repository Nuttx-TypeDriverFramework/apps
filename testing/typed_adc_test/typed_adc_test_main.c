/* NSH built-in board verification utility for OS_FAMILY_ADC & OS_FAMILY_ADC_STREAM:
 *   - info               : inspect static info & runtime state of board ADC devices
 *   - internal           : read VREFINT -> calibrated VDDA, TempSensor (mC), VBAT/4
 *   - read <alias|path>  : read single/group raw code & microvolts
 *   - stream [frames]    : capture continuous TIM+DMA waveform frames & check zero overrun
 *
 * Strictly zero vendor HAL headers, zero parent-relative includes, zero bare
 * void* interfaces, zero floating point, and zero large stack buffers.
 */
#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/adc.h>
#include <nuttx/typed/adc_stream.h>
#include <nuttx/typed/dma.h>
#include <nuttx/typed/types.h>

#include <inttypes.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#define ADC_TEST_MAX_GROUP_CH     16u
#define ADC_TEST_STREAM_CHUNK     512u
#define ADC_TEST_DEFAULT_FRAMES   1024u

#ifdef CONFIG_OS_ADC
typedef struct adc_named_alias
{
  const char         *label;
  const os_adc_alias *alias;
} adc_named_alias;

static const adc_named_alias g_board_adcs[] =
{
#ifdef OS_ALIAS_VREFINT
  { "vrefint", OS_ALIAS_VREFINT },
#endif
#ifdef OS_ALIAS_CHIP_TEMP
  { "chip_temp", OS_ALIAS_CHIP_TEMP },
#endif
#ifdef OS_ALIAS_VBAT_DIV4
  { "vbat_div4", OS_ALIAS_VBAT_DIV4 },
#endif
  { NULL, NULL }
};
#endif /* CONFIG_OS_ADC */

#ifdef CONFIG_OS_ADC_STREAM
static uint16_t g_stream_chunk[ADC_TEST_STREAM_CHUNK];
static uint32_t g_ch_min[ADC_TEST_MAX_GROUP_CH];
static uint32_t g_ch_max[ADC_TEST_MAX_GROUP_CH];
static uint64_t g_ch_sum[ADC_TEST_MAX_GROUP_CH];
#endif

#if defined(CONFIG_OS_ADC) || defined(CONFIG_OS_ADC_STREAM)
static const char *input_mode_label(os_adc_input_mode mode)
{
  return mode == OS_ADC_INPUT_DIFFERENTIAL ? "DIFF" : "SINGLE";
}
#endif

#ifdef CONFIG_OS_ADC
static const char *internal_kind_label(os_adc_internal_kind kind)
{
  switch (kind)
    {
      case OS_ADC_INTERNAL_VREFINT:     return "VREFINT";
      case OS_ADC_INTERNAL_TEMP_SENSOR: return "TEMP";
      case OS_ADC_INTERNAL_VBAT_DIV4:   return "VBAT/4";
      default:                          return "EXT";
    }
}
#endif

static void print_usage(void)
{
  printf("Usage:\n");
  printf("  typed_adc_test info\n");
  printf("  typed_adc_test internal\n");
  printf("  typed_adc_test read <alias|path>\n");
  printf("  typed_adc_test stream [frames]\n");
}

#if defined(CONFIG_OS_ADC) || \
    (defined(CONFIG_OS_ADC_STREAM) && defined(OS_ALIAS_WAVE_IN))
static void print_uv_as_mv(int32_t uv)
{
  int32_t abs_uv;

  if (uv < 0)
    {
      printf("-");
      abs_uv = -uv;
    }
  else
    {
      abs_uv = uv;
    }

  printf("%" PRId32 ".%03" PRId32 " mV", abs_uv / 1000, abs_uv % 1000);
}
#endif

#if defined(CONFIG_OS_ADC) && defined(OS_ALIAS_VREFINT) && \
    defined(OS_ALIAS_CHIP_TEMP) && defined(OS_ALIAS_VBAT_DIV4)
static void print_mc_as_degc(int32_t mc)
{
  int32_t abs_mc;

  if (mc < 0)
    {
      printf("-");
      abs_mc = -mc;
    }
  else
    {
      abs_mc = mc;
    }

  printf("%" PRId32 ".%03" PRId32 " C", abs_mc / 1000, abs_mc % 1000);
}
#endif

static int cmd_info(void)
{
  int found = 0;

#ifdef CONFIG_OS_ADC
  size_t i;

  printf("=== OS_FAMILY_ADC (On-Demand Channels) ===\n");
  printf("%-12s %-4s %-4s %-6s %-8s %-8s %-8s %-3s\n",
         "ALIAS", "BITS", "CH", "MODE", "KIND", "FS_CODE", "VREF_MV", "CAL");

  for (i = 0u; g_board_adcs[i].label != NULL; i++)
    {
      os_adc h = OS_ADC_INVALID;
      os_adc_info info;
      os_adc_state st;
      os_result rc;

      rc = os_adc_open(g_board_adcs[i].alias, &h);
      if (rc.code == OS_NOT_FOUND)
        {
          printf("%-12s <not present on this DTB>\n", g_board_adcs[i].label);
          continue;
        }
      if (rc.code != OS_OK)
        {
          printf("%-12s [FAIL] open err=%u\n",
                 g_board_adcs[i].label, (unsigned)rc.code);
          continue;
        }

      found++;
      rc = os_adc_get_info(h, &info);
      if (rc.code == OS_OK)
        {
          rc = os_adc_get_state(h, &st);
        }

      if (rc.code == OS_OK)
        {
          printf("%-12s %-4u %-4u %-6s %-8s %-8" PRIu32 " %-8" PRIu32 " %-3s\n",
                 g_board_adcs[i].label,
                 (unsigned)info.resolution_bits,
                 (unsigned)info.group_channel_count,
                 input_mode_label(info.input_mode),
                 internal_kind_label(info.internal_kind),
                 info.full_scale_code,
                 info.vref_uv / 1000u,
                 st.calibrated ? "YES" : "NO");
        }
      else
        {
          printf("%-12s [FAIL] query err=%u\n",
                 g_board_adcs[i].label, (unsigned)rc.code);
        }

      (void)os_adc_close(h, OS_DEADLINE_MS(50));
    }
#endif

#if defined(CONFIG_OS_ADC_STREAM) && defined(OS_ALIAS_WAVE_IN)
  {
    os_adc_stream sh = OS_ADC_STREAM_INVALID;
    os_adc_stream_info sinfo;
    os_adc_stream_state sst;
    os_result rc;

    printf("\n=== OS_FAMILY_ADC_STREAM (Continuous Waveform) ===\n");
    printf("%-12s %-4s %-4s %-6s %-10s %-8s %-8s %-3s\n",
           "ALIAS", "BITS", "CH", "MODE", "SAMPLE_HZ", "RING_FR", "VREF_MV", "CAL");

    rc = os_adc_stream_open(OS_ALIAS_WAVE_IN, &sh);
    if (rc.code == OS_NOT_FOUND)
      {
        printf("%-12s <not present on this DTB>\n", "wave_in");
      }
    else if (rc.code != OS_OK)
      {
        printf("%-12s [FAIL] open err=%u\n", "wave_in", (unsigned)rc.code);
      }
    else
      {
        found++;
        rc = os_adc_stream_get_info(sh, &sinfo);
        if (rc.code == OS_OK)
          {
            rc = os_adc_stream_get_state(sh, &sst);
          }

        if (rc.code == OS_OK)
          {
            printf("%-12s %-4u %-4u %-6s %-10" PRIu32 " %-8" PRIu32 " %-8" PRIu32 " %-3s\n",
                   "wave_in",
                   (unsigned)sinfo.resolution_bits,
                   (unsigned)sinfo.channel_count,
                   input_mode_label(sinfo.input_mode),
                   sinfo.actual_sample_hz,
                   sinfo.ring_frames,
                   sinfo.vref_uv / 1000u,
                   sst.calibrated ? "YES" : "NO");
          }
        else
          {
            printf("%-12s [FAIL] query err=%u\n", "wave_in", (unsigned)rc.code);
          }

        (void)os_adc_stream_close(sh, OS_DEADLINE_MS(50));
      }
  }
#endif

  if (found == 0)
    {
      printf("[WARN] No typed ADC or ADC_STREAM aliases available on this DTB.\n");
      return 1;
    }

#ifdef CONFIG_OS_DMA
  {
    uint32_t heap_count = os_dma_heap_count();
    uint32_t hi;

    printf("\n=== OS_DMA Independent Domain Heaps (%" PRIu32 ") ===\n",
           heap_count);
    printf("%-12s %-10s %-8s %-8s %-8s %-8s %-6s %-10s\n",
           "WINDOW", "BASE", "TOTAL", "USED", "FREE", "LARGEST",
           "ALLOCS", "MASTERS");
    for (hi = 0u; hi < heap_count; hi++)
      {
        os_dma_heap_info hinfo;
        char hname[64];
        if (os_dma_get_heap_info(hi, &hinfo, hname, sizeof(hname)).code == OS_OK)
          {
            printf("%-12s 0x%08" PRIxPTR " %-8zu %-8zu %-8zu %-8zu %-6" PRIu32
                   " 0x%08" PRIx64 "\n",
                   hinfo.window_name != NULL ? hinfo.window_name : "<unnamed>",
                   hinfo.cpu_base,
                   hinfo.total_bytes,
                   hinfo.used_bytes,
                   hinfo.free_bytes,
                   hinfo.largest_free_bytes,
                   hinfo.alloc_count,
                   hinfo.master_mask);
          }
      }
  }
#endif

  return 0;
}

#if defined(CONFIG_OS_ADC)
static int32_t adc_raw_to_uv(int32_t raw,
                             uint32_t full_scale_code,
                             uint32_t vref_uv,
                             os_adc_input_mode input_mode)
{
  int64_t num;
  int64_t den;

  if (full_scale_code == 0u || vref_uv == 0u)
    {
      return 0;
    }

  if (input_mode == OS_ADC_INPUT_DIFFERENTIAL)
    {
      den = (int64_t)((full_scale_code + 1u) / 2u);
      if (den == 0)
        {
          return 0;
        }
      num = (int64_t)raw * (int64_t)vref_uv;
      return (int32_t)(num >= 0 ? (num + den / 2) / den
                                : (num - den / 2) / den);
    }

  den = (int64_t)full_scale_code;
  num = (int64_t)raw * (int64_t)vref_uv;
  return (int32_t)(num >= 0 ? (num + den / 2) / den
                            : (num - den / 2) / den);
}
#endif

static int cmd_internal(void)
{
#if defined(CONFIG_OS_ADC) && defined(OS_ALIAS_VREFINT) && \
    defined(OS_ALIAS_CHIP_TEMP) && defined(OS_ALIAS_VBAT_DIV4)
  os_adc h_vref = OS_ADC_INVALID;
  os_adc h_temp = OS_ADC_INVALID;
  os_adc h_vbat = OS_ADC_INVALID;
  os_adc_info vbat_info;
  uint32_t vref_uv = 3300000u;
  int32_t temp_mc = 0;
  int32_t vbat_raw = 0;
  int32_t vbat_div4_uv = 0;
  int32_t vbat_uv = 0;
  os_result rc;
  int ret = 0;

  rc = os_adc_open(OS_ALIAS_VREFINT, &h_vref);
  if (rc.code != OS_OK)
    {
      printf("[FAIL] open vrefint err=%u\n", (unsigned)rc.code);
      return 1;
    }

  /* Single calibrated VREFINT sample -> actual VDDA/VREF+ in uV */
  rc = os_adc_read_vref_uv(h_vref, &vref_uv, OS_DEADLINE_MS(100));
  if (rc.code != OS_OK)
    {
      printf("[FAIL] read vrefint err=%u\n", (unsigned)rc.code);
      ret = 1;
    }
  else
    {
      printf("VREFINT : measured VREF+ = ");
      print_uv_as_mv((int32_t)vref_uv);
      printf(" (%" PRIu32 " uV)\n", vref_uv);
      if (vref_uv < 2800000u || vref_uv > 3600000u)
        {
          printf("[WARN] measured VREF+ outside expected 2.8V..3.6V range\n");
          ret = 1;
        }
    }

  rc = os_adc_open(OS_ALIAS_CHIP_TEMP, &h_temp);
  if (rc.code != OS_OK)
    {
      printf("[FAIL] open chip_temp err=%u\n", (unsigned)rc.code);
      ret = 1;
    }
  else
    {
      rc = os_adc_read_temp_mc(h_temp, vref_uv, &temp_mc, OS_DEADLINE_MS(100));
      if (rc.code != OS_OK)
        {
          printf("[FAIL] read chip_temp err=%u\n", (unsigned)rc.code);
          ret = 1;
        }
      else
        {
          printf("TEMP    : junction = ");
          print_mc_as_degc(temp_mc);
          printf(" (%" PRId32 " mC)\n", temp_mc);
          if (temp_mc < -20000 || temp_mc > 125000)
            {
              printf("[WARN] junction temperature outside expected -20..125 C range\n");
              ret = 1;
            }
        }
      (void)os_adc_close(h_temp, OS_DEADLINE_MS(50));
    }

  rc = os_adc_open(OS_ALIAS_VBAT_DIV4, &h_vbat);
  if (rc.code != OS_OK)
    {
      printf("[FAIL] open vbat_div4 err=%u\n", (unsigned)rc.code);
      ret = 1;
    }
  else
    {
      /* Single VBAT/4 sample converted with the measured VREF+ from VREFINT */
      rc = os_adc_get_info(h_vbat, &vbat_info);
      if (rc.code == OS_OK)
        {
          rc = os_adc_read_raw(h_vbat, &vbat_raw, OS_DEADLINE_MS(100));
        }

      if (rc.code != OS_OK)
        {
          printf("[FAIL] read vbat_div4 err=%u\n", (unsigned)rc.code);
          ret = 1;
        }
      else
        {
          vbat_div4_uv = adc_raw_to_uv(vbat_raw,
                                       vbat_info.full_scale_code,
                                       vref_uv,
                                       vbat_info.input_mode);
          vbat_uv = vbat_div4_uv * 4;
          printf("VBAT/4  : raw=%" PRId32 ", VBAT/4 = ", vbat_raw);
          print_uv_as_mv(vbat_div4_uv);
          printf(", VBAT = ");
          print_uv_as_mv(vbat_uv);
          printf(" (using measured VREF+)\n");
        }
      (void)os_adc_close(h_vbat, OS_DEADLINE_MS(50));
    }

  /* Repeat 36 back-to-back VREFINT samples (>32 os_dma mapping slots) to
   * prove BDMA Normal-mode EN re-arming and zero DMA mapping / D3_SRAM4 leaks.
   */
  if (ret == 0)
    {
      uint32_t soak_i;
      uint32_t soak_vref_uv = 0u;
      for (soak_i = 0u; soak_i < 36u; soak_i++)
        {
          rc = os_adc_read_vref_uv(h_vref, &soak_vref_uv, OS_DEADLINE_MS(100));
          if (rc.code != OS_OK)
            {
              printf("[FAIL] BDMA repeat sample #%" PRIu32 " failed err=%u\n",
                     soak_i + 1u, (unsigned)rc.code);
              ret = 1;
              break;
            }
        }
      if (ret == 0)
        {
          printf("BDMA    : 36x consecutive ADC3 samples OK (last=%" PRIu32 " uV)\n",
                 soak_vref_uv);
        }
    }

  (void)os_adc_close(h_vref, OS_DEADLINE_MS(50));

#ifdef CONFIG_OS_DMA
  {
    uint32_t heap_count = os_dma_heap_count();
    uint32_t hi;
    bool checked_d3 = false;

    for (hi = 0u; hi < heap_count; hi++)
      {
        os_dma_heap_info hinfo;
        char hname[64];
        if (os_dma_get_heap_info(hi, &hinfo, hname, sizeof(hname)).code == OS_OK &&
            hinfo.window_name != NULL &&
            strcmp(hinfo.window_name, "D3_SRAM4") == 0)
          {
            checked_d3 = true;
            if (hinfo.alloc_count != 0u)
              {
                printf("[FAIL] D3_SRAM4 DMA heap leaked %" PRIu32
                       " allocation(s) (used=%zu B)\n",
                       hinfo.alloc_count, hinfo.used_bytes);
                ret = 1;
              }
            else
              {
                printf("D3_SRAM4: alloc_count=0 (zero bounce leak verified)\n");
              }
          }
      }

    if (!checked_d3)
      {
        printf("[WARN] D3_SRAM4 heap not found in os_dma_get_heap_info()\n");
      }
  }
#endif

  printf("[%s] internal ADC diagnostics complete.\n", ret == 0 ? "PASS" : "FAIL");
  return ret;
#else
  printf("[FAIL] Internal ADC aliases (vrefint/chip_temp/vbat_div4) not enabled.\n");
  return 1;
#endif
}

static int cmd_read(const char *target)
{
#ifdef CONFIG_OS_ADC
  os_adc h = OS_ADC_INVALID;
  os_adc_info info;
  os_result rc;
  size_t i;
  bool opened = false;

  if (target == NULL)
    {
      print_usage();
      return 1;
    }

  for (i = 0u; g_board_adcs[i].label != NULL; i++)
    {
      if (strcmp(g_board_adcs[i].label, target) == 0)
        {
          rc = os_adc_open(g_board_adcs[i].alias, &h);
          opened = true;
          break;
        }
    }

  if (!opened)
    {
      rc = os_adc_open_path(target, &h);
    }

  if (rc.code != OS_OK)
    {
      printf("[FAIL] open '%s' err=%u\n", target, (unsigned)rc.code);
      return 1;
    }

  rc = os_adc_get_info(h, &info);
  if (rc.code != OS_OK)
    {
      printf("[FAIL] get_info err=%u\n", (unsigned)rc.code);
      (void)os_adc_close(h, OS_DEADLINE_MS(50));
      return 1;
    }

  if (info.group_channel_count <= 1u)
    {
      int32_t raw = 0;
      int32_t uv = 0;

      /* Single sample converted locally so raw and voltage match identically */
      rc = os_adc_read_raw(h, &raw, OS_DEADLINE_MS(100));
      if (rc.code != OS_OK)
        {
          printf("[FAIL] read '%s' err=%u\n", target, (unsigned)rc.code);
          (void)os_adc_close(h, OS_DEADLINE_MS(50));
          return 1;
        }

      uv = adc_raw_to_uv(raw,
                         info.full_scale_code,
                         info.vref_uv,
                         info.input_mode);
      printf("%s: raw=%" PRId32 ", voltage=", target, raw);
      print_uv_as_mv(uv);
      printf(" (%" PRId32 " uV)\n", uv);
    }
  else
    {
      int32_t raw_buf[ADC_TEST_MAX_GROUP_CH];
      uint32_t count = info.group_channel_count;
      uint32_t ch;

      if (count > ADC_TEST_MAX_GROUP_CH)
        {
          count = ADC_TEST_MAX_GROUP_CH;
        }

      rc = os_adc_sample_group_raw(h, raw_buf, count, OS_DEADLINE_MS(100));
      if (rc.code != OS_OK)
        {
          printf("[FAIL] sample_group '%s' err=%u\n", target, (unsigned)rc.code);
          (void)os_adc_close(h, OS_DEADLINE_MS(50));
          return 1;
        }

      printf("%s group (%" PRIu32 " ch):", target, count);
      for (ch = 0u; ch < count; ch++)
        {
          printf(" [%" PRIu32 "]=%" PRId32, ch, raw_buf[ch]);
        }
      printf("\n");
    }

  (void)os_adc_close(h, OS_DEADLINE_MS(50));
  return 0;
#else
  (void)target;
  printf("[FAIL] CONFIG_OS_ADC is not enabled.\n");
  return 1;
#endif
}

static int cmd_stream(uint32_t target_frames)
{
#if defined(CONFIG_OS_ADC_STREAM) && defined(OS_ALIAS_WAVE_IN)
  os_adc_stream sh = OS_ADC_STREAM_INVALID;
  os_adc_stream_info info;
  os_adc_stream_state st;
  os_adc_stream_rx_info rx;
  uint64_t t_start_ns;
  uint64_t elapsed_ns;
  uint32_t total_frames = 0u;
  uint32_t dropped = 0u;
  uint32_t ch_count;
  uint32_t chunk_cap;
  uint32_t ch;
  os_result rc;

  if (target_frames == 0u)
    {
      target_frames = ADC_TEST_DEFAULT_FRAMES;
    }

  rc = os_adc_stream_open(OS_ALIAS_WAVE_IN, &sh);
  if (rc.code != OS_OK)
    {
      printf("[FAIL] open wave_in err=%u\n", (unsigned)rc.code);
      return 1;
    }

  rc = os_adc_stream_get_info(sh, &info);
  if (rc.code != OS_OK || info.channel_count == 0u ||
      info.channel_count > ADC_TEST_MAX_GROUP_CH)
    {
      printf("[FAIL] stream get_info err=%u\n", (unsigned)rc.code);
      (void)os_adc_stream_close(sh, OS_DEADLINE_MS(50));
      return 1;
    }

  ch_count = info.channel_count;
  chunk_cap = (ADC_TEST_STREAM_CHUNK / ch_count) * ch_count;
  for (ch = 0u; ch < ch_count; ch++)
    {
      g_ch_min[ch] = UINT32_MAX;
      g_ch_max[ch] = 0u;
      g_ch_sum[ch] = 0u;
    }

  t_start_ns = os_typed_now_ns();
  while (total_frames < target_frames)
    {
      uint32_t rem_samples = (target_frames - total_frames) * ch_count;
      uint32_t req_samples = rem_samples < chunk_cap ? rem_samples : chunk_cap;
      uint32_t f;

      rc = os_adc_stream_read(sh,
                              g_stream_chunk,
                              req_samples,
                              OS_DEADLINE_MS(1000),
                              &rx);
      if (rc.code != OS_OK)
        {
          printf("[FAIL] stream read err=%u at frame %" PRIu32 "\n",
                 (unsigned)rc.code, total_frames);
          (void)os_adc_stream_close(sh, OS_DEADLINE_MS(50));
          return 1;
        }

      dropped += rx.dropped_frames;
      for (f = 0u; f < rx.frames_read; f++)
        {
          for (ch = 0u; ch < ch_count; ch++)
            {
              uint32_t val = g_stream_chunk[f * ch_count + ch];
              if (val < g_ch_min[ch])
                {
                  g_ch_min[ch] = val;
                }
              if (val > g_ch_max[ch])
                {
                  g_ch_max[ch] = val;
                }
              g_ch_sum[ch] += val;
            }
        }

      total_frames += rx.frames_read;
    }

  elapsed_ns = os_typed_now_ns() - t_start_ns;
  rc = os_adc_stream_get_state(sh, &st);
  (void)os_adc_stream_close(sh, OS_DEADLINE_MS(50));

  printf("Captured %" PRIu32 " frames (%" PRIu32 " ch @ %" PRIu32 " Hz nominal)\n",
         total_frames, ch_count, info.actual_sample_hz);
  if (elapsed_ns > 0u)
    {
      uint64_t meas_hz = ((uint64_t)total_frames * UINT64_C(1000000000)) /
                         elapsed_ns;
      printf("Elapsed  : %" PRIu64 " us, effective rate = %" PRIu64 " Hz\n",
             elapsed_ns / UINT64_C(1000), meas_hz);
    }

  for (ch = 0u; ch < ch_count; ch++)
    {
      uint32_t avg = total_frames > 0u
                       ? (uint32_t)(g_ch_sum[ch] / (uint64_t)total_frames)
                       : 0u;
      int32_t avg_uv = info.full_scale_code > 0u
                         ? (int32_t)(((uint64_t)avg * (uint64_t)info.vref_uv) /
                                     (uint64_t)info.full_scale_code)
                         : 0;
      printf("  ch%" PRIu32 " : min=%" PRIu32 " avg=%" PRIu32 " max=%" PRIu32
             " (avg=", ch, g_ch_min[ch], avg, g_ch_max[ch]);
      print_uv_as_mv(avg_uv);
      printf(")\n");
    }

  if (rc.code == OS_OK)
    {
      printf("State    : total_frames=%" PRIu64 " overruns=%" PRIu32
             " errors=%" PRIu32 " dropped=%" PRIu32 "\n",
             st.total_frames, st.overrun_count, st.error_count, dropped);
    }

  if (rc.code != OS_OK || st.overrun_count != 0u || st.error_count != 0u ||
      dropped != 0u)
    {
      printf("[FAIL] stream capture reported overruns or hardware errors.\n");
      return 1;
    }

  printf("[PASS] continuous ADC stream capture verified (zero overrun).\n");
  return 0;
#else
  (void)target_frames;
  printf("[FAIL] OS_ALIAS_WAVE_IN / CONFIG_OS_ADC_STREAM is not enabled.\n");
  return 1;
#endif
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

  if (strcmp(argv[1], "internal") == 0)
    {
      return cmd_internal();
    }

  if (strcmp(argv[1], "read") == 0)
    {
      if (argc < 3)
        {
          print_usage();
          return 1;
        }
      return cmd_read(argv[2]);
    }

  if (strcmp(argv[1], "stream") == 0)
    {
      uint32_t frames = ADC_TEST_DEFAULT_FRAMES;
      if (argc >= 3)
        {
          unsigned long parsed = strtoul(argv[2], NULL, 10);
          if (parsed == 0ul || parsed > 1000000ul)
            {
              printf("[FAIL] invalid frame count '%s' (1..1000000)\n", argv[2]);
              return 1;
            }
          frames = (uint32_t)parsed;
        }
      return cmd_stream(frames);
    }

  print_usage();
  return 1;
}
