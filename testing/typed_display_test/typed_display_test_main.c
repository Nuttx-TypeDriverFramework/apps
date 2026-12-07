/* NSH built-in verification utility for OS_FAMILY_DISPLAY (display_test):
 *   - info                                    : print panel geometry, refresh, formats, caps, and live state
 *   - bars [pad]                              : render 8-bar SMPTE color bars + border (native or +64B padded stride)
 *   - flip [frames] [async]                   : double/triple-buffered moving bar animation across VSync flips
 *   - overlay [frames] [async] [rgb888] [ckey]: dual-layer atomic VSync overlay verification
 *   - bl <0..100>                             : set backlight brightness (mapped to 0..1_000_000 ppm)
 *   - on | standby | off                      : exercise os_display_set_power()
 *
 * Strictly zero vendor HAL headers, zero parent-relative includes, zero bare
 * void* interfaces, and zero large stack temporaries.
 */
#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/dma.h>
#include <nuttx/typed/platform.h>
#include <nuttx/typed/types.h>
#ifdef CONFIG_OS_DISPLAY
#  include <nuttx/typed/display.h>
#  include <nuttx/typed/surface.h>
#endif

#include <inttypes.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#if defined(CONFIG_OS_DISPLAY) && defined(OS_ALIAS_DISPLAY)

#define DISPLAY_TEST_SDRAM_PREFIX   "FMC_SDRAM"
#define DISPLAY_TEST_SDRAM_HEAP     "sdram_heap"
#define DISPLAY_TEST_DEFAULT_FPS_N  120u
#define DISPLAY_TEST_OVERLAY_FRAMES 180u
#define DISPLAY_TEST_MAX_FRAMES     60000u
#define DISPLAY_TEST_DEADLINE_MS    500u
#define DISPLAY_TEST_PAD_BYTES      64u
#define DISPLAY_TEST_CKEY_RGB888    UINT32_C(0x00FF00FF)

static os_display    g_disp = OS_DISPLAY_INVALID;
static os_surface    g_bars_fb;
static bool          g_bars_fb_valid;
static uint8_t      *g_bars_ext_buf;
static bool          g_sdram_heap_owned;
static os_surface    g_ov_l0_fbs[3];
static os_surface    g_ov_l1_fbs[3];
static uint8_t      *g_ov_l1_fast_bufs[3];

static const char *fmt_label(os_pixel_format fmt)
{
  switch (fmt)
    {
      case OS_PIXEL_FMT_RGB565:   return "RGB565";
      case OS_PIXEL_FMT_RGB888:   return "RGB888";
      case OS_PIXEL_FMT_XRGB8888: return "XRGB8888";
      case OS_PIXEL_FMT_ARGB8888: return "ARGB8888";
      case OS_PIXEL_FMT_ARGB1555: return "ARGB1555";
      case OS_PIXEL_FMT_ARGB4444: return "ARGB4444";
      case OS_PIXEL_FMT_A8:       return "A8";
      case OS_PIXEL_FMT_BGR888:   return "BGR888";
      case OS_PIXEL_FMT_XBGR8888: return "XBGR8888";
      case OS_PIXEL_FMT_ABGR8888: return "ABGR8888";
      default:                    return "UNKNOWN";
    }
}

static const char *power_label(os_display_power_state pwr)
{
  switch (pwr)
    {
      case OS_DISPLAY_POWER_OFF:     return "OFF";
      case OS_DISPLAY_POWER_STANDBY: return "STANDBY";
      case OS_DISPLAY_POWER_ON:      return "ON";
      default:                       return "UNKNOWN";
    }
}

static void print_formats(uint32_t mask)
{
  bool first = true;
  const os_pixel_format fmts[10] =
  {
    OS_PIXEL_FMT_RGB565,
    OS_PIXEL_FMT_RGB888,
    OS_PIXEL_FMT_XRGB8888,
    OS_PIXEL_FMT_ARGB8888,
    OS_PIXEL_FMT_ARGB1555,
    OS_PIXEL_FMT_ARGB4444,
    OS_PIXEL_FMT_A8,
    OS_PIXEL_FMT_BGR888,
    OS_PIXEL_FMT_XBGR8888,
    OS_PIXEL_FMT_ABGR8888
  };
  size_t i;

  for (i = 0u; i < (sizeof(fmts) / sizeof(fmts[0])); i++)
    {
      if ((mask & OS_PIXEL_FMT_BIT(fmts[i])) != 0u)
        {
          printf("%s%s", first ? "" : "|", fmt_label(fmts[i]));
          first = false;
        }
    }

  if (first)
    {
      printf("NONE");
    }
}

static void print_caps(uint32_t caps)
{
  bool first = true;

  if ((caps & OS_DISPLAY_CAP_HW_SCANOUT) != 0u)
    {
      printf("%sHW_SCANOUT", first ? "" : "|");
      first = false;
    }
  if ((caps & OS_DISPLAY_CAP_VSYNC) != 0u)
    {
      printf("%sVSYNC", first ? "" : "|");
      first = false;
    }
  if ((caps & OS_DISPLAY_CAP_DIRTY_RECT) != 0u)
    {
      printf("%sDIRTY_RECT", first ? "" : "|");
      first = false;
    }
  if ((caps & OS_DISPLAY_CAP_BACKLIGHT) != 0u)
    {
      printf("%sBACKLIGHT", first ? "" : "|");
      first = false;
    }
  if ((caps & OS_DISPLAY_CAP_BL_DIMMING) != 0u)
    {
      printf("%sBL_DIMMING", first ? "" : "|");
      first = false;
    }
  if ((caps & OS_DISPLAY_CAP_OVERLAY) != 0u)
    {
      printf("%sOVERLAY", first ? "" : "|");
      first = false;
    }
  if ((caps & OS_DISPLAY_CAP_COLOR_KEY) != 0u)
    {
      printf("%sCOLOR_KEY", first ? "" : "|");
      first = false;
    }
  if (first)
    {
      printf("NONE");
    }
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
          strncmp(w->name, DISPLAY_TEST_SDRAM_PREFIX,
                  sizeof(DISPLAY_TEST_SDRAM_PREFIX) - 1u) == 0)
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

/* Path B: dynamically register external SDRAM as "sdram_heap" if not already mounted. */
static void ensure_sdram_heap(void)
{
  const os_memory_window *win;
  os_dma_heap_desc desc;
  uint64_t primary_mask = 0u;
  uint32_t heap_count;
  uint32_t i;
  os_result res;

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
  desc.name         = DISPLAY_TEST_SDRAM_HEAP;
  desc.cpu_base     = win->cpu_base;
  desc.dma_base     = win->dma_base;
  desc.size         = win->size;
  desc.master_mask  = (primary_mask != 0u && (win->master_mask & primary_mask) != 0u)
                        ? (win->master_mask & primary_mask)
                        : win->master_mask;
  desc.preference   = (uint8_t)OS_DMA_HEAP_EXTERNAL_BULK;
  desc.use_krn_heap = false;

  res = os_dma_register_heap(&desc);
  if (res.code == OS_OK)
    {
      g_sdram_heap_owned = true;
    }
}

static os_result release_owned_sdram_heap(void)
{
  os_result res;

  if (!g_sdram_heap_owned)
    {
      return OS_RESULT_OK;
    }

  res = os_dma_unregister_heap(DISPLAY_TEST_SDRAM_HEAP);
  if (res.code == OS_OK || res.code == OS_NOT_FOUND)
    {
      g_sdram_heap_owned = false;
      return OS_RESULT_OK;
    }

  return res;
}

static os_result ensure_display_open(void)
{
  if (g_disp.v != 0u)
    {
      return OS_RESULT_OK;
    }

  return os_display_open(OS_ALIAS_DISPLAY, &g_disp);
}

static os_result release_bars_fb(void)
{
  os_result res = OS_RESULT_OK;

  if (g_bars_fb_valid)
    {
      (void)os_surface_unmap_cpu(&g_bars_fb);

      if (g_disp.v != 0u)
        {
          (void)os_display_set_power(g_disp, OS_DISPLAY_POWER_OFF,
                                     OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
          res = os_display_fb_free(g_disp, &g_bars_fb);
          if (res.code == OS_OK)
            {
              memset(&g_bars_fb, 0, sizeof(g_bars_fb));
              g_bars_fb_valid = false;
            }
          else if (res.code == OS_NOT_FOUND)
            {
              if ((g_bars_fb.flags & OS_SURFACE_EXTERNAL) == 0u &&
                  g_bars_fb._addr.rw != NULL)
                {
                  res = os_dma_free(g_bars_fb._addr.rw);
                }
              else
                {
                  res = os_surface_free(&g_bars_fb);
                }

              if (res.code == OS_OK)
                {
                  memset(&g_bars_fb, 0, sizeof(g_bars_fb));
                  g_bars_fb_valid = false;
                }
            }
        }
      else
        {
          if ((g_bars_fb.flags & OS_SURFACE_EXTERNAL) == 0u &&
              g_bars_fb._addr.rw != NULL)
            {
              res = os_dma_free(g_bars_fb._addr.rw);
            }
          else
            {
              res = os_surface_free(&g_bars_fb);
            }

          if (res.code == OS_OK)
            {
              memset(&g_bars_fb, 0, sizeof(g_bars_fb));
              g_bars_fb_valid = false;
            }
        }
    }

  if (g_bars_ext_buf != NULL && !g_bars_fb_valid)
    {
      os_result ext_res = os_dma_free(g_bars_ext_buf);
      if (ext_res.code == OS_OK)
        {
          g_bars_ext_buf = NULL;
        }
      else if (res.code == OS_OK)
        {
          res = ext_res;
        }
    }

  return res;
}

static void write_pixel_rgba(uint8_t *row,
                             uint32_t x,
                             os_pixel_format fmt,
                             uint8_t r,
                             uint8_t g,
                             uint8_t b,
                             uint8_t a)
{
  switch (fmt)
    {
      case OS_PIXEL_FMT_RGB565:
        {
          uint16_t px = (uint16_t)((((uint16_t)r & 0xF8u) << 8u) |
                                   (((uint16_t)g & 0xFCu) << 3u) |
                                   (((uint16_t)b & 0xF8u) >> 3u));
          row[(x * 2u) + 0u] = (uint8_t)(px & 0xFFu);
          row[(x * 2u) + 1u] = (uint8_t)(px >> 8u);
        }
        break;

      case OS_PIXEL_FMT_RGB888:
        row[(x * 3u) + 0u] = b;
        row[(x * 3u) + 1u] = g;
        row[(x * 3u) + 2u] = r;
        break;

      case OS_PIXEL_FMT_XRGB8888:
        row[(x * 4u) + 0u] = b;
        row[(x * 4u) + 1u] = g;
        row[(x * 4u) + 2u] = r;
        row[(x * 4u) + 3u] = 0x00u; /* Explicitly 0x00 to exercise BF1=CA/CACR=0xFF */
        break;

      case OS_PIXEL_FMT_ARGB8888:
        row[(x * 4u) + 0u] = b;
        row[(x * 4u) + 1u] = g;
        row[(x * 4u) + 2u] = r;
        row[(x * 4u) + 3u] = a;
        break;

      case OS_PIXEL_FMT_ARGB1555:
        {
          uint16_t px = (uint16_t)(((a >= 128u ? 1u : 0u) << 15u) |
                                   (((uint16_t)r & 0xF8u) << 7u) |
                                   (((uint16_t)g & 0xF8u) << 2u) |
                                   (((uint16_t)b & 0xF8u) >> 3u));
          row[(x * 2u) + 0u] = (uint8_t)(px & 0xFFu);
          row[(x * 2u) + 1u] = (uint8_t)(px >> 8u);
        }
        break;

      case OS_PIXEL_FMT_ARGB4444:
        row[(x * 2u) + 0u] = (uint8_t)((g & 0xF0u) | (b >> 4u));
        row[(x * 2u) + 1u] = (uint8_t)((a & 0xF0u) | (r >> 4u));
        break;

      default:
        break;
    }
}

static void write_pixel(uint8_t *row,
                        uint32_t x,
                        os_pixel_format fmt,
                        uint8_t r,
                        uint8_t g,
                        uint8_t b)
{
  write_pixel_rgba(row, x, fmt, r, g, b, 0xFFu);
}

static void draw_smpte_bars(uint8_t *buf, const os_surface *fb)
{
  /* 8-bar SMPTE palette: White, Yellow, Cyan, Green, Magenta, Red, Blue, Black */
  static const uint8_t k_bars[8][3] =
  {
    { 0xFFu, 0xFFu, 0xFFu },
    { 0xFFu, 0xFFu, 0x00u },
    { 0x00u, 0xFFu, 0xFFu },
    { 0x00u, 0xFFu, 0x00u },
    { 0xFFu, 0x00u, 0xFFu },
    { 0xFFu, 0x00u, 0x00u },
    { 0x00u, 0x00u, 0xFFu },
    { 0x00u, 0x00u, 0x00u }
  };
  uint32_t y;
  uint32_t x;
  uint32_t w = fb->width;
  uint32_t h = fb->height;

  for (y = 0u; y < h; y++)
    {
      uint8_t *row = buf + ((size_t)y * fb->stride_bytes);
      bool y_border = (y < 2u || y >= (h - 2u));

      for (x = 0u; x < w; x++)
        {
          if (y_border || x < 2u || x >= (w - 2u))
            {
              write_pixel(row, x, fb->format, 0xFFu, 0xFFu, 0xFFu);
            }
          else
            {
              uint32_t bar = (x * 8u) / w;
              if (bar > 7u)
                {
                  bar = 7u;
                }
              write_pixel(row, x, fb->format,
                          k_bars[bar][0], k_bars[bar][1], k_bars[bar][2]);
            }
        }
    }
}

static void draw_moving_bar_frame(uint8_t *buf,
                                  const os_surface *fb,
                                  uint32_t bar_x,
                                  uint32_t bar_w,
                                  bool has_prev,
                                  uint32_t prev_x)
{
  uint32_t w = fb->width;
  uint32_t h = fb->height;
  uint32_t y;
  uint32_t x;

  if (!has_prev)
    {
      /* Initial full clear to dark slate background */
      for (y = 0u; y < h; y++)
        {
          uint8_t *row = buf + ((size_t)y * fb->stride_bytes);

          for (x = 0u; x < w; x++)
            {
              write_pixel(row, x, fb->format, 0x10u, 0x18u, 0x24u);
            }
        }
    }
  else
    {
      /* Erase only the previous vertical bar strip */
      uint32_t end_x = prev_x + bar_w;
      if (end_x > w)
        {
          end_x = w;
        }
      for (y = 0u; y < h; y++)
        {
          uint8_t *row = buf + ((size_t)y * fb->stride_bytes);

          for (x = prev_x; x < end_x; x++)
            {
              write_pixel(row, x, fb->format, 0x10u, 0x18u, 0x24u);
            }
        }
    }

  /* Draw bright white/cyan vertical bar at bar_x */
  {
    uint32_t end_x = bar_x + bar_w;
    if (end_x > w)
      {
        end_x = w;
      }
    for (y = 0u; y < h; y++)
      {
        uint8_t *row = buf + ((size_t)y * fb->stride_bytes);

        for (x = bar_x; x < end_x; x++)
          {
            write_pixel(row, x, fb->format, 0xFFu, 0xFFu, 0xFFu);
          }
      }
  }
}

static int cmd_info(void)
{
  os_display disp = g_disp;
  bool temp_open = false;
  os_display_info info;
  os_display_state st;
  os_result res;

  if (disp.v == 0u)
    {
      res = os_display_open(OS_ALIAS_DISPLAY, &disp);
      if (res.code != OS_OK)
        {
          printf("[FAIL] os_display_open(OS_ALIAS_DISPLAY) failed (code=%u)\n",
                 (unsigned int)res.code);
          return 1;
        }
      temp_open = true;
    }

  memset(&info, 0, sizeof(info));
  res = os_display_get_info(disp, &info);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_get_info failed (code=%u)\n",
             (unsigned int)res.code);
      if (temp_open)
        {
          (void)os_display_close(disp, OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
        }
      return 1;
    }

  memset(&st, 0, sizeof(st));
  res = os_display_get_state(disp, &st);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_get_state failed (code=%u)\n",
             (unsigned int)res.code);
      if (temp_open)
        {
          (void)os_display_close(disp, OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
        }
      return 1;
    }

  printf("=== Typed Display Info (OS_ALIAS_DISPLAY) ===\n");
  printf("  Resolution     : %ux%u\n",
         (unsigned int)info.width, (unsigned int)info.height);
  printf("  Refresh        : %" PRIu32 ".%03" PRIu32 " Hz (pixel_clock=%" PRIu32 " Hz)\n",
         info.refresh_mhz / 1000u,
         info.refresh_mhz % 1000u,
         info.pixel_clock_hz);
  printf("  Default Format : %s\n", fmt_label(info.default_format));
  printf("  Formats        : ");
  print_formats(info.supported_formats);
  printf("\n");
  printf("  Capabilities   : ");
  print_caps(info.caps);
  printf("\n");
  printf("  FB Align       : %u bytes  (max_layers=%u)\n",
         (unsigned int)info.fb_align_bytes,
         (unsigned int)info.max_layers);
  printf("  Power          : %s  (brightness=%" PRIu32 " ppm, %u%%)\n",
         power_label(st.power),
         st.brightness_ppm,
         (unsigned int)(st.brightness_ppm / 10000u));
  printf("  Active Layers  : 0x%" PRIx32 "\n", st.active_layers_mask);
  printf("  Flip Pending   : %s\n", st.flip_pending ? "yes" : "no");
  printf("  Counters       : frames=%" PRIu64 " vsync=%" PRIu64
         " underrun=%" PRIu32 " tx_err=%" PRIu32 " drops=%" PRIu32 "\n",
         st.frame_count,
         st.vsync_count,
         st.underrun_count,
         st.tx_error_count,
         st.present_drops);

  if (temp_open)
    {
      (void)os_display_close(disp, OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
    }

  return 0;
}

static int cmd_bars(bool padded)
{
  os_display_info info;
  uint8_t *ptr = NULL;
  os_result res;

  ensure_sdram_heap();

  res = ensure_display_open();
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_open failed (code=%u)\n", (unsigned int)res.code);
      (void)release_owned_sdram_heap();
      return 1;
    }

  /* Release any previous bars buffer and drop to OFF so format/stride latches cleanly */
  res = release_bars_fb();
  if (res.code != OS_OK)
    {
      printf("[FAIL] Failed to release previous bars framebuffer (code=%u)\n",
             (unsigned int)res.code);
      return 1;
    }
  (void)os_display_set_power(g_disp, OS_DISPLAY_POWER_OFF,
                             OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));

  memset(&info, 0, sizeof(info));
  res = os_display_get_info(g_disp, &info);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_get_info failed (code=%u)\n", (unsigned int)res.code);
      goto fail;
    }

  if (!padded)
    {
      res = os_display_fb_alloc(g_disp, NULL, &g_bars_fb);
      if (res.code != OS_OK)
        {
          printf("[FAIL] os_display_fb_alloc failed (code=%u)\n", (unsigned int)res.code);
          goto fail;
        }
    }
  else
    {
      uint32_t bpp = os_pixel_format_bpp(info.default_format);
      uint32_t eff_align = info.fb_align_bytes > 64u ? info.fb_align_bytes : 64u;
      uint32_t native_stride = ((uint32_t)info.width * bpp + (eff_align - 1u)) & ~(eff_align - 1u);
      uint32_t pad_stride = native_stride + DISPLAY_TEST_PAD_BYTES;
      uint32_t total_bytes = pad_stride * info.height;
      os_surface_spec spec;

      if (bpp == 0u)
        {
          printf("[FAIL] Unsupported default pixel format (%u)\n",
                 (unsigned int)info.default_format);
          goto fail;
        }

      res = os_dma_alloc(OS_DMA_MASTER_CPU, OS_DMA_ALLOC_LARGE,
                         total_bytes, eff_align, &g_bars_ext_buf, NULL);
      if (res.code != OS_OK || g_bars_ext_buf == NULL)
        {
          printf("[FAIL] os_dma_alloc(padded %" PRIu32 " B) failed (code=%u)\n",
                 total_bytes, (unsigned int)res.code);
          goto fail;
        }

      spec.width  = info.width;
      spec.height = info.height;
      spec.format = info.default_format;

      res = os_display_fb_wrap(g_disp, g_bars_ext_buf, total_bytes, pad_stride,
                               &spec, &g_bars_fb);
      if (res.code != OS_OK)
        {
          printf("[FAIL] os_display_fb_wrap(stride=%" PRIu32 ") failed (code=%u)\n",
                 pad_stride, (unsigned int)res.code);
          (void)os_dma_free(g_bars_ext_buf);
          g_bars_ext_buf = NULL;
          goto fail;
        }
    }

  g_bars_fb_valid = true;

  res = os_surface_map_cpu(&g_bars_fb, OS_SURFACE_MAP_WRITE_DISCARD, &ptr);
  if (res.code != OS_OK || ptr == NULL)
    {
      printf("[FAIL] os_surface_map_cpu failed (code=%u)\n", (unsigned int)res.code);
      goto fail;
    }

  draw_smpte_bars(ptr, &g_bars_fb);

  res = os_surface_unmap_cpu(&g_bars_fb);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_surface_unmap_cpu failed (code=%u)\n", (unsigned int)res.code);
      goto fail;
    }

  res = os_display_present(g_disp, &g_bars_fb, NULL, 0u,
                           OS_DISPLAY_PRESENT_SYNC,
                           OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_present failed (code=%u)\n", (unsigned int)res.code);
      goto fail;
    }

  res = os_display_set_power(g_disp, OS_DISPLAY_POWER_ON,
                             OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_set_power(ON) failed (code=%u)\n", (unsigned int)res.code);
      goto fail;
    }

  printf("[PASS] SMPTE color bars displayed (%ux%u %s, stride=%" PRIu32 " B%s)\n",
         (unsigned int)g_bars_fb.width,
         (unsigned int)g_bars_fb.height,
         fmt_label(g_bars_fb.format),
         g_bars_fb.stride_bytes,
         padded ? ", wrapped +64B custom CFBLR" : ", native");
  return 0;

fail:
  (void)release_bars_fb();
  if (g_disp.v != 0u)
    {
      os_result close_res = os_display_close(
          g_disp, OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
      if (close_res.code == OS_OK || close_res.code == OS_NOT_FOUND)
        {
          g_disp = OS_DISPLAY_INVALID;
        }
    }
  (void)release_owned_sdram_heap();
  return 1;
}

static int cmd_flip(int argc, char *argv[])
{
  uint32_t frames = DISPLAY_TEST_DEFAULT_FPS_N;
  bool async_mode = false;
  os_surface fbs[3];
  bool fb_alloced[3] = { false, false, false };
  bool fb_has_prev[3] = { false, false, false };
  uint32_t fb_prev_x[3] = { 0u, 0u, 0u };
  uint32_t buf_count;
  uint32_t i;
  uint32_t f;
  uint32_t bar_w;
  uint32_t stride_step;
  uint64_t t0_ns;
  uint64_t dt_ns;
  uint64_t dt_ms;
  uint64_t fps_x100;
  os_display_state st_before;
  os_display_state st_after;
  os_result res;
  int ret = 1;

  for (i = 2u; i < (uint32_t)argc; i++)
    {
      if (strcmp(argv[i], "async") == 0)
        {
          async_mode = true;
        }
      else
        {
          char *endp = NULL;
          unsigned long parsed = strtoul(argv[i], &endp, 10);

          if (endp == argv[i] || *endp != '\0' ||
              parsed < 1ul || parsed > (unsigned long)DISPLAY_TEST_MAX_FRAMES)
            {
              printf("[FAIL] Invalid flip argument '%s' (expected 1..%u or 'async')\n",
                     argv[i], (unsigned int)DISPLAY_TEST_MAX_FRAMES);
              return 1;
            }
          frames = (uint32_t)parsed;
        }
    }

  memset(fbs, 0, sizeof(fbs));
  buf_count = async_mode ? 3u : 2u;

  ensure_sdram_heap();

  res = ensure_display_open();
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_open failed (code=%u)\n", (unsigned int)res.code);
      goto cleanup;
    }

  res = release_bars_fb();
  if (res.code != OS_OK)
    {
      printf("[FAIL] Failed to release previous bars framebuffer (code=%u)\n",
             (unsigned int)res.code);
      goto cleanup;
    }
  (void)os_display_set_power(g_disp, OS_DISPLAY_POWER_OFF,
                             OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));

  for (i = 0u; i < buf_count; i++)
    {
      res = os_display_fb_alloc(g_disp, NULL, &fbs[i]);
      if (res.code != OS_OK)
        {
          printf("[FAIL] os_display_fb_alloc[%lu] failed (code=%u)\n",
                 (unsigned long)i, (unsigned int)res.code);
          goto cleanup;
        }
      fb_alloced[i] = true;
    }

  bar_w = fbs[0].width / 16u;
  if (bar_w < 8u)
    {
      bar_w = 8u;
    }
  stride_step = (fbs[0].width > bar_w) ? (fbs[0].width - bar_w) : 1u;

  /* Preload initial frame 0 and turn panel ON */
  {
    uint8_t *ptr = NULL;

    res = os_surface_map_cpu(&fbs[0], OS_SURFACE_MAP_WRITE_DISCARD, &ptr);
    if (res.code != OS_OK || ptr == NULL)
      {
        printf("[FAIL] Initial map_cpu failed (code=%u)\n", (unsigned int)res.code);
        goto cleanup;
      }
    draw_moving_bar_frame(ptr, &fbs[0], 0u, bar_w, false, 0u);
    fb_has_prev[0] = true;
    fb_prev_x[0] = 0u;
    (void)os_surface_unmap_cpu(&fbs[0]);
  }

  res = os_display_present(g_disp, &fbs[0], NULL, 0u,
                           OS_DISPLAY_PRESENT_SYNC,
                           OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("[FAIL] Initial present failed (code=%u)\n", (unsigned int)res.code);
      goto cleanup;
    }

  res = os_display_set_power(g_disp, OS_DISPLAY_POWER_ON,
                             OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_set_power(ON) failed (code=%u)\n", (unsigned int)res.code);
      goto cleanup;
    }

  memset(&st_before, 0, sizeof(st_before));
  (void)os_display_get_state(g_disp, &st_before);

  t0_ns = os_typed_now_ns();
  for (f = 0u; f < frames; f++)
    {
      uint32_t chosen = buf_count;
      uint32_t bar_x = ((f + 1u) * 8u) % stride_step;
      uint8_t *ptr = NULL;
      uint32_t attempts;

      for (attempts = 0u; attempts < 4u && chosen == buf_count; attempts++)
        {
          for (i = 0u; i < buf_count; i++)
            {
              if (!os_display_fb_in_use(g_disp, &fbs[i]))
                {
                  chosen = i;
                  break;
                }
            }

          if (chosen == buf_count)
            {
              (void)os_display_wait_vsync(g_disp, NULL,
                                          OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
            }
        }

      if (chosen == buf_count)
        {
          printf("[FAIL] Frame %" PRIu32 ": no free framebuffer slot available\n", f);
          goto cleanup;
        }

      res = os_surface_map_cpu(&fbs[chosen],
                               fb_has_prev[chosen]
                                 ? OS_SURFACE_MAP_READ_WRITE
                                 : OS_SURFACE_MAP_WRITE_DISCARD,
                               &ptr);
      if (res.code != OS_OK || ptr == NULL)
        {
          printf("[FAIL] Frame %" PRIu32 ": map_cpu failed (code=%u)\n",
                 f, (unsigned int)res.code);
          goto cleanup;
        }

      draw_moving_bar_frame(ptr, &fbs[chosen], bar_x, bar_w,
                            fb_has_prev[chosen], fb_prev_x[chosen]);
      fb_has_prev[chosen] = true;
      fb_prev_x[chosen] = bar_x;

      res = os_surface_unmap_cpu(&fbs[chosen]);
      if (res.code != OS_OK)
        {
          printf("[FAIL] Frame %" PRIu32 ": unmap_cpu failed (code=%u)\n",
                 f, (unsigned int)res.code);
          goto cleanup;
        }

      res = os_display_present(g_disp, &fbs[chosen], NULL, 0u,
                               async_mode ? OS_DISPLAY_PRESENT_ASYNC
                                          : OS_DISPLAY_PRESENT_SYNC,
                               OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
      if (res.code != OS_OK)
        {
          printf("[FAIL] Frame %" PRIu32 ": present(%s) failed (code=%u)\n",
                 f, async_mode ? "ASYNC" : "SYNC", (unsigned int)res.code);
          goto cleanup;
        }
    }

  if (async_mode)
    {
      /* Wait one final VSync so queued mailbox slot settles */
      (void)os_display_wait_vsync(g_disp, NULL,
                                  OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
    }

  dt_ns = os_typed_now_ns() - t0_ns;
  memset(&st_after, 0, sizeof(st_after));
  (void)os_display_get_state(g_disp, &st_after);

  dt_ms = dt_ns / UINT64_C(1000000);
  if (dt_ns == 0u)
    {
      dt_ns = 1u;
    }
  fps_x100 = ((uint64_t)frames * UINT64_C(100000000000)) / dt_ns;

  printf("[PASS] Flip test (%s, %" PRIu32 " frames, %" PRIu32 " bufs): "
         "%" PRIu64 " ms, %" PRIu64 ".%02" PRIu64 " FPS | "
         "delta_frames=%" PRIu64 " delta_vsync=%" PRIu64
         " drops=%" PRIu32 " underrun=%" PRIu32 " tx_err=%" PRIu32 "\n",
         async_mode ? "ASYNC" : "SYNC",
         frames,
         buf_count,
         dt_ms,
         fps_x100 / 100u,
         fps_x100 % 100u,
         st_after.frame_count - st_before.frame_count,
         st_after.vsync_count - st_before.vsync_count,
         st_after.present_drops - st_before.present_drops,
         st_after.underrun_count - st_before.underrun_count,
         st_after.tx_error_count - st_before.tx_error_count);

  ret = ((st_after.underrun_count == st_before.underrun_count) &&
         (st_after.tx_error_count == st_before.tx_error_count)) ? 0 : 1;

cleanup:
  if (g_disp.v != 0u)
    {
      os_result close_res;

      (void)os_display_set_power(g_disp, OS_DISPLAY_POWER_OFF,
                                 OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
      for (i = 0u; i < buf_count; i++)
        {
          if (fb_alloced[i])
            {
              (void)os_surface_unmap_cpu(&fbs[i]);
              (void)os_display_fb_free(g_disp, &fbs[i]);
            }
        }
      (void)release_bars_fb();
      close_res = os_display_close(g_disp, OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
      if (close_res.code == OS_OK || close_res.code == OS_NOT_FOUND)
        {
          g_disp = OS_DISPLAY_INVALID;
        }
    }
  else
    {
      (void)release_bars_fb();
    }

  (void)release_owned_sdram_heap();
  return ret;
}

static bool fmt_supported(uint32_t mask, os_pixel_format fmt)
{
  return (mask & OS_PIXEL_FMT_BIT(fmt)) != 0u;
}

static uint16_t triangle_wave(uint32_t step, uint32_t span)
{
  uint32_t period;
  uint32_t pos;

  if (span == 0u)
    {
      return 0u;
    }

  period = span * 2u;
  pos = step % period;
  if (pos > span)
    {
      pos = period - pos;
    }

  return (uint16_t)pos;
}

static void draw_overlay_bg_base(uint8_t *buf, const os_surface *fb)
{
  uint32_t w = fb->width;
  uint32_t h = fb->height;
  uint32_t wh = w + h;
  uint32_t y;
  uint32_t x;

  if (wh == 0u)
    {
      return;
    }

  for (y = 0u; y < h; y++)
    {
      uint8_t *row = buf + ((size_t)y * fb->stride_bytes);
      bool y_border = (y < 2u || y >= (h - 2u));
      bool y_grid = ((y & 63u) == 0u);
      uint8_t g_base = (uint8_t)(24u + ((y * 112u) / h));

      for (x = 0u; x < w; x++)
        {
          if (y_border || x < 2u || x >= (w - 2u))
            {
              write_pixel(row, x, fb->format, 0xE0u, 0xF0u, 0xFFu);
            }
          else if (y_grid || (x & 63u) == 0u)
            {
              write_pixel(row, x, fb->format, 0x4Cu, 0x70u, 0x98u);
            }
          else
            {
              uint8_t r = (uint8_t)(16u + ((x * 112u) / w));
              uint8_t b = (uint8_t)(48u + (((x + y) * 144u) / wh));
              write_pixel(row, x, fb->format, r, g_base, b);
            }
        }
    }
}

static void draw_overlay_bg_ribbon(uint8_t *buf,
                                   const os_surface *fb,
                                   os_rect band,
                                   uint32_t phase)
{
  static const uint8_t k_stripes[8][3] =
  {
    { 0xFFu, 0x40u, 0x40u },
    { 0xFFu, 0xA8u, 0x20u },
    { 0xF0u, 0xF0u, 0x20u },
    { 0x28u, 0xE0u, 0x60u },
    { 0x20u, 0xD8u, 0xF0u },
    { 0x40u, 0x80u, 0xFFu },
    { 0xB8u, 0x58u, 0xFFu },
    { 0xF0u, 0xF0u, 0xF0u }
  };
  uint32_t y_end = (uint32_t)band.y + (uint32_t)band.height;
  uint32_t x_end = (uint32_t)band.x + (uint32_t)band.width;
  uint32_t y;
  uint32_t x;
  uint32_t shift = phase * 4u;

  for (y = band.y; y < y_end; y++)
    {
      uint8_t *row = buf + ((size_t)y * fb->stride_bytes);
      bool edge = (y == band.y || y == (y_end - 1u));

      for (x = band.x; x < x_end; x++)
        {
          if (edge)
            {
              write_pixel(row, x, fb->format, 0xFFu, 0xFFu, 0xFFu);
            }
          else
            {
              uint32_t idx = (((x + shift) / 32u) & 7u);
              write_pixel(row, x, fb->format,
                          k_stripes[idx][0], k_stripes[idx][1], k_stripes[idx][2]);
            }
        }
    }
}

static void draw_overlay_hud_base(uint8_t *buf,
                                  const os_surface *fb,
                                  bool ckey_mode)
{
  uint32_t w = fb->width;
  uint32_t h = fb->height;
  uint32_t cut = (w >= 64u && h >= 64u) ? 16u : 4u;
  uint32_t hdr_h = h / 4u;
  uint32_t grad_y0 = h / 3u;
  uint32_t grad_y1 = h / 2u;
  uint32_t y;
  uint32_t x;

  for (y = 0u; y < h; y++)
    {
      uint8_t *row = buf + ((size_t)y * fb->stride_bytes);
      uint32_t dy = 0u;

      if (y < cut)
        {
          dy = (cut - 1u) - y;
        }
      else if (y >= (h - cut))
        {
          dy = y - (h - cut);
        }

      for (x = 0u; x < w; x++)
        {
          uint32_t dx = 0u;

          if (x < cut)
            {
              dx = (cut - 1u) - x;
            }
          else if (x >= (w - cut))
            {
              dx = x - (w - cut);
            }

          if ((dx + dy) >= cut)
            {
              if (ckey_mode)
                {
                  /* 0x00FF00FF -> 0xF81F in RGB565, keyed out by hardware COLKEN */
                  write_pixel_rgba(row, x, fb->format, 0xFFu, 0x00u, 0xFFu, 0xFFu);
                }
              else
                {
                  write_pixel_rgba(row, x, fb->format, 0x00u, 0x00u, 0x00u, 0x00u);
                }
            }
          else if ((dx + dy) >= (cut - 2u) ||
                   x < 2u || x >= (w - 2u) || y < 2u || y >= (h - 2u))
            {
              write_pixel_rgba(row, x, fb->format, 0xD8u, 0xF8u, 0xFFu, 0xFFu);
            }
          else if (y < hdr_h)
            {
              write_pixel_rgba(row, x, fb->format, 0x14u, 0x4Cu, 0x7Cu,
                               ckey_mode ? 0xFFu : 0xE0u);
            }
          else if (y >= grad_y0 && y < grad_y1 && x >= cut && x < (w - cut))
            {
              uint32_t span = (w > (cut * 2u)) ? (w - (cut * 2u)) : 1u;
              uint8_t alpha = ckey_mode
                                ? 0xFFu
                                : (uint8_t)(48u + (((x - cut) * 207u) / span));
              uint8_t r = (uint8_t)(32u + (((x - cut) * 200u) / span));
              uint8_t g = (uint8_t)(180u - (((x - cut) * 60u) / span));
              uint8_t b = 0xD0u;
              write_pixel_rgba(row, x, fb->format, r, g, b, alpha);
            }
          else
            {
              write_pixel_rgba(row, x, fb->format, 0x18u, 0x26u, 0x38u,
                               ckey_mode ? 0xFFu : 0xB8u);
            }
        }
    }
}

static void draw_overlay_hud_progress(uint8_t *buf,
                                      const os_surface *fb,
                                      os_rect bar,
                                      uint32_t frame_idx,
                                      uint32_t total_frames)
{
  uint32_t y_end = (uint32_t)bar.y + (uint32_t)bar.height;
  uint32_t x_end = (uint32_t)bar.x + (uint32_t)bar.width;
  uint32_t inner_w = (bar.width > 2u) ? ((uint32_t)bar.width - 2u) : 1u;
  uint32_t fill_w = (total_frames > 0u)
                      ? (((frame_idx + 1u) * inner_w) / total_frames)
                      : inner_w;
  uint32_t y;
  uint32_t x;

  if (fill_w > inner_w)
    {
      fill_w = inner_w;
    }

  for (y = bar.y; y < y_end; y++)
    {
      uint8_t *row = buf + ((size_t)y * fb->stride_bytes);
      bool y_edge = (y == bar.y || y == (y_end - 1u));

      for (x = bar.x; x < x_end; x++)
        {
          if (y_edge || x == bar.x || x == (x_end - 1u))
            {
              write_pixel_rgba(row, x, fb->format, 0xC0u, 0xE8u, 0xFFu, 0xFFu);
            }
          else if ((x - (uint32_t)bar.x - 1u) < fill_w)
            {
              write_pixel_rgba(row, x, fb->format, 0x24u, 0xE0u, 0x7Cu, 0xFFu);
            }
          else
            {
              write_pixel_rgba(row, x, fb->format, 0x10u, 0x1Au, 0x28u, 0xD0u);
            }
        }
    }
}

/* Prefer on-chip fast SRAM for the compact L1 overlay plane so dual-layer
 * LTDC scanout streams L0 from FMC SDRAM and L1 from internal AXI/D2 SRAM
 * without SDRAM bank/row contention. Falls back gracefully to standard
 * os_display_fb_alloc() when no display-reachable ONCHIP_FAST heap fits.
 */
static os_result alloc_overlay_l1_fb(os_display disp,
                                     const os_display_info *info,
                                     const os_surface_spec *spec,
                                     os_surface *out_fb,
                                     uint8_t **out_fast_buf)
{
  uint32_t bpp;
  uint32_t align;
  uint32_t row_bytes;
  uint32_t stride;
  uint32_t total_bytes;
  uint32_t heap_count;
  uint32_t h;

  *out_fast_buf = NULL;
  bpp = os_pixel_format_bpp(spec->format);
  if (bpp > 0u)
    {
      align = (info->fb_align_bytes > 0u) ? (uint32_t)info->fb_align_bytes : 64u;
      row_bytes = (uint32_t)spec->width * bpp;
      stride = ((row_bytes + align - 1u) / align) * align;
      total_bytes = stride * (uint32_t)spec->height;

      heap_count = os_dma_heap_count();
      for (h = 0u; h < heap_count; h++)
        {
          os_dma_heap_info hinfo;
          char heap_name[40];
          uint8_t *buf = NULL;
          os_result res;

          memset(&hinfo, 0, sizeof(hinfo));
          memset(heap_name, 0, sizeof(heap_name));
          if (os_dma_get_heap_info(h, &hinfo, heap_name,
                                   sizeof(heap_name)).code != OS_OK)
            {
              continue;
            }
          if (hinfo.preference != (uint8_t)OS_DMA_HEAP_ONCHIP_FAST ||
              hinfo.master_mask == 0u ||
              hinfo.largest_free_bytes < total_bytes ||
              hinfo.name_len == 0u ||
              hinfo.name_len >= sizeof(heap_name))
            {
              continue;
            }

          res = os_dma_alloc_from_heap(heap_name, total_bytes, align,
                                       &buf, NULL);
          if (res.code != OS_OK || buf == NULL)
            {
              continue;
            }

          res = os_display_fb_wrap(disp, buf, total_bytes, stride,
                                   spec, out_fb);
          if (res.code == OS_OK)
            {
              *out_fast_buf = buf;
              return OS_RESULT_OK;
            }

          (void)os_dma_free(buf);
        }
    }

  return os_display_fb_alloc(disp, spec, out_fb);
}

static os_result free_overlay_l1_fb(os_display disp,
                                    os_surface *fb,
                                    uint8_t **fast_buf)
{
  os_result res = os_display_fb_free(disp, fb);

  if (res.code == OS_OK && *fast_buf != NULL)
    {
      os_result dres = os_dma_free(*fast_buf);

      *fast_buf = NULL;
      if (dres.code != OS_OK)
        {
          return dres;
        }
    }

  return res;
}

static int cmd_overlay(int argc, char *argv[])
{
  uint32_t frames = DISPLAY_TEST_OVERLAY_FRAMES;
  bool async_mode = false;
  bool rgb888_mode = false;
  bool ckey_mode = false;
  os_display_info info;
  os_display_state st;
  os_surface_spec l0_spec;
  os_surface_spec l1_spec;
  bool l0_alloced[3] = { false, false, false };
  bool l1_alloced[3] = { false, false, false };
  uint32_t l1_sram_count = 0u;
  os_display_layer_cfg batch[2];
  os_rect l0_ribbon;
  os_rect l1_prog;
  uint32_t buf_count;
  uint32_t i;
  uint32_t f;
  uint32_t max_x;
  uint32_t max_y;
  uint64_t t0_ns;
  uint64_t dt_ns;
  uint64_t dt_ms;
  uint64_t fps_x100;
  uint64_t base_frames = 0u;
  uint64_t base_vsync = 0u;
  uint32_t base_drops = 0u;
  uint32_t base_underrun = 0u;
  uint32_t base_tx_err = 0u;
  uint64_t delta_frames = 0u;
  uint64_t delta_vsync = 0u;
  uint32_t delta_drops = 0u;
  uint32_t delta_underrun = 0u;
  uint32_t delta_tx_err = 0u;
  uint32_t active_mask_run = 0u;
  uint32_t active_mask_after = 0u;
  os_result res;
  int ret = 1;

  for (i = 2u; i < (uint32_t)argc; i++)
    {
      if (strcmp(argv[i], "async") == 0)
        {
          async_mode = true;
        }
      else if (strcmp(argv[i], "rgb888") == 0)
        {
          rgb888_mode = true;
        }
      else if (strcmp(argv[i], "ckey") == 0)
        {
          ckey_mode = true;
        }
      else
        {
          char *endp = NULL;
          unsigned long parsed = strtoul(argv[i], &endp, 10);

          if (endp == argv[i] || *endp != '\0' ||
              parsed < 1ul || parsed > (unsigned long)DISPLAY_TEST_MAX_FRAMES)
            {
              printf("[FAIL] Invalid overlay argument '%s' "
                     "(expected 1..%u, 'async', 'rgb888', or 'ckey')\n",
                     argv[i], (unsigned int)DISPLAY_TEST_MAX_FRAMES);
              return 1;
            }
          frames = (uint32_t)parsed;
        }
    }

  memset(&info, 0, sizeof(info));
  memset(&st, 0, sizeof(st));
  memset(&l0_spec, 0, sizeof(l0_spec));
  memset(&l1_spec, 0, sizeof(l1_spec));
  memset(g_ov_l0_fbs, 0, sizeof(g_ov_l0_fbs));
  memset(g_ov_l1_fbs, 0, sizeof(g_ov_l1_fbs));
  memset(g_ov_l1_fast_bufs, 0, sizeof(g_ov_l1_fast_bufs));
  memset(batch, 0, sizeof(batch));
  buf_count = async_mode ? 3u : 2u;

  ensure_sdram_heap();

  res = ensure_display_open();
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_open failed (code=%u)\n", (unsigned int)res.code);
      goto cleanup;
    }

  res = release_bars_fb();
  if (res.code != OS_OK)
    {
      printf("[FAIL] Failed to release previous bars framebuffer (code=%u)\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  (void)os_display_set_power(g_disp, OS_DISPLAY_POWER_OFF,
                             OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));

  res = os_display_get_info(g_disp, &info);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_get_info failed (code=%u)\n", (unsigned int)res.code);
      goto cleanup;
    }

  if (info.max_layers < 2u || (info.caps & OS_DISPLAY_CAP_OVERLAY) == 0u)
    {
      printf("[SKIP] Overlay unsupported on this display (max_layers=%u, caps=0x%" PRIx32 ")\n",
             (unsigned int)info.max_layers, info.caps);
      ret = 0;
      goto cleanup;
    }

  if (ckey_mode && (info.caps & OS_DISPLAY_CAP_COLOR_KEY) == 0u)
    {
      printf("[SKIP] Hardware color keying unsupported on this display (caps=0x%" PRIx32 ")\n",
             info.caps);
      ret = 0;
      goto cleanup;
    }

  if (async_mode && (info.caps & OS_DISPLAY_CAP_HW_SCANOUT) == 0u)
    {
      printf("[SKIP] Async overlay commit requires HW_SCANOUT capability (caps=0x%" PRIx32 ")\n",
             info.caps);
      ret = 0;
      goto cleanup;
    }

  if (info.width == 0u || info.height == 0u)
    {
      printf("[FAIL] Invalid panel dimensions (%ux%u)\n",
             (unsigned int)info.width, (unsigned int)info.height);
      goto cleanup;
    }

  /* Select bandwidth-safe L0 & L1 pixel formats and HUD dimensions */
  l0_spec.width = info.width;
  l0_spec.height = info.height;
  if (rgb888_mode)
    {
      l0_spec.format = fmt_supported(info.supported_formats, OS_PIXEL_FMT_RGB888)
                         ? OS_PIXEL_FMT_RGB888
                         : info.default_format;
    }
  else
    {
      l0_spec.format = fmt_supported(info.supported_formats, OS_PIXEL_FMT_RGB565)
                         ? OS_PIXEL_FMT_RGB565
                         : info.default_format;
    }

  if (ckey_mode)
    {
      l1_spec.width = 256u;
      l1_spec.height = 128u;
      if (rgb888_mode && fmt_supported(info.supported_formats, OS_PIXEL_FMT_RGB888))
        {
          l1_spec.format = OS_PIXEL_FMT_RGB888;
        }
      else if (fmt_supported(info.supported_formats, OS_PIXEL_FMT_RGB565))
        {
          l1_spec.format = OS_PIXEL_FMT_RGB565;
        }
      else if (fmt_supported(info.supported_formats, OS_PIXEL_FMT_RGB888))
        {
          l1_spec.format = OS_PIXEL_FMT_RGB888;
        }
      else
        {
          l1_spec.format = info.default_format;
        }
    }
  else if (rgb888_mode)
    {
      l1_spec.width = 256u;
      l1_spec.height = 128u;
      if (fmt_supported(info.supported_formats, OS_PIXEL_FMT_ARGB4444))
        {
          l1_spec.format = OS_PIXEL_FMT_ARGB4444;
        }
      else if (fmt_supported(info.supported_formats, OS_PIXEL_FMT_ARGB8888))
        {
          l1_spec.format = OS_PIXEL_FMT_ARGB8888;
        }
      else if (fmt_supported(info.supported_formats, OS_PIXEL_FMT_ARGB1555))
        {
          l1_spec.format = OS_PIXEL_FMT_ARGB1555;
        }
      else
        {
          l1_spec.format = info.default_format;
        }
    }
  else
    {
      l1_spec.width = 256u;
      l1_spec.height = 128u;
      if (fmt_supported(info.supported_formats, OS_PIXEL_FMT_ARGB8888))
        {
          l1_spec.format = OS_PIXEL_FMT_ARGB8888;
        }
      else if (fmt_supported(info.supported_formats, OS_PIXEL_FMT_ARGB4444))
        {
          l1_spec.format = OS_PIXEL_FMT_ARGB4444;
        }
      else if (fmt_supported(info.supported_formats, OS_PIXEL_FMT_ARGB1555))
        {
          l1_spec.format = OS_PIXEL_FMT_ARGB1555;
        }
      else
        {
          l1_spec.format = info.default_format;
        }
    }

  if (l1_spec.width > info.width)
    {
      l1_spec.width = (info.width >= 64u) ? (uint16_t)(info.width / 2u) : info.width;
    }
  if (l1_spec.height > info.height)
    {
      l1_spec.height = (info.height >= 64u) ? (uint16_t)(info.height / 2u) : info.height;
    }

  for (i = 0u; i < buf_count; i++)
    {
      res = os_display_fb_alloc(g_disp, &l0_spec, &g_ov_l0_fbs[i]);
      if (res.code != OS_OK)
        {
          printf("[FAIL] os_display_fb_alloc(L0[%lu]) failed (code=%u)\n",
                 (unsigned long)i, (unsigned int)res.code);
          goto cleanup;
        }
      l0_alloced[i] = true;

      res = alloc_overlay_l1_fb(g_disp, &info, &l1_spec, &g_ov_l1_fbs[i],
                                &g_ov_l1_fast_bufs[i]);
      if (res.code != OS_OK)
        {
          printf("[FAIL] alloc_overlay_l1_fb(L1[%lu]) failed (code=%u)\n",
                 (unsigned long)i, (unsigned int)res.code);
          goto cleanup;
        }
      l1_alloced[i] = true;
      if (g_ov_l1_fast_bufs[i] != NULL)
        {
          l1_sram_count++;
        }
    }

  /* Compute animated dirty sub-bands for L0 ribbon and L1 progress bar */
  l0_ribbon.x = 0u;
  l0_ribbon.width = info.width;
  l0_ribbon.height = (info.height >= 96u) ? 48u : (uint16_t)(info.height / 2u);
  if (l0_ribbon.height == 0u)
    {
      l0_ribbon.height = 1u;
    }
  l0_ribbon.y = (info.height > (l0_ribbon.height + 16u))
                  ? (uint16_t)(info.height - l0_ribbon.height - 16u)
                  : (uint16_t)(info.height - l0_ribbon.height);

  {
    uint16_t inset = (l1_spec.width >= 64u) ? 20u : 2u;
    uint16_t bar_h = (l1_spec.height >= 64u) ? 20u : (uint16_t)(l1_spec.height / 4u);

    if (bar_h < 4u)
      {
        bar_h = (l1_spec.height >= 4u) ? 4u : 1u;
      }
    if ((uint32_t)inset * 2u >= l1_spec.width)
      {
        inset = 0u;
      }
    l1_prog.x = inset;
    l1_prog.width = (uint16_t)(l1_spec.width - (inset * 2u));
    l1_prog.height = bar_h;
    l1_prog.y = (l1_spec.height > (bar_h + 16u))
                  ? (uint16_t)(l1_spec.height - bar_h - 16u)
                  : (uint16_t)(l1_spec.height - bar_h);
  }

  /* Pre-render static background and HUD shell into all buffers once */
  for (i = 0u; i < buf_count; i++)
    {
      uint8_t *ptr = NULL;

      res = os_surface_map_cpu(&g_ov_l0_fbs[i], OS_SURFACE_MAP_WRITE_DISCARD, &ptr);
      if (res.code != OS_OK || ptr == NULL)
        {
          printf("[FAIL] L0[%lu] initial map_cpu failed (code=%u)\n",
                 (unsigned long)i, (unsigned int)res.code);
          goto cleanup;
        }
      draw_overlay_bg_base(ptr, &g_ov_l0_fbs[i]);
      draw_overlay_bg_ribbon(ptr, &g_ov_l0_fbs[i], l0_ribbon, 0u);
      res = os_surface_unmap_cpu(&g_ov_l0_fbs[i]);
      if (res.code != OS_OK)
        {
          printf("[FAIL] L0[%lu] initial unmap_cpu failed (code=%u)\n",
                 (unsigned long)i, (unsigned int)res.code);
          goto cleanup;
        }

      ptr = NULL;
      res = os_surface_map_cpu(&g_ov_l1_fbs[i], OS_SURFACE_MAP_WRITE_DISCARD, &ptr);
      if (res.code != OS_OK || ptr == NULL)
        {
          printf("[FAIL] L1[%lu] initial map_cpu failed (code=%u)\n",
                 (unsigned long)i, (unsigned int)res.code);
          goto cleanup;
        }
      draw_overlay_hud_base(ptr, &g_ov_l1_fbs[i], ckey_mode);
      draw_overlay_hud_progress(ptr, &g_ov_l1_fbs[i], l1_prog, 0u, frames);
      res = os_surface_unmap_cpu(&g_ov_l1_fbs[i]);
      if (res.code != OS_OK)
        {
          printf("[FAIL] L1[%lu] initial unmap_cpu failed (code=%u)\n",
                 (unsigned long)i, (unsigned int)res.code);
          goto cleanup;
        }
    }

  max_x = (uint32_t)info.width - (uint32_t)l1_spec.width;
  max_y = (uint32_t)info.height - (uint32_t)l1_spec.height;

  /* Preload initial dual-layer frame (L0 + L1) while power == OFF, then power ON */
  memset(batch, 0, sizeof(batch));
  batch[0].layer_index = 0u;
  batch[0].surface = &g_ov_l0_fbs[0];
  batch[0].blend = OS_DISPLAY_BLEND_PIXEL_ALPHA;

  batch[1].layer_index = 1u;
  batch[1].surface = &g_ov_l1_fbs[0];
  batch[1].dst.x = triangle_wave(max_x / 4u, max_x);
  batch[1].dst.y = triangle_wave(max_y / 4u, max_y);
  batch[1].blend = OS_DISPLAY_BLEND_PIXEL_X_CONST_ALPHA;
  batch[1].opacity = 255u;
  batch[1].color_key_enable = ckey_mode;
  batch[1].color_key_rgb888 = ckey_mode ? DISPLAY_TEST_CKEY_RGB888 : 0u;

  res = os_display_commit(g_disp, batch, 2u, OS_DISPLAY_PRESENT_SYNC,
                          OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("[FAIL] Initial dual-layer os_display_commit failed (code=%u)\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  res = os_display_set_power(g_disp, OS_DISPLAY_POWER_ON,
                             OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_set_power(ON) failed (code=%u)\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  memset(&st, 0, sizeof(st));
  res = os_display_get_state(g_disp, &st);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_get_state failed after power ON (code=%u)\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  if (st.active_layers_mask != 0x3u)
    {
      printf("[FAIL] Expected active_layers_mask=0x3 after dual-layer power ON, got 0x%" PRIx32 "\n",
             st.active_layers_mask);
      goto cleanup;
    }

  base_frames = st.frame_count;
  base_vsync = st.vsync_count;
  base_drops = st.present_drops;
  base_underrun = st.underrun_count;
  base_tx_err = st.tx_error_count;

  t0_ns = os_typed_now_ns();
  for (f = 0u; f < frames; f++)
    {
      uint32_t chosen_l0 = buf_count;
      uint32_t chosen_l1 = buf_count;
      uint32_t attempts;
      uint8_t *ptr = NULL;
      uint8_t alpha;

      for (attempts = 0u;
           attempts < 4u && (chosen_l0 == buf_count || chosen_l1 == buf_count);
           attempts++)
        {
          if (chosen_l0 == buf_count)
            {
              for (i = 0u; i < buf_count; i++)
                {
                  if (!os_display_fb_in_use(g_disp, &g_ov_l0_fbs[i]))
                    {
                      chosen_l0 = i;
                      break;
                    }
                }
            }

          if (chosen_l1 == buf_count)
            {
              for (i = 0u; i < buf_count; i++)
                {
                  if (!os_display_fb_in_use(g_disp, &g_ov_l1_fbs[i]))
                    {
                      chosen_l1 = i;
                      break;
                    }
                }
            }

          if (chosen_l0 == buf_count || chosen_l1 == buf_count)
            {
              (void)os_display_wait_vsync(g_disp, NULL,
                                          OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
            }
        }

      if (chosen_l0 == buf_count || chosen_l1 == buf_count)
        {
          printf("[FAIL] Frame %" PRIu32 ": no free L0/L1 framebuffer slot available\n", f);
          goto cleanup;
        }

      res = os_surface_map_cpu_rect(&g_ov_l0_fbs[chosen_l0], l0_ribbon, &ptr);
      if (res.code != OS_OK || ptr == NULL)
        {
          printf("[FAIL] Frame %" PRIu32 ": L0 map_cpu_rect failed (code=%u)\n",
                 f, (unsigned int)res.code);
          goto cleanup;
        }
      draw_overlay_bg_ribbon(ptr, &g_ov_l0_fbs[chosen_l0], l0_ribbon, f + 1u);
      res = os_surface_unmap_cpu(&g_ov_l0_fbs[chosen_l0]);
      if (res.code != OS_OK)
        {
          printf("[FAIL] Frame %" PRIu32 ": L0 unmap_cpu failed (code=%u)\n",
                 f, (unsigned int)res.code);
          goto cleanup;
        }

      ptr = NULL;
      res = os_surface_map_cpu_rect(&g_ov_l1_fbs[chosen_l1], l1_prog, &ptr);
      if (res.code != OS_OK || ptr == NULL)
        {
          printf("[FAIL] Frame %" PRIu32 ": L1 map_cpu_rect failed (code=%u)\n",
                 f, (unsigned int)res.code);
          goto cleanup;
        }
      draw_overlay_hud_progress(ptr, &g_ov_l1_fbs[chosen_l1], l1_prog, f, frames);
      res = os_surface_unmap_cpu(&g_ov_l1_fbs[chosen_l1]);
      if (res.code != OS_OK)
        {
          printf("[FAIL] Frame %" PRIu32 ": L1 unmap_cpu failed (code=%u)\n",
                 f, (unsigned int)res.code);
          goto cleanup;
        }

      alpha = (uint8_t)(64u + triangle_wave(((f + 1u) * 3u) + 191u, 191u));

      memset(batch, 0, sizeof(batch));
      batch[0].layer_index = 0u;
      batch[0].surface = &g_ov_l0_fbs[chosen_l0];
      batch[0].blend = OS_DISPLAY_BLEND_PIXEL_ALPHA;

      batch[1].layer_index = 1u;
      batch[1].surface = &g_ov_l1_fbs[chosen_l1];
      batch[1].dst.x = triangle_wave(((f + 1u) * 4u) + (max_x / 4u), max_x);
      batch[1].dst.y = triangle_wave(((f + 1u) * 3u) + (max_y / 4u), max_y);
      batch[1].blend = OS_DISPLAY_BLEND_PIXEL_X_CONST_ALPHA;
      batch[1].opacity = alpha;
      batch[1].color_key_enable = ckey_mode;
      batch[1].color_key_rgb888 = ckey_mode ? DISPLAY_TEST_CKEY_RGB888 : 0u;

      res = os_display_commit(g_disp, batch, 2u,
                              async_mode ? OS_DISPLAY_PRESENT_ASYNC
                                         : OS_DISPLAY_PRESENT_SYNC,
                              OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
      if (res.code != OS_OK)
        {
          printf("[FAIL] Frame %" PRIu32 ": os_display_commit(%s) failed (code=%u)\n",
                 f, async_mode ? "ASYNC" : "SYNC", (unsigned int)res.code);
          goto cleanup;
        }

      if (f == (frames / 2u))
        {
          memset(&st, 0, sizeof(st));
          if (os_display_get_state(g_disp, &st).code != OS_OK ||
              st.active_layers_mask != 0x3u)
            {
              printf("[FAIL] Frame %" PRIu32 ": expected active_layers_mask=0x3, got 0x%" PRIx32 "\n",
                     f, st.active_layers_mask);
              goto cleanup;
            }
        }
    }

  if (async_mode)
    {
      uint32_t settle;

      for (settle = 0u; settle < 4u; settle++)
        {
          memset(&st, 0, sizeof(st));
          if (os_display_get_state(g_disp, &st).code == OS_OK && !st.flip_pending)
            {
              break;
            }
          (void)os_display_wait_vsync(g_disp, NULL,
                                      OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
        }
    }

  dt_ns = os_typed_now_ns() - t0_ns;
  memset(&st, 0, sizeof(st));
  res = os_display_get_state(g_disp, &st);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_get_state failed after loop (code=%u)\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  active_mask_run = st.active_layers_mask;
  delta_frames = st.frame_count - base_frames;
  delta_vsync = st.vsync_count - base_vsync;
  delta_drops = st.present_drops - base_drops;
  delta_underrun = st.underrun_count - base_underrun;
  delta_tx_err = st.tx_error_count - base_tx_err;

  /* Cleanly disable Layer 1 while Layer 0 continues scanning uninterrupted */
  memset(&batch[0], 0, sizeof(batch[0]));
  batch[0].layer_index = 1u;
  batch[0].surface = NULL;

  res = os_display_commit(g_disp, &batch[0], 1u, OS_DISPLAY_PRESENT_SYNC,
                          OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("[FAIL] Layer 1 teardown os_display_commit(NULL) failed (code=%u)\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  memset(&st, 0, sizeof(st));
  res = os_display_get_state(g_disp, &st);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_get_state failed after L1 disable (code=%u)\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  active_mask_after = st.active_layers_mask;
  if (active_mask_after != 0x1u)
    {
      printf("[FAIL] Expected active_layers_mask=0x1 after L1 disable, got 0x%" PRIx32 "\n",
             active_mask_after);
      goto cleanup;
    }

  /* Verify all L1 buffers are released from scanout and freeable while L0 stays ON */
  for (i = 0u; i < buf_count; i++)
    {
      if (os_display_fb_in_use(g_disp, &g_ov_l1_fbs[i]))
        {
          printf("[FAIL] L1[%lu] still reported in-use after SYNC disable\n",
                 (unsigned long)i);
          goto cleanup;
        }
      res = free_overlay_l1_fb(g_disp, &g_ov_l1_fbs[i], &g_ov_l1_fast_bufs[i]);
      if (res.code != OS_OK)
        {
          printf("[FAIL] Runtime free_overlay_l1_fb(L1[%lu]) failed (code=%u)\n",
                 (unsigned long)i, (unsigned int)res.code);
          goto cleanup;
        }
      l1_alloced[i] = false;
    }

  dt_ms = dt_ns / UINT64_C(1000000);
  if (dt_ns == 0u)
    {
      dt_ns = 1u;
    }
  fps_x100 = ((uint64_t)frames * UINT64_C(100000000000)) / dt_ns;

  {
    bool pass = (active_mask_run == 0x3u) &&
                (active_mask_after == 0x1u) &&
                (delta_underrun == 0u) &&
                (delta_tx_err == 0u) &&
                (async_mode || delta_drops == 0u);

    printf("[%s] Overlay test (%s, L0=%ux%u %s, L1=%ux%u %s%s [%s], %" PRIu32 " frames, %" PRIu32 " bufs): ",
           pass ? "PASS" : "FAIL",
           async_mode ? "ASYNC" : "SYNC",
           (unsigned int)l0_spec.width,
           (unsigned int)l0_spec.height,
           fmt_label(l0_spec.format),
           (unsigned int)l1_spec.width,
           (unsigned int)l1_spec.height,
           fmt_label(l1_spec.format),
           ckey_mode ? "+CKEY" : "",
           (l1_sram_count == buf_count)
             ? "SRAM"
             : ((l1_sram_count > 0u) ? "MIXED" : "SDRAM"),
           frames,
           buf_count);
    printf("%" PRIu64 " ms, %" PRIu64 ".%02" PRIu64 " FPS | "
           "layers=0x%" PRIx32 "->0x%" PRIx32
           " delta_frames=%" PRIu64 " delta_vsync=%" PRIu64
           " drops=%" PRIu32 " underrun=%" PRIu32 " tx_err=%" PRIu32 "\n",
           dt_ms,
           fps_x100 / 100u,
           fps_x100 % 100u,
           active_mask_run,
           active_mask_after,
           delta_frames,
           delta_vsync,
           delta_drops,
           delta_underrun,
           delta_tx_err);
    ret = pass ? 0 : 1;
  }

cleanup:
  if (g_disp.v != 0u)
    {
      os_result close_res;

      (void)os_display_set_power(g_disp, OS_DISPLAY_POWER_OFF,
                                 OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
      for (i = 0u; i < buf_count; i++)
        {
          if (l1_alloced[i])
            {
              (void)os_surface_unmap_cpu(&g_ov_l1_fbs[i]);
              (void)free_overlay_l1_fb(g_disp, &g_ov_l1_fbs[i],
                                       &g_ov_l1_fast_bufs[i]);
            }
          if (l0_alloced[i])
            {
              (void)os_surface_unmap_cpu(&g_ov_l0_fbs[i]);
              (void)os_display_fb_free(g_disp, &g_ov_l0_fbs[i]);
            }
        }
      (void)release_bars_fb();
      close_res = os_display_close(g_disp, OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
      if (close_res.code == OS_OK || close_res.code == OS_NOT_FOUND)
        {
          g_disp = OS_DISPLAY_INVALID;
        }
    }
  else
    {
      (void)release_bars_fb();
    }

  for (i = 0u; i < 3u; i++)
    {
      if (g_ov_l1_fast_bufs[i] != NULL)
        {
          (void)os_dma_free(g_ov_l1_fast_bufs[i]);
          g_ov_l1_fast_bufs[i] = NULL;
        }
    }

  memset(g_ov_l0_fbs, 0, sizeof(g_ov_l0_fbs));
  memset(g_ov_l1_fbs, 0, sizeof(g_ov_l1_fbs));
  memset(g_ov_l1_fast_bufs, 0, sizeof(g_ov_l1_fast_bufs));
  (void)release_owned_sdram_heap();
  return ret;
}

static int cmd_bl(const char *arg)
{
  char *endp = NULL;
  unsigned long pct;
  uint32_t ppm;
  os_result res;

  if (arg == NULL || arg[0] == '\0')
    {
      printf("[FAIL] Missing brightness percentage (0..100)\n");
      return 1;
    }

  pct = strtoul(arg, &endp, 10);
  if (endp == arg || *endp != '\0' || pct > 100ul)
    {
      printf("[FAIL] Invalid brightness '%s' (expected 0..100)\n", arg);
      return 1;
    }

  res = ensure_display_open();
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_open failed (code=%u)\n", (unsigned int)res.code);
      return 1;
    }

  ppm = (uint32_t)pct * 10000u;
  res = os_display_set_brightness(g_disp, ppm);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_set_brightness(%" PRIu32 " ppm) failed (code=%u)\n",
             ppm, (unsigned int)res.code);
      return 1;
    }

  printf("[PASS] Backlight brightness set to %lu%% (%" PRIu32 " ppm)\n", pct, ppm);
  return 0;
}

static int cmd_power(os_display_power_state target)
{
  os_result res;

  if (target == OS_DISPLAY_POWER_OFF)
    {
      os_result pwr_res = OS_RESULT_OK;
      os_result fb_res;
      os_result close_res = OS_RESULT_OK;
      os_result heap_res;
      bool was_open = (g_disp.v != 0u);
      bool had_fb = g_bars_fb_valid || (g_bars_ext_buf != NULL);
      bool had_heap = g_sdram_heap_owned;

      if (was_open)
        {
          pwr_res = os_display_set_power(g_disp, OS_DISPLAY_POWER_OFF,
                                         OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
        }

      fb_res = release_bars_fb();

      if (was_open)
        {
          close_res = os_display_close(g_disp,
                                       OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
          if (close_res.code == OS_OK || close_res.code == OS_NOT_FOUND)
            {
              g_disp = OS_DISPLAY_INVALID;
              if (fb_res.code != OS_OK)
                {
                  fb_res = release_bars_fb();
                }
            }
        }

      heap_res = release_owned_sdram_heap();

      if (pwr_res.code != OS_OK)
        {
          printf("[FAIL] os_display_set_power(OFF) failed (code=%u)\n",
                 (unsigned int)pwr_res.code);
          return 1;
        }
      if (fb_res.code != OS_OK)
        {
          printf("[FAIL] Failed to free display framebuffer (code=%u)\n",
                 (unsigned int)fb_res.code);
          return 1;
        }
      if (close_res.code != OS_OK && close_res.code != OS_NOT_FOUND)
        {
          printf("[FAIL] os_display_close failed (code=%u)\n",
                 (unsigned int)close_res.code);
          return 1;
        }
      if (heap_res.code != OS_OK)
        {
          printf("[FAIL] os_dma_unregister_heap(\"%s\") failed (code=%u)\n",
                 DISPLAY_TEST_SDRAM_HEAP, (unsigned int)heap_res.code);
          return 1;
        }

      if (!was_open && !had_fb && !had_heap)
        {
          printf("[PASS] Display power is already OFF (session closed)\n");
        }
      else
        {
          printf("[PASS] Display power OFF and session closed%s%s\n",
                 had_fb ? " (fb freed)" : "",
                 had_heap ? " (sdram_heap unregistered)" : "");
        }
      return 0;
    }

  res = ensure_display_open();
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_open failed (code=%u)\n", (unsigned int)res.code);
      return 1;
    }

  res = os_display_set_power(g_disp, target,
                             OS_DEADLINE_MS(DISPLAY_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_set_power(%s) failed (code=%u)\n",
             power_label(target), (unsigned int)res.code);
      return 1;
    }

  printf("[PASS] Display power set to %s\n", power_label(target));
  return 0;
}

static void print_usage(void)
{
  printf("Usage:\n");
  printf("  display_test info\n");
  printf("  display_test bars [pad]\n");
  printf("  display_test flip [frames] [async]\n");
  printf("  display_test overlay [frames] [async] [rgb888] [ckey]\n");
  printf("  display_test bl <0..100>\n");
  printf("  display_test on | standby | off\n");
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

  if (strcmp(argv[1], "bars") == 0)
    {
      bool padded = (argc >= 3 && strcmp(argv[2], "pad") == 0);
      return cmd_bars(padded);
    }

  if (strcmp(argv[1], "flip") == 0)
    {
      return cmd_flip(argc, argv);
    }

  if (strcmp(argv[1], "overlay") == 0)
    {
      return cmd_overlay(argc, argv);
    }

  if (strcmp(argv[1], "bl") == 0)
    {
      return cmd_bl(argc >= 3 ? argv[2] : NULL);
    }

  if (strcmp(argv[1], "on") == 0)
    {
      return cmd_power(OS_DISPLAY_POWER_ON);
    }

  if (strcmp(argv[1], "standby") == 0)
    {
      return cmd_power(OS_DISPLAY_POWER_STANDBY);
    }

  if (strcmp(argv[1], "off") == 0)
    {
      return cmd_power(OS_DISPLAY_POWER_OFF);
    }

  print_usage();
  return 1;
}

#else

int main(int argc, char *argv[])
{
  (void)argc;
  (void)argv;
  printf("display_test: CONFIG_OS_DISPLAY / OS_ALIAS_DISPLAY not enabled on this board.\n");
  return 1;
}

#endif
