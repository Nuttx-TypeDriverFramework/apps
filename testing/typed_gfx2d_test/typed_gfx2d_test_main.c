/* NSH built-in verification utility for OS_FAMILY_GFX2D (gfx2d_test):
 *   - info            : print accelerator capabilities, formats, and runtime state
 *   - fill            : verify R2M solid fill across supported dst formats
 *   - blit            : verify M2M copy, M2M_PFC conversions, and padded 64B RGB888 stride
 *   - blend           : verify FILL_BLEND, in-place & 3-surface BLEND, and BLEND_BG
 *   - mask            : verify multi-chunk (32 > 16) tinted A8 glyph batch incl. unaligned stride=13
 *   - bench           : measure FILL/BLIT/BLEND MB/s vs CPU memset/memcpy
 *   - demo [hold_ms]  : render multi-panel 0-byte-clean scene onto LTDC (CONFIG_OS_DISPLAY)
 *   - stress [secs]   : concurrent DMA2D + LTDC 60 FPS stress (or headless offscreen loop)
 *   - all             : run info, fill, blit, blend, mask, and bench sequentially
 *
 * Strictly zero vendor HAL headers, zero parent-relative includes, zero bare
 * void* interfaces, and zero large stack temporaries.
 */
#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/dma.h>
#include <nuttx/typed/platform.h>
#include <nuttx/typed/types.h>
#ifdef CONFIG_OS_GFX2D
#  include <nuttx/typed/gfx2d.h>
#  include <nuttx/typed/surface.h>
#endif
#ifdef CONFIG_OS_DISPLAY
#  include <nuttx/typed/display.h>
#endif

#include <inttypes.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#ifdef CONFIG_OS_GFX2D

#define GFX2D_TEST_SDRAM_PREFIX      "FMC_SDRAM"
#define GFX2D_TEST_SDRAM_HEAP        "sdram_heap"
#define GFX2D_TEST_DEADLINE_MS       500u
#define GFX2D_TEST_MASK_BATCH_COUNT  32u
#define GFX2D_TEST_STRESS_BATCH_OPS  24u
#define GFX2D_TEST_STRESS_DEFAULT_S  5u
#define GFX2D_TEST_STRESS_MAX_S      3600u
#define GFX2D_TEST_DEMO_DEFAULT_MS   3000u
#define GFX2D_TEST_DEMO_MAX_MS       60000u
#define GFX2D_TEST_PAD_W             480u
#define GFX2D_TEST_PAD_H             16u
#define GFX2D_TEST_PAD_STRIDE        1472u /* 64B-aligned RGB888; 1472 % 3 == 2 */
#define GFX2D_TEST_PAD_SENTINEL      UINT8_C(0xA5)
#define GFX2D_TEST_GLYPH_W           13u
#define GFX2D_TEST_GLYPH_H           16u

static bool g_sdram_heap_owned;

static const os_pixel_format k_all_formats[10] =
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

static const os_pixel_format k_dst_formats[9] =
{
  OS_PIXEL_FMT_RGB565,
  OS_PIXEL_FMT_RGB888,
  OS_PIXEL_FMT_XRGB8888,
  OS_PIXEL_FMT_ARGB8888,
  OS_PIXEL_FMT_BGR888,
  OS_PIXEL_FMT_ARGB1555,
  OS_PIXEL_FMT_ARGB4444,
  OS_PIXEL_FMT_XBGR8888,
  OS_PIXEL_FMT_ABGR8888
};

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

static void print_formats(uint32_t mask)
{
  bool first = true;
  size_t i;

  for (i = 0u; i < (sizeof(k_all_formats) / sizeof(k_all_formats[0])); i++)
    {
      if ((mask & OS_PIXEL_FMT_BIT(k_all_formats[i])) != 0u)
        {
          printf("%s%s", first ? "" : "|", fmt_label(k_all_formats[i]));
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
  static const struct
  {
    uint32_t    bit;
    const char *name;
  } k_caps[] =
  {
    { OS_GFX2D_CAP_FILL,        "FILL" },
    { OS_GFX2D_CAP_FILL_BLEND,  "FILL_BLEND" },
    { OS_GFX2D_CAP_BLIT,        "BLIT" },
    { OS_GFX2D_CAP_PFC,         "PFC" },
    { OS_GFX2D_CAP_BLEND,       "BLEND" },
    { OS_GFX2D_CAP_BLEND_BG,    "BLEND_BG" },
    { OS_GFX2D_CAP_MASK_BLEND,  "MASK_BLEND" },
    { OS_GFX2D_CAP_ALPHA_MOD,   "ALPHA_MOD" },
    { OS_GFX2D_CAP_BYTE_STRIDE, "BYTE_STRIDE" }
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

static void print_res_fail(const char *op_name, os_result res)
{
  printf("[FAIL] %s failed (code=%u domain=%u detail=%u)\n",
         op_name,
         (unsigned int)res.code,
         (unsigned int)res.domain,
         (unsigned int)os_gfx2d_result_detail(res));
}

static uint32_t abs_diff_u8(uint8_t a, uint8_t b)
{
  return (a >= b) ? (uint32_t)(a - b) : (uint32_t)(b - a);
}

static uint8_t div255_round(uint32_t v)
{
  return (uint8_t)((v + 127u) / 255u);
}

static uint32_t pack_argb(uint8_t a, uint8_t r, uint8_t g, uint8_t b)
{
  return ((uint32_t)a << 24u) | ((uint32_t)r << 16u) |
         ((uint32_t)g << 8u)  | (uint32_t)b;
}

static void encode_pixel_bytes(os_pixel_format fmt,
                               uint32_t argb,
                               bool force_x_ff,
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
      case OS_PIXEL_FMT_A8:
        out[0] = a;
        break;

      case OS_PIXEL_FMT_RGB565:
        {
          uint16_t px = (uint16_t)((((uint16_t)r & 0xF8u) << 8u) |
                                   (((uint16_t)g & 0xFCu) << 3u) |
                                   (((uint16_t)b & 0xF8u) >> 3u));
          out[0] = (uint8_t)(px & 0xFFu);
          out[1] = (uint8_t)(px >> 8u);
        }
        break;

      case OS_PIXEL_FMT_ARGB1555:
        {
          uint16_t px = (uint16_t)((((uint16_t)a & 0x80u) << 8u) |
                                   (((uint16_t)r & 0xF8u) << 7u) |
                                   (((uint16_t)g & 0xF8u) << 2u) |
                                   (((uint16_t)b & 0xF8u) >> 3u));
          out[0] = (uint8_t)(px & 0xFFu);
          out[1] = (uint8_t)(px >> 8u);
        }
        break;

      case OS_PIXEL_FMT_ARGB4444:
        {
          uint16_t px = (uint16_t)((((uint16_t)a & 0xF0u) << 8u) |
                                   (((uint16_t)r & 0xF0u) << 4u) |
                                   ((uint16_t)g & 0xF0u) |
                                   (((uint16_t)b & 0xF0u) >> 4u));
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
        out[0] = b;
        out[1] = g;
        out[2] = r;
        out[3] = force_x_ff ? 0xFFu : a;
        break;

      case OS_PIXEL_FMT_ARGB8888:
        out[0] = b;
        out[1] = g;
        out[2] = r;
        out[3] = a;
        break;

      case OS_PIXEL_FMT_XBGR8888:
        out[0] = r;
        out[1] = g;
        out[2] = b;
        out[3] = force_x_ff ? 0xFFu : a;
        break;

      case OS_PIXEL_FMT_ABGR8888:
        out[0] = r;
        out[1] = g;
        out[2] = b;
        out[3] = a;
        break;

      default:
        break;
    }
}

static uint32_t decode_pixel_argb(os_pixel_format fmt, const uint8_t *px)
{
  switch (fmt)
    {
      case OS_PIXEL_FMT_RGB565:
        {
          uint16_t v = (uint16_t)px[0] | (uint16_t)((uint16_t)px[1] << 8u);
          uint8_t r5 = (uint8_t)((v >> 11u) & 0x1Fu);
          uint8_t g6 = (uint8_t)((v >> 5u) & 0x3Fu);
          uint8_t b5 = (uint8_t)(v & 0x1Fu);
          return pack_argb(0xFFu,
                           (uint8_t)((r5 << 3u) | (r5 >> 2u)),
                           (uint8_t)((g6 << 2u) | (g6 >> 4u)),
                           (uint8_t)((b5 << 3u) | (b5 >> 2u)));
        }

      case OS_PIXEL_FMT_RGB888:
        return pack_argb(0xFFu, px[2], px[1], px[0]);

      case OS_PIXEL_FMT_BGR888:
        return pack_argb(0xFFu, px[0], px[1], px[2]);

      case OS_PIXEL_FMT_XRGB8888:
        return pack_argb(0xFFu, px[2], px[1], px[0]);

      case OS_PIXEL_FMT_ARGB8888:
        return pack_argb(px[3], px[2], px[1], px[0]);

      case OS_PIXEL_FMT_XBGR8888:
        return pack_argb(0xFFu, px[0], px[1], px[2]);

      case OS_PIXEL_FMT_ABGR8888:
        return pack_argb(px[3], px[0], px[1], px[2]);

      default:
        return 0u;
    }
}

/* Straight Porter-Duff SrcOver reference matching gfx2d.h / RM0433 §16.4.7 */
static uint32_t ref_srcover(uint32_t fg, uint32_t bg)
{
  uint32_t fa = (fg >> 24u) & 0xFFu;
  uint32_t fr = (fg >> 16u) & 0xFFu;
  uint32_t fgg = (fg >> 8u) & 0xFFu;
  uint32_t fb = fg & 0xFFu;
  uint32_t ba = (bg >> 24u) & 0xFFu;
  uint32_t br = (bg >> 16u) & 0xFFu;
  uint32_t bgg = (bg >> 8u) & 0xFFu;
  uint32_t bb = bg & 0xFFu;
  uint32_t inv_fa = 255u - fa;
  uint32_t a_num = fa * 255u + ba * inv_fa;
  uint32_t ao;
  uint32_t ro;
  uint32_t go;
  uint32_t bo;

  if (a_num == 0u)
    {
      return 0u;
    }

  ao = (a_num + 127u) / 255u;
  ro = (fr * fa * 255u + br * ba * inv_fa + (a_num / 2u)) / a_num;
  go = (fgg * fa * 255u + bgg * ba * inv_fa + (a_num / 2u)) / a_num;
  bo = (fb * fa * 255u + bb * ba * inv_fa + (a_num / 2u)) / a_num;
  return pack_argb((uint8_t)ao, (uint8_t)ro, (uint8_t)go, (uint8_t)bo);
}

static uint64_t calc_rate_x100(uint64_t count, uint64_t scale, uint64_t dt_ns)
{
  uint64_t num = count;
  uint64_t den = (dt_ns == 0u) ? 1u : dt_ns;

  while (num > (UINT64_MAX / scale))
    {
      num >>= 1u;
      den >>= 1u;
      if (den == 0u)
        {
          den = 1u;
          break;
        }
    }

  return (num * scale) / den;
}

/* Rate in decimal MB/s (10^6 B/s) * 100: (bytes * 100_000) / dt_ns */
static uint64_t calc_mbps_x100(uint64_t total_bytes, uint64_t dt_ns)
{
  return calc_rate_x100(total_bytes, UINT64_C(100000), dt_ns);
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

static os_result open_gfx2d(os_gfx2d *out, const char **out_label)
{
#ifdef OS_ALIAS_GFX2D
  if (out_label != NULL)
    {
      *out_label = "OS_ALIAS_GFX2D";
    }
  return os_gfx2d_open(OS_ALIAS_GFX2D, out);
#else
  if (out_label != NULL)
    {
      *out_label = "/dev/typed/gfx0";
    }
  return os_gfx2d_open_path("/dev/typed/gfx0", out);
#endif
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
          strncmp(w->name, GFX2D_TEST_SDRAM_PREFIX,
                  sizeof(GFX2D_TEST_SDRAM_PREFIX) - 1u) == 0)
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

/* Path B: temporarily register external SDRAM as "sdram_heap" if not already mounted. */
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
  desc.name         = GFX2D_TEST_SDRAM_HEAP;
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

static void release_owned_sdram_heap(void)
{
  os_result res;

  if (!g_sdram_heap_owned)
    {
      return;
    }

  res = os_dma_unregister_heap(GFX2D_TEST_SDRAM_HEAP);
  if (res.code == OS_OK || res.code == OS_NOT_FOUND)
    {
      g_sdram_heap_owned = false;
    }
  else
    {
      printf("[WARN] os_dma_unregister_heap(\"%s\") failed (code=%u)\n",
             GFX2D_TEST_SDRAM_HEAP, (unsigned int)res.code);
    }
}

static void fill_aa_glyph_13x16(uint8_t *buf, uint32_t stride)
{
  uint32_t y;
  uint32_t x;

  for (y = 0u; y < GFX2D_TEST_GLYPH_H; y++)
    {
      uint8_t *row = buf + ((size_t)y * stride);

      for (x = 0u; x < GFX2D_TEST_GLYPH_W; x++)
        {
          uint8_t cov;
          int32_t dx = (int32_t)x - 6;
          int32_t dy = (int32_t)y - 8;
          int32_t dist = (dx < 0 ? -dx : dx) + (dy < 0 ? -dy : dy);

          if (dist <= 3)
            {
              cov = 0xFFu;
            }
          else if (dist <= 7)
            {
              cov = (uint8_t)(255u - (uint32_t)(dist - 3) * 52u);
            }
          else
            {
              cov = 0u;
            }

          row[x] = cov;
        }
    }
}

static int open_and_query(os_gfx2d *out_gfx,
                          os_gfx2d_info *out_info,
                          const char **out_label)
{
  const char *label = NULL;
  os_result res;

  *out_gfx = OS_GFX2D_INVALID;
  res = open_gfx2d(out_gfx, &label);
  if (res.code != OS_OK)
    {
      printf("[FAIL] open_gfx2d(%s) failed (code=%u detail=%u)\n",
             label != NULL ? label : "?",
             (unsigned int)res.code,
             (unsigned int)os_gfx2d_result_detail(res));
      return 1;
    }

  if (out_label != NULL)
    {
      *out_label = label;
    }

  if (out_info != NULL)
    {
      memset(out_info, 0, sizeof(*out_info));
      res = os_gfx2d_get_info(*out_gfx, out_info);
      if (res.code != OS_OK)
        {
          print_res_fail("os_gfx2d_get_info", res);
          (void)os_gfx2d_close(*out_gfx, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
          *out_gfx = OS_GFX2D_INVALID;
          return 1;
        }
    }

  return 0;
}

/* ---- Subcommand: info ---- */

static int cmd_info(void)
{
  os_gfx2d gfx;
  os_gfx2d_info info;
  os_gfx2d_state st;
  const char *label = NULL;
  os_result res;

  if (open_and_query(&gfx, &info, &label) != 0)
    {
      return 1;
    }

  memset(&st, 0, sizeof(st));
  res = os_gfx2d_get_state(gfx, &st);
  if (res.code != OS_OK)
    {
      print_res_fail("os_gfx2d_get_state", res);
      (void)os_gfx2d_close(gfx, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
      return 1;
    }

  printf("=== Typed GFX2D Info (%s) ===\n", label);
  printf("  Clock          : %" PRIu32 " Hz\n", info.clock_hz);
  printf("  Max Geometry   : %ux%u  (max_line_offset_bytes=%" PRIu32 ")\n",
         (unsigned int)info.max_width,
         (unsigned int)info.max_height,
         info.max_line_offset_bytes);
  printf("  Alignment      : surface_align_bytes=%u  src_align_bytes=%u\n",
         (unsigned int)info.surface_align_bytes,
         (unsigned int)info.src_align_bytes);
  printf("  Batch Chunk    : %u ops\n", (unsigned int)info.batch_chunk_size);
  printf("  Capabilities   : 0x%08" PRIx32 " (", info.caps);
  print_caps(info.caps);
  printf(")\n");
  printf("  Src Formats    : 0x%08" PRIx32 " (", info.supported_src_formats);
  print_formats(info.supported_src_formats);
  printf(")\n");
  printf("  Dst Formats    : 0x%08" PRIx32 " (", info.supported_dst_formats);
  print_formats(info.supported_dst_formats);
  printf(")\n");
  printf("  State          : open_sessions=%u busy=%s faulted=%s\n",
         (unsigned int)st.open_sessions,
         st.busy ? "yes" : "no",
         st.faulted ? "yes" : "no");
  printf("  Counters       : ops=%" PRIu64 " batches=%" PRIu64
         " pixels=%" PRIu64 " errors=%" PRIu32
         " aborts=%" PRIu32 " timeouts=%" PRIu32 "\n",
         st.op_count,
         st.batch_count,
         st.pixel_count,
         st.error_count,
         st.abort_count,
         st.timeout_count);

  res = os_gfx2d_close(gfx, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("os_gfx2d_close", res);
      return 1;
    }

  printf("[PASS] gfx2d info\n");
  return 0;
}

/* ---- Subcommand: fill ---- */

static int test_fill_one_format(os_gfx2d gfx, os_pixel_format fmt)
{
  const uint32_t bg_color = 0x12345678u; /* Low alpha verifies X=0xFF on XRGB/XBGR */
  const uint32_t fg_color = 0x80F0A42Cu;
  const os_rect full_r = { 0u, 0u, 32u, 16u };
  const os_rect sub_r  = { 7u, 4u, 13u, 7u };
  os_surface_spec spec;
  os_surface dst;
  uint8_t exp_bg[4];
  uint8_t exp_fg[4];
  uint32_t bpp = os_pixel_format_bpp(fmt);
  uint8_t *ptr = NULL;
  uint32_t y;
  uint32_t x;
  os_result res;
  int ret = 1;

  memset(&dst, 0, sizeof(dst));
  spec.width  = full_r.width;
  spec.height = full_r.height;
  spec.format = fmt;

  res = os_gfx2d_surface_alloc(gfx, &spec, OS_DMA_ALLOC_FAST, &dst);
  if (res.code != OS_OK)
    {
      printf("[FAIL] fill(%s): alloc failed (code=%u)\n",
             fmt_label(fmt), (unsigned int)res.code);
      return 1;
    }

  res = os_gfx2d_fill(gfx, &dst, full_r, bg_color,
                      OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("[FAIL] fill(%s): full R2M failed (code=%u detail=%u)\n",
             fmt_label(fmt), (unsigned int)res.code,
             (unsigned int)os_gfx2d_result_detail(res));
      goto out;
    }

  res = os_gfx2d_fill(gfx, &dst, sub_r, fg_color,
                      OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("[FAIL] fill(%s): subrect R2M failed (code=%u detail=%u)\n",
             fmt_label(fmt), (unsigned int)res.code,
             (unsigned int)os_gfx2d_result_detail(res));
      goto out;
    }

  if (os_surface_domain_get(&dst) != OS_SURFACE_DOMAIN_HW_DIRTY)
    {
      printf("[FAIL] fill(%s): expected HW_DIRTY domain, got %u\n",
             fmt_label(fmt), (unsigned int)os_surface_domain_get(&dst));
      goto out;
    }

  res = os_surface_map_cpu(&dst, OS_SURFACE_MAP_READ_WRITE, &ptr);
  if (res.code != OS_OK || ptr == NULL)
    {
      printf("[FAIL] fill(%s): map_cpu failed (code=%u)\n",
             fmt_label(fmt), (unsigned int)res.code);
      goto out;
    }

  encode_pixel_bytes(fmt, bg_color, true, exp_bg);
  encode_pixel_bytes(fmt, fg_color, true, exp_fg);

  for (y = 0u; y < full_r.height; y++)
    {
      const uint8_t *row = ptr + ((size_t)y * dst.stride_bytes);

      for (x = 0u; x < full_r.width; x++)
        {
          bool inside = (x >= sub_r.x && x < (uint32_t)(sub_r.x + sub_r.width) &&
                         y >= sub_r.y && y < (uint32_t)(sub_r.y + sub_r.height));
          const uint8_t *exp = inside ? exp_fg : exp_bg;
          const uint8_t *got = row + ((size_t)x * bpp);

          if (memcmp(got, exp, bpp) != 0)
            {
              printf("[FAIL] fill(%s) mismatch at (%" PRIu32 ",%" PRIu32 "): "
                     "got %02x %02x %02x %02x exp %02x %02x %02x %02x\n",
                     fmt_label(fmt), x, y,
                     got[0], bpp > 1u ? got[1] : 0u,
                     bpp > 2u ? got[2] : 0u, bpp > 3u ? got[3] : 0u,
                     exp[0], exp[1], exp[2], exp[3]);
              (void)os_surface_unmap_cpu(&dst);
              goto out;
            }
        }
    }

  (void)os_surface_unmap_cpu(&dst);
  ret = 0;

out:
  (void)os_surface_free(&dst);
  return ret;
}

static int cmd_fill(void)
{
  os_gfx2d gfx;
  os_gfx2d_info info;
  uint32_t checked = 0u;
  uint32_t failed = 0u;
  size_t i;

  if (open_and_query(&gfx, &info, NULL) != 0)
    {
      return 1;
    }

  if ((info.caps & OS_GFX2D_CAP_FILL) == 0u)
    {
      printf("[FAIL] fill: OS_GFX2D_CAP_FILL not reported\n");
      (void)os_gfx2d_close(gfx, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
      return 1;
    }

  for (i = 0u; i < (sizeof(k_dst_formats) / sizeof(k_dst_formats[0])); i++)
    {
      os_pixel_format fmt = k_dst_formats[i];

      if ((info.supported_dst_formats & OS_PIXEL_FMT_BIT(fmt)) == 0u)
        {
          continue;
        }

      checked++;
      if (test_fill_one_format(gfx, fmt) != 0)
        {
          failed++;
        }
      else
        {
          printf("  [OK] R2M fill %-8s (32x16 + subrect%s%s)\n",
                 fmt_label(fmt),
                 (fmt == OS_PIXEL_FMT_XRGB8888 || fmt == OS_PIXEL_FMT_XBGR8888)
                   ? ", X=0xFF" : "",
                 os_pixel_format_is_bgr(fmt) ? ", BGR order" : "");
        }
    }

  (void)os_gfx2d_close(gfx, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));

  if (checked == 0u || failed != 0u)
    {
      printf("[FAIL] gfx2d fill (checked=%" PRIu32 " failed=%" PRIu32 ")\n",
             checked, failed);
      return 1;
    }

  printf("[PASS] gfx2d fill (%" PRIu32 " dst formats verified)\n", checked);
  return 0;
}

/* ---- Subcommand: blit ---- */

static uint32_t pattern_argb(uint32_t x, uint32_t y)
{
  uint8_t a = (uint8_t)(((x * 19u + y * 37u) & 0xFFu));
  uint8_t r = (uint8_t)(((x * 13u + y * 5u + 17u) & 0xFFu));
  uint8_t g = (uint8_t)(((x * 7u + y * 23u + 61u) & 0xFFu));
  uint8_t b = (uint8_t)(((x * 29u + y * 11u + 97u) & 0xFFu));
  return pack_argb(a, r, g, b);
}

static int test_blit_pair(os_gfx2d gfx,
                          os_pixel_format src_fmt,
                          os_pixel_format dst_fmt,
                          bool zero_src_x,
                          bool expect_dst_x_ff)
{
  const uint16_t surf_w = 48u;
  const uint16_t surf_h = 20u;
  const os_rect src_r = { 7u, 3u, 27u, 11u };
  const uint16_t dst_x = 5u;
  const uint16_t dst_y = 4u;
  const uint32_t bg_c = 0xFF14283Cu;
  os_surface_spec s_spec = { surf_w, surf_h, src_fmt };
  os_surface_spec d_spec = { surf_w, surf_h, dst_fmt };
  os_surface src;
  os_surface dst;
  uint32_t src_bpp = os_pixel_format_bpp(src_fmt);
  uint32_t dst_bpp = os_pixel_format_bpp(dst_fmt);
  uint8_t *sptr = NULL;
  uint8_t *dptr = NULL;
  uint8_t exp_bg[4];
  uint32_t y;
  uint32_t x;
  os_result res;
  int ret = 1;

  memset(&src, 0, sizeof(src));
  memset(&dst, 0, sizeof(dst));

  res = os_gfx2d_surface_alloc(gfx, &s_spec, OS_DMA_ALLOC_FAST, &src);
  if (res.code != OS_OK)
    {
      print_res_fail("blit src alloc", res);
      return 1;
    }

  res = os_gfx2d_surface_alloc(gfx, &d_spec, OS_DMA_ALLOC_FAST, &dst);
  if (res.code != OS_OK)
    {
      print_res_fail("blit dst alloc", res);
      goto out;
    }

  res = os_surface_map_cpu(&src, OS_SURFACE_MAP_WRITE_DISCARD, &sptr);
  if (res.code != OS_OK || sptr == NULL)
    {
      print_res_fail("blit src map", res);
      goto out;
    }

  for (y = 0u; y < surf_h; y++)
    {
      uint8_t *row = sptr + ((size_t)y * src.stride_bytes);

      for (x = 0u; x < surf_w; x++)
        {
          uint32_t c = pattern_argb(x, y);
          uint8_t enc[4];

          if (zero_src_x)
            {
              c &= 0x00FFFFFFu;
            }
          encode_pixel_bytes(src_fmt, c, false, enc);
          memcpy(row + ((size_t)x * src_bpp), enc, src_bpp);
        }
    }
  (void)os_surface_unmap_cpu(&src);

  res = os_gfx2d_fill(gfx, &dst, (os_rect){ 0u, 0u, surf_w, surf_h }, bg_c,
                      OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("blit dst pre-fill", res);
      goto out;
    }

  res = os_gfx2d_blit(gfx, &dst, dst_x, dst_y, &src, src_r,
                      OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("[FAIL] blit(%s->%s) failed (code=%u detail=%u)\n",
             fmt_label(src_fmt), fmt_label(dst_fmt),
             (unsigned int)res.code,
             (unsigned int)os_gfx2d_result_detail(res));
      goto out;
    }

  res = os_surface_map_cpu(&dst, OS_SURFACE_MAP_READ_WRITE, &dptr);
  if (res.code != OS_OK || dptr == NULL)
    {
      print_res_fail("blit dst map", res);
      goto out;
    }

  encode_pixel_bytes(dst_fmt, bg_c, true, exp_bg);

  for (y = 0u; y < surf_h; y++)
    {
      const uint8_t *drow = dptr + ((size_t)y * dst.stride_bytes);

      for (x = 0u; x < surf_w; x++)
        {
          const uint8_t *got = drow + ((size_t)x * dst_bpp);
          bool inside = (x >= dst_x && x < (uint32_t)(dst_x + src_r.width) &&
                         y >= dst_y && y < (uint32_t)(dst_y + src_r.height));

          if (!inside)
            {
              if (memcmp(got, exp_bg, dst_bpp) != 0)
                {
                  printf("[FAIL] blit(%s->%s) clobbered bg at (%" PRIu32 ",%" PRIu32 ")\n",
                         fmt_label(src_fmt), fmt_label(dst_fmt), x, y);
                  (void)os_surface_unmap_cpu(&dst);
                  goto out;
                }
            }
          else
            {
              uint32_t sx = (uint32_t)src_r.x + (x - dst_x);
              uint32_t sy = (uint32_t)src_r.y + (y - dst_y);
              uint32_t raw_c = pattern_argb(sx, sy);
              uint8_t src_enc[4];
              uint32_t decoded;
              uint8_t exp[4];
              uint32_t ch;

              if (zero_src_x)
                {
                  raw_c &= 0x00FFFFFFu;
                }
              encode_pixel_bytes(src_fmt, raw_c, false, src_enc);
              decoded = decode_pixel_argb(src_fmt, src_enc);
              encode_pixel_bytes(dst_fmt, decoded, expect_dst_x_ff, exp);

              if (expect_dst_x_ff && dst_bpp == 4u && got[3] != 0xFFu)
                {
                  printf("[FAIL] blit(%s->%s) X/A byte at (%" PRIu32 ",%" PRIu32
                         ") = 0x%02x (expected 0xFF)\n",
                         fmt_label(src_fmt), fmt_label(dst_fmt), x, y, got[3]);
                  (void)os_surface_unmap_cpu(&dst);
                  goto out;
                }

              for (ch = 0u; ch < dst_bpp; ch++)
                {
                  uint32_t tol = (src_fmt == OS_PIXEL_FMT_RGB565) ? 1u : 0u;
                  if (abs_diff_u8(got[ch], exp[ch]) > tol)
                    {
                      printf("[FAIL] blit(%s->%s) at (%" PRIu32 ",%" PRIu32
                             ") ch%" PRIu32 ": got=0x%02x exp=0x%02x\n",
                             fmt_label(src_fmt), fmt_label(dst_fmt),
                             x, y, ch, got[ch], exp[ch]);
                      (void)os_surface_unmap_cpu(&dst);
                      goto out;
                    }
                }
            }
        }
    }

  (void)os_surface_unmap_cpu(&dst);
  printf("  [OK] %s %s -> %s%s\n",
         (src_fmt == dst_fmt) ? "M2M    " : "M2M_PFC",
         fmt_label(src_fmt),
         fmt_label(dst_fmt),
         expect_dst_x_ff ? " (X/A==0xFF)" : "");
  ret = 0;

out:
  (void)os_surface_free(&dst);
  (void)os_surface_free(&src);
  return ret;
}

static int test_blit_padded_rgb888(os_gfx2d gfx, const os_gfx2d_info *info)
{
  const uint32_t active_bytes = GFX2D_TEST_PAD_W * 3u;
  const uint32_t total_bytes  = GFX2D_TEST_PAD_STRIDE * GFX2D_TEST_PAD_H;
  const os_rect full_r = { 0u, 0u, GFX2D_TEST_PAD_W, GFX2D_TEST_PAD_H };
  os_surface_spec spec = { GFX2D_TEST_PAD_W, GFX2D_TEST_PAD_H, OS_PIXEL_FMT_RGB888 };
  os_surface native_src;
  os_surface native_dst;
  os_surface padded;
  uint8_t *raw_pad = NULL;
  uint8_t *ptr = NULL;
  uint32_t y;
  uint32_t x;
  uint32_t eff_align;
  os_result res;
  int ret = 1;

  if ((info->caps & OS_GFX2D_CAP_BYTE_STRIDE) == 0u)
    {
      printf("  [SKIP] padded RGB888 stride: OS_GFX2D_CAP_BYTE_STRIDE unsupported\n");
      return 0;
    }

  eff_align = (info->surface_align_bytes > 64u)
                ? (uint32_t)info->surface_align_bytes : 64u;
  if ((GFX2D_TEST_PAD_STRIDE % eff_align) != 0u)
    {
      printf("  [SKIP] padded RGB888 stride=1472 incompatible with align=%" PRIu32 "\n",
             eff_align);
      return 0;
    }

  memset(&native_src, 0, sizeof(native_src));
  memset(&native_dst, 0, sizeof(native_dst));
  memset(&padded, 0, sizeof(padded));

  res = os_gfx2d_surface_alloc(gfx, &spec, OS_DMA_ALLOC_FAST, &native_src);
  if (res.code != OS_OK)
    {
      print_res_fail("padded native_src alloc", res);
      return 1;
    }

  res = os_gfx2d_surface_alloc(gfx, &spec, OS_DMA_ALLOC_FAST, &native_dst);
  if (res.code != OS_OK)
    {
      print_res_fail("padded native_dst alloc", res);
      goto out;
    }

  res = os_dma_alloc(OS_DMA_MASTER_CPU, OS_DMA_ALLOC_FAST,
                     total_bytes, eff_align, &raw_pad, NULL);
  if (res.code != OS_OK || raw_pad == NULL)
    {
      print_res_fail("padded raw os_dma_alloc", res);
      goto out;
    }

  res = os_gfx2d_surface_wrap(gfx, raw_pad, total_bytes,
                              GFX2D_TEST_PAD_STRIDE, &spec, &padded);
  if (res.code != OS_OK)
    {
      print_res_fail("padded os_gfx2d_surface_wrap", res);
      goto out;
    }

  /* Populate native_src with unique position-dependent RGB888 pattern */
  res = os_surface_map_cpu(&native_src, OS_SURFACE_MAP_WRITE_DISCARD, &ptr);
  if (res.code != OS_OK || ptr == NULL)
    {
      print_res_fail("padded native_src map", res);
      goto out;
    }
  for (y = 0u; y < GFX2D_TEST_PAD_H; y++)
    {
      uint8_t *row = ptr + ((size_t)y * native_src.stride_bytes);
      for (x = 0u; x < GFX2D_TEST_PAD_W; x++)
        {
          uint32_t c = pattern_argb(x, y);
          row[(x * 3u) + 0u] = (uint8_t)(c & 0xFFu);
          row[(x * 3u) + 1u] = (uint8_t)((c >> 8u) & 0xFFu);
          row[(x * 3u) + 2u] = (uint8_t)((c >> 16u) & 0xFFu);
        }
    }
  (void)os_surface_unmap_cpu(&native_src);

  /* Fill entire padded buffer (including 32-byte row tail) with sentinel 0xA5 */
  res = os_surface_map_cpu(&padded, OS_SURFACE_MAP_WRITE_DISCARD, &ptr);
  if (res.code != OS_OK || ptr == NULL)
    {
      print_res_fail("padded map sentinel", res);
      goto out;
    }
  memset(ptr, GFX2D_TEST_PAD_SENTINEL, total_bytes);
  (void)os_surface_unmap_cpu(&padded);

  /* Step 1: native -> padded (tests byte-granular output line offset = 32 B) */
  res = os_gfx2d_blit(gfx, &padded, 0u, 0u, &native_src, full_r,
                      OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("blit native->padded", res);
      goto out;
    }

  res = os_surface_map_cpu(&padded, OS_SURFACE_MAP_READ_WRITE, &ptr);
  if (res.code != OS_OK || ptr == NULL)
    {
      print_res_fail("padded readback map", res);
      goto out;
    }
  for (y = 0u; y < GFX2D_TEST_PAD_H; y++)
    {
      const uint8_t *row = ptr + ((size_t)y * GFX2D_TEST_PAD_STRIDE);

      for (x = 0u; x < GFX2D_TEST_PAD_W; x++)
        {
          uint32_t c = pattern_argb(x, y);
          if (row[(x * 3u) + 0u] != (uint8_t)(c & 0xFFu) ||
              row[(x * 3u) + 1u] != (uint8_t)((c >> 8u) & 0xFFu) ||
              row[(x * 3u) + 2u] != (uint8_t)((c >> 16u) & 0xFFu))
            {
              printf("[FAIL] padded OOR mismatch at (%" PRIu32 ",%" PRIu32 ")\n", x, y);
              (void)os_surface_unmap_cpu(&padded);
              goto out;
            }
        }

      for (x = active_bytes; x < GFX2D_TEST_PAD_STRIDE; x++)
        {
          if (row[x] != GFX2D_TEST_PAD_SENTINEL)
            {
              printf("[FAIL] padded tail overrun row %" PRIu32 " off %" PRIu32
                     ": got 0x%02x\n", y, x, row[x]);
              (void)os_surface_unmap_cpu(&padded);
              goto out;
            }
        }
    }
  (void)os_surface_unmap_cpu(&padded);

  /* Step 2: padded -> native (tests byte-granular source line offset = 32 B) */
  res = os_gfx2d_blit(gfx, &native_dst, 0u, 0u, &padded, full_r,
                      OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("blit padded->native", res);
      goto out;
    }

  res = os_surface_map_cpu(&native_dst, OS_SURFACE_MAP_READ_WRITE, &ptr);
  if (res.code != OS_OK || ptr == NULL)
    {
      print_res_fail("padded native_dst map", res);
      goto out;
    }
  for (y = 0u; y < GFX2D_TEST_PAD_H; y++)
    {
      const uint8_t *row = ptr + ((size_t)y * native_dst.stride_bytes);
      for (x = 0u; x < GFX2D_TEST_PAD_W; x++)
        {
          uint32_t c = pattern_argb(x, y);
          if (row[(x * 3u) + 0u] != (uint8_t)(c & 0xFFu) ||
              row[(x * 3u) + 1u] != (uint8_t)((c >> 8u) & 0xFFu) ||
              row[(x * 3u) + 2u] != (uint8_t)((c >> 16u) & 0xFFu))
            {
              printf("[FAIL] padded FGOR mismatch at (%" PRIu32 ",%" PRIu32 ")\n", x, y);
              (void)os_surface_unmap_cpu(&native_dst);
              goto out;
            }
        }
    }
  (void)os_surface_unmap_cpu(&native_dst);

  printf("  [OK] BYTE_STRIDE 480x16 RGB888 stride=1472 B (1472%%3==2, 32B tail intact)\n");
  ret = 0;

out:
  (void)os_surface_free(&padded);
  if (raw_pad != NULL)
    {
      (void)os_dma_free(raw_pad);
    }
  (void)os_surface_free(&native_dst);
  (void)os_surface_free(&native_src);
  return ret;
}

static int cmd_blit(void)
{
  static const struct
  {
    os_pixel_format src_fmt;
    os_pixel_format dst_fmt;
    bool            zero_src_x;
    bool            expect_dst_x_ff;
  } k_pairs[] =
  {
    { OS_PIXEL_FMT_RGB888,   OS_PIXEL_FMT_RGB888,   false, false },
    { OS_PIXEL_FMT_RGB565,   OS_PIXEL_FMT_RGB888,   false, false },
    { OS_PIXEL_FMT_ARGB8888, OS_PIXEL_FMT_RGB888,   false, false },
    { OS_PIXEL_FMT_RGB888,   OS_PIXEL_FMT_BGR888,   false, false },
    { OS_PIXEL_FMT_RGB888,   OS_PIXEL_FMT_XRGB8888, false, true  },
    { OS_PIXEL_FMT_XRGB8888, OS_PIXEL_FMT_ARGB8888, true,  true  }
  };
  os_gfx2d gfx;
  os_gfx2d_info info;
  uint32_t failed = 0u;
  size_t i;

  if (open_and_query(&gfx, &info, NULL) != 0)
    {
      return 1;
    }

  if ((info.caps & OS_GFX2D_CAP_BLIT) == 0u)
    {
      printf("[FAIL] blit: OS_GFX2D_CAP_BLIT not reported\n");
      (void)os_gfx2d_close(gfx, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
      return 1;
    }

  for (i = 0u; i < (sizeof(k_pairs) / sizeof(k_pairs[0])); i++)
    {
      bool is_pfc = (k_pairs[i].src_fmt != k_pairs[i].dst_fmt);

      if (is_pfc && (info.caps & OS_GFX2D_CAP_PFC) == 0u)
        {
          continue;
        }
      if ((info.supported_src_formats & OS_PIXEL_FMT_BIT(k_pairs[i].src_fmt)) == 0u ||
          (info.supported_dst_formats & OS_PIXEL_FMT_BIT(k_pairs[i].dst_fmt)) == 0u)
        {
          continue;
        }

      if (test_blit_pair(gfx, k_pairs[i].src_fmt, k_pairs[i].dst_fmt,
                         k_pairs[i].zero_src_x, k_pairs[i].expect_dst_x_ff) != 0)
        {
          failed++;
        }
    }

  if ((info.supported_src_formats & OS_PIXEL_FMT_BIT(OS_PIXEL_FMT_RGB888)) != 0u &&
      (info.supported_dst_formats & OS_PIXEL_FMT_BIT(OS_PIXEL_FMT_RGB888)) != 0u)
    {
      if (test_blit_padded_rgb888(gfx, &info) != 0)
        {
          failed++;
        }
    }

  (void)os_gfx2d_close(gfx, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));

  if (failed != 0u)
    {
      printf("[FAIL] gfx2d blit (%" PRIu32 " subtests failed)\n", failed);
      return 1;
    }

  printf("[PASS] gfx2d blit\n");
  return 0;
}

/* ---- Subcommand: blend ---- */

static bool check_argb_tol(const char *tag,
                           uint32_t x,
                           uint32_t y,
                           uint32_t got,
                           uint32_t ref,
                           bool check_alpha,
                           uint32_t tol)
{
  uint8_t ga = (uint8_t)(got >> 24u);
  uint8_t gr = (uint8_t)(got >> 16u);
  uint8_t gg = (uint8_t)(got >> 8u);
  uint8_t gb = (uint8_t)(got & 0xFFu);
  uint8_t ra = (uint8_t)(ref >> 24u);
  uint8_t rr = (uint8_t)(ref >> 16u);
  uint8_t rg = (uint8_t)(ref >> 8u);
  uint8_t rb = (uint8_t)(ref & 0xFFu);

  if ((check_alpha && abs_diff_u8(ga, ra) > tol) ||
      abs_diff_u8(gr, rr) > tol ||
      abs_diff_u8(gg, rg) > tol ||
      abs_diff_u8(gb, rb) > tol)
    {
      printf("[FAIL] %s mismatch at (%" PRIu32 ",%" PRIu32 "): "
             "got=0x%08" PRIx32 " ref=0x%08" PRIx32 " (tol=%" PRIu32 ")\n",
             tag, x, y, got, ref, tol);
      return false;
    }

  return true;
}

static int test_fill_blend(os_gfx2d gfx)
{
  const uint32_t bg_c   = 0xFF2060C0u;
  const uint32_t ov_80  = 0x80E04020u;
  const uint32_t ov_ff  = 0xFF33AA55u;
  const os_rect full_r  = { 0u, 0u, 32u, 16u };
  const os_rect half_r  = { 2u, 2u, 12u, 12u };
  const os_rect fast_r  = { 16u, 2u, 12u, 12u };
  os_surface_spec spec  = { 32u, 16u, OS_PIXEL_FMT_RGB888 };
  os_surface dst;
  uint8_t *ptr = NULL;
  uint32_t exp_80 = ref_srcover(ov_80, bg_c);
  uint32_t y;
  uint32_t x;
  os_result res;
  int ret = 1;

  memset(&dst, 0, sizeof(dst));
  res = os_gfx2d_surface_alloc(gfx, &spec, OS_DMA_ALLOC_FAST, &dst);
  if (res.code != OS_OK)
    {
      print_res_fail("fill_blend alloc", res);
      return 1;
    }

  res = os_gfx2d_fill(gfx, &dst, full_r, bg_c,
                      OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code == OS_OK)
    {
      res = os_gfx2d_fill_blend(gfx, &dst, half_r, ov_80,
                                OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
    }
  if (res.code == OS_OK)
    {
      res = os_gfx2d_fill_blend(gfx, &dst, fast_r, ov_ff,
                                OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
    }
  if (res.code != OS_OK)
    {
      print_res_fail("os_gfx2d_fill_blend", res);
      goto out;
    }

  res = os_surface_map_cpu(&dst, OS_SURFACE_MAP_READ_WRITE, &ptr);
  if (res.code != OS_OK || ptr == NULL)
    {
      print_res_fail("fill_blend map", res);
      goto out;
    }

  for (y = 0u; y < full_r.height; y++)
    {
      const uint8_t *row = ptr + ((size_t)y * dst.stride_bytes);
      for (x = 0u; x < full_r.width; x++)
        {
          uint32_t got = decode_pixel_argb(OS_PIXEL_FMT_RGB888, row + (size_t)x * 3u);
          bool in_half = (x >= half_r.x && x < (uint32_t)(half_r.x + half_r.width) &&
                          y >= half_r.y && y < (uint32_t)(half_r.y + half_r.height));
          bool in_fast = (x >= fast_r.x && x < (uint32_t)(fast_r.x + fast_r.width) &&
                          y >= fast_r.y && y < (uint32_t)(fast_r.y + fast_r.height));
          uint32_t ref = in_half ? exp_80 : (in_fast ? ov_ff : bg_c);
          uint32_t tol = in_half ? 1u : 0u;

          if (!check_argb_tol("FILL_BLEND", x, y, got, ref, false, tol))
            {
              (void)os_surface_unmap_cpu(&dst);
              goto out;
            }
        }
    }

  (void)os_surface_unmap_cpu(&dst);
  printf("  [OK] OP_FILL_BLEND (alpha=0x80 +-1 LSB + alpha=0xFF exact fast-path)\n");
  ret = 0;

out:
  (void)os_surface_free(&dst);
  return ret;
}

static int test_blend_inplace(os_gfx2d gfx, uint8_t opacity)
{
  static const uint8_t k_alphas[5] = { 0u, 64u, 128u, 192u, 255u };
  const uint32_t bg_c = 0xFF1C3A5Cu;
  const uint16_t w = 25u;
  const uint16_t h = 8u;
  os_surface_spec fg_spec  = { w, h, OS_PIXEL_FMT_ARGB8888 };
  os_surface_spec dst_spec = { w, h, OS_PIXEL_FMT_RGB888 };
  os_surface fg;
  os_surface dst;
  uint8_t *ptr = NULL;
  uint32_t y;
  uint32_t x;
  os_result res;
  int ret = 1;

  memset(&fg, 0, sizeof(fg));
  memset(&dst, 0, sizeof(dst));

  res = os_gfx2d_surface_alloc(gfx, &fg_spec, OS_DMA_ALLOC_FAST, &fg);
  if (res.code != OS_OK)
    {
      print_res_fail("blend_inplace fg alloc", res);
      return 1;
    }
  res = os_gfx2d_surface_alloc(gfx, &dst_spec, OS_DMA_ALLOC_FAST, &dst);
  if (res.code != OS_OK)
    {
      print_res_fail("blend_inplace dst alloc", res);
      goto out;
    }

  res = os_surface_map_cpu(&fg, OS_SURFACE_MAP_WRITE_DISCARD, &ptr);
  if (res.code != OS_OK || ptr == NULL)
    {
      print_res_fail("blend_inplace fg map", res);
      goto out;
    }
  for (y = 0u; y < h; y++)
    {
      uint8_t *row = ptr + ((size_t)y * fg.stride_bytes);
      for (x = 0u; x < w; x++)
        {
          uint8_t a = k_alphas[x % 5u];
          uint8_t r = (uint8_t)((x * 9u + 20u) & 0xFFu);
          uint8_t g = (uint8_t)((y * 28u + 30u) & 0xFFu);
          uint8_t b = (uint8_t)((240u - x * 6u) & 0xFFu);
          row[(x * 4u) + 0u] = b;
          row[(x * 4u) + 1u] = g;
          row[(x * 4u) + 2u] = r;
          row[(x * 4u) + 3u] = a;
        }
    }
  (void)os_surface_unmap_cpu(&fg);

  res = os_gfx2d_fill(gfx, &dst, (os_rect){ 0u, 0u, w, h }, bg_c,
                      OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code == OS_OK)
    {
      res = os_gfx2d_blend(gfx, &dst, 0u, 0u, &fg, (os_rect){ 0u, 0u, w, h },
                           opacity, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
    }
  if (res.code != OS_OK)
    {
      print_res_fail("os_gfx2d_blend", res);
      goto out;
    }

  res = os_surface_map_cpu(&dst, OS_SURFACE_MAP_READ_WRITE, &ptr);
  if (res.code != OS_OK || ptr == NULL)
    {
      print_res_fail("blend_inplace dst map", res);
      goto out;
    }
  for (y = 0u; y < h; y++)
    {
      const uint8_t *row = ptr + ((size_t)y * dst.stride_bytes);
      for (x = 0u; x < w; x++)
        {
          uint8_t a = k_alphas[x % 5u];
          uint8_t eff_a = (opacity == 0xFFu)
                            ? a : div255_round((uint32_t)a * opacity);
          uint8_t r = (uint8_t)((x * 9u + 20u) & 0xFFu);
          uint8_t g = (uint8_t)((y * 28u + 30u) & 0xFFu);
          uint8_t b = (uint8_t)((240u - x * 6u) & 0xFFu);
          uint32_t ref = ref_srcover(pack_argb(eff_a, r, g, b), bg_c);
          uint32_t got = decode_pixel_argb(OS_PIXEL_FMT_RGB888, row + (size_t)x * 3u);

          if (!check_argb_tol("BLEND(in-place)", x, y, got, ref, false, 1u))
            {
              (void)os_surface_unmap_cpu(&dst);
              goto out;
            }
        }
    }

  (void)os_surface_unmap_cpu(&dst);
  printf("  [OK] OP_BLEND in-place (BG==DST, opacity=0x%02x, +-1 LSB)\n",
         (unsigned int)opacity);
  ret = 0;

out:
  (void)os_surface_free(&dst);
  (void)os_surface_free(&fg);
  return ret;
}

static int test_blend_3surf(os_gfx2d gfx)
{
  static const uint8_t k_a[5] = { 0u, 64u, 128u, 192u, 255u };
  const uint16_t w = 25u;
  const uint16_t h = 5u;
  os_surface_spec spec = { w, h, OS_PIXEL_FMT_ARGB8888 };
  os_surface fg;
  os_surface bg;
  os_surface dst;
  os_gfx2d_cmd cmd;
  uint8_t *ptr = NULL;
  uint32_t y;
  uint32_t x;
  os_result res;
  int ret = 1;

  memset(&fg, 0, sizeof(fg));
  memset(&bg, 0, sizeof(bg));
  memset(&dst, 0, sizeof(dst));

  res = os_gfx2d_surface_alloc(gfx, &spec, OS_DMA_ALLOC_FAST, &fg);
  if (res.code != OS_OK)
    {
      print_res_fail("blend_3surf fg alloc", res);
      return 1;
    }
  res = os_gfx2d_surface_alloc(gfx, &spec, OS_DMA_ALLOC_FAST, &bg);
  if (res.code != OS_OK)
    {
      print_res_fail("blend_3surf bg alloc", res);
      goto out;
    }
  res = os_gfx2d_surface_alloc(gfx, &spec, OS_DMA_ALLOC_FAST, &dst);
  if (res.code != OS_OK)
    {
      print_res_fail("blend_3surf dst alloc", res);
      goto out;
    }

  res = os_surface_map_cpu(&fg, OS_SURFACE_MAP_WRITE_DISCARD, &ptr);
  if (res.code != OS_OK || ptr == NULL)
    {
      print_res_fail("blend_3surf fg map", res);
      goto out;
    }
  for (y = 0u; y < h; y++)
    {
      uint8_t *row = ptr + ((size_t)y * fg.stride_bytes);
      for (x = 0u; x < w; x++)
        {
          row[(x * 4u) + 0u] = (uint8_t)(40u + x * 7u);
          row[(x * 4u) + 1u] = (uint8_t)(200u - y * 30u);
          row[(x * 4u) + 2u] = (uint8_t)(220u - x * 5u);
          row[(x * 4u) + 3u] = k_a[x % 5u];
        }
    }
  (void)os_surface_unmap_cpu(&fg);

  res = os_surface_map_cpu(&bg, OS_SURFACE_MAP_WRITE_DISCARD, &ptr);
  if (res.code != OS_OK || ptr == NULL)
    {
      print_res_fail("blend_3surf bg map", res);
      goto out;
    }
  for (y = 0u; y < h; y++)
    {
      uint8_t *row = ptr + ((size_t)y * bg.stride_bytes);
      for (x = 0u; x < w; x++)
        {
          row[(x * 4u) + 0u] = (uint8_t)(180u - x * 4u);
          row[(x * 4u) + 1u] = (uint8_t)(60u + y * 35u);
          row[(x * 4u) + 2u] = (uint8_t)(30u + x * 6u);
          row[(x * 4u) + 3u] = k_a[y % 5u];
        }
    }
  (void)os_surface_unmap_cpu(&bg);

  memset(&cmd, 0, sizeof(cmd));
  cmd.op = OS_GFX2D_OP_BLEND;
  cmd.dst = &dst;
  cmd.rect = (os_rect){ 0u, 0u, w, h };
  cmd.u.blend.fg = &fg;
  cmd.u.blend.bg = &bg;
  cmd.u.blend.fg_alpha_mode = OS_GFX2D_ALPHA_PASSTHROUGH;
  cmd.u.blend.fg_alpha = 0xFFu;

  res = os_gfx2d_submit(gfx, &cmd, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("blend_3surf submit", res);
      goto out;
    }

  res = os_surface_map_cpu(&dst, OS_SURFACE_MAP_READ_WRITE, &ptr);
  if (res.code != OS_OK || ptr == NULL)
    {
      print_res_fail("blend_3surf dst map", res);
      goto out;
    }
  for (y = 0u; y < h; y++)
    {
      const uint8_t *row = ptr + ((size_t)y * dst.stride_bytes);
      for (x = 0u; x < w; x++)
        {
          uint32_t fgc = pack_argb(k_a[x % 5u],
                                   (uint8_t)(220u - x * 5u),
                                   (uint8_t)(200u - y * 30u),
                                   (uint8_t)(40u + x * 7u));
          uint32_t bgc = pack_argb(k_a[y % 5u],
                                   (uint8_t)(30u + x * 6u),
                                   (uint8_t)(60u + y * 35u),
                                   (uint8_t)(180u - x * 4u));
          uint32_t ref = ref_srcover(fgc, bgc);
          uint32_t got = decode_pixel_argb(OS_PIXEL_FMT_ARGB8888,
                                           row + (size_t)x * 4u);

          if ((ref >> 24u) == 0u)
            {
              /* Straight-alpha A_out == 0 (A_fg == 0 && A_bg == 0): output
               * alpha MUST be 0x00; RGB channels are unspecified across
               * hardware blitters (verified STM32H743 Rev V Chrom-ART
               * saturates 0/0 unsigned division to 0x00FFFFFF).
               */
              if ((got >> 24u) != 0x00u)
                {
                  printf("[FAIL] BLEND(3-surf) non-zero alpha at (%" PRIu32
                         ",%" PRIu32 "): got=0x%08" PRIx32
                         " (expected A=0x00)\n",
                         x, y, got);
                  (void)os_surface_unmap_cpu(&dst);
                  goto out;
                }
            }
          else if (!check_argb_tol("BLEND(3-surf)", x, y, got, ref, true, 1u))
            {
              (void)os_surface_unmap_cpu(&dst);
              goto out;
            }
        }
    }

  (void)os_surface_unmap_cpu(&dst);
  printf("  [OK] OP_BLEND 3-surface ARGB8888 SrcOver "
         "(Aout==0: A==0x00 RGB unspec, else +-1 LSB)\n");
  ret = 0;

out:
  (void)os_surface_free(&dst);
  (void)os_surface_free(&bg);
  (void)os_surface_free(&fg);
  return ret;
}

static int test_blend_bg(os_gfx2d gfx)
{
  static const uint8_t k_a[5] = { 0u, 64u, 128u, 192u, 255u };
  const uint32_t solid_bg = 0x8024486Cu;
  const uint16_t w = 20u;
  const uint16_t h = 6u;
  os_surface_spec spec = { w, h, OS_PIXEL_FMT_ARGB8888 };
  os_surface fg;
  os_surface dst;
  uint8_t *ptr = NULL;
  uint32_t y;
  uint32_t x;
  os_result res;
  int ret = 1;

  memset(&fg, 0, sizeof(fg));
  memset(&dst, 0, sizeof(dst));

  res = os_gfx2d_surface_alloc(gfx, &spec, OS_DMA_ALLOC_FAST, &fg);
  if (res.code != OS_OK)
    {
      print_res_fail("blend_bg fg alloc", res);
      return 1;
    }
  res = os_gfx2d_surface_alloc(gfx, &spec, OS_DMA_ALLOC_FAST, &dst);
  if (res.code != OS_OK)
    {
      print_res_fail("blend_bg dst alloc", res);
      goto out;
    }

  res = os_surface_map_cpu(&fg, OS_SURFACE_MAP_WRITE_DISCARD, &ptr);
  if (res.code != OS_OK || ptr == NULL)
    {
      print_res_fail("blend_bg fg map", res);
      goto out;
    }
  for (y = 0u; y < h; y++)
    {
      uint8_t *row = ptr + ((size_t)y * fg.stride_bytes);
      for (x = 0u; x < w; x++)
        {
          row[(x * 4u) + 0u] = (uint8_t)(24u + x * 9u);
          row[(x * 4u) + 1u] = (uint8_t)(210u - y * 24u);
          row[(x * 4u) + 2u] = (uint8_t)(230u - x * 8u);
          row[(x * 4u) + 3u] = k_a[x % 5u];
        }
    }
  (void)os_surface_unmap_cpu(&fg);

  res = os_gfx2d_blend_bg(gfx, &dst, 0u, 0u, &fg, (os_rect){ 0u, 0u, w, h },
                          solid_bg, 0xFFu,
                          OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("os_gfx2d_blend_bg", res);
      goto out;
    }

  res = os_surface_map_cpu(&dst, OS_SURFACE_MAP_READ_WRITE, &ptr);
  if (res.code != OS_OK || ptr == NULL)
    {
      print_res_fail("blend_bg dst map", res);
      goto out;
    }
  for (y = 0u; y < h; y++)
    {
      const uint8_t *row = ptr + ((size_t)y * dst.stride_bytes);
      for (x = 0u; x < w; x++)
        {
          uint32_t fgc = pack_argb(k_a[x % 5u],
                                   (uint8_t)(230u - x * 8u),
                                   (uint8_t)(210u - y * 24u),
                                   (uint8_t)(24u + x * 9u));
          uint32_t ref = ref_srcover(fgc, solid_bg);
          uint32_t got = decode_pixel_argb(OS_PIXEL_FMT_ARGB8888,
                                           row + (size_t)x * 4u);

          if (!check_argb_tol("BLEND_BG", x, y, got, ref, true, 1u))
            {
              (void)os_surface_unmap_cpu(&dst);
              goto out;
            }
        }
    }

  (void)os_surface_unmap_cpu(&dst);
  printf("  [OK] OP_BLEND_BG (FG over solid 0x%08" PRIx32 ", +-1 LSB)\n", solid_bg);
  ret = 0;

out:
  (void)os_surface_free(&dst);
  (void)os_surface_free(&fg);
  return ret;
}

static int cmd_blend(void)
{
  os_gfx2d gfx;
  os_gfx2d_info info;
  uint32_t failed = 0u;

  if (open_and_query(&gfx, &info, NULL) != 0)
    {
      return 1;
    }

  if ((info.caps & OS_GFX2D_CAP_FILL_BLEND) != 0u)
    {
      if (test_fill_blend(gfx) != 0)
        {
          failed++;
        }
    }
  else
    {
      printf("  [SKIP] OP_FILL_BLEND unsupported\n");
    }

  if ((info.caps & OS_GFX2D_CAP_BLEND) != 0u)
    {
      if (test_blend_inplace(gfx, 0xFFu) != 0)
        {
          failed++;
        }
      if ((info.caps & OS_GFX2D_CAP_ALPHA_MOD) != 0u &&
          test_blend_inplace(gfx, 0x80u) != 0)
        {
          failed++;
        }
      if (test_blend_3surf(gfx) != 0)
        {
          failed++;
        }
    }
  else
    {
      printf("  [SKIP] OP_BLEND unsupported\n");
    }

  if ((info.caps & OS_GFX2D_CAP_BLEND_BG) != 0u)
    {
      if (test_blend_bg(gfx) != 0)
        {
          failed++;
        }
    }
  else
    {
      printf("  [SKIP] OP_BLEND_BG unsupported\n");
    }

  (void)os_gfx2d_close(gfx, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));

  if (failed != 0u)
    {
      printf("[FAIL] gfx2d blend (%" PRIu32 " subtests failed)\n", failed);
      return 1;
    }

  printf("[PASS] gfx2d blend\n");
  return 0;
}

/* ---- Subcommand: mask ---- */

static uint32_t mask_ink_for_slot(uint32_t slot)
{
  uint8_t a = ((slot & 1u) == 0u) ? 0xFFu : 0x80u;
  uint8_t r = (uint8_t)(48u + ((slot * 29u) & 0xBFu));
  uint8_t g = (uint8_t)(48u + ((slot * 53u) & 0xBFu));
  uint8_t b = (uint8_t)(48u + ((slot * 71u) & 0xBFu));
  return pack_argb(a, r, g, b);
}

static int cmd_mask(void)
{
  const uint32_t bg_c = 0xFF102030u;
  const uint16_t dst_w = 256u;
  const uint16_t dst_h = 64u;
  os_gfx2d gfx;
  os_gfx2d_info info;
  os_surface_spec dst_spec = { dst_w, dst_h, OS_PIXEL_FMT_RGB888 };
  os_surface_spec back_spec = { 64u, GFX2D_TEST_GLYPH_H, OS_PIXEL_FMT_A8 };
  os_surface_spec glyph_spec = { GFX2D_TEST_GLYPH_W, GFX2D_TEST_GLYPH_H,
                                 OS_PIXEL_FMT_A8 };
  os_surface dst;
  os_surface backing;
  os_surface glyph_ro;
  os_gfx2d_cmd *cmds = NULL;
  uint8_t *back_ptr = NULL;
  uint8_t *glyph_ptr = NULL;
  uint8_t *dptr = NULL;
  uint32_t glyph_stride;
  uint32_t odd_off;
  uint32_t completed = 0u;
  uint32_t i;
  uint32_t y;
  uint32_t x;
  os_result res;
  int ret = 1;

  if (open_and_query(&gfx, &info, NULL) != 0)
    {
      return 1;
    }

  if ((info.caps & OS_GFX2D_CAP_MASK_BLEND) == 0u ||
      (info.supported_src_formats & OS_PIXEL_FMT_BIT(OS_PIXEL_FMT_A8)) == 0u)
    {
      printf("[FAIL] mask: OS_GFX2D_CAP_MASK_BLEND / A8 not supported\n");
      (void)os_gfx2d_close(gfx, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
      return 1;
    }

  memset(&dst, 0, sizeof(dst));
  memset(&backing, 0, sizeof(backing));
  memset(&glyph_ro, 0, sizeof(glyph_ro));

  cmds = (os_gfx2d_cmd *)calloc(GFX2D_TEST_MASK_BATCH_COUNT,
                                sizeof(os_gfx2d_cmd));
  if (cmds == NULL)
    {
      printf("[FAIL] mask: out of memory allocating %u cmds\n",
             (unsigned int)GFX2D_TEST_MASK_BATCH_COUNT);
      goto out;
    }

  res = os_gfx2d_surface_alloc(gfx, &dst_spec, OS_DMA_ALLOC_FAST, &dst);
  if (res.code != OS_OK)
    {
      print_res_fail("mask dst alloc", res);
      goto out;
    }

  res = os_gfx2d_surface_alloc(gfx, &back_spec, OS_DMA_ALLOC_FAST, &backing);
  if (res.code != OS_OK)
    {
      print_res_fail("mask backing alloc", res);
      goto out;
    }

  /* Place tight stride=13 A8 glyph at an unaligned odd address (+1 B) inside
   * DMA2D-reachable RAM (backing surface in AXI SRAM) to test os_surface_wrap_ro().
   */
  odd_off = (info.src_align_bytes <= 1u) ? 1u : 0u;
  glyph_stride = (info.src_align_bytes <= 1u)
                   ? GFX2D_TEST_GLYPH_W
                   : ((GFX2D_TEST_GLYPH_W + info.src_align_bytes - 1u) &
                      ~((uint32_t)info.src_align_bytes - 1u));

  res = os_surface_map_cpu(&backing, OS_SURFACE_MAP_WRITE_DISCARD, &back_ptr);
  if (res.code != OS_OK || back_ptr == NULL)
    {
      print_res_fail("mask backing map", res);
      goto out;
    }
  glyph_ptr = back_ptr + odd_off;
  fill_aa_glyph_13x16(glyph_ptr, glyph_stride);
  (void)os_surface_unmap_cpu(&backing);

  res = os_surface_wrap_ro(glyph_ptr, glyph_stride * GFX2D_TEST_GLYPH_H,
                           glyph_stride, &glyph_spec, &glyph_ro);
  if (res.code != OS_OK)
    {
      print_res_fail("os_surface_wrap_ro(A8)", res);
      goto out;
    }

  res = os_gfx2d_fill(gfx, &dst, (os_rect){ 0u, 0u, dst_w, dst_h }, bg_c,
                      OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("mask bg fill", res);
      goto out;
    }

  /* Build 32-op multi-chunk batch (32 > default chunk=16) on a 16x2 grid */
  for (i = 0u; i < GFX2D_TEST_MASK_BATCH_COUNT; i++)
    {
      uint16_t gx = (uint16_t)((i % 16u) * 16u);
      uint16_t gy = (uint16_t)((i / 16u) * 20u);

      cmds[i].op   = OS_GFX2D_OP_MASK_BLEND;
      cmds[i].dst  = &dst;
      cmds[i].rect = (os_rect){ gx, gy, GFX2D_TEST_GLYPH_W, GFX2D_TEST_GLYPH_H };
      cmds[i].u.mask_blend.mask           = &glyph_ro;
      cmds[i].u.mask_blend.bg             = &dst;
      cmds[i].u.mask_blend.color_argb8888 = mask_ink_for_slot(i);
      cmds[i].u.mask_blend.mask_x         = 0u;
      cmds[i].u.mask_blend.mask_y         = 0u;
      cmds[i].u.mask_blend.bg_x           = gx;
      cmds[i].u.mask_blend.bg_y           = gy;
    }

  res = os_gfx2d_submit_batch(gfx, cmds, GFX2D_TEST_MASK_BATCH_COUNT,
                              &completed, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code != OS_OK || completed != GFX2D_TEST_MASK_BATCH_COUNT)
    {
      printf("[FAIL] mask batch: code=%u detail=%u completed=%" PRIu32 "/%u\n",
             (unsigned int)res.code,
             (unsigned int)os_gfx2d_result_detail(res),
             completed,
             (unsigned int)GFX2D_TEST_MASK_BATCH_COUNT);
      goto out;
    }

  /* Also exercise os_gfx2d_draw_mask() inline helper at (4, 44) */
  res = os_gfx2d_draw_mask(gfx, &dst, 4u, 44u, &glyph_ro,
                           (os_rect){ 0u, 0u, GFX2D_TEST_GLYPH_W, GFX2D_TEST_GLYPH_H },
                           0xC0FFCC33u, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("os_gfx2d_draw_mask", res);
      goto out;
    }

  res = os_surface_map_cpu(&dst, OS_SURFACE_MAP_READ_WRITE, &dptr);
  if (res.code != OS_OK || dptr == NULL)
    {
      print_res_fail("mask dst map", res);
      goto out;
    }

  for (i = 0u; i < GFX2D_TEST_MASK_BATCH_COUNT; i++)
    {
      uint32_t gx = (i % 16u) * 16u;
      uint32_t gy = (i / 16u) * 20u;
      uint32_t ink = mask_ink_for_slot(i);
      uint32_t ink_a = (ink >> 24u) & 0xFFu;

      /* Single-stage (ink_a == 0xFF, NO_MODIF_ALPHA) is within +-1 LSB of the
       * rounded reference. When ink_a < 0xFF, Chrom-ART performs two-stage
       * truncating /255 (COMBINE_ALPHA then SrcOver blender), giving a proven
       * worst-case diff in [-1, +2] LSB over all [0..255]^4 inputs (verified on
       * STM32H743 Rev V at slot 5 (86,1), cov=0x2F, ink=0x80C13953,
       * bg=0xFF102030: hw floor(128*47/255)=23, R=floor(8151/255)=0x1F vs ref
       * round=24, R=0x21 -> got=0xFF1F2233 vs ref=0xFF212233).
       */
      uint32_t tol = (ink_a == 0xFFu) ? 1u : 2u;

      for (y = 0u; y < GFX2D_TEST_GLYPH_H; y++)
        {
          const uint8_t *drow = dptr + ((size_t)(gy + y) * dst.stride_bytes);
          const uint8_t *mrow = glyph_ptr + ((size_t)y * glyph_stride);

          for (x = 0u; x < GFX2D_TEST_GLYPH_W; x++)
            {
              uint8_t eff_a = (ink_a == 0xFFu)
                                ? mrow[x]
                                : div255_round(ink_a * mrow[x]);
              uint32_t fg_c = (ink & 0x00FFFFFFu) | ((uint32_t)eff_a << 24u);
              uint32_t ref  = ref_srcover(fg_c, bg_c);
              uint32_t got  = decode_pixel_argb(OS_PIXEL_FMT_RGB888,
                                                drow + (size_t)(gx + x) * 3u);

              if (!check_argb_tol("MASK_BLEND", gx + x, gy + y, got, ref,
                                  false, tol))
                {
                  (void)os_surface_unmap_cpu(&dst);
                  goto out;
                }
            }
        }
    }

  /* Verify extra os_gfx2d_draw_mask() slot at (4, 44).
   * ink_a = 0xC0 < 0xFF uses two-stage COMBINE_ALPHA + blender truncation
   * (up to +-2 LSB vs rounded ref, e.g. at (10,46) cov=99: G=81 vs 83).
   */
  for (y = 0u; y < GFX2D_TEST_GLYPH_H; y++)
    {
      const uint8_t *drow = dptr + ((size_t)(44u + y) * dst.stride_bytes);
      const uint8_t *mrow = glyph_ptr + ((size_t)y * glyph_stride);

      for (x = 0u; x < GFX2D_TEST_GLYPH_W; x++)
        {
          uint8_t eff_a = div255_round(0xC0u * mrow[x]);
          uint32_t ref  = ref_srcover(0x00FFCC33u | ((uint32_t)eff_a << 24u), bg_c);
          uint32_t got  = decode_pixel_argb(OS_PIXEL_FMT_RGB888,
                                            drow + (size_t)(4u + x) * 3u);

          if (!check_argb_tol("draw_mask", 4u + x, 44u + y, got, ref, false, 2u))
            {
              (void)os_surface_unmap_cpu(&dst);
              goto out;
            }
        }
    }

  /* Verify untouched gap column x=14 in row y=8 */
  {
    uint32_t gap = decode_pixel_argb(OS_PIXEL_FMT_RGB888,
                                     dptr + (size_t)8u * dst.stride_bytes + 14u * 3u);
    if (gap != bg_c)
      {
        printf("[FAIL] mask gap pixel (14,8) corrupted: got=0x%08" PRIx32 "\n", gap);
        (void)os_surface_unmap_cpu(&dst);
        goto out;
      }
  }

  (void)os_surface_unmap_cpu(&dst);
  printf("[PASS] gfx2d mask (batch=%" PRIu32 " ops > chunk=%u, "
         "wrap_ro stride=%" PRIu32 " B, align_off=%" PRIu32 " B, odd=%s)\n",
         completed,
         (unsigned int)info.batch_chunk_size,
         glyph_stride,
         odd_off,
         (((uintptr_t)glyph_ptr & 1u) != 0u) ? "yes" : "no");
  ret = 0;

out:
  free(cmds);
  (void)os_surface_free(&glyph_ro);
  (void)os_surface_free(&backing);
  (void)os_surface_free(&dst);
  (void)os_gfx2d_close(gfx, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  return ret;
}

/* ---- Subcommand: bench ---- */

static void print_bench_row(const char *name,
                            uint32_t iters,
                            uint64_t total_bytes,
                            uint64_t dt_ns)
{
  uint64_t ms_x100 = calc_rate_x100(dt_ns, UINT64_C(100), UINT64_C(1000000));
  uint64_t mbps_x100 = calc_mbps_x100(total_bytes, dt_ns);

  printf("  %-14s : %" PRIu32 " iters  %5" PRIu64 ".%02" PRIu64 " ms  "
         "%6" PRIu64 ".%02" PRIu64 " MB/s\n",
         name,
         iters,
         ms_x100 / 100u,
         ms_x100 % 100u,
         mbps_x100 / 100u,
         mbps_x100 % 100u);
}

static int cmd_bench(void)
{
  os_gfx2d gfx;
  os_gfx2d_info info;
  os_surface src;
  os_surface dst;
  os_surface_spec spec;
  os_dma_alloc_policy policy;
  bool use_sdram;
  uint32_t iters;
  uint32_t frame_bytes;
  uint32_t i;
  uint64_t t0;
  uint64_t dt;
  uint8_t *sptr = NULL;
  uint8_t *dptr = NULL;
  os_rect r;
  os_result res;
  int ret = 1;

  ensure_sdram_heap();
  use_sdram = has_external_bulk_heap();

  if (open_and_query(&gfx, &info, NULL) != 0)
    {
      release_owned_sdram_heap();
      return 1;
    }

  memset(&src, 0, sizeof(src));
  memset(&dst, 0, sizeof(dst));

  if (use_sdram)
    {
      spec.width  = 640u;
      spec.height = 480u;
      spec.format = OS_PIXEL_FMT_RGB888;
      policy      = OS_DMA_ALLOC_LARGE;
      iters       = 10u;
    }
  else
    {
      spec.width  = 128u;
      spec.height = 64u;
      spec.format = OS_PIXEL_FMT_RGB888;
      policy      = OS_DMA_ALLOC_FAST;
      iters       = 50u;
    }

  res = os_gfx2d_surface_alloc(gfx, &spec, policy, &src);
  if (res.code == OS_NO_MEMORY && use_sdram)
    {
      use_sdram   = false;
      spec.width  = 128u;
      spec.height = 64u;
      policy      = OS_DMA_ALLOC_FAST;
      iters       = 50u;
      res = os_gfx2d_surface_alloc(gfx, &spec, policy, &src);
    }
  if (res.code != OS_OK)
    {
      print_res_fail("bench src alloc", res);
      goto out;
    }

  res = os_gfx2d_surface_alloc(gfx, &spec, policy, &dst);
  if (res.code != OS_OK)
    {
      print_res_fail("bench dst alloc", res);
      goto out;
    }

  frame_bytes = (uint32_t)spec.width * (uint32_t)spec.height * 3u;
  r = (os_rect){ 0u, 0u, spec.width, spec.height };

  printf("=== GFX2D Bandwidth Benchmark (%ux%u RGB888 = %" PRIu32 " B, %s) ===\n",
         (unsigned int)spec.width,
         (unsigned int)spec.height,
         frame_bytes,
         use_sdram ? "OS_DMA_ALLOC_LARGE / SDRAM" : "OS_DMA_ALLOC_FAST / SRAM");

  /* Warmup + FILL */
  if ((info.caps & OS_GFX2D_CAP_FILL) != 0u)
    {
      res = os_gfx2d_fill(gfx, &src, r, 0xFF336699u,
                          OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
      if (res.code != OS_OK)
        {
          print_res_fail("bench warmup fill", res);
          goto out;
        }
      t0 = os_typed_now_ns();
      for (i = 0u; i < iters; i++)
        {
          res = os_gfx2d_fill(gfx, &dst, r, 0xFF102030u + i,
                              OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
          if (res.code != OS_OK)
            {
              print_res_fail("bench FILL", res);
              goto out;
            }
        }
      dt = os_typed_now_ns() - t0;
      print_bench_row("HW FILL (W)", iters, (uint64_t)frame_bytes * iters, dt);
    }

  /* BLIT (R + W = 2 * frame_bytes) */
  if ((info.caps & OS_GFX2D_CAP_BLIT) != 0u)
    {
      t0 = os_typed_now_ns();
      for (i = 0u; i < iters; i++)
        {
          res = os_gfx2d_blit(gfx, &dst, 0u, 0u, &src, r,
                              OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
          if (res.code != OS_OK)
            {
              print_res_fail("bench BLIT", res);
              goto out;
            }
        }
      dt = os_typed_now_ns() - t0;
      print_bench_row("HW BLIT (R+W)", iters,
                      (uint64_t)frame_bytes * 2u * iters, dt);
    }

  /* BLEND (FG R + BG R + DST W = 3 * frame_bytes) */
  if ((info.caps & (OS_GFX2D_CAP_BLEND | OS_GFX2D_CAP_ALPHA_MOD)) ==
      (OS_GFX2D_CAP_BLEND | OS_GFX2D_CAP_ALPHA_MOD))
    {
      t0 = os_typed_now_ns();
      for (i = 0u; i < iters; i++)
        {
          res = os_gfx2d_blend(gfx, &dst, 0u, 0u, &src, r, 0x80u,
                               OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
          if (res.code != OS_OK)
            {
              print_res_fail("bench BLEND", res);
              goto out;
            }
        }
      dt = os_typed_now_ns() - t0;
      print_bench_row("HW BLEND (3x)", iters,
                      (uint64_t)frame_bytes * 3u * iters, dt);
    }

  /* CPU memset / memcpy baseline */
  res = os_surface_map_cpu(&src, OS_SURFACE_MAP_WRITE_DISCARD, &sptr);
  if (res.code != OS_OK || sptr == NULL)
    {
      print_res_fail("bench cpu src map", res);
      goto out;
    }
  res = os_surface_map_cpu(&dst, OS_SURFACE_MAP_WRITE_DISCARD, &dptr);
  if (res.code != OS_OK || dptr == NULL)
    {
      (void)os_surface_unmap_cpu(&src);
      print_res_fail("bench cpu dst map", res);
      goto out;
    }

  t0 = os_typed_now_ns();
  for (i = 0u; i < iters; i++)
    {
      memset(dptr, (int)(0x5Au ^ i), frame_bytes);
    }
  dt = os_typed_now_ns() - t0;
  print_bench_row("CPU memset", iters, (uint64_t)frame_bytes * iters, dt);

  t0 = os_typed_now_ns();
  for (i = 0u; i < iters; i++)
    {
      memcpy(dptr, sptr, frame_bytes);
    }
  dt = os_typed_now_ns() - t0;
  print_bench_row("CPU memcpy", iters,
                  (uint64_t)frame_bytes * 2u * iters, dt);

  (void)os_surface_unmap_cpu(&dst);
  (void)os_surface_unmap_cpu(&src);

  printf("[PASS] gfx2d bench\n");
  ret = 0;

out:
  (void)os_surface_free(&dst);
  (void)os_surface_free(&src);
  (void)os_gfx2d_close(gfx, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  release_owned_sdram_heap();
  return ret;
}

/* ---- Subcommand: demo (CONFIG_OS_DISPLAY) ---- */

#ifdef CONFIG_OS_DISPLAY

/* Endian-independent 4-byte-aligned 8x8 ARGB8888 icon stored in const ROM/Flash */
#define _PX_T 0x00u, 0x00u, 0x00u, 0x00u
#define _PX_C 0xF8u, 0xBDu, 0x38u, 0xFFu /* Cyan  (#38BDF8, A=FF) */
#define _PX_W 0xFFu, 0xFFu, 0xFFu, 0xE0u /* White (#FFFFFF, A=E0) */
#define _PX_G 0x81u, 0xB9u, 0x10u, 0xD0u /* Emerald (#10B981, A=D0) */

static _Alignas(4) const uint8_t k_demo_icon_argb8888[8u * 8u * 4u] =
{
  _PX_T, _PX_C, _PX_C, _PX_C, _PX_C, _PX_C, _PX_C, _PX_T,
  _PX_C, _PX_W, _PX_W, _PX_C, _PX_C, _PX_G, _PX_G, _PX_C,
  _PX_C, _PX_W, _PX_C, _PX_C, _PX_G, _PX_G, _PX_C, _PX_C,
  _PX_C, _PX_C, _PX_C, _PX_W, _PX_W, _PX_C, _PX_C, _PX_C,
  _PX_C, _PX_C, _PX_G, _PX_W, _PX_W, _PX_C, _PX_C, _PX_C,
  _PX_C, _PX_G, _PX_G, _PX_C, _PX_C, _PX_W, _PX_C, _PX_C,
  _PX_C, _PX_G, _PX_C, _PX_C, _PX_W, _PX_W, _PX_C, _PX_C,
  _PX_T, _PX_C, _PX_C, _PX_C, _PX_C, _PX_C, _PX_C, _PX_T
};

#undef _PX_T
#undef _PX_C
#undef _PX_W
#undef _PX_G

static os_result open_display(os_display *out)
{
#ifdef OS_ALIAS_DISPLAY
  return os_display_open(OS_ALIAS_DISPLAY, out);
#else
  return os_display_open_path("/dev/typed/lcd0", out);
#endif
}

static void fill_gradient_logo(uint8_t *buf, uint32_t stride,
                               uint16_t w, uint16_t h)
{
  uint32_t y;
  uint32_t x;
  int32_t cx = (int32_t)w / 2;
  int32_t cy = (int32_t)h / 2;
  int32_t r_max = (cx < cy) ? cx : cy;
  int32_t r_sq = r_max * r_max;

  for (y = 0u; y < h; y++)
    {
      uint8_t *row = buf + ((size_t)y * stride);
      int32_t dy = (int32_t)y - cy;

      for (x = 0u; x < w; x++)
        {
          int32_t dx = (int32_t)x - cx;
          int32_t d2 = dx * dx + dy * dy;
          uint8_t a = 0u;

          if (d2 < r_sq)
            {
              int32_t edge = r_sq - d2;
              int32_t band = r_max * 6;
              a = (edge >= band) ? 0xFFu
                                 : (uint8_t)(((uint32_t)edge * 255u) / (uint32_t)band);
            }

          row[(x * 4u) + 0u] = (uint8_t)(248u - (x * 160u) / w);
          row[(x * 4u) + 1u] = (uint8_t)(80u + (y * 160u) / h);
          row[(x * 4u) + 2u] = (uint8_t)(40u + (x * 200u) / w);
          row[(x * 4u) + 3u] = a;
        }
    }
}

static void fill_aa_badge_32(uint8_t *buf, uint32_t stride)
{
  uint32_t y;
  uint32_t x;

  for (y = 0u; y < 32u; y++)
    {
      uint8_t *row = buf + ((size_t)y * stride);
      int32_t dy = (int32_t)y - 16;

      for (x = 0u; x < 32u; x++)
        {
          int32_t dx = (int32_t)x - 16;
          int32_t d = (dx < 0 ? -dx : dx) + (dy < 0 ? -dy : dy);
          uint8_t cov;

          if (d <= 9)
            {
              cov = 0xFFu;
            }
          else if (d <= 14)
            {
              cov = (uint8_t)(255u - (uint32_t)(d - 9) * 48u);
            }
          else
            {
              cov = 0u;
            }
          row[x] = cov;
        }
    }
}

typedef struct demo_ctx
{
  os_surface fb;
  os_surface logo;
  os_surface badge;
  os_surface flash_icon;
} demo_ctx;

static int cmd_demo(int argc, char *argv[])
{
  static const uint32_t k_smpte[8] =
  {
    0xFFE8ECEFu, 0xFFF2C94Cu, 0xFF2DC7D6u, 0xFF27AE60u,
    0xFFBB6BD9u, 0xFFEB5757u, 0xFF2F80EDu, 0xFF141B24u
  };
  static const uint32_t k_badge_colors[6] =
  {
    0xFF38BDF8u, 0xFF34D399u, 0xFFFBBF24u,
    0xFFF472B6u, 0xFFA78BFAu, 0xD0FFFFFFu
  };
  uint32_t hold_ms = GFX2D_TEST_DEMO_DEFAULT_MS;
  os_gfx2d gfx = OS_GFX2D_INVALID;
  os_gfx2d_info ginfo;
  os_display disp = OS_DISPLAY_INVALID;
  demo_ctx *ctx = NULL;
  bool fb_alloced = false;
  uint8_t *ptr = NULL;
  uint32_t i;
  uint32_t rem_ms;
  uint16_t bar_top;
  uint16_t bar_h;
  uint16_t card_x;
  uint16_t card_y;
  uint16_t card_w;
  uint16_t card_h;
  os_result res;
  int ret = 1;

  if (argc >= 3 &&
      !parse_u32_range(argv[2], 0u, GFX2D_TEST_DEMO_MAX_MS, &hold_ms))
    {
      printf("[FAIL] Invalid demo hold_ms '%s' (expected 0..%u)\n",
             argv[2], (unsigned int)GFX2D_TEST_DEMO_MAX_MS);
      return 1;
    }

  ctx = (demo_ctx *)calloc(1u, sizeof(*ctx));
  if (ctx == NULL)
    {
      printf("[FAIL] demo: out of memory\n");
      return 1;
    }

  ensure_sdram_heap();

  if (open_and_query(&gfx, &ginfo, NULL) != 0)
    {
      goto cleanup;
    }

  res = open_display(&disp);
  if (res.code != OS_OK)
    {
      printf("[FAIL] open_display failed (code=%u)\n", (unsigned int)res.code);
      goto cleanup;
    }

  (void)os_display_set_power(disp, OS_DISPLAY_POWER_OFF,
                             OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));

  res = os_display_fb_alloc(disp, NULL, &ctx->fb);
  if (res.code != OS_OK)
    {
      printf("[FAIL] os_display_fb_alloc failed (code=%u)\n", (unsigned int)res.code);
      goto cleanup;
    }
  fb_alloced = true;

  /* 1. Multi-panel SMPTE tiles + header/footer purely via DMA2D FILL */
  bar_top = (uint16_t)(ctx->fb.height / 10u);
  bar_h   = (uint16_t)(ctx->fb.height - (uint16_t)(bar_top * 2u));
  if (bar_h == 0u)
    {
      bar_h = ctx->fb.height;
      bar_top = 0u;
    }

  res = os_gfx2d_fill(gfx, &ctx->fb,
                      (os_rect){ 0u, 0u, ctx->fb.width, ctx->fb.height },
                      0xFF0B1120u, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("demo bg fill", res);
      goto cleanup;
    }

  for (i = 0u; i < 8u; i++)
    {
      uint16_t x0 = (uint16_t)((i * ctx->fb.width) / 8u);
      uint16_t x1 = (uint16_t)(((i + 1u) * ctx->fb.width) / 8u);
      if (x1 > x0)
        {
          res = os_gfx2d_fill(gfx, &ctx->fb,
                              (os_rect){ x0, bar_top, (uint16_t)(x1 - x0), bar_h },
                              k_smpte[i], OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
          if (res.code != OS_OK)
            {
              print_res_fail("demo bar fill", res);
              goto cleanup;
            }
        }
    }

  /* 2. Translucent glass card overlay via FILL_BLEND */
  card_w = (uint16_t)((ctx->fb.width * 3u) / 5u);
  card_h = (uint16_t)((ctx->fb.height * 3u) / 5u);
  card_x = (uint16_t)((ctx->fb.width - card_w) / 2u);
  card_y = (uint16_t)((ctx->fb.height - card_h) / 2u);

  if ((ginfo.caps & OS_GFX2D_CAP_FILL_BLEND) != 0u &&
      card_w >= 16u && card_h >= 16u)
    {
      res = os_gfx2d_fill_blend(gfx, &ctx->fb,
                                (os_rect){ card_x, card_y, card_w, card_h },
                                0xA40F172Au,
                                OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
      if (res.code == OS_OK)
        {
          res = os_gfx2d_fill_blend(gfx, &ctx->fb,
                                    (os_rect){ card_x, card_y, card_w, 6u },
                                    0xE038BDF8u,
                                    OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
        }
      if (res.code == OS_OK && card_h > 32u)
        {
          res = os_gfx2d_fill_blend(
              gfx, &ctx->fb,
              (os_rect){ (uint16_t)(card_x + 12u),
                         (uint16_t)(card_y + card_h - 24u),
                         (uint16_t)(card_w - 24u), 12u },
              0x48FFFFFFu,
              OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
        }
      if (res.code != OS_OK)
        {
          print_res_fail("demo glass fill_blend", res);
          goto cleanup;
        }
    }

  /* 3. Alpha-blended _Alignas(4) Flash RO icon + 64x64 procedural emblem via BLEND */
  if ((ginfo.caps & OS_GFX2D_CAP_BLEND) != 0u &&
      (ginfo.supported_src_formats & OS_PIXEL_FMT_BIT(OS_PIXEL_FMT_ARGB8888)) != 0u)
    {
      os_surface_spec icon_spec = { 8u, 8u, OS_PIXEL_FMT_ARGB8888 };

      res = os_surface_wrap_ro(k_demo_icon_argb8888,
                               sizeof(k_demo_icon_argb8888),
                               8u * 4u, &icon_spec, &ctx->flash_icon);
      if (res.code != OS_OK)
        {
          print_res_fail("demo icon wrap_ro", res);
          goto cleanup;
        }

      if (ctx->fb.width >= 24u && ctx->fb.height >= 24u)
        {
          res = os_gfx2d_blend(gfx, &ctx->fb, (uint16_t)(card_x + 12u),
                               (uint16_t)(card_y + 12u),
                               &ctx->flash_icon, (os_rect){ 0u, 0u, 8u, 8u },
                               0xFFu, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
          if (res.code != OS_OK)
            {
              print_res_fail("demo flash_icon blend", res);
              goto cleanup;
            }
        }

      if (card_w >= 88u && card_h >= 88u)
        {
          os_surface_spec logo_spec = { 64u, 64u, OS_PIXEL_FMT_ARGB8888 };

          res = os_gfx2d_surface_alloc(gfx, &logo_spec, OS_DMA_ALLOC_FAST,
                                       &ctx->logo);
          if (res.code != OS_OK)
            {
              print_res_fail("demo logo alloc", res);
              goto cleanup;
            }
          res = os_surface_map_cpu(&ctx->logo, OS_SURFACE_MAP_WRITE_DISCARD, &ptr);
          if (res.code != OS_OK || ptr == NULL)
            {
              print_res_fail("demo logo map", res);
              goto cleanup;
            }
          fill_gradient_logo(ptr, ctx->logo.stride_bytes, 64u, 64u);
          (void)os_surface_unmap_cpu(&ctx->logo);

          res = os_gfx2d_blend(gfx, &ctx->fb,
                               (uint16_t)(card_x + 24u),
                               (uint16_t)(card_y + (card_h - 64u) / 2u),
                               &ctx->logo, (os_rect){ 0u, 0u, 64u, 64u },
                               0xF0u, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
          if (res.code != OS_OK)
            {
              print_res_fail("demo emblem blend", res);
              goto cleanup;
            }
        }
    }

  /* 4. Tinted A8 anti-aliased badges via MASK_BLEND */
  if ((ginfo.caps & OS_GFX2D_CAP_MASK_BLEND) != 0u &&
      (ginfo.supported_src_formats & OS_PIXEL_FMT_BIT(OS_PIXEL_FMT_A8)) != 0u &&
      card_w >= 140u && card_h >= 64u)
    {
      os_surface_spec badge_spec = { 32u, 32u, OS_PIXEL_FMT_A8 };
      uint16_t base_x = (uint16_t)(card_x + 104u);
      uint16_t base_y = (uint16_t)(card_y + (card_h - 32u) / 2u);

      res = os_gfx2d_surface_alloc(gfx, &badge_spec, OS_DMA_ALLOC_FAST,
                                   &ctx->badge);
      if (res.code != OS_OK)
        {
          print_res_fail("demo badge alloc", res);
          goto cleanup;
        }
      res = os_surface_map_cpu(&ctx->badge, OS_SURFACE_MAP_WRITE_DISCARD, &ptr);
      if (res.code != OS_OK || ptr == NULL)
        {
          print_res_fail("demo badge map", res);
          goto cleanup;
        }
      fill_aa_badge_32(ptr, ctx->badge.stride_bytes);
      (void)os_surface_unmap_cpu(&ctx->badge);

      for (i = 0u; i < 6u; i++)
        {
          uint16_t bx = (uint16_t)(base_x + i * 40u);
          if ((uint32_t)bx + 32u > (uint32_t)(card_x + card_w - 8u))
            {
              break;
            }
          res = os_gfx2d_draw_mask(gfx, &ctx->fb, bx, base_y, &ctx->badge,
                                   (os_rect){ 0u, 0u, 32u, 32u },
                                   k_badge_colors[i],
                                   OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
          if (res.code != OS_OK)
            {
              print_res_fail("demo badge mask", res);
              goto cleanup;
            }
        }
    }

  /* Pure DMA2D rendering must leave fb strictly HW_DIRTY -> 0-byte D-Cache Clean! */
  if (os_surface_domain_get(&ctx->fb) != OS_SURFACE_DOMAIN_HW_DIRTY)
    {
      printf("[FAIL] demo: expected HW_DIRTY (0-byte clean), got domain=%u\n",
             (unsigned int)os_surface_domain_get(&ctx->fb));
      goto cleanup;
    }

  res = os_display_present(disp, &ctx->fb, NULL, 0u,
                           OS_DISPLAY_PRESENT_SYNC,
                           OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("[FAIL] demo: os_display_present failed (code=%u)\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  res = os_display_set_power(disp, OS_DISPLAY_POWER_ON,
                             OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("[FAIL] demo: os_display_set_power(ON) failed (code=%u)\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  printf("[PASS] gfx2d demo (%ux%u %s, stride=%" PRIu32
         " B, domain=HW_DIRTY, 0-byte D-Cache clean, hold=%" PRIu32 " ms)\n",
         (unsigned int)ctx->fb.width,
         (unsigned int)ctx->fb.height,
         fmt_label(ctx->fb.format),
         ctx->fb.stride_bytes,
         hold_ms);

  rem_ms = hold_ms;
  while (rem_ms > 0u)
    {
      uint32_t step = (rem_ms > 50u) ? 50u : rem_ms;
      os_typed_sleep_us(step * 1000u);
      rem_ms -= step;
    }

  ret = 0;

cleanup:
  (void)os_surface_free(&ctx->flash_icon);
  (void)os_surface_free(&ctx->badge);
  (void)os_surface_free(&ctx->logo);
  if (disp.v != 0u)
    {
      (void)os_display_set_power(disp, OS_DISPLAY_POWER_OFF,
                                 OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
      if (fb_alloced)
        {
          (void)os_display_fb_free(disp, &ctx->fb);
        }
      (void)os_display_close(disp, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
    }
  if (gfx.v != 0u)
    {
      (void)os_gfx2d_close(gfx, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
    }
  free(ctx);
  release_owned_sdram_heap();
  return ret;
}

#endif /* CONFIG_OS_DISPLAY */

/* ---- Subcommand: stress ---- */

typedef struct stress_headless_ctx
{
  os_surface     dst;
  os_surface     tile;
  os_surface     sprite;
  os_surface     mask;
  os_gfx2d_state gx_before;
  os_gfx2d_state gx_after;
  os_gfx2d_cmd   cmds[GFX2D_TEST_STRESS_BATCH_OPS];
} stress_headless_ctx;

static int run_stress_headless(os_gfx2d gfx,
                               const os_gfx2d_info *info,
                               uint32_t seconds)
{
  os_surface_spec dst_spec    = { 128u, 64u, OS_PIXEL_FMT_RGB888 };
  os_surface_spec tile_spec   = { 64u, 32u, OS_PIXEL_FMT_RGB888 };
  os_surface_spec sprite_spec = { 32u, 32u, OS_PIXEL_FMT_ARGB8888 };
  os_surface_spec mask_spec   = { GFX2D_TEST_GLYPH_W, GFX2D_TEST_GLYPH_H,
                                  OS_PIXEL_FMT_A8 };
  stress_headless_ctx *ctx;
  uint8_t *ptr = NULL;
  uint64_t t0_ns;
  uint64_t end_ns;
  uint64_t dt_ns;
  uint64_t bytes_moved = 0u;
  uint64_t local_batches = 0u;
  uint64_t local_ops = 0u;
  uint32_t errors = 0u;
  uint32_t iter = 0u;
  uint32_t i;
  os_result res;
  int ret = 1;

  ctx = (stress_headless_ctx *)calloc(1u, sizeof(*ctx));
  if (ctx == NULL)
    {
      printf("[FAIL] stress(headless): out of memory\n");
      return 1;
    }

  res = os_gfx2d_surface_alloc(gfx, &dst_spec, OS_DMA_ALLOC_FAST, &ctx->dst);
  if (res.code == OS_OK)
    {
      res = os_gfx2d_surface_alloc(gfx, &tile_spec, OS_DMA_ALLOC_FAST,
                                   &ctx->tile);
    }
  if (res.code == OS_OK)
    {
      res = os_gfx2d_surface_alloc(gfx, &sprite_spec, OS_DMA_ALLOC_FAST,
                                   &ctx->sprite);
    }
  if (res.code == OS_OK)
    {
      res = os_gfx2d_surface_alloc(gfx, &mask_spec, OS_DMA_ALLOC_FAST,
                                   &ctx->mask);
    }
  if (res.code != OS_OK)
    {
      print_res_fail("stress(headless) alloc", res);
      goto cleanup;
    }

  res = os_surface_map_cpu(&ctx->mask, OS_SURFACE_MAP_WRITE_DISCARD, &ptr);
  if (res.code != OS_OK || ptr == NULL)
    {
      print_res_fail("stress(headless) mask map", res);
      goto cleanup;
    }
  fill_aa_glyph_13x16(ptr, ctx->mask.stride_bytes);
  (void)os_surface_unmap_cpu(&ctx->mask);

  (void)os_gfx2d_fill(gfx, &ctx->tile, (os_rect){ 0u, 0u, 64u, 32u },
                      0xFF285580u, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  (void)os_gfx2d_fill(gfx, &ctx->sprite, (os_rect){ 0u, 0u, 32u, 32u },
                      0x80F08030u, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));

  (void)os_gfx2d_get_state(gfx, &ctx->gx_before);

  t0_ns = os_typed_now_ns();
  end_ns = t0_ns + ((uint64_t)seconds * UINT64_C(1000000000));

  while (os_typed_now_ns() < end_ns)
    {
      uint32_t bg_c = 0xFF000000u | ((iter * 17u) & 0xFFu) |
                      (((iter * 31u) & 0xFFu) << 8u) |
                      (((iter * 13u) & 0xFFu) << 16u);
      uint16_t tx = (uint16_t)((iter * 3u) % 64u);
      uint16_t ty = (uint16_t)((iter * 5u) % 32u);
      uint32_t done = 0u;

      res = os_gfx2d_fill(gfx, &ctx->dst, (os_rect){ 0u, 0u, 128u, 64u }, bg_c,
                          OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
      if (res.code != OS_OK)
        {
          errors++;
        }
      else
        {
          bytes_moved += 128u * 64u * 3u;
          local_batches++;
          local_ops++;
        }

      res = os_gfx2d_blit(gfx, &ctx->dst, tx, ty, &ctx->tile,
                          (os_rect){ 0u, 0u, 64u, 32u },
                          OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
      if (res.code != OS_OK)
        {
          errors++;
        }
      else
        {
          bytes_moved += 64u * 32u * 3u * 2u;
          local_batches++;
          local_ops++;
        }

      if ((info->caps & OS_GFX2D_CAP_BLEND) != 0u)
        {
          res = os_gfx2d_blend(gfx, &ctx->dst, (uint16_t)(tx / 2u), ty,
                               &ctx->sprite, (os_rect){ 0u, 0u, 32u, 32u },
                               0xFFu, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
          if (res.code != OS_OK)
            {
              errors++;
            }
          else
            {
              bytes_moved += 32u * 32u * (4u + 3u + 3u);
              local_batches++;
              local_ops++;
            }
        }

      if ((info->caps & OS_GFX2D_CAP_MASK_BLEND) != 0u)
        {
          for (i = 0u; i < GFX2D_TEST_STRESS_BATCH_OPS; i++)
            {
              uint16_t gx = (uint16_t)((i % 8u) * 15u);
              uint16_t gy = (uint16_t)((i / 8u) * 20u);

              ctx->cmds[i].op   = OS_GFX2D_OP_MASK_BLEND;
              ctx->cmds[i].dst  = &ctx->dst;
              ctx->cmds[i].rect = (os_rect){ gx, gy, GFX2D_TEST_GLYPH_W,
                                             GFX2D_TEST_GLYPH_H };
              ctx->cmds[i].u.mask_blend.mask           = &ctx->mask;
              ctx->cmds[i].u.mask_blend.bg             = &ctx->dst;
              ctx->cmds[i].u.mask_blend.color_argb8888 = mask_ink_for_slot(i + iter);
              ctx->cmds[i].u.mask_blend.mask_x         = 0u;
              ctx->cmds[i].u.mask_blend.mask_y         = 0u;
              ctx->cmds[i].u.mask_blend.bg_x           = gx;
              ctx->cmds[i].u.mask_blend.bg_y           = gy;
            }

          res = os_gfx2d_submit_batch(gfx, ctx->cmds, GFX2D_TEST_STRESS_BATCH_OPS,
                                      &done,
                                      OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
          if (res.code != OS_OK || done != GFX2D_TEST_STRESS_BATCH_OPS)
            {
              errors++;
            }
          else
            {
              bytes_moved += (uint64_t)GFX2D_TEST_STRESS_BATCH_OPS *
                             GFX2D_TEST_GLYPH_W * GFX2D_TEST_GLYPH_H * (1u + 3u + 3u);
              local_batches++;
              local_ops += done;
            }
        }

      /* Periodic readback verification on corner pixel (127, 63) */
      if ((iter & 0x3Fu) == 0u)
        {
          const uint8_t *ro_ptr = NULL;

          res = os_gfx2d_fill(gfx, &ctx->dst, (os_rect){ 124u, 60u, 4u, 4u },
                              bg_c, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
          if (res.code == OS_OK &&
              os_surface_map_cpu_ro(&ctx->dst, &ro_ptr).code == OS_OK &&
              ro_ptr != NULL)
            {
              uint32_t px = decode_pixel_argb(
                  OS_PIXEL_FMT_RGB888,
                  ro_ptr + ((size_t)63u * ctx->dst.stride_bytes) + 127u * 3u);
              if (px != bg_c)
                {
                  errors++;
                }
              (void)os_surface_unmap_cpu(&ctx->dst);
            }
          else
            {
              errors++;
            }
        }

      iter++;
    }

  dt_ns = os_typed_now_ns() - t0_ns;
  (void)os_gfx2d_get_state(gfx, &ctx->gx_after);

  {
    uint64_t bps_x100  = calc_rate_x100(local_batches, UINT64_C(100000000000), dt_ns);
    uint64_t ops_x100  = calc_rate_x100(local_ops, UINT64_C(100000000000), dt_ns);
    uint64_t mbps_x100 = calc_mbps_x100(bytes_moved, dt_ns);
    uint32_t d_gerr    = ctx->gx_after.error_count - ctx->gx_before.error_count;
    bool ok            = (errors == 0u && d_gerr == 0u);

    printf("[%s] gfx2d stress (headless, %" PRIu64 " ms): "
           "%" PRIu64 ".%02" PRIu64 " batches/s  "
           "%" PRIu64 ".%02" PRIu64 " ops/s  "
           "%" PRIu64 ".%02" PRIu64 " MB/s | "
           "errors=%" PRIu32 " gfx_err=%" PRIu32 "\n",
           ok ? "PASS" : "FAIL",
           dt_ns / UINT64_C(1000000),
           bps_x100 / 100u, bps_x100 % 100u,
           ops_x100 / 100u, ops_x100 % 100u,
           mbps_x100 / 100u, mbps_x100 % 100u,
           errors, d_gerr);
    ret = ok ? 0 : 1;
  }

cleanup:
  (void)os_surface_free(&ctx->mask);
  (void)os_surface_free(&ctx->sprite);
  (void)os_surface_free(&ctx->tile);
  (void)os_surface_free(&ctx->dst);
  free(ctx);
  return ret;
}

#if defined(CONFIG_OS_DISPLAY) && defined(OS_ALIAS_DISPLAY)

typedef struct stress_display_ctx
{
  os_surface       fbs[3];
  bool             fb_alloced[3];
  os_surface       tile;
  os_surface       sprite;
  os_surface       mask;
  os_display_state st_before;
  os_display_state st_after;
  os_gfx2d_state   gx_before;
  os_gfx2d_state   gx_after;
  os_gfx2d_cmd     cmds[GFX2D_TEST_STRESS_BATCH_OPS];
} stress_display_ctx;

static int run_stress_display(os_gfx2d gfx,
                              const os_gfx2d_info *ginfo,
                              os_display disp,
                              uint32_t seconds)
{
  stress_display_ctx *ctx;
  uint32_t buf_count = 0u;
  uint8_t *ptr = NULL;
  uint32_t fb_bpp;
  uint16_t tile_w = 128u;
  uint16_t tile_h = 96u;
  uint16_t spr_w  = 96u;
  uint16_t spr_h  = 64u;
  uint64_t t0_ns;
  uint64_t end_ns;
  uint64_t dt_ns;
  uint64_t frames = 0u;
  uint64_t bytes_moved = 0u;
  uint64_t local_batches = 0u;
  uint64_t local_ops = 0u;
  uint32_t errors = 0u;
  uint32_t i;
  bool async_mode;
  os_result res;
  int ret = 1;

  ctx = (stress_display_ctx *)calloc(1u, sizeof(*ctx));
  if (ctx == NULL)
    {
      printf("[FAIL] stress: out of memory\n");
      return 1;
    }

  (void)os_display_set_power(disp, OS_DISPLAY_POWER_OFF,
                             OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));

  for (i = 0u; i < 3u; i++)
    {
      res = os_display_fb_alloc(disp, NULL, &ctx->fbs[i]);
      if (res.code != OS_OK)
        {
          break;
        }
      ctx->fb_alloced[i] = true;
      buf_count++;
    }

  if (buf_count < 2u)
    {
      printf("[FAIL] stress: need >= 2 display framebuffers (got %" PRIu32 ")\n",
             buf_count);
      goto cleanup;
    }

  async_mode = (buf_count >= 3u);
  fb_bpp = os_pixel_format_bpp(ctx->fbs[0].format);

  if (tile_w > ctx->fbs[0].width)  tile_w = ctx->fbs[0].width;
  if (tile_h > ctx->fbs[0].height) tile_h = ctx->fbs[0].height;
  if (spr_w  > ctx->fbs[0].width)  spr_w  = ctx->fbs[0].width;
  if (spr_h  > ctx->fbs[0].height) spr_h  = ctx->fbs[0].height;

  {
    os_surface_spec t_spec = { tile_w, tile_h, ctx->fbs[0].format };
    os_surface_spec s_spec = { spr_w, spr_h, OS_PIXEL_FMT_ARGB8888 };
    os_surface_spec m_spec = { GFX2D_TEST_GLYPH_W, GFX2D_TEST_GLYPH_H,
                               OS_PIXEL_FMT_A8 };

    res = os_gfx2d_surface_alloc(gfx, &t_spec, OS_DMA_ALLOC_FAST, &ctx->tile);
    if (res.code == OS_OK)
      {
        res = os_gfx2d_surface_alloc(gfx, &s_spec, OS_DMA_ALLOC_FAST,
                                     &ctx->sprite);
      }
    if (res.code == OS_OK)
      {
        res = os_gfx2d_surface_alloc(gfx, &m_spec, OS_DMA_ALLOC_FAST,
                                     &ctx->mask);
      }
    if (res.code != OS_OK)
      {
        print_res_fail("stress offscreen alloc", res);
        goto cleanup;
      }
  }

  res = os_surface_map_cpu(&ctx->sprite, OS_SURFACE_MAP_WRITE_DISCARD, &ptr);
  if (res.code != OS_OK || ptr == NULL)
    {
      print_res_fail("stress sprite map", res);
      goto cleanup;
    }
  fill_gradient_logo(ptr, ctx->sprite.stride_bytes, spr_w, spr_h);
  (void)os_surface_unmap_cpu(&ctx->sprite);

  res = os_surface_map_cpu(&ctx->mask, OS_SURFACE_MAP_WRITE_DISCARD, &ptr);
  if (res.code != OS_OK || ptr == NULL)
    {
      print_res_fail("stress mask map", res);
      goto cleanup;
    }
  fill_aa_glyph_13x16(ptr, ctx->mask.stride_bytes);
  (void)os_surface_unmap_cpu(&ctx->mask);

  res = os_gfx2d_fill(gfx, &ctx->tile, (os_rect){ 0u, 0u, tile_w, tile_h },
                      0xFF1D4ED8u, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code == OS_OK)
    {
      res = os_gfx2d_fill(
          gfx, &ctx->fbs[0],
          (os_rect){ 0u, 0u, ctx->fbs[0].width, ctx->fbs[0].height },
          0xFF0F172Au, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
    }
  if (res.code != OS_OK)
    {
      print_res_fail("stress initial fill", res);
      goto cleanup;
    }

  res = os_display_present(disp, &ctx->fbs[0], NULL, 0u,
                           OS_DISPLAY_PRESENT_SYNC,
                           OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("[FAIL] stress: initial present failed (code=%u)\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  res = os_display_set_power(disp, OS_DISPLAY_POWER_ON,
                             OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      printf("[FAIL] stress: set_power(ON) failed (code=%u)\n",
             (unsigned int)res.code);
      goto cleanup;
    }

  (void)os_display_get_state(disp, &ctx->st_before);
  (void)os_gfx2d_get_state(gfx, &ctx->gx_before);

  t0_ns = os_typed_now_ns();
  end_ns = t0_ns + ((uint64_t)seconds * UINT64_C(1000000000));

  while (os_typed_now_ns() < end_ns)
    {
      uint32_t chosen = buf_count;
      uint32_t attempt;
      uint32_t fidx = (uint32_t)frames;
      uint32_t bg_c = 0xFF101824u + ((fidx * 3u) & 0x3Fu);
      uint16_t fw = ctx->fbs[0].width;
      uint16_t fh = ctx->fbs[0].height;
      uint16_t tx = (fw > tile_w) ? (uint16_t)((fidx * 7u) % (uint32_t)(fw - tile_w)) : 0u;
      uint16_t ty = (fh > tile_h) ? (uint16_t)((fidx * 5u) % (uint32_t)(fh - tile_h)) : 0u;
      uint16_t sx = (fw > spr_w)  ? (uint16_t)((fidx * 11u) % (uint32_t)(fw - spr_w)) : 0u;
      uint16_t sy = (fh > spr_h)  ? (uint16_t)((fidx * 3u) % (uint32_t)(fh - spr_h)) : 0u;
      uint16_t cw = (uint16_t)((fw >= 4u) ? (fw / 2u) : fw);
      uint16_t ch = (uint16_t)((fh >= 4u) ? (fh / 3u) : fh);
      uint16_t cx = (fw > cw) ? (uint16_t)((fidx * 4u) % (uint32_t)(fw - cw)) : 0u;
      uint16_t cy = (fh > ch) ? (uint16_t)((fh - ch) / 2u) : 0u;

      for (attempt = 0u; attempt < 4u && chosen == buf_count; attempt++)
        {
          for (i = 0u; i < buf_count; i++)
            {
              if (!os_display_fb_in_use(disp, &ctx->fbs[i]))
                {
                  chosen = i;
                  break;
                }
            }
          if (chosen == buf_count)
            {
              (void)os_display_wait_vsync(disp, NULL,
                                          OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
            }
        }

      if (chosen == buf_count)
        {
          errors++;
          continue;
        }

      /* Full-screen R2M FILL (deadline >= 200 ms) */
      res = os_gfx2d_fill(gfx, &ctx->fbs[chosen], (os_rect){ 0u, 0u, fw, fh },
                          bg_c, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
      if (res.code != OS_OK)
        {
          errors++;
        }
      else
        {
          bytes_moved += (uint64_t)fw * fh * fb_bpp;
          local_batches++;
          local_ops++;
        }

      /* BLIT tile */
      res = os_gfx2d_blit(gfx, &ctx->fbs[chosen], tx, ty, &ctx->tile,
                          (os_rect){ 0u, 0u, tile_w, tile_h },
                          OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
      if (res.code != OS_OK)
        {
          errors++;
        }
      else
        {
          bytes_moved += (uint64_t)tile_w * tile_h * fb_bpp * 2u;
          local_batches++;
          local_ops++;
        }

      /* Large translucent FILL_BLEND overlay */
      if ((ginfo->caps & OS_GFX2D_CAP_FILL_BLEND) != 0u)
        {
          res = os_gfx2d_fill_blend(gfx, &ctx->fbs[chosen],
                                    (os_rect){ cx, cy, cw, ch },
                                    0x7038BDF8u,
                                    OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
          if (res.code != OS_OK)
            {
              errors++;
            }
          else
            {
              bytes_moved += (uint64_t)cw * ch * fb_bpp * 2u;
              local_batches++;
              local_ops++;
            }
        }

      /* Alpha-blended ARGB8888 sprite */
      if ((ginfo->caps & OS_GFX2D_CAP_BLEND) != 0u)
        {
          res = os_gfx2d_blend(gfx, &ctx->fbs[chosen], sx, sy, &ctx->sprite,
                               (os_rect){ 0u, 0u, spr_w, spr_h }, 0xFFu,
                               OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
          if (res.code != OS_OK)
            {
              errors++;
            }
          else
            {
              bytes_moved += (uint64_t)spr_w * spr_h * (4u + fb_bpp * 2u);
              local_batches++;
              local_ops++;
            }
        }

      /* Multi-chunk A8 MASK_BLEND batch (24 > 16 ops) */
      if ((ginfo->caps & OS_GFX2D_CAP_MASK_BLEND) != 0u &&
          fw >= GFX2D_TEST_GLYPH_W && fh >= GFX2D_TEST_GLYPH_H)
        {
          uint32_t cols = fw / (GFX2D_TEST_GLYPH_W + 2u);
          uint32_t done = 0u;

          if (cols == 0u)
            {
              cols = 1u;
            }
          for (i = 0u; i < GFX2D_TEST_STRESS_BATCH_OPS; i++)
            {
              uint16_t gx = (uint16_t)(((i % cols) * (GFX2D_TEST_GLYPH_W + 2u)) %
                                       (uint32_t)(fw - GFX2D_TEST_GLYPH_W + 1u));
              uint16_t gy = (uint16_t)(((i / cols) * (GFX2D_TEST_GLYPH_H + 4u) +
                                        (fidx & 0x1Fu)) %
                                       (uint32_t)(fh - GFX2D_TEST_GLYPH_H + 1u));

              ctx->cmds[i].op   = OS_GFX2D_OP_MASK_BLEND;
              ctx->cmds[i].dst  = &ctx->fbs[chosen];
              ctx->cmds[i].rect = (os_rect){ gx, gy, GFX2D_TEST_GLYPH_W,
                                             GFX2D_TEST_GLYPH_H };
              ctx->cmds[i].u.mask_blend.mask           = &ctx->mask;
              ctx->cmds[i].u.mask_blend.bg             = &ctx->fbs[chosen];
              ctx->cmds[i].u.mask_blend.color_argb8888 = mask_ink_for_slot(i + fidx);
              ctx->cmds[i].u.mask_blend.mask_x         = 0u;
              ctx->cmds[i].u.mask_blend.mask_y         = 0u;
              ctx->cmds[i].u.mask_blend.bg_x           = gx;
              ctx->cmds[i].u.mask_blend.bg_y           = gy;
            }

          res = os_gfx2d_submit_batch(gfx, ctx->cmds, GFX2D_TEST_STRESS_BATCH_OPS,
                                      &done,
                                      OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
          if (res.code != OS_OK || done != GFX2D_TEST_STRESS_BATCH_OPS)
            {
              errors++;
            }
          else
            {
              bytes_moved += (uint64_t)GFX2D_TEST_STRESS_BATCH_OPS *
                             GFX2D_TEST_GLYPH_W * GFX2D_TEST_GLYPH_H *
                             (1u + fb_bpp * 2u);
              local_batches++;
              local_ops += done;
            }
        }

      res = os_display_present(disp, &ctx->fbs[chosen], NULL, 0u,
                               async_mode ? OS_DISPLAY_PRESENT_ASYNC
                                          : OS_DISPLAY_PRESENT_SYNC,
                               OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
      if (res.code != OS_OK)
        {
          errors++;
        }
      else
        {
          frames++;
        }
    }

  if (async_mode)
    {
      (void)os_display_wait_vsync(disp, NULL,
                                  OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
    }

  dt_ns = os_typed_now_ns() - t0_ns;
  (void)os_display_get_state(disp, &ctx->st_after);
  (void)os_gfx2d_get_state(gfx, &ctx->gx_after);

  {
    uint64_t fps_x100   = calc_rate_x100(frames, UINT64_C(100000000000), dt_ns);
    uint64_t bps_x100   = calc_rate_x100(local_batches, UINT64_C(100000000000), dt_ns);
    uint64_t ops_x100   = calc_rate_x100(local_ops, UINT64_C(100000000000), dt_ns);
    uint64_t mbps_x100  = calc_mbps_x100(bytes_moved, dt_ns);
    uint64_t d_frames   = ctx->st_after.frame_count - ctx->st_before.frame_count;
    uint64_t d_vsync    = ctx->st_after.vsync_count - ctx->st_before.vsync_count;
    uint32_t d_underrun = ctx->st_after.underrun_count - ctx->st_before.underrun_count;
    uint32_t d_tx_err   = ctx->st_after.tx_error_count - ctx->st_before.tx_error_count;
    uint32_t d_drops    = ctx->st_after.present_drops - ctx->st_before.present_drops;
    uint32_t d_gfx_err  = ctx->gx_after.error_count - ctx->gx_before.error_count;
    bool ok = (d_underrun == 0u && d_tx_err == 0u &&
               errors == 0u && d_gfx_err == 0u);

    printf("[%s] gfx2d stress (LTDC %s, %" PRIu32 " bufs, %" PRIu64 " ms): "
           "%" PRIu64 ".%02" PRIu64 " FPS  "
           "%" PRIu64 ".%02" PRIu64 " batches/s  "
           "%" PRIu64 ".%02" PRIu64 " ops/s  "
           "%" PRIu64 ".%02" PRIu64 " MB/s | "
           "delta_frames=%" PRIu64 " delta_vsync=%" PRIu64
           " drops=%" PRIu32 " delta_underrun=%" PRIu32
           " delta_tx_err=%" PRIu32 " errors=%" PRIu32
           " gfx_err=%" PRIu32 "\n",
           ok ? "PASS" : "FAIL",
           async_mode ? "ASYNC" : "SYNC",
           buf_count,
           dt_ns / UINT64_C(1000000),
           fps_x100 / 100u, fps_x100 % 100u,
           bps_x100 / 100u, bps_x100 % 100u,
           ops_x100 / 100u, ops_x100 % 100u,
           mbps_x100 / 100u, mbps_x100 % 100u,
           d_frames, d_vsync, d_drops, d_underrun, d_tx_err,
           errors, d_gfx_err);
    ret = ok ? 0 : 1;
  }

cleanup:
  (void)os_surface_free(&ctx->mask);
  (void)os_surface_free(&ctx->sprite);
  (void)os_surface_free(&ctx->tile);
  (void)os_display_set_power(disp, OS_DISPLAY_POWER_OFF,
                             OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  for (i = 0u; i < 3u; i++)
    {
      if (ctx->fb_alloced[i])
        {
          (void)os_display_fb_free(disp, &ctx->fbs[i]);
        }
    }
  free(ctx);
  return ret;
}

#endif /* CONFIG_OS_DISPLAY && OS_ALIAS_DISPLAY */

static int cmd_stress(int argc, char *argv[])
{
  uint32_t seconds = GFX2D_TEST_STRESS_DEFAULT_S;
  os_gfx2d gfx = OS_GFX2D_INVALID;
  os_gfx2d_info ginfo;
  int ret = 1;

  if (argc >= 3 &&
      !parse_u32_range(argv[2], 1u, GFX2D_TEST_STRESS_MAX_S, &seconds))
    {
      printf("[FAIL] Invalid stress duration '%s' (expected 1..%u s)\n",
             argv[2], (unsigned int)GFX2D_TEST_STRESS_MAX_S);
      return 1;
    }

  ensure_sdram_heap();

  if (open_and_query(&gfx, &ginfo, NULL) != 0)
    {
      release_owned_sdram_heap();
      return 1;
    }

#if defined(CONFIG_OS_DISPLAY) && defined(OS_ALIAS_DISPLAY)
  {
    os_display disp = OS_DISPLAY_INVALID;
    os_result dres = os_display_open(OS_ALIAS_DISPLAY, &disp);

    if (dres.code == OS_OK)
      {
        ret = run_stress_display(gfx, &ginfo, disp, seconds);
        (void)os_display_close(disp, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
      }
    else if (dres.code == OS_NOT_FOUND)
      {
        printf("  [INFO] OS_ALIAS_DISPLAY not present; running headless stress\n");
        ret = run_stress_headless(gfx, &ginfo, seconds);
      }
    else
      {
        printf("[FAIL] os_display_open(OS_ALIAS_DISPLAY) failed (code=%u)\n",
               (unsigned int)dres.code);
        ret = 1;
      }
  }
#else
  ret = run_stress_headless(gfx, &ginfo, seconds);
#endif

  (void)os_gfx2d_close(gfx, OS_DEADLINE_MS(GFX2D_TEST_DEADLINE_MS));
  release_owned_sdram_heap();
  return ret;
}

/* ---- Subcommand: all ---- */

static int cmd_all(void)
{
  uint32_t failed = 0u;

  if (cmd_info() != 0)  failed++;
  if (cmd_fill() != 0)  failed++;
  if (cmd_blit() != 0)  failed++;
  if (cmd_blend() != 0) failed++;
  if (cmd_mask() != 0)  failed++;
  if (cmd_bench() != 0) failed++;

  if (failed != 0u)
    {
      printf("[FAIL] gfx2d all: %" PRIu32 "/6 suites failed\n", failed);
      return 1;
    }

  printf("[PASS] gfx2d all: 6/6 suites passed\n");
  return 0;
}

static void print_usage(void)
{
  printf("Usage:\n");
  printf("  gfx2d_test info\n");
  printf("  gfx2d_test fill\n");
  printf("  gfx2d_test blit\n");
  printf("  gfx2d_test blend\n");
  printf("  gfx2d_test mask\n");
  printf("  gfx2d_test bench\n");
#ifdef CONFIG_OS_DISPLAY
  printf("  gfx2d_test demo [hold_ms]\n");
#endif
  printf("  gfx2d_test stress [seconds]\n");
  printf("  gfx2d_test all\n");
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
  if (strcmp(argv[1], "fill") == 0)
    {
      return cmd_fill();
    }
  if (strcmp(argv[1], "blit") == 0)
    {
      return cmd_blit();
    }
  if (strcmp(argv[1], "blend") == 0)
    {
      return cmd_blend();
    }
  if (strcmp(argv[1], "mask") == 0)
    {
      return cmd_mask();
    }
  if (strcmp(argv[1], "bench") == 0)
    {
      return cmd_bench();
    }
#ifdef CONFIG_OS_DISPLAY
  if (strcmp(argv[1], "demo") == 0)
    {
      return cmd_demo(argc, argv);
    }
#endif
  if (strcmp(argv[1], "stress") == 0)
    {
      return cmd_stress(argc, argv);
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
  printf("gfx2d_test: CONFIG_OS_GFX2D not enabled on this board.\n");
  return 1;
}

#endif
