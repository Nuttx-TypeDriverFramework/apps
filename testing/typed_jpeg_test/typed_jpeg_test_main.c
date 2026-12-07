/* NSH built-in verification utility for OS_FAMILY_JPEG (jpeg_test):
 *   - info              : print codec caps, formats, clock, geometry, and state
 *   - roundtrip         : encode -> probe -> decode matrix (4:2:0/4:2:2/4:4:4/GRAY,
 *                         Q50/Q85/Q95, RGB565/RGB888/XRGB8888/ARGB8888, odd/1024x600,
 *                         crop encode, sub-rect & clip decode, tight dst_cap)
 *   - bench [frames]    : time full-frame encode & decode throughput (ms & MP/s)
 *   - demo [hold_ms]    : encode colorful scene & hardware-decode onto OS_ALIAS_DISPLAY
 *   - file <path> [ms]  : read VFS .jpg, probe header, hardware-decode to display/offscreen
 *   - all               : run info, roundtrip, and bench sequentially
 *
 * Strictly zero vendor HAL headers, zero parent-relative includes, zero bare
 * void* interfaces, and zero large stack temporaries (< 512 B per function).
 */
#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/dma.h>
#include <nuttx/typed/platform.h>
#include <nuttx/typed/types.h>
#ifdef CONFIG_OS_JPEG
#  include <nuttx/typed/jpeg.h>
#  include <nuttx/typed/surface.h>
#endif
#ifdef CONFIG_OS_DISPLAY
#  include <nuttx/typed/display.h>
#endif
#ifdef CONFIG_OS_GFX2D
#  include <nuttx/typed/gfx2d.h>
#endif

#include <errno.h>
#include <fcntl.h>
#include <inttypes.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <sys/stat.h>
#include <unistd.h>

#ifdef CONFIG_OS_JPEG

#define JPEG_TEST_SDRAM_PREFIX        "FMC_SDRAM"
#define JPEG_TEST_SDRAM_HEAP          "sdram_heap"
#define JPEG_TEST_DEADLINE_MS         5000u
#define JPEG_TEST_DISP_DEADLINE_MS    1000u
#define JPEG_TEST_BS_CAP_BYTES        (512u * 1024u)
#define JPEG_TEST_MAX_FILE_BYTES      (8u * 1024u * 1024u)
#define JPEG_TEST_BENCH_DEFAULT_N     20u
#define JPEG_TEST_BENCH_MAX_N         200u
#define JPEG_TEST_DEMO_DEFAULT_MS     3000u
#define JPEG_TEST_FILE_DEFAULT_MS     5000u
#define JPEG_TEST_HOLD_MAX_MS         60000u
#define JPEG_TEST_SENTINEL_A          UINT8_C(0x5A)
#define JPEG_TEST_SENTINEL_B          UINT8_C(0xA5)

static bool g_sdram_heap_owned;

typedef struct jpeg_test_buf
{
  uint8_t *ptr;
  size_t   cap;
  bool     from_dma;
} jpeg_test_buf;

typedef struct jpeg_metric
{
  uint32_t psnr_x100;
  uint32_t max_err;
  uint32_t bad_alpha;
  uint32_t bad_gray;
} jpeg_metric;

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

static const char *chroma_label(os_jpeg_chroma chroma)
{
  switch (chroma)
    {
      case OS_JPEG_CHROMA_420:  return "4:2:0";
      case OS_JPEG_CHROMA_422:  return "4:2:2";
      case OS_JPEG_CHROMA_444:  return "4:4:4";
      case OS_JPEG_CHROMA_GRAY: return "GRAY8";
      default:                  return "OTHER";
    }
}

static uint32_t chroma_cap_bit(os_jpeg_chroma chroma)
{
  switch (chroma)
    {
      case OS_JPEG_CHROMA_420:  return OS_JPEG_CAP_CHROMA_420;
      case OS_JPEG_CHROMA_422:  return OS_JPEG_CAP_CHROMA_422;
      case OS_JPEG_CHROMA_444:  return OS_JPEG_CAP_CHROMA_444;
      case OS_JPEG_CHROMA_GRAY: return OS_JPEG_CAP_CHROMA_GRAY;
      default:                  return 0u;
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
    { OS_JPEG_CAP_DECODE,          "DECODE" },
    { OS_JPEG_CAP_ENCODE,          "ENCODE" },
    { OS_JPEG_CAP_CHROMA_420,      "CHROMA_420" },
    { OS_JPEG_CAP_CHROMA_422,      "CHROMA_422" },
    { OS_JPEG_CAP_CHROMA_444,      "CHROMA_444" },
    { OS_JPEG_CAP_CHROMA_GRAY,     "CHROMA_GRAY" },
    { OS_JPEG_CAP_PROGRESSIVE_DEC, "PROGRESSIVE_DEC" },
    { OS_JPEG_CAP_MJPEG_AUTO_DHT,  "MJPEG_AUTO_DHT" },
    { OS_JPEG_CAP_RESTART_MARKERS, "RESTART_MARKERS" },
    { OS_JPEG_CAP_DIRECT_RGB_DMA,  "DIRECT_RGB_DMA" },
    { OS_JPEG_CAP_SUBRECT_CLIP,    "SUBRECT_CLIP" }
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
         (unsigned int)os_jpeg_result_detail(res));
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

static uint32_t abs_diff_u8(uint8_t a, uint8_t b)
{
  return (a >= b) ? (uint32_t)(a - b) : (uint32_t)(b - a);
}

static uint8_t clamp_u8(int32_t v)
{
  return (v < 0) ? 0u : ((v > 255) ? 255u : (uint8_t)v);
}

static uint8_t rgb_to_luma_u8(uint8_t r, uint8_t g, uint8_t b)
{
  uint32_t y = (UINT32_C(19595) * r + UINT32_C(38470) * g +
                UINT32_C(7471) * b + UINT32_C(32768)) >> 16u;
  return (y > 255u) ? 255u : (uint8_t)y;
}

static void rgb_to_ycbcr(uint8_t r, uint8_t g, uint8_t b,
                         uint8_t *out_y, uint8_t *out_cb, uint8_t *out_cr)
{
  int32_t ri = (int32_t)r;
  int32_t gi = (int32_t)g;
  int32_t bi = (int32_t)b;
  uint32_t cb_sum = (uint32_t)(-11058 * ri - 21710 * gi + 32768 * bi + 8421376);
  uint32_t cr_sum = (uint32_t)( 32768 * ri - 27439 * gi -  5329 * bi + 8421376);

  *out_y  = rgb_to_luma_u8(r, g, b);
  *out_cb = clamp_u8((int32_t)(cb_sum >> 16u));
  *out_cr = clamp_u8((int32_t)(cr_sum >> 16u));
}

static void ycbcr_to_rgb(uint8_t y, uint8_t cb, uint8_t cr,
                         uint8_t *out_r, uint8_t *out_g, uint8_t *out_b)
{
  int32_t yi = (int32_t)y;
  int32_t cbi = (int32_t)cb - 128;
  int32_t cri = (int32_t)cr - 128;
  uint32_t r_off = (uint32_t)(91881 * cri + 32768 + (256 << 16));
  uint32_t g_off = (uint32_t)(-22554 * cbi - 46802 * cri + 32768 + (256 << 16));
  uint32_t b_off = (uint32_t)(116130 * cbi + 32768 + (256 << 16));

  *out_r = clamp_u8(yi + (int32_t)(r_off >> 16u) - 256);
  *out_g = clamp_u8(yi + (int32_t)(g_off >> 16u) - 256);
  *out_b = clamp_u8(yi + (int32_t)(b_off >> 16u) - 256);
}

/* Pure-integer PSNR in dB * 100 (1000 * log10(255^2 * N / sum_sq_err)).
 * Zero libm/soft-float dependency; exact to <= 0.01 dB.
 */
static uint32_t calc_psnr_x100(uint64_t sum_sq_err, uint64_t sample_count)
{
  uint64_t num;
  uint64_t den;
  uint32_t int_part = 0u;
  uint32_t frac = 0u;
  uint64_t q;
  uint32_t i;

  if (sample_count == 0u)
    {
      return 0u;
    }

  if (sum_sq_err == 0u)
    {
      return 9999u;
    }

  num = sample_count;
  den = sum_sq_err;
  while (num > (UINT64_MAX / UINT64_C(65025)))
    {
      num >>= 1u;
      den >>= 1u;
      if (den == 0u)
        {
          return 9999u;
        }
    }
  num *= UINT64_C(65025);

  if (num <= den)
    {
      return 0u;
    }

  while (den <= (UINT64_MAX >> 1u) && num >= (den << 1u))
    {
      den <<= 1u;
      int_part++;
      if (int_part >= 34u)
        {
          return 9999u;
        }
    }

  while (num > (UINT64_MAX >> 30u))
    {
      num >>= 1u;
      den >>= 1u;
      if (den == 0u)
        {
          return 9999u;
        }
    }

  q = (num << 30u) / den;
  for (i = 0u; i < 16u; i++)
    {
      q = (q * q) >> 30u;
      if (q >= (UINT64_C(2) << 30u))
        {
          q >>= 1u;
          frac |= (UINT32_C(1) << (15u - i));
        }
    }

  {
    uint64_t log2_q16 = ((uint64_t)int_part << 16u) | (uint64_t)frac;
    uint64_t scaled = (log2_q16 * UINT64_C(30103) + UINT64_C(3276800)) /
                      UINT64_C(6553600);
    return (scaled > UINT64_C(9999)) ? 9999u : (uint32_t)scaled;
  }
}

/* Rate in MP/s * 100 = (pixels * 100_000) / dt_ns */
static uint64_t calc_mpps_x100(uint64_t total_pixels, uint64_t dt_ns)
{
  uint64_t num = total_pixels;
  uint64_t den = (dt_ns == 0u) ? 1u : dt_ns;
  const uint64_t scale = UINT64_C(100000);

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

static void sleep_ms_chunked(uint32_t hold_ms)
{
  uint32_t rem = hold_ms;

  while (rem > 0u)
    {
      uint32_t step = (rem > 50u) ? 50u : rem;
      os_typed_sleep_us(step * 1000u);
      rem -= step;
    }
}

static os_result open_jpeg(os_jpeg *out, const char **out_label)
{
#ifdef OS_ALIAS_JPEG
  if (out_label != NULL)
    {
      *out_label = "OS_ALIAS_JPEG";
    }
  return os_jpeg_open(OS_ALIAS_JPEG, out);
#else
  if (out_label != NULL)
    {
      *out_label = "/dev/typed/jpeg0";
    }
  return os_jpeg_open_path("/dev/typed/jpeg0", out);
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
          strncmp(w->name, JPEG_TEST_SDRAM_PREFIX,
                  sizeof(JPEG_TEST_SDRAM_PREFIX) - 1u) == 0)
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

/* Path B: temporarily register external SDRAM as "sdram_heap" if not mounted. */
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
  desc.name         = JPEG_TEST_SDRAM_HEAP;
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

  res = os_dma_unregister_heap(JPEG_TEST_SDRAM_HEAP);
  if (res.code == OS_OK || res.code == OS_NOT_FOUND)
    {
      g_sdram_heap_owned = false;
    }
  else
    {
      printf("[WARN] os_dma_unregister_heap(\"%s\") failed (code=%u)\n",
             JPEG_TEST_SDRAM_HEAP, (unsigned int)res.code);
    }
}

static bool alloc_large_buf(size_t cap, jpeg_test_buf *out)
{
  uint32_t align = os_dma_cache_line_bytes();
  uint8_t *ptr = NULL;
  os_result res;

  memset(out, 0, sizeof(*out));
  if (cap == 0u)
    {
      return false;
    }

  if (align < 32u)
    {
      align = 32u;
    }

  res = os_dma_alloc(OS_DMA_MASTER_CPU, OS_DMA_ALLOC_LARGE, cap, align, &ptr, NULL);
  if (res.code == OS_OK && ptr != NULL)
    {
      out->ptr = ptr;
      out->cap = cap;
      out->from_dma = true;
      return true;
    }

  ptr = (uint8_t *)malloc(cap);
  if (ptr != NULL)
    {
      out->ptr = ptr;
      out->cap = cap;
      out->from_dma = false;
      return true;
    }

  return false;
}

static void free_large_buf(jpeg_test_buf *buf)
{
  if (buf == NULL || buf->ptr == NULL)
    {
      return;
    }

  if (buf->from_dma)
    {
      (void)os_dma_free(buf->ptr);
    }
  else
    {
      free(buf->ptr);
    }

  memset(buf, 0, sizeof(*buf));
}

static void write_pixel(os_pixel_format fmt,
                        uint8_t *px,
                        uint8_t r,
                        uint8_t g,
                        uint8_t b,
                        uint8_t a)
{
  switch (fmt)
    {
      case OS_PIXEL_FMT_RGB565:
        {
          uint16_t v = (uint16_t)((((uint16_t)r & 0xF8u) << 8u) |
                                  (((uint16_t)g & 0xFCu) << 3u) |
                                  (((uint16_t)b & 0xF8u) >> 3u));
          px[0] = (uint8_t)(v & 0xFFu);
          px[1] = (uint8_t)(v >> 8u);
        }
        break;

      case OS_PIXEL_FMT_ARGB1555:
        {
          uint16_t v = (uint16_t)((((uint16_t)a & 0x80u) << 8u) |
                                  (((uint16_t)r & 0xF8u) << 7u) |
                                  (((uint16_t)g & 0xF8u) << 2u) |
                                  (((uint16_t)b & 0xF8u) >> 3u));
          px[0] = (uint8_t)(v & 0xFFu);
          px[1] = (uint8_t)(v >> 8u);
        }
        break;

      case OS_PIXEL_FMT_ARGB4444:
        {
          uint16_t v = (uint16_t)((((uint16_t)a & 0xF0u) << 8u) |
                                  (((uint16_t)r & 0xF0u) << 4u) |
                                  ((uint16_t)g & 0xF0u) |
                                  (((uint16_t)b & 0xF0u) >> 4u));
          px[0] = (uint8_t)(v & 0xFFu);
          px[1] = (uint8_t)(v >> 8u);
        }
        break;

      case OS_PIXEL_FMT_RGB888:
        px[0] = b;
        px[1] = g;
        px[2] = r;
        break;

      case OS_PIXEL_FMT_BGR888:
        px[0] = r;
        px[1] = g;
        px[2] = b;
        break;

      case OS_PIXEL_FMT_XRGB8888:
      case OS_PIXEL_FMT_ARGB8888:
        px[0] = b;
        px[1] = g;
        px[2] = r;
        px[3] = a;
        break;

      case OS_PIXEL_FMT_XBGR8888:
      case OS_PIXEL_FMT_ABGR8888:
        px[0] = r;
        px[1] = g;
        px[2] = b;
        px[3] = a;
        break;

      default:
        break;
    }
}

static void read_pixel(os_pixel_format fmt,
                       const uint8_t *px,
                       uint8_t *r,
                       uint8_t *g,
                       uint8_t *b,
                       uint8_t *a)
{
  *a = 0xFFu;
  switch (fmt)
    {
      case OS_PIXEL_FMT_RGB565:
        {
          uint16_t v = (uint16_t)px[0] | (uint16_t)((uint16_t)px[1] << 8u);
          uint8_t r5 = (uint8_t)((v >> 11u) & 0x1Fu);
          uint8_t g6 = (uint8_t)((v >> 5u) & 0x3Fu);
          uint8_t b5 = (uint8_t)(v & 0x1Fu);
          *r = (uint8_t)((r5 << 3u) | (r5 >> 2u));
          *g = (uint8_t)((g6 << 2u) | (g6 >> 4u));
          *b = (uint8_t)((b5 << 3u) | (b5 >> 2u));
        }
        break;

      case OS_PIXEL_FMT_ARGB1555:
        {
          uint16_t v = (uint16_t)px[0] | (uint16_t)((uint16_t)px[1] << 8u);
          uint8_t r5 = (uint8_t)((v >> 10u) & 0x1Fu);
          uint8_t g5 = (uint8_t)((v >> 5u) & 0x1Fu);
          uint8_t b5 = (uint8_t)(v & 0x1Fu);
          *a = ((v & 0x8000u) != 0u) ? 0xFFu : 0x00u;
          *r = (uint8_t)((r5 << 3u) | (r5 >> 2u));
          *g = (uint8_t)((g5 << 3u) | (g5 >> 2u));
          *b = (uint8_t)((b5 << 3u) | (b5 >> 2u));
        }
        break;

      case OS_PIXEL_FMT_ARGB4444:
        {
          uint16_t v = (uint16_t)px[0] | (uint16_t)((uint16_t)px[1] << 8u);
          uint8_t a4 = (uint8_t)((v >> 12u) & 0x0Fu);
          uint8_t r4 = (uint8_t)((v >> 8u) & 0x0Fu);
          uint8_t g4 = (uint8_t)((v >> 4u) & 0x0Fu);
          uint8_t b4 = (uint8_t)(v & 0x0Fu);
          *a = (uint8_t)((a4 << 4u) | a4);
          *r = (uint8_t)((r4 << 4u) | r4);
          *g = (uint8_t)((g4 << 4u) | g4);
          *b = (uint8_t)((b4 << 4u) | b4);
        }
        break;

      case OS_PIXEL_FMT_RGB888:
        *b = px[0];
        *g = px[1];
        *r = px[2];
        break;

      case OS_PIXEL_FMT_BGR888:
        *r = px[0];
        *g = px[1];
        *b = px[2];
        break;

      case OS_PIXEL_FMT_XRGB8888:
      case OS_PIXEL_FMT_ARGB8888:
        *b = px[0];
        *g = px[1];
        *r = px[2];
        *a = px[3];
        break;

      case OS_PIXEL_FMT_XBGR8888:
      case OS_PIXEL_FMT_ABGR8888:
        *r = px[0];
        *g = px[1];
        *b = px[2];
        *a = px[3];
        break;

      default:
        *r = 0u;
        *g = 0u;
        *b = 0u;
        break;
    }
}

/* Generate deterministic scenic test pattern covering:
 *  - Top half: smooth RGB gradients & warm-to-cool color sweep
 *  - Band 3: wide saturated color bars (pure Red/Green/Blue/Cyan/Magenta/Yellow/White/Black)
 *    exercising BT.601 clamp_u8 extremes (pure Red/Blue -> Cb/Cr=255)
 *  - Bottom band: smooth grayscale ramp (R == G == B -> exact Cb == Cr == 128)
 */
static void sample_test_pattern(uint32_t x,
                                uint32_t y,
                                uint32_t w,
                                uint32_t h,
                                uint8_t *out_r,
                                uint8_t *out_g,
                                uint8_t *out_b)
{
  static const uint8_t k_bars[8][3] =
  {
    { 255u,   0u,   0u }, /* Pure Red   */
    {   0u, 255u,   0u }, /* Pure Green */
    {   0u,   0u, 255u }, /* Pure Blue  */
    {   0u, 255u, 255u }, /* Cyan       */
    { 255u,   0u, 255u }, /* Magenta    */
    { 255u, 255u,   0u }, /* Yellow     */
    { 255u, 255u, 255u }, /* White      */
    {  16u,  16u,  16u }  /* Near Black */
  };
  uint32_t y_bar0 = (h * 45u) / 100u;
  uint32_t y_bar1 = (h * 75u) / 100u;
  uint32_t u = (w > 1u) ? ((x * 255u) / (w - 1u)) : 0u;
  uint32_t v = (h > 1u) ? ((y * 255u) / (h - 1u)) : 0u;

  if (y < y_bar0)
    {
      /* Smooth 2D sky-to-sunset gradient + gentle diamond wave */
      uint32_t vy = (y_bar0 > 1u) ? ((y * 255u) / (y_bar0 - 1u)) : 0u;
      uint32_t wave = (((x >> 4u) + (y >> 4u)) & 1u) ? 14u : 0u;
      uint32_t r = 32u + ((u * 180u) / 255u) + ((vy * 30u) / 255u);
      uint32_t g = 64u + ((vy * 140u) / 255u) + wave;
      uint32_t b = 220u - ((u * 140u) / 255u) + ((vy * 20u) / 255u);
      *out_r = (r > 255u) ? 255u : (uint8_t)r;
      *out_g = (g > 255u) ? 255u : (uint8_t)g;
      *out_b = (b > 255u) ? 255u : (uint8_t)b;
    }
  else if (y < y_bar1)
    {
      uint32_t idx = (w > 0u) ? ((x * 8u) / w) : 0u;
      if (idx > 7u)
        {
          idx = 7u;
        }
      *out_r = k_bars[idx][0];
      *out_g = k_bars[idx][1];
      *out_b = k_bars[idx][2];
    }
  else
    {
      /* Pure grayscale ramp (R == G == B) + subtle vertical modulation */
      uint32_t gval = (u * 235u + v * 20u) / 255u;
      uint8_t c = (gval > 255u) ? 255u : (uint8_t)gval;
      *out_r = c;
      *out_g = c;
      *out_b = c;
    }
}

static os_result fill_surface_pattern(os_surface *surf)
{
  uint8_t *base = NULL;
  uint32_t bpp = os_pixel_format_bpp(surf->format);
  uint32_t y;
  uint32_t x;
  os_result res;

  res = os_surface_map_cpu(surf, OS_SURFACE_MAP_WRITE_DISCARD, &base);
  if (res.code != OS_OK || base == NULL)
    {
      return (res.code != OS_OK) ? res : ((os_result){ OS_IO_ERROR, OS_DOMAIN_CORE, 0u, 0u });
    }

  for (y = 0u; y < surf->height; y++)
    {
      uint8_t *row = base + ((size_t)y * surf->stride_bytes);

      for (x = 0u; x < surf->width; x++)
        {
          uint8_t r;
          uint8_t g;
          uint8_t b;
          uint8_t a = (uint8_t)(0x40u + ((x + y) & 0x7Fu));

          sample_test_pattern(x, y, surf->width, surf->height, &r, &g, &b);
          write_pixel(surf->format, row + ((size_t)x * bpp), r, g, b, a);
        }
    }

  return os_surface_unmap_cpu(surf);
}

static os_result fill_surface_byte(os_surface *surf, uint8_t value)
{
  uint8_t *base = NULL;
  os_result res;

  res = os_surface_map_cpu(surf, OS_SURFACE_MAP_WRITE_DISCARD, &base);
  if (res.code != OS_OK || base == NULL)
    {
      return (res.code != OS_OK) ? res : ((os_result){ OS_IO_ERROR, OS_DOMAIN_CORE, 0u, 0u });
    }

  memset(base, value, surf->size_bytes);
  return os_surface_unmap_cpu(surf);
}

static os_result compare_surfaces_rect(os_surface *src,
                                       uint16_t src_x,
                                       uint16_t src_y,
                                       os_surface *dst,
                                       uint16_t dst_x,
                                       uint16_t dst_y,
                                       uint16_t width,
                                       uint16_t height,
                                       os_jpeg_chroma chroma,
                                       bool check_opaque_alpha,
                                       jpeg_metric *out)
{
  const uint8_t *src_base = NULL;
  const uint8_t *dst_base = NULL;
  uint32_t src_bpp = os_pixel_format_bpp(src->format);
  uint32_t dst_bpp = os_pixel_format_bpp(dst->format);
  uint64_t sum_sq = 0u;
  uint64_t samples = 0u;
  uint32_t max_err = 0u;
  uint32_t bad_alpha = 0u;
  uint32_t bad_gray = 0u;
  os_result res;

  memset(out, 0, sizeof(*out));

  res = os_surface_map_cpu_ro(src, &src_base);
  if (res.code != OS_OK || src_base == NULL)
    {
      return (res.code != OS_OK) ? res : ((os_result){ OS_IO_ERROR, OS_DOMAIN_CORE, 0u, 0u });
    }

  res = os_surface_map_cpu_ro(dst, &dst_base);
  if (res.code != OS_OK || dst_base == NULL)
    {
      (void)os_surface_unmap_cpu(src);
      return (res.code != OS_OK) ? res : ((os_result){ OS_IO_ERROR, OS_DOMAIN_CORE, 0u, 0u });
    }

  if (chroma == OS_JPEG_CHROMA_420 || chroma == OS_JPEG_CHROMA_422)
    {
      uint32_t bh = (chroma == OS_JPEG_CHROMA_420) ? 2u : 1u;
      uint32_t by;
      uint32_t bx;

      for (by = 0u; by < height; by += bh)
        {
          for (bx = 0u; bx < width; bx += 2u)
            {
              uint8_t y_blk[2][2];
              uint32_t cb_sum = 0u;
              uint32_t cr_sum = 0u;
              uint8_t cb_avg;
              uint8_t cr_avg;
              uint32_t dy;
              uint32_t dx;

              for (dy = 0u; dy < bh; dy++)
                {
                  uint32_t cy = (by + dy < height) ? (by + dy) : ((uint32_t)height - 1u);
                  const uint8_t *srow = src_base + ((size_t)(src_y + cy) * src->stride_bytes);

                  for (dx = 0u; dx < 2u; dx++)
                    {
                      uint32_t cx = (bx + dx < width) ? (bx + dx) : ((uint32_t)width - 1u);
                      uint8_t sr;
                      uint8_t sg;
                      uint8_t sb;
                      uint8_t sa;
                      uint8_t cb;
                      uint8_t cr;

                      read_pixel(src->format, srow + ((size_t)(src_x + cx) * src_bpp),
                                 &sr, &sg, &sb, &sa);
                      rgb_to_ycbcr(sr, sg, sb, &y_blk[dy][dx], &cb, &cr);
                      cb_sum += cb;
                      cr_sum += cr;
                    }
                }

              if (bh == 2u)
                {
                  cb_avg = (uint8_t)((cb_sum + 2u) >> 2u);
                  cr_avg = (uint8_t)((cr_sum + 2u) >> 2u);
                }
              else
                {
                  cb_avg = (uint8_t)((cb_sum + 1u) >> 1u);
                  cr_avg = (uint8_t)((cr_sum + 1u) >> 1u);
                }

              for (dy = 0u; dy < bh && (by + dy) < height; dy++)
                {
                  const uint8_t *drow = dst_base + ((size_t)(dst_y + by + dy) * dst->stride_bytes);

                  for (dx = 0u; dx < 2u && (bx + dx) < width; dx++)
                    {
                      uint8_t ref_r;
                      uint8_t ref_g;
                      uint8_t ref_b;
                      uint8_t dr;
                      uint8_t dg;
                      uint8_t db;
                      uint8_t da;
                      uint32_t er;
                      uint32_t eg;
                      uint32_t eb;

                      ycbcr_to_rgb(y_blk[dy][dx], cb_avg, cr_avg, &ref_r, &ref_g, &ref_b);
                      read_pixel(dst->format, drow + ((size_t)(dst_x + bx + dx) * dst_bpp),
                                 &dr, &dg, &db, &da);

                      if (check_opaque_alpha && da != 0xFFu)
                        {
                          bad_alpha++;
                        }

                      er = abs_diff_u8(ref_r, dr);
                      eg = abs_diff_u8(ref_g, dg);
                      eb = abs_diff_u8(ref_b, db);

                      sum_sq += (uint64_t)er * er + (uint64_t)eg * eg + (uint64_t)eb * eb;
                      samples += 3u;
                      if (er > max_err)
                        {
                          max_err = er;
                        }
                      if (eg > max_err)
                        {
                          max_err = eg;
                        }
                      if (eb > max_err)
                        {
                          max_err = eb;
                        }
                    }
                }
            }
        }
    }
  else
    {
      uint32_t y;
      uint32_t x;

      for (y = 0u; y < height; y++)
        {
          const uint8_t *srow = src_base + ((size_t)(src_y + y) * src->stride_bytes);
          const uint8_t *drow = dst_base + ((size_t)(dst_y + y) * dst->stride_bytes);

          for (x = 0u; x < width; x++)
            {
              uint8_t sr;
              uint8_t sg;
              uint8_t sb;
              uint8_t sa;
              uint8_t dr;
              uint8_t dg;
              uint8_t db;
              uint8_t da;

              read_pixel(src->format, srow + ((size_t)(src_x + x) * src_bpp),
                         &sr, &sg, &sb, &sa);
              read_pixel(dst->format, drow + ((size_t)(dst_x + x) * dst_bpp),
                         &dr, &dg, &db, &da);

              if (check_opaque_alpha && da != 0xFFu)
                {
                  bad_alpha++;
                }

              if (chroma == OS_JPEG_CHROMA_GRAY)
                {
                  uint8_t y_ref = rgb_to_luma_u8(sr, sg, sb);
                  uint8_t y_dec = rgb_to_luma_u8(dr, dg, db);
                  uint32_t dy = abs_diff_u8(y_ref, y_dec);
                  uint32_t rg = abs_diff_u8(dr, dg);
                  uint32_t gb = abs_diff_u8(dg, db);

                  sum_sq += (uint64_t)dy * dy;
                  samples++;
                  if (dy > max_err)
                    {
                      max_err = dy;
                    }
                  if (rg > 8u || gb > 8u)
                    {
                      bad_gray++;
                    }
                }
              else
                {
                  uint32_t er = abs_diff_u8(sr, dr);
                  uint32_t eg = abs_diff_u8(sg, dg);
                  uint32_t eb = abs_diff_u8(sb, db);

                  sum_sq += (uint64_t)er * er + (uint64_t)eg * eg + (uint64_t)eb * eb;
                  samples += 3u;
                  if (er > max_err)
                    {
                      max_err = er;
                    }
                  if (eg > max_err)
                    {
                      max_err = eg;
                    }
                  if (eb > max_err)
                    {
                      max_err = eb;
                    }
                }
            }
        }
    }

  (void)os_surface_unmap_cpu(dst);
  (void)os_surface_unmap_cpu(src);

  out->psnr_x100 = calc_psnr_x100(sum_sq, samples);
  out->max_err   = max_err;
  out->bad_alpha = bad_alpha;
  out->bad_gray  = bad_gray;
  return OS_RESULT_OK;
}

static os_result verify_sentinel_outside(os_surface *surf,
                                         os_rect inner,
                                         uint8_t sentinel,
                                         uint32_t *out_corrupt)
{
  const uint8_t *base = NULL;
  uint32_t bpp = os_pixel_format_bpp(surf->format);
  uint32_t corrupt = 0u;
  uint32_t y;
  uint32_t x;
  os_result res;

  *out_corrupt = 0u;
  res = os_surface_map_cpu_ro(surf, &base);
  if (res.code != OS_OK || base == NULL)
    {
      return (res.code != OS_OK) ? res : ((os_result){ OS_IO_ERROR, OS_DOMAIN_CORE, 0u, 0u });
    }

  for (y = 0u; y < surf->height; y++)
    {
      const uint8_t *row = base + ((size_t)y * surf->stride_bytes);
      bool row_inside = (y >= inner.y && y < (uint32_t)inner.y + inner.height);

      for (x = 0u; x < surf->width; x++)
        {
          bool inside = row_inside &&
                        (x >= inner.x && x < (uint32_t)inner.x + inner.width);

          if (!inside)
            {
              uint32_t k;
              const uint8_t *px = row + ((size_t)x * bpp);

              for (k = 0u; k < bpp; k++)
                {
                  if (px[k] != sentinel)
                    {
                      corrupt++;
                    }
                }
            }
        }
    }

  (void)os_surface_unmap_cpu(surf);
  *out_corrupt = corrupt;
  return OS_RESULT_OK;
}

static bool verify_jpeg_markers(const uint8_t *buf, size_t len)
{
  return buf != NULL && len >= 4u &&
         buf[0] == 0xFFu && buf[1] == 0xD8u &&
         buf[len - 2u] == 0xFFu && buf[len - 1u] == 0xD9u;
}

/* Verify pure-red/pure-blue/pure-gray bar interiors have zero clamp wraparound */
static os_result verify_color_bar_interiors(os_surface *dst,
                                            bool grayscale,
                                            uint32_t *out_bad)
{
  const uint8_t *base = NULL;
  uint32_t bpp = os_pixel_format_bpp(dst->format);
  uint32_t y_bar = (dst->height * 60u) / 100u;
  uint32_t y_gray = (dst->height * 88u) / 100u;
  uint32_t x_red = dst->width / 16u;
  uint32_t x_blue = (dst->width * 5u) / 16u;
  uint32_t x_gray = dst->width / 2u;
  uint32_t bad = 0u;
  uint8_t r;
  uint8_t g;
  uint8_t b;
  uint8_t a;
  os_result res;

  *out_bad = 0u;
  if (dst->width < 32u || dst->height < 32u)
    {
      return OS_RESULT_OK;
    }

  res = os_surface_map_cpu_ro(dst, &base);
  if (res.code != OS_OK || base == NULL)
    {
      return (res.code != OS_OK) ? res : ((os_result){ OS_IO_ERROR, OS_DOMAIN_CORE, 0u, 0u });
    }

  if (!grayscale)
    {
      /* Pure Red interior: must stay strongly red (catches Cb/Cr 256->0 wrap!) */
      read_pixel(dst->format,
                 base + ((size_t)y_bar * dst->stride_bytes) + ((size_t)x_red * bpp),
                 &r, &g, &b, &a);
      if (r < 210u || g > 45u || b > 45u)
        {
          bad++;
        }

      /* Pure Blue interior: must stay strongly blue */
      read_pixel(dst->format,
                 base + ((size_t)y_bar * dst->stride_bytes) + ((size_t)x_blue * bpp),
                 &r, &g, &b, &a);
      if (b < 210u || r > 45u || g > 45u)
        {
          bad++;
        }
    }

  /* Pure Gray interior: R == G == B within quantization tolerance */
  read_pixel(dst->format,
             base + ((size_t)y_gray * dst->stride_bytes) + ((size_t)x_gray * bpp),
             &r, &g, &b, &a);
  if (abs_diff_u8(r, g) > 12u || abs_diff_u8(g, b) > 12u)
    {
      bad++;
    }

  (void)os_surface_unmap_cpu(dst);
  *out_bad = bad;
  return OS_RESULT_OK;
}

/* ---- Subcommand: info ---- */

static int cmd_info(void)
{
  const char *label = NULL;
  os_jpeg jpeg = OS_JPEG_INVALID;
  os_jpeg_info info;
  os_jpeg_state state;
  os_result res;

  res = open_jpeg(&jpeg, &label);
  if (res.code != OS_OK)
    {
      print_res_fail("os_jpeg_open", res);
      return 1;
    }

  memset(&info, 0, sizeof(info));
  memset(&state, 0, sizeof(state));

  res = os_jpeg_get_info(jpeg, &info);
  if (res.code != OS_OK)
    {
      print_res_fail("os_jpeg_get_info", res);
      (void)os_jpeg_close(jpeg, OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
      return 1;
    }

  res = os_jpeg_get_state(jpeg, &state);
  if (res.code != OS_OK)
    {
      print_res_fail("os_jpeg_get_state", res);
      (void)os_jpeg_close(jpeg, OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
      return 1;
    }

  printf("jpeg info (%s):\n", label != NULL ? label : "unknown");
  printf("  caps       : 0x%08" PRIx32 " (", info.caps);
  print_caps(info.caps);
  printf(")\n");
  printf("  formats    : 0x%08" PRIx32 " (", info.supported_pixel_formats);
  print_formats(info.supported_pixel_formats);
  printf(")\n");
  printf("  clock      : %" PRIu32 " Hz (%" PRIu32 ".%02" PRIu32 " MHz)\n",
         info.clock_hz,
         info.clock_hz / UINT32_C(1000000),
         (info.clock_hz % UINT32_C(1000000)) / UINT32_C(10000));
  printf("  max_geom   : %ux%u\n",
         (unsigned int)info.max_width,
         (unsigned int)info.max_height);
  printf("  mcu_buf    : %" PRIu32 " B/slot\n", info.mcu_buf_bytes);
  printf("  alignment  : surface=%u B  src=%u B\n",
         (unsigned int)info.surface_align_bytes,
         (unsigned int)info.src_align_bytes);
  printf("  state      : open_sessions=%u busy=%u faulted=%u\n",
         (unsigned int)state.open_sessions,
         state.busy ? 1u : 0u,
         state.faulted ? 1u : 0u);
  printf("  counters   : decode=%" PRIu64 " encode=%" PRIu64
         " pixels=%" PRIu64 " err=%" PRIu32 " abort=%" PRIu32
         " timeout=%" PRIu32 "\n",
         state.decode_count,
         state.encode_count,
         state.pixel_count,
         state.error_count,
         state.abort_count,
         state.timeout_count);

  (void)os_jpeg_close(jpeg, OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
  printf("[PASS] jpeg info\n");
  return 0;
}

/* ---- Subcommand: roundtrip ---- */

typedef struct roundtrip_case
{
  const char     *tag;
  uint16_t        width;
  uint16_t        height;
  os_pixel_format fmt;
  os_jpeg_chroma  chroma;
  uint8_t         quality;
  uint32_t        min_psnr_x100;
  uint32_t        max_err_limit;
} roundtrip_case;

static int run_single_roundtrip(os_jpeg jpeg,
                                const os_jpeg_info *info,
                                jpeg_test_buf *bs,
                                const roundtrip_case *tc,
                                size_t *out_encoded_bytes,
                                uint32_t *out_psnr_x100)
{
  os_surface src;
  os_surface dst;
  os_surface_spec spec;
  os_jpeg_encode_opts eopts;
  os_jpeg_image_info img;
  jpeg_metric m;
  size_t encoded_len = 0u;
  uint32_t bar_bad = 0u;
  bool check_alpha;
  os_result res;
  int ret = 1;

  memset(&src, 0, sizeof(src));
  memset(&dst, 0, sizeof(dst));
  memset(&spec, 0, sizeof(spec));
  memset(&eopts, 0, sizeof(eopts));
  memset(&img, 0, sizeof(img));

  if ((info->caps & chroma_cap_bit(tc->chroma)) == 0u ||
      (info->supported_pixel_formats & OS_PIXEL_FMT_BIT(tc->fmt)) == 0u)
    {
      printf("  [SKIP] %s (%ux%u %s %s Q%u): unsupported by device\n",
             tc->tag,
             (unsigned int)tc->width, (unsigned int)tc->height,
             fmt_label(tc->fmt), chroma_label(tc->chroma),
             (unsigned int)tc->quality);
      return 0;
    }

  spec.width  = tc->width;
  spec.height = tc->height;
  spec.format = tc->fmt;

  res = os_jpeg_surface_alloc(jpeg, &spec, OS_DMA_ALLOC_LARGE, &src);
  if (res.code != OS_OK)
    {
      print_res_fail("roundtrip src alloc", res);
      goto cleanup;
    }

  res = os_jpeg_surface_alloc(jpeg, &spec, OS_DMA_ALLOC_LARGE, &dst);
  if (res.code != OS_OK)
    {
      print_res_fail("roundtrip dst alloc", res);
      goto cleanup;
    }

  res = fill_surface_pattern(&src);
  if (res.code != OS_OK)
    {
      print_res_fail("roundtrip fill src", res);
      goto cleanup;
    }

  res = fill_surface_byte(&dst, 0x00u);
  if (res.code != OS_OK)
    {
      print_res_fail("roundtrip clear dst", res);
      goto cleanup;
    }

  eopts.chroma  = tc->chroma;
  eopts.quality = tc->quality;

  res = os_jpeg_encode(jpeg, &src, bs->ptr, bs->cap, &encoded_len,
                       &eopts, OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail(tc->tag, res);
      goto cleanup;
    }

  if (!verify_jpeg_markers(bs->ptr, encoded_len))
    {
      printf("  [FAIL] %s: invalid SOI/EOI markers (len=%zu)\n",
             tc->tag, encoded_len);
      goto cleanup;
    }

  res = os_jpeg_probe(jpeg, bs->ptr, encoded_len, &img);
  if (res.code != OS_OK)
    {
      print_res_fail("roundtrip os_jpeg_probe", res);
      goto cleanup;
    }

  if (img.width != tc->width || img.height != tc->height ||
      img.chroma != tc->chroma || !img.hw_decodable ||
      img.precision_bits != 8u || !img.has_dqt)
    {
      printf("  [FAIL] %s: probe mismatch got=%ux%u chroma=%s hw=%u p=%u dqt=%u\n",
             tc->tag,
             (unsigned int)img.width, (unsigned int)img.height,
             chroma_label(img.chroma),
             img.hw_decodable ? 1u : 0u,
             (unsigned int)img.precision_bits,
             img.has_dqt ? 1u : 0u);
      goto cleanup;
    }

  res = os_jpeg_decode(jpeg, bs->ptr, encoded_len, &dst, NULL,
                       OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("roundtrip os_jpeg_decode", res);
      goto cleanup;
    }

  check_alpha = (tc->fmt == OS_PIXEL_FMT_ARGB8888 ||
                 tc->fmt == OS_PIXEL_FMT_XRGB8888 ||
                 tc->fmt == OS_PIXEL_FMT_ABGR8888 ||
                 tc->fmt == OS_PIXEL_FMT_XBGR8888);

  res = compare_surfaces_rect(&src, 0u, 0u, &dst, 0u, 0u,
                              tc->width, tc->height,
                              tc->chroma,
                              check_alpha, &m);
  if (res.code != OS_OK)
    {
      print_res_fail("roundtrip compare", res);
      goto cleanup;
    }

  res = verify_color_bar_interiors(&dst, tc->chroma == OS_JPEG_CHROMA_GRAY, &bar_bad);
  if (res.code != OS_OK)
    {
      print_res_fail("roundtrip color bars", res);
      goto cleanup;
    }

  if (m.psnr_x100 < tc->min_psnr_x100 ||
      m.max_err > tc->max_err_limit ||
      m.bad_alpha != 0u ||
      m.bad_gray != 0u ||
      bar_bad != 0u)
    {
      printf("  [FAIL] %s (%ux%u %s %s Q%u): %zu B  PSNR=%" PRIu32 ".%02" PRIu32
             " dB (min %" PRIu32 ".%02" PRIu32 ") max_err=%" PRIu32
             " bad_a=%" PRIu32 " bad_gray=%" PRIu32 " bar_bad=%" PRIu32 "\n",
             tc->tag,
             (unsigned int)tc->width, (unsigned int)tc->height,
             fmt_label(tc->fmt), chroma_label(tc->chroma),
             (unsigned int)tc->quality,
             encoded_len,
             m.psnr_x100 / 100u, m.psnr_x100 % 100u,
             tc->min_psnr_x100 / 100u, tc->min_psnr_x100 % 100u,
             m.max_err, m.bad_alpha, m.bad_gray, bar_bad);
      goto cleanup;
    }

  printf("  [PASS] %-14s %4ux%-4u %-8s %-5s Q%-2u -> %6zu B  PSNR=%"
         PRIu32 ".%02" PRIu32 " dB  max_err=%" PRIu32 "\n",
         tc->tag,
         (unsigned int)tc->width, (unsigned int)tc->height,
         fmt_label(tc->fmt), chroma_label(tc->chroma),
         (unsigned int)tc->quality,
         encoded_len,
         m.psnr_x100 / 100u, m.psnr_x100 % 100u,
         m.max_err);

  if (out_encoded_bytes != NULL)
    {
      *out_encoded_bytes = encoded_len;
    }
  if (out_psnr_x100 != NULL)
    {
      *out_psnr_x100 = m.psnr_x100;
    }
  ret = 0;

cleanup:
  (void)os_surface_free(&dst);
  (void)os_surface_free(&src);
  return ret;
}

/* Verify crop encode (src_rect), offset sub-rect decode, clip_to_dst decode,
 * and exact tight dst_cap / dst_cap-1 handling.
 */
static int run_crop_clip_and_cap_tests(os_jpeg jpeg,
                                       const os_jpeg_info *info,
                                       jpeg_test_buf *bs)
{
  os_surface src;
  os_surface dst;
  os_surface clip_dst;
  os_surface_spec spec;
  os_jpeg_encode_opts eopts;
  os_jpeg_decode_opts dopts;
  os_jpeg_image_info img;
  jpeg_metric m;
  size_t encoded_len = 0u;
  size_t tight_len = 0u;
  uint32_t corrupt = 0u;
  os_result res;
  int ret = 1;

  memset(&src, 0, sizeof(src));
  memset(&dst, 0, sizeof(dst));
  memset(&clip_dst, 0, sizeof(clip_dst));
  memset(&eopts, 0, sizeof(eopts));
  memset(&dopts, 0, sizeof(dopts));
  memset(&img, 0, sizeof(img));

  spec.width  = 160u;
  spec.height = 120u;
  spec.format = OS_PIXEL_FMT_RGB888;
  res = os_jpeg_surface_alloc(jpeg, &spec, OS_DMA_ALLOC_LARGE, &src);
  if (res.code != OS_OK)
    {
      print_res_fail("crop src alloc", res);
      goto cleanup;
    }
  res = fill_surface_pattern(&src);
  if (res.code != OS_OK)
    {
      print_res_fail("crop fill src", res);
      goto cleanup;
    }

  /* 1. Crop encode odd sub-rect {17, 13, 93, 67} */
  eopts.chroma          = OS_JPEG_CHROMA_420;
  eopts.quality         = 85u;
  eopts.src_rect.x      = 17u;
  eopts.src_rect.y      = 13u;
  eopts.src_rect.width  = 93u;
  eopts.src_rect.height = 67u;

  res = os_jpeg_encode(jpeg, &src, bs->ptr, bs->cap, &encoded_len,
                       &eopts, OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
  if (res.code != OS_OK || !verify_jpeg_markers(bs->ptr, encoded_len))
    {
      print_res_fail("crop os_jpeg_encode", res);
      goto cleanup;
    }

  res = os_jpeg_probe(jpeg, bs->ptr, encoded_len, &img);
  if (res.code != OS_OK || img.width != 93u || img.height != 67u)
    {
      printf("  [FAIL] crop probe expected 93x67, got %ux%u (code=%u)\n",
             (unsigned int)img.width, (unsigned int)img.height,
             (unsigned int)res.code);
      goto cleanup;
    }

  /* 2. Tight dst_cap == exact encoded_len must succeed; encoded_len - 1 must fail */
  res = os_jpeg_encode(jpeg, &src, bs->ptr, encoded_len, &tight_len,
                       &eopts, OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
  if (res.code != OS_OK || tight_len != encoded_len ||
      !verify_jpeg_markers(bs->ptr, tight_len))
    {
      printf("  [FAIL] tight dst_cap=%zu failed (code=%u detail=%u out=%zu)\n",
             encoded_len, (unsigned int)res.code,
             (unsigned int)os_jpeg_result_detail(res), tight_len);
      goto cleanup;
    }

  if (encoded_len > 1u)
    {
      size_t fail_len = 12345u;

      res = os_jpeg_encode(jpeg, &src, bs->ptr, encoded_len - 1u, &fail_len,
                           &eopts, OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
      if (res.code != OS_NO_MEMORY ||
          os_jpeg_result_detail(res) != OS_JPEG_ERR_OUTPUT_TOO_SMALL ||
          fail_len != 0u)
        {
          printf("  [FAIL] undersized dst_cap expected NO_MEMORY/OUTPUT_TOO_SMALL "
                 "out=0, got code=%u detail=%u out=%zu\n",
                 (unsigned int)res.code,
                 (unsigned int)os_jpeg_result_detail(res), fail_len);
          goto cleanup;
        }
    }

  /* Re-encode into bs->ptr for sub-rect & clip decode tests */
  res = os_jpeg_encode(jpeg, &src, bs->ptr, bs->cap, &encoded_len,
                       &eopts, OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("crop re-encode", res);
      goto cleanup;
    }

  if ((info->caps & OS_JPEG_CAP_SUBRECT_CLIP) != 0u)
    {
      /* 3. Offset sub-rect decode into sentinel-filled 128x96 surface */
      spec.width  = 128u;
      spec.height = 96u;
      spec.format = OS_PIXEL_FMT_RGB888;
      res = os_jpeg_surface_alloc(jpeg, &spec, OS_DMA_ALLOC_LARGE, &dst);
      if (res.code != OS_OK)
        {
          print_res_fail("subrect dst alloc", res);
          goto cleanup;
        }
      res = fill_surface_byte(&dst, JPEG_TEST_SENTINEL_A);
      if (res.code != OS_OK)
        {
          print_res_fail("subrect fill sentinel", res);
          goto cleanup;
        }

      dopts.dst_x       = 11u;
      dopts.dst_y       = 7u;
      dopts.clip_to_dst = false;
      res = os_jpeg_decode(jpeg, bs->ptr, encoded_len, &dst, &dopts,
                           OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
      if (res.code != OS_OK)
        {
          print_res_fail("subrect os_jpeg_decode", res);
          goto cleanup;
        }

      res = verify_sentinel_outside(&dst, (os_rect){ 11u, 7u, 93u, 67u },
                                    JPEG_TEST_SENTINEL_A, &corrupt);
      if (res.code != OS_OK || corrupt != 0u)
        {
          printf("  [FAIL] subrect sentinel corrupted bytes=%" PRIu32 "\n", corrupt);
          goto cleanup;
        }

      res = compare_surfaces_rect(&src, 17u, 13u, &dst, 11u, 7u,
                                  93u, 67u, eopts.chroma, false, &m);
      if (res.code != OS_OK || m.psnr_x100 < 3000u)
        {
          printf("  [FAIL] subrect compare PSNR=%" PRIu32 ".%02" PRIu32 " dB\n",
                 m.psnr_x100 / 100u, m.psnr_x100 % 100u);
          goto cleanup;
        }

      printf("  [PASS] %-14s crop 93x67 @ (11,7) -> %zu B  PSNR=%"
             PRIu32 ".%02" PRIu32 " dB  border_corrupt=0\n",
             "crop+subrect", encoded_len,
             m.psnr_x100 / 100u, m.psnr_x100 % 100u);

      /* 4. Clip-to-dst decode: 93x67 at (60, 50) into 96x80 -> clipped 36x30 */
      spec.width  = 96u;
      spec.height = 80u;
      spec.format = OS_PIXEL_FMT_RGB888;
      res = os_jpeg_surface_alloc(jpeg, &spec, OS_DMA_ALLOC_LARGE, &clip_dst);
      if (res.code != OS_OK)
        {
          print_res_fail("clip dst alloc", res);
          goto cleanup;
        }
      res = fill_surface_byte(&clip_dst, JPEG_TEST_SENTINEL_B);
      if (res.code != OS_OK)
        {
          print_res_fail("clip fill sentinel", res);
          goto cleanup;
        }

      dopts.dst_x       = 60u;
      dopts.dst_y       = 50u;
      dopts.clip_to_dst = true;
      res = os_jpeg_decode(jpeg, bs->ptr, encoded_len, &clip_dst, &dopts,
                           OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
      if (res.code != OS_OK)
        {
          print_res_fail("clip os_jpeg_decode", res);
          goto cleanup;
        }

      res = verify_sentinel_outside(&clip_dst, (os_rect){ 60u, 50u, 36u, 30u },
                                    JPEG_TEST_SENTINEL_B, &corrupt);
      if (res.code != OS_OK || corrupt != 0u)
        {
          printf("  [FAIL] clip sentinel corrupted bytes=%" PRIu32 "\n", corrupt);
          goto cleanup;
        }

      res = compare_surfaces_rect(&src, 17u, 13u, &clip_dst, 60u, 50u,
                                  36u, 30u, eopts.chroma, false, &m);
      if (res.code != OS_OK || m.psnr_x100 < 2900u)
        {
          printf("  [FAIL] clip compare PSNR=%" PRIu32 ".%02" PRIu32 " dB\n",
                 m.psnr_x100 / 100u, m.psnr_x100 % 100u);
          goto cleanup;
        }

      printf("  [PASS] %-14s clip 93x67 @ (60,50) in 96x80 -> 36x30  PSNR=%"
             PRIu32 ".%02" PRIu32 " dB  border_corrupt=0\n",
             "clip_to_dst", m.psnr_x100 / 100u, m.psnr_x100 % 100u);
    }

  printf("  [PASS] %-14s tight dst_cap=%zu OK, dst_cap-1 -> OUTPUT_TOO_SMALL\n",
         "tight_cap", encoded_len);
  ret = 0;

cleanup:
  (void)os_surface_free(&clip_dst);
  (void)os_surface_free(&dst);
  (void)os_surface_free(&src);
  return ret;
}

static int cmd_roundtrip(void)
{
  static const roundtrip_case k_cases[] =
  {
    /* Chroma sweep (160x120 RGB888 Q85) */
    { "chroma_420",   160u, 120u, OS_PIXEL_FMT_RGB888,   OS_JPEG_CHROMA_420,  85u, 3200u, 96u },
    { "chroma_422",   160u, 120u, OS_PIXEL_FMT_RGB888,   OS_JPEG_CHROMA_422,  85u, 3300u, 96u },
    { "chroma_444",   160u, 120u, OS_PIXEL_FMT_RGB888,   OS_JPEG_CHROMA_444,  85u, 3600u, 48u },
    { "chroma_gray",  160u, 120u, OS_PIXEL_FMT_RGB888,   OS_JPEG_CHROMA_GRAY, 85u, 3600u, 48u },
    /* Quality sweep (160x120 RGB888 4:2:0) */
    { "quality_50",   160u, 120u, OS_PIXEL_FMT_RGB888,   OS_JPEG_CHROMA_420,  50u, 2800u, 128u },
    { "quality_95",   160u, 120u, OS_PIXEL_FMT_RGB888,   OS_JPEG_CHROMA_420,  95u, 3400u, 96u },
    /* Pixel format sweep (160x120 4:2:0 Q85) */
    { "fmt_rgb565",   160u, 120u, OS_PIXEL_FMT_RGB565,   OS_JPEG_CHROMA_420,  85u, 3000u, 96u },
    { "fmt_xrgb8888", 160u, 120u, OS_PIXEL_FMT_XRGB8888, OS_JPEG_CHROMA_420,  85u, 3200u, 96u },
    { "fmt_argb8888", 160u, 120u, OS_PIXEL_FMT_ARGB8888, OS_JPEG_CHROMA_420,  85u, 3200u, 96u },
    /* Odd & non-16-aligned dimensions */
    { "odd_137x91",   137u,  91u, OS_PIXEL_FMT_RGB888,   OS_JPEG_CHROMA_420,  85u, 3200u, 96u },
    { "lcd_1024x600", 1024u, 600u, OS_PIXEL_FMT_RGB888,  OS_JPEG_CHROMA_420,  85u, 3200u, 96u }
  };
  os_jpeg jpeg = OS_JPEG_INVALID;
  os_jpeg_info info;
  os_jpeg_state state;
  jpeg_test_buf bs;
  size_t q50_len = 0u;
  size_t q95_len = 0u;
  uint32_t q50_psnr = 0u;
  uint32_t q95_psnr = 0u;
  uint32_t failed = 0u;
  size_t i;
  os_result res;
  int ret = 1;

  memset(&info, 0, sizeof(info));
  memset(&state, 0, sizeof(state));
  memset(&bs, 0, sizeof(bs));

  ensure_sdram_heap();

  res = open_jpeg(&jpeg, NULL);
  if (res.code != OS_OK)
    {
      print_res_fail("os_jpeg_open", res);
      goto cleanup;
    }

  res = os_jpeg_get_info(jpeg, &info);
  if (res.code != OS_OK)
    {
      print_res_fail("os_jpeg_get_info", res);
      goto cleanup;
    }

  if ((info.caps & (OS_JPEG_CAP_ENCODE | OS_JPEG_CAP_DECODE)) !=
      (OS_JPEG_CAP_ENCODE | OS_JPEG_CAP_DECODE))
    {
      printf("[SKIP] jpeg roundtrip: codec lacks ENCODE+DECODE caps\n");
      ret = 0;
      goto cleanup;
    }

  if (!alloc_large_buf(JPEG_TEST_BS_CAP_BYTES, &bs))
    {
      printf("[FAIL] jpeg roundtrip: failed to allocate %u B bitstream buffer\n",
             (unsigned int)JPEG_TEST_BS_CAP_BYTES);
      goto cleanup;
    }

  printf("jpeg roundtrip matrix:\n");
  for (i = 0u; i < (sizeof(k_cases) / sizeof(k_cases[0])); i++)
    {
      size_t enc_len = 0u;
      uint32_t psnr = 0u;

      if (run_single_roundtrip(jpeg, &info, &bs, &k_cases[i], &enc_len, &psnr) != 0)
        {
          failed++;
        }
      else if (strcmp(k_cases[i].tag, "quality_50") == 0)
        {
          q50_len = enc_len;
          q50_psnr = psnr;
        }
      else if (strcmp(k_cases[i].tag, "quality_95") == 0)
        {
          q95_len = enc_len;
          q95_psnr = psnr;
        }
    }

  if (q50_len > 0u && q95_len > 0u)
    {
      if (q95_len < q50_len || q95_psnr < q50_psnr)
        {
          printf("  [FAIL] quality monotonicity: Q50=%zu B (%" PRIu32 ".%02" PRIu32
                 " dB) vs Q95=%zu B (%" PRIu32 ".%02" PRIu32 " dB)\n",
                 q50_len, q50_psnr / 100u, q50_psnr % 100u,
                 q95_len, q95_psnr / 100u, q95_psnr % 100u);
          failed++;
        }
    }

  if (run_crop_clip_and_cap_tests(jpeg, &info, &bs) != 0)
    {
      failed++;
    }

  res = os_jpeg_get_state(jpeg, &state);
  if (res.code != OS_OK || state.faulted)
    {
      printf("[FAIL] jpeg roundtrip: device faulted=%u (code=%u)\n",
             state.faulted ? 1u : 0u, (unsigned int)res.code);
      failed++;
    }

  if (failed == 0u)
    {
      printf("[PASS] jpeg roundtrip: all cases passed (decode=%" PRIu64
             " encode=%" PRIu64 " err=%" PRIu32 ")\n",
             state.decode_count, state.encode_count, state.error_count);
      ret = 0;
    }
  else
    {
      printf("[FAIL] jpeg roundtrip: %" PRIu32 " case(s) failed\n", failed);
      ret = 1;
    }

cleanup:
  free_large_buf(&bs);
  if (jpeg.v != 0u)
    {
      (void)os_jpeg_close(jpeg, OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
    }
  release_owned_sdram_heap();
  return ret;
}

/* ---- Subcommand: bench ---- */

static int cmd_bench(int argc, char *argv[])
{
  uint32_t frames = JPEG_TEST_BENCH_DEFAULT_N;
  os_jpeg jpeg = OS_JPEG_INVALID;
  os_jpeg_info info;
  os_surface src;
  os_surface dst;
  os_surface_spec spec;
  os_jpeg_encode_opts eopts;
  jpeg_test_buf bs;
  uint16_t width = 1024u;
  uint16_t height = 600u;
  size_t encoded_len = 0u;
  uint64_t t0_ns;
  uint64_t enc_ns;
  uint64_t dec_ns;
  uint32_t i;
  os_result res;
  int ret = 1;

  memset(&info, 0, sizeof(info));
  memset(&src, 0, sizeof(src));
  memset(&dst, 0, sizeof(dst));
  memset(&spec, 0, sizeof(spec));
  memset(&eopts, 0, sizeof(eopts));
  memset(&bs, 0, sizeof(bs));

  if (argc >= 3 &&
      !parse_u32_range(argv[2], 1u, JPEG_TEST_BENCH_MAX_N, &frames))
    {
      printf("[FAIL] Invalid bench frame count '%s' (expected 1..%u)\n",
             argv[2], (unsigned int)JPEG_TEST_BENCH_MAX_N);
      return 1;
    }

  ensure_sdram_heap();

  res = open_jpeg(&jpeg, NULL);
  if (res.code != OS_OK)
    {
      print_res_fail("os_jpeg_open", res);
      goto cleanup;
    }

  res = os_jpeg_get_info(jpeg, &info);
  if (res.code != OS_OK)
    {
      print_res_fail("os_jpeg_get_info", res);
      goto cleanup;
    }

  if ((info.caps & (OS_JPEG_CAP_ENCODE | OS_JPEG_CAP_DECODE)) !=
      (OS_JPEG_CAP_ENCODE | OS_JPEG_CAP_DECODE))
    {
      printf("[SKIP] jpeg bench: codec lacks ENCODE+DECODE caps\n");
      ret = 0;
      goto cleanup;
    }

  if (!alloc_large_buf(JPEG_TEST_BS_CAP_BYTES, &bs))
    {
      printf("[FAIL] jpeg bench: out of memory for bitstream buffer\n");
      goto cleanup;
    }

  spec.width  = width;
  spec.height = height;
  spec.format = OS_PIXEL_FMT_RGB888;
  res = os_jpeg_surface_alloc(jpeg, &spec, OS_DMA_ALLOC_LARGE, &src);
  if (res.code != OS_OK)
    {
      /* Fallback to 640x480 on boards without large SDRAM */
      width  = 640u;
      height = 480u;
      spec.width  = width;
      spec.height = height;
      res = os_jpeg_surface_alloc(jpeg, &spec, OS_DMA_ALLOC_LARGE, &src);
      if (res.code != OS_OK)
        {
          print_res_fail("bench src alloc", res);
          goto cleanup;
        }
    }

  res = os_jpeg_surface_alloc(jpeg, &spec, OS_DMA_ALLOC_LARGE, &dst);
  if (res.code != OS_OK)
    {
      print_res_fail("bench dst alloc", res);
      goto cleanup;
    }

  res = fill_surface_pattern(&src);
  if (res.code != OS_OK)
    {
      print_res_fail("bench fill src", res);
      goto cleanup;
    }

  eopts.chroma  = OS_JPEG_CHROMA_420;
  eopts.quality = 85u;

  /* Warm-up encode + decode */
  res = os_jpeg_encode(jpeg, &src, bs.ptr, bs.cap, &encoded_len,
                       &eopts, OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
  if (res.code != OS_OK || !verify_jpeg_markers(bs.ptr, encoded_len))
    {
      print_res_fail("bench warmup encode", res);
      goto cleanup;
    }

  res = os_jpeg_decode(jpeg, bs.ptr, encoded_len, &dst, NULL,
                       OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
  if (res.code != OS_OK)
    {
      print_res_fail("bench warmup decode", res);
      goto cleanup;
    }

  /* Timed encode loop */
  t0_ns = os_typed_now_ns();
  for (i = 0u; i < frames; i++)
    {
      size_t len = 0u;

      res = os_jpeg_encode(jpeg, &src, bs.ptr, bs.cap, &len,
                           &eopts, OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
      if (res.code != OS_OK)
        {
          print_res_fail("bench encode", res);
          goto cleanup;
        }
      encoded_len = len;
    }
  enc_ns = os_typed_now_ns() - t0_ns;

  /* Timed decode loop */
  t0_ns = os_typed_now_ns();
  for (i = 0u; i < frames; i++)
    {
      res = os_jpeg_decode(jpeg, bs.ptr, encoded_len, &dst, NULL,
                           OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
      if (res.code != OS_OK)
        {
          print_res_fail("bench decode", res);
          goto cleanup;
        }
    }
  dec_ns = os_typed_now_ns() - t0_ns;

  {
    uint64_t total_px     = (uint64_t)width * height * frames;
    uint64_t enc_ms_x100  = (enc_ns / UINT64_C(10000)) / frames;
    uint64_t dec_ms_x100  = (dec_ns / UINT64_C(10000)) / frames;
    uint64_t enc_mpps_100 = calc_mpps_x100(total_px, enc_ns);
    uint64_t dec_mpps_100 = calc_mpps_x100(total_px, dec_ns);
    uint64_t raw_bytes    = (uint64_t)width * height * 3u;
    uint64_t ratio_x10    = (encoded_len > 0u)
                              ? ((raw_bytes * 10u) / (uint64_t)encoded_len)
                              : 0u;

    printf("jpeg bench (%ux%u RGB888 4:2:0 Q85, %" PRIu32 " frames, %zu B, %"
           PRIu64 ".%" PRIu64 ":1):\n",
           (unsigned int)width, (unsigned int)height,
           frames, encoded_len,
           ratio_x10 / 10u, ratio_x10 % 10u);
    printf("  encode : %" PRIu64 ".%02" PRIu64 " ms/frame  %"
           PRIu64 ".%02" PRIu64 " MP/s  (total %" PRIu64 " ms)\n",
           enc_ms_x100 / 100u, enc_ms_x100 % 100u,
           enc_mpps_100 / 100u, enc_mpps_100 % 100u,
           enc_ns / UINT64_C(1000000));
    printf("  decode : %" PRIu64 ".%02" PRIu64 " ms/frame  %"
           PRIu64 ".%02" PRIu64 " MP/s  (total %" PRIu64 " ms)\n",
           dec_ms_x100 / 100u, dec_ms_x100 % 100u,
           dec_mpps_100 / 100u, dec_mpps_100 % 100u,
           dec_ns / UINT64_C(1000000));
    printf("[PASS] jpeg bench\n");
  }

  ret = 0;

cleanup:
  (void)os_surface_free(&dst);
  (void)os_surface_free(&src);
  free_large_buf(&bs);
  if (jpeg.v != 0u)
    {
      (void)os_jpeg_close(jpeg, OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
    }
  release_owned_sdram_heap();
  return ret;
}

/* ---- Subcommand: demo ---- */

static int cmd_demo(int argc, char *argv[])
{
  uint32_t hold_ms = JPEG_TEST_DEMO_DEFAULT_MS;

  if (argc >= 3 &&
      !parse_u32_range(argv[2], 100u, JPEG_TEST_HOLD_MAX_MS, &hold_ms))
    {
      printf("[FAIL] Invalid demo hold_ms '%s' (expected 100..%u)\n",
             argv[2], (unsigned int)JPEG_TEST_HOLD_MAX_MS);
      return 1;
    }

#if defined(CONFIG_OS_DISPLAY) && defined(OS_ALIAS_DISPLAY)
  {
    os_jpeg jpeg = OS_JPEG_INVALID;
    os_display disp = OS_DISPLAY_INVALID;
    os_display_info dinfo;
    os_surface fb;
    os_surface src;
    os_surface_spec spec;
    os_jpeg_encode_opts eopts;
    os_jpeg_image_info img;
    jpeg_test_buf bs;
    size_t encoded_len = 0u;
    uint64_t t0_ns;
    uint64_t dec_ns;
    bool fb_alloced = false;
    bool gfx_overlay_done = false;
    os_result res;
    int ret = 1;

    memset(&dinfo, 0, sizeof(dinfo));
    memset(&fb, 0, sizeof(fb));
    memset(&src, 0, sizeof(src));
    memset(&spec, 0, sizeof(spec));
    memset(&eopts, 0, sizeof(eopts));
    memset(&img, 0, sizeof(img));
    memset(&bs, 0, sizeof(bs));

    ensure_sdram_heap();

    res = open_jpeg(&jpeg, NULL);
    if (res.code != OS_OK)
      {
        print_res_fail("os_jpeg_open", res);
        goto cleanup;
      }

    res = os_display_open(OS_ALIAS_DISPLAY, &disp);
    if (res.code == OS_NOT_FOUND)
      {
        printf("[SKIP] jpeg demo: OS_ALIAS_DISPLAY unavailable\n");
        ret = 0;
        goto cleanup;
      }
    if (res.code != OS_OK)
      {
        printf("[FAIL] demo: os_display_open failed (code=%u)\n",
               (unsigned int)res.code);
        goto cleanup;
      }

    res = os_display_get_info(disp, &dinfo);
    if (res.code != OS_OK || dinfo.width == 0u || dinfo.height == 0u)
      {
        printf("[FAIL] demo: os_display_get_info failed (code=%u)\n",
               (unsigned int)res.code);
        goto cleanup;
      }

    (void)os_display_set_power(disp, OS_DISPLAY_POWER_OFF,
                               OS_DEADLINE_MS(JPEG_TEST_DISP_DEADLINE_MS));

    res = os_display_fb_alloc(disp, NULL, &fb);
    if (res.code != OS_OK)
      {
        printf("[FAIL] demo: os_display_fb_alloc failed (code=%u)\n",
               (unsigned int)res.code);
        goto cleanup;
      }
    fb_alloced = true;

    spec.width  = fb.width;
    spec.height = fb.height;
    spec.format = fb.format;
    res = os_jpeg_surface_alloc(jpeg, &spec, OS_DMA_ALLOC_LARGE, &src);
    if (res.code != OS_OK)
      {
        print_res_fail("demo src alloc", res);
        goto cleanup;
      }

    if (!alloc_large_buf(JPEG_TEST_BS_CAP_BYTES, &bs))
      {
        printf("[FAIL] demo: out of memory for bitstream buffer\n");
        goto cleanup;
      }

    res = fill_surface_pattern(&src);
    if (res.code != OS_OK)
      {
        print_res_fail("demo fill scene", res);
        goto cleanup;
      }

    eopts.chroma  = OS_JPEG_CHROMA_420;
    eopts.quality = 85u;
    res = os_jpeg_encode(jpeg, &src, bs.ptr, bs.cap, &encoded_len,
                         &eopts, OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
    if (res.code != OS_OK || !verify_jpeg_markers(bs.ptr, encoded_len))
      {
        print_res_fail("demo encode", res);
        goto cleanup;
      }

    res = os_jpeg_probe(jpeg, bs.ptr, encoded_len, &img);
    if (res.code != OS_OK || !img.hw_decodable)
      {
        print_res_fail("demo probe", res);
        goto cleanup;
      }

    /* Hardware decode directly onto display framebuffer (0 manual cache calls!) */
    t0_ns = os_typed_now_ns();
    res = os_jpeg_decode(jpeg, bs.ptr, encoded_len, &fb, NULL,
                         OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
    dec_ns = os_typed_now_ns() - t0_ns;
    if (res.code != OS_OK)
      {
        print_res_fail("demo decode", res);
        goto cleanup;
      }

#  if defined(CONFIG_OS_GFX2D) && defined(OS_ALIAS_GFX2D)
    {
      /* Optional orthogonal GFX2D translucent badge overlay on decoded surface */
      os_gfx2d gfx = OS_GFX2D_INVALID;

      if (os_gfx2d_open(OS_ALIAS_GFX2D, &gfx).code == OS_OK)
        {
          os_rect badge = { 24u, 24u, 200u, 48u };

          if (fb.width > 248u && fb.height > 96u)
            {
              os_result gres = os_gfx2d_fill_blend(
                  gfx, &fb, badge, 0x90102030u,
                  OS_DEADLINE_MS(JPEG_TEST_DISP_DEADLINE_MS));
              if (gres.code == OS_OK)
                {
                  gfx_overlay_done = true;
                }
            }
          (void)os_gfx2d_close(gfx, OS_DEADLINE_MS(JPEG_TEST_DISP_DEADLINE_MS));
        }
    }
#  endif

    res = os_display_present(disp, &fb, NULL, 0u,
                             OS_DISPLAY_PRESENT_SYNC,
                             OS_DEADLINE_MS(JPEG_TEST_DISP_DEADLINE_MS));
    if (res.code != OS_OK)
      {
        printf("[FAIL] demo: os_display_present failed (code=%u)\n",
               (unsigned int)res.code);
        goto cleanup;
      }

    res = os_display_set_power(disp, OS_DISPLAY_POWER_ON,
                               OS_DEADLINE_MS(JPEG_TEST_DISP_DEADLINE_MS));
    if (res.code != OS_OK)
      {
        printf("[FAIL] demo: os_display_set_power(ON) failed (code=%u)\n",
               (unsigned int)res.code);
        goto cleanup;
      }

    {
      uint64_t dec_ms_100 = dec_ns / UINT64_C(10000);
      uint64_t mpps_100   = calc_mpps_x100((uint64_t)fb.width * fb.height, dec_ns);

      printf("[PASS] jpeg demo (%ux%u %s, %zu B, decode=%" PRIu64 ".%02" PRIu64
             " ms / %" PRIu64 ".%02" PRIu64 " MP/s, gfx2d_overlay=%u, hold=%"
             PRIu32 " ms)\n",
             (unsigned int)fb.width, (unsigned int)fb.height,
             fmt_label(fb.format), encoded_len,
             dec_ms_100 / 100u, dec_ms_100 % 100u,
             mpps_100 / 100u, mpps_100 % 100u,
             gfx_overlay_done ? 1u : 0u,
             hold_ms);
    }

    sleep_ms_chunked(hold_ms);
    ret = 0;

  cleanup:
    free_large_buf(&bs);
    (void)os_surface_free(&src);
    if (disp.v != 0u)
      {
        (void)os_display_set_power(disp, OS_DISPLAY_POWER_OFF,
                                   OS_DEADLINE_MS(JPEG_TEST_DISP_DEADLINE_MS));
        if (fb_alloced)
          {
            (void)os_display_fb_free(disp, &fb);
          }
        (void)os_display_close(disp, OS_DEADLINE_MS(JPEG_TEST_DISP_DEADLINE_MS));
      }
    if (jpeg.v != 0u)
      {
        (void)os_jpeg_close(jpeg, OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
      }
    release_owned_sdram_heap();
    return ret;
  }
#else
  (void)hold_ms;
  printf("[SKIP] jpeg demo: CONFIG_OS_DISPLAY unavailable on this board\n");
  return 0;
#endif
}

/* ---- Subcommand: file ---- */

static bool read_file_to_buf(const char *path,
                             jpeg_test_buf *out_buf,
                             size_t *out_len)
{
  struct stat st;
  int fd;
  size_t file_size;
  size_t total = 0u;

  memset(out_buf, 0, sizeof(*out_buf));
  *out_len = 0u;

  fd = open(path, O_RDONLY);
  if (fd < 0)
    {
      printf("[FAIL] file: cannot open '%s' (errno=%d)\n", path, errno);
      return false;
    }

  memset(&st, 0, sizeof(st));
  if (fstat(fd, &st) != 0 || st.st_size <= 0)
    {
      printf("[FAIL] file: invalid or empty file '%s' (errno=%d)\n", path, errno);
      (void)close(fd);
      return false;
    }

  if ((uint64_t)st.st_size > (uint64_t)JPEG_TEST_MAX_FILE_BYTES)
    {
      printf("[FAIL] file: '%s' exceeds max size (%u B)\n",
             path, (unsigned int)JPEG_TEST_MAX_FILE_BYTES);
      (void)close(fd);
      return false;
    }

  file_size = (size_t)st.st_size;
  if (!alloc_large_buf(file_size, out_buf))
    {
      printf("[FAIL] file: out of memory allocating %zu B for '%s'\n",
             file_size, path);
      (void)close(fd);
      return false;
    }

  while (total < file_size)
    {
      ssize_t n = read(fd, out_buf->ptr + total, file_size - total);
      if (n < 0)
        {
          if (errno == EINTR)
            {
              continue;
            }
          printf("[FAIL] file: read error on '%s' (errno=%d)\n", path, errno);
          (void)close(fd);
          free_large_buf(out_buf);
          return false;
        }
      if (n == 0)
        {
          break;
        }
      total += (size_t)n;
    }

  (void)close(fd);
  if (total == 0u)
    {
      printf("[FAIL] file: 0 bytes read from '%s'\n", path);
      free_large_buf(out_buf);
      return false;
    }

  *out_len = total;
  return true;
}

static int decode_file_offscreen(os_jpeg jpeg,
                                 const uint8_t *buf,
                                 size_t len,
                                 const os_jpeg_image_info *img)
{
  os_surface surf;
  os_surface_spec spec;
  os_jpeg_decode_opts dopts;
  uint64_t t0_ns;
  uint64_t dec_ns;
  os_result res;

  memset(&surf, 0, sizeof(surf));
  memset(&spec, 0, sizeof(spec));
  memset(&dopts, 0, sizeof(dopts));

  spec.width  = (img->width > 1024u) ? 1024u : img->width;
  spec.height = (img->height > 600u) ? 600u : img->height;
  spec.format = OS_PIXEL_FMT_RGB888;
  dopts.clip_to_dst = true;

  res = os_jpeg_surface_alloc(jpeg, &spec, OS_DMA_ALLOC_LARGE, &surf);
  if (res.code != OS_OK)
    {
      print_res_fail("file offscreen surface alloc", res);
      return 1;
    }

  t0_ns = os_typed_now_ns();
  res = os_jpeg_decode(jpeg, buf, len, &surf, &dopts,
                       OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
  dec_ns = os_typed_now_ns() - t0_ns;
  (void)os_surface_free(&surf);

  if (res.code != OS_OK)
    {
      print_res_fail("file offscreen decode", res);
      return 1;
    }

  {
    uint64_t dec_ms_100 = dec_ns / UINT64_C(10000);
    uint64_t mpps_100   = calc_mpps_x100((uint64_t)img->width * img->height, dec_ns);

    printf("[PASS] jpeg file (offscreen %ux%u, decode=%" PRIu64 ".%02" PRIu64
           " ms / %" PRIu64 ".%02" PRIu64 " MP/s)\n",
           (unsigned int)spec.width, (unsigned int)spec.height,
           dec_ms_100 / 100u, dec_ms_100 % 100u,
           mpps_100 / 100u, mpps_100 % 100u);
  }

  return 0;
}

static int cmd_file(int argc, char *argv[])
{
  const char *path;
  uint32_t hold_ms = JPEG_TEST_FILE_DEFAULT_MS;
  os_jpeg jpeg = OS_JPEG_INVALID;
  os_jpeg_image_info img;
  jpeg_test_buf fbuf;
  size_t flen = 0u;
  os_result res;
  int ret = 1;

  memset(&img, 0, sizeof(img));
  memset(&fbuf, 0, sizeof(fbuf));

  if (argc < 3 || argv[2][0] == '\0')
    {
      printf("Usage: jpeg_test file <path.jpg> [hold_ms]\n");
      return 1;
    }
  path = argv[2];

  if (argc >= 4 &&
      !parse_u32_range(argv[3], 100u, JPEG_TEST_HOLD_MAX_MS, &hold_ms))
    {
      printf("[FAIL] Invalid file hold_ms '%s' (expected 100..%u)\n",
             argv[3], (unsigned int)JPEG_TEST_HOLD_MAX_MS);
      return 1;
    }

  ensure_sdram_heap();

  if (!read_file_to_buf(path, &fbuf, &flen))
    {
      goto cleanup;
    }

  res = open_jpeg(&jpeg, NULL);
  if (res.code != OS_OK)
    {
      print_res_fail("os_jpeg_open", res);
      goto cleanup;
    }

  res = os_jpeg_probe(jpeg, fbuf.ptr, flen, &img);
  if (res.code != OS_OK)
    {
      print_res_fail("file os_jpeg_probe", res);
      goto cleanup;
    }

  printf("jpeg file '%s' (%zu B):\n", path, flen);
  printf("  header     : %ux%u chroma=%s comp=%u P=%u-bit SOF=0x%02X "
         "prog=%u dqt=%u dht=%u jfif=%u exif=%u dri=%u hw_decodable=%u\n",
         (unsigned int)img.width, (unsigned int)img.height,
         chroma_label(img.chroma),
         (unsigned int)img.components,
         (unsigned int)img.precision_bits,
         (unsigned int)img.sof_marker,
         img.progressive ? 1u : 0u,
         img.has_dqt ? 1u : 0u,
         img.has_dht ? 1u : 0u,
         img.has_jfif ? 1u : 0u,
         img.has_exif ? 1u : 0u,
         (unsigned int)img.restart_interval,
         img.hw_decodable ? 1u : 0u);

  if (!img.hw_decodable)
    {
      printf("[FAIL] file: image is not hardware-decodable (progressive=%u SOF=0x%02X)\n",
             img.progressive ? 1u : 0u, (unsigned int)img.sof_marker);
      goto cleanup;
    }

#if defined(CONFIG_OS_DISPLAY) && defined(OS_ALIAS_DISPLAY)
  {
    os_display disp = OS_DISPLAY_INVALID;
    os_surface fb;
    os_jpeg_decode_opts dopts;
    bool fb_alloced = false;
    uint64_t t0_ns;
    uint64_t dec_ns;

    memset(&fb, 0, sizeof(fb));
    memset(&dopts, 0, sizeof(dopts));

    res = os_display_open(OS_ALIAS_DISPLAY, &disp);
    if (res.code == OS_NOT_FOUND)
      {
        printf("  [INFO] OS_ALIAS_DISPLAY not present; verifying offscreen decode\n");
        ret = decode_file_offscreen(jpeg, fbuf.ptr, flen, &img);
        goto cleanup;
      }
    if (res.code != OS_OK)
      {
        printf("[FAIL] file: os_display_open failed (code=%u)\n",
               (unsigned int)res.code);
        goto cleanup;
      }

    (void)os_display_set_power(disp, OS_DISPLAY_POWER_OFF,
                               OS_DEADLINE_MS(JPEG_TEST_DISP_DEADLINE_MS));

    res = os_display_fb_alloc(disp, NULL, &fb);
    if (res.code != OS_OK)
      {
        printf("[FAIL] file: os_display_fb_alloc failed (code=%u)\n",
               (unsigned int)res.code);
        (void)os_display_close(disp, OS_DEADLINE_MS(JPEG_TEST_DISP_DEADLINE_MS));
        goto cleanup;
      }
    fb_alloced = true;

    /* Clear letterbox background to black when image is smaller than panel */
    if (img.width < fb.width || img.height < fb.height)
      {
        (void)fill_surface_byte(&fb, 0x00u);
      }

    dopts.dst_x       = (img.width < fb.width) ? (uint16_t)((fb.width - img.width) / 2u) : 0u;
    dopts.dst_y       = (img.height < fb.height) ? (uint16_t)((fb.height - img.height) / 2u) : 0u;
    dopts.clip_to_dst = true;

    t0_ns = os_typed_now_ns();
    res = os_jpeg_decode(jpeg, fbuf.ptr, flen, &fb, &dopts,
                         OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
    dec_ns = os_typed_now_ns() - t0_ns;
    if (res.code != OS_OK)
      {
        print_res_fail("file decode to display", res);
        goto disp_cleanup;
      }

    res = os_display_present(disp, &fb, NULL, 0u,
                             OS_DISPLAY_PRESENT_SYNC,
                             OS_DEADLINE_MS(JPEG_TEST_DISP_DEADLINE_MS));
    if (res.code != OS_OK)
      {
        printf("[FAIL] file: os_display_present failed (code=%u)\n",
               (unsigned int)res.code);
        goto disp_cleanup;
      }

    res = os_display_set_power(disp, OS_DISPLAY_POWER_ON,
                               OS_DEADLINE_MS(JPEG_TEST_DISP_DEADLINE_MS));
    if (res.code != OS_OK)
      {
        printf("[FAIL] file: os_display_set_power(ON) failed (code=%u)\n",
               (unsigned int)res.code);
        goto disp_cleanup;
      }

    {
      uint64_t dec_ms_100 = dec_ns / UINT64_C(10000);
      uint64_t mpps_100   = calc_mpps_x100((uint64_t)img.width * img.height, dec_ns);

      printf("[PASS] jpeg file (displayed @ (%u,%u) on %ux%u %s, decode=%"
             PRIu64 ".%02" PRIu64 " ms / %" PRIu64 ".%02" PRIu64
             " MP/s, hold=%" PRIu32 " ms)\n",
             (unsigned int)dopts.dst_x, (unsigned int)dopts.dst_y,
             (unsigned int)fb.width, (unsigned int)fb.height,
             fmt_label(fb.format),
             dec_ms_100 / 100u, dec_ms_100 % 100u,
             mpps_100 / 100u, mpps_100 % 100u,
             hold_ms);
    }

    sleep_ms_chunked(hold_ms);
    ret = 0;

  disp_cleanup:
    (void)os_display_set_power(disp, OS_DISPLAY_POWER_OFF,
                               OS_DEADLINE_MS(JPEG_TEST_DISP_DEADLINE_MS));
    if (fb_alloced)
      {
        (void)os_display_fb_free(disp, &fb);
      }
    (void)os_display_close(disp, OS_DEADLINE_MS(JPEG_TEST_DISP_DEADLINE_MS));
  }
#else
  (void)hold_ms;
  ret = decode_file_offscreen(jpeg, fbuf.ptr, flen, &img);
#endif

cleanup:
  free_large_buf(&fbuf);
  if (jpeg.v != 0u)
    {
      (void)os_jpeg_close(jpeg, OS_DEADLINE_MS(JPEG_TEST_DEADLINE_MS));
    }
  release_owned_sdram_heap();
  return ret;
}

/* ---- Subcommand: all ---- */

static int cmd_all(void)
{
  char *bench_argv[2];
  uint32_t failed = 0u;

  bench_argv[0] = "jpeg_test";
  bench_argv[1] = "bench";

  if (cmd_info() != 0)
    {
      failed++;
    }
  if (cmd_roundtrip() != 0)
    {
      failed++;
    }
  if (cmd_bench(2, bench_argv) != 0)
    {
      failed++;
    }

  if (failed != 0u)
    {
      printf("[FAIL] jpeg all: %" PRIu32 "/3 suites failed\n", failed);
      return 1;
    }

  printf("[PASS] jpeg all: 3/3 suites passed\n");
  return 0;
}

static void print_usage(void)
{
  printf("Usage:\n");
  printf("  jpeg_test info\n");
  printf("  jpeg_test roundtrip\n");
  printf("  jpeg_test bench [frames]\n");
  printf("  jpeg_test demo [hold_ms]\n");
  printf("  jpeg_test file <path.jpg> [hold_ms]\n");
  printf("  jpeg_test all\n");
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
  if (strcmp(argv[1], "roundtrip") == 0)
    {
      return cmd_roundtrip();
    }
  if (strcmp(argv[1], "bench") == 0)
    {
      return cmd_bench(argc, argv);
    }
  if (strcmp(argv[1], "demo") == 0)
    {
      return cmd_demo(argc, argv);
    }
  if (strcmp(argv[1], "file") == 0)
    {
      return cmd_file(argc, argv);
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
  printf("jpeg_test: CONFIG_OS_JPEG not enabled on this board.\n");
  return 1;
}

#endif
