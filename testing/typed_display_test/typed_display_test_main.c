/* NSH built-in verification utility for OS_FAMILY_DISPLAY (display_test):
 *   - info                   : print panel geometry, refresh, formats, caps, and live state
 *   - bars [pad]             : render 8-bar SMPTE color bars + border (native or +64B padded stride)
 *   - flip [frames] [async]  : double/triple-buffered moving bar animation across VSync flips
 *   - bl <0..100>            : set backlight brightness (mapped to 0..1_000_000 ppm)
 *   - on | standby | off     : exercise os_display_set_power()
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

#define DISPLAY_TEST_SDRAM_PREFIX  "FMC_SDRAM"
#define DISPLAY_TEST_SDRAM_HEAP    "sdram_heap"
#define DISPLAY_TEST_DEFAULT_FPS_N 120u
#define DISPLAY_TEST_MAX_FRAMES    60000u
#define DISPLAY_TEST_DEADLINE_MS   500u
#define DISPLAY_TEST_PAD_BYTES     64u

static os_display    g_disp = OS_DISPLAY_INVALID;
static os_surface    g_bars_fb;
static bool          g_bars_fb_valid;
static uint8_t      *g_bars_ext_buf;
static bool          g_sdram_heap_owned;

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

static void write_pixel(uint8_t *row,
                        uint32_t x,
                        os_pixel_format fmt,
                        uint8_t r,
                        uint8_t g,
                        uint8_t b)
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
        row[(x * 4u) + 3u] = 0xFFu;
        break;

      default:
        break;
    }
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
