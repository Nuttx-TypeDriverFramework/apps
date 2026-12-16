/****************************************************************************
 * apps/testing/typed_dtb_tool/typed_dtb_tool_main.c
 *
 * Controller-agnostic, chip-agnostic DTB runtime overlay & Flash partition
 * utility (dtb_tool) built exclusively on <nuttx/typed/platform.h> and
 * (when CONFIG_OS_MTD is enabled) <nuttx/typed/mtd.h>.
 *
 * Subcommands:
 *   dtb_tool apply <file>
 *   dtb_tool [-d <alias-or-path>] status            (CONFIG_OS_MTD)
 *   dtb_tool [-d <alias-or-path>] verify <file>     (CONFIG_OS_MTD)
 *   dtb_tool [-d <alias-or-path>] burn <file>       (CONFIG_OS_MTD)
 *   dtb_tool [-d <alias-or-path>] restore-default   (CONFIG_OS_MTD)
 *   dtb_tool [-d <alias-or-path>] erase             (CONFIG_OS_MTD)
 *
 * Runtime Overlay Apply (Apply-Once, Zero Blob-Lifetime Coupling):
 *   1. Validate regular file size in [1..OS_PLATFORM_OVERLAY_MAX_BYTES]
 *      before allocating RAM.
 *   2. Call os_platform_apply_dtb(buf, len) and immediately free(buf).
 *   3. Report ready/overlay counts on success, or status code/domain/detail
 *      plus os_platform_last_overlay_error() on partial or full failure.
 *
 * Power-Loss Safety (Commit-Word-Last / Reverse-Commit):
 *   1. Full RAM os_dtb_check() + exact be32(blob+4) == file_size BEFORE
 *      ever erasing the existing partition.
 *   2. 0xFF tail padding to dynamic write_align = (page_size ? page_size : 1)
 *      without modifying FDT totalsize.
 *   3. Erase required erase_size sectors, then program body
 *      [write_align .. aligned_size) FIRST, and program offset 0
 *      [0 .. write_align) containing the 0xd00dfeed FDT magic LAST.
 *   4. 4 KB streaming os_mtd_read() byte-for-byte verify + post-program
 *      os_dtb_check() (via XIP view if supported, else os_mtd_read() fallback).
 ****************************************************************************/

#include <nuttx/config.h>

#include <errno.h>
#include <fcntl.h>
#include <inttypes.h>
#include <stdbool.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <sys/stat.h>
#include <unistd.h>

#include <nuttx/typed/platform.h>
#include <nuttx/typed/types.h>
#ifdef CONFIG_OS_MTD
#  include <nuttx/typed/mtd.h>
#endif

static bool load_file_to_ram(const char *file_path,
                             uint64_t min_bytes,
                             uint64_t max_bytes,
                             uint8_t **out_buf,
                             uint32_t *out_size)
{
  struct stat st;
  uint32_t file_size;
  uint8_t *buf;
  uint32_t done = 0u;
  int fd;

  *out_buf  = NULL;
  *out_size = 0u;

  fd = open(file_path, O_RDONLY);
  if (fd < 0)
    {
      printf("dtb_tool: open(\"%s\") failed (errno=%d)\n", file_path, errno);
      return false;
    }

  if (fstat(fd, &st) < 0)
    {
      printf("dtb_tool: fstat(\"%s\") failed (errno=%d)\n", file_path, errno);
      close(fd);
      return false;
    }

  if (!S_ISREG(st.st_mode))
    {
      printf("dtb_tool: \"%s\" is not a regular file\n", file_path);
      close(fd);
      return false;
    }

  if (st.st_size <= 0 ||
      (uint64_t)st.st_size < min_bytes ||
      (uint64_t)st.st_size > max_bytes ||
      (uint64_t)st.st_size > (uint64_t)UINT32_MAX)
    {
      printf("dtb_tool: \"%s\" size %" PRId64 " B out of range "
             "[%" PRIu64 "..%" PRIu64 "]\n",
             file_path,
             (int64_t)st.st_size,
             min_bytes,
             max_bytes);
      close(fd);
      return false;
    }

  file_size = (uint32_t)st.st_size;
  buf = (uint8_t *)malloc(file_size);
  if (buf == NULL)
    {
      printf("dtb_tool: out of memory (%" PRIu32 " B)\n", file_size);
      close(fd);
      return false;
    }

  while (done < file_size)
    {
      ssize_t n = read(fd, buf + done, (size_t)(file_size - done));
      if (n < 0)
        {
          if (errno == EINTR)
            {
              continue;
            }

          printf("dtb_tool: read(\"%s\") failed (errno=%d)\n",
                 file_path, errno);
          close(fd);
          free(buf);
          return false;
        }

      if (n == 0)
        {
          printf("dtb_tool: unexpected EOF reading \"%s\" at %" PRIu32
                 "/%" PRIu32 " B\n",
                 file_path, done, file_size);
          close(fd);
          free(buf);
          return false;
        }

      done += (uint32_t)n;
    }

  close(fd);
  *out_buf  = buf;
  *out_size = file_size;
  return true;
}

static const char *status_code_label(uint16_t code)
{
  switch (code)
    {
      case OS_OK:
        return "OK";
      case OS_BUSY:
        return "BUSY";
      case OS_NO_MEMORY:
        return "NO_MEMORY";
      case OS_INVALID_ARGUMENT:
        return "INVALID_ARGUMENT";
      case OS_NOT_FOUND:
        return "NOT_FOUND";
      case OS_TYPE_MISMATCH:
        return "TYPE_MISMATCH";
      case OS_ALREADY_EXISTS:
        return "ALREADY_EXISTS";
      case OS_PERMISSION_DENIED:
        return "PERMISSION_DENIED";
      case OS_UNSUPPORTED:
        return "UNSUPPORTED";
      case OS_IO_ERROR:
        return "IO_ERROR";
      case OS_UNAVAILABLE:
        return "UNAVAILABLE";
      case OS_CONFIG_CONFLICT:
        return "CONFIG_CONFLICT";
      case OS_INVALID_CONTEXT:
        return "INVALID_CONTEXT";
      case OS_PARTIAL_FAILURE:
        return "PARTIAL_FAILURE";
      case OS_DEPENDENCY_FAILED:
        return "DEPENDENCY_FAILED";
      case OS_DMA_UNREACHABLE:
        return "DMA_UNREACHABLE";
      case OS_ALIGNMENT_ERROR:
        return "ALIGNMENT_ERROR";
      default:
        return "ERROR";
    }
}

static uint32_t count_ready_devices(uint32_t start, uint32_t end)
{
  uint32_t ready = 0u;
  uint32_t i;

  for (i = start; i < end; i++)
    {
      if (os_device_state_load_acq(os_platform_device_at(i)) ==
          OS_DEVICE_STATE_READY)
        {
          ready++;
        }
    }

  return ready;
}

static int cmd_apply(const char *file_path)
{
  uint8_t *buf = NULL;
  uint32_t file_size = 0u;
  uint32_t before_devs;
  uint32_t before_aliases;
  uint32_t after_devs;
  uint32_t after_aliases;
  uint32_t added_devs;
  uint32_t added_aliases;
  uint32_t overlay_ready;
  uint32_t total_ready;
  char err_msg[128];
  os_result res;

  if (!load_file_to_ram(file_path, 1u, (uint64_t)OS_PLATFORM_OVERLAY_MAX_BYTES,
                        &buf, &file_size))
    {
      return EXIT_FAILURE;
    }

  before_devs = os_platform_device_count();
  before_aliases = os_platform_alias_count();
  res = os_platform_apply_dtb(buf, file_size);
  free(buf);
  buf = NULL;

  after_devs = os_platform_device_count();
  after_aliases = os_platform_alias_count();
  added_devs = (after_devs >= before_devs) ? (after_devs - before_devs) : 0u;
  added_aliases = (after_aliases >= before_aliases)
                    ? (after_aliases - before_aliases)
                    : 0u;
  overlay_ready = count_ready_devices(before_devs, after_devs);
  total_ready = count_ready_devices(0u, after_devs);

  if (res.code == OS_OK)
    {
      printf("dtb_tool: PASS: applied overlay \"%s\" (%" PRIu32 " B): "
             "+%" PRIu32 " devices (%" PRIu32 " ready), +%" PRIu32
             " new aliases; total=%" PRIu32 " devices (%" PRIu32 " ready)\n",
             file_path, file_size,
             added_devs, overlay_ready, added_aliases,
             after_devs, total_ready);
      return EXIT_SUCCESS;
    }

  err_msg[0] = '\0';
  (void)os_platform_last_overlay_error(err_msg, sizeof(err_msg));

  if (res.code == OS_PARTIAL_FAILURE)
    {
      printf("dtb_tool: PARTIAL_FAILURE: overlay \"%s\" (%" PRIu32 " B): "
             "code=%u (%s) domain=%u detail=%" PRIu32 "; "
             "+%" PRIu32 " devices (%" PRIu32 " ready), "
             "total=%" PRIu32 " devices (%" PRIu32 " ready)\n",
             file_path, file_size,
             (unsigned int)res.code, status_code_label(res.code),
             (unsigned int)res.domain, res.detail,
             added_devs, overlay_ready, after_devs, total_ready);
    }
  else
    {
      printf("dtb_tool: FAIL: apply \"%s\" (%" PRIu32 " B): "
             "code=%u (%s) domain=%u detail=%" PRIu32 "\n",
             file_path, file_size,
             (unsigned int)res.code, status_code_label(res.code),
             (unsigned int)res.domain, res.detail);
    }

  if (err_msg[0] != '\0')
    {
      printf("dtb_tool: overlay_error: %s\n", err_msg);
    }

  return EXIT_FAILURE;
}

#ifdef CONFIG_OS_MTD

#define DTB_TOOL_DEFAULT_PATH     "/dev/typed/dtb"
#define DTB_TOOL_PATH_PREFIX      "/dev/typed/"
#define DTB_TOOL_PATH_MAX         64u
#define DTB_TOOL_FDT_HDR_BYTES    40u
#define DTB_TOOL_CHUNK_BYTES      4096u
#define DTB_TOOL_ERASE_TIMEOUT_MS 10000u
#define DTB_TOOL_IO_TIMEOUT_MS    10000u

typedef enum dtb_part_status
{
  DTB_PART_IO_ERROR    = 0u,
  DTB_PART_BLANK       = 1u,
  DTB_PART_VALID       = 2u,
  DTB_PART_FP_MISMATCH = 3u,
  DTB_PART_INVALID     = 4u
} dtb_part_status;

static inline uint32_t read_be32(const uint8_t *p)
{
  return ((uint32_t)p[0] << 24) |
         ((uint32_t)p[1] << 16) |
         ((uint32_t)p[2] << 8)  |
         (uint32_t)p[3];
}

static bool is_all_ff(const uint8_t *buf, size_t len)
{
  size_t i;

  for (i = 0u; i < len; i++)
    {
      if (buf[i] != 0xFFu)
        {
          return false;
        }
    }

  return true;
}

static const os_platform_boot_desc *get_boot_desc(void)
{
  const os_platform_boot_desc *desc = os_platform_current_boot_desc();
  return (desc != NULL) ? desc : &g_os_platform_boot_desc;
}

static void print_fingerprint(const uint8_t fp[OS_DTB_FINGERPRINT_BYTES])
{
  size_t i;

  for (i = 0u; i < OS_DTB_FINGERPRINT_BYTES; i++)
    {
      printf("%02x", (unsigned int)fp[i]);
    }
}

static bool resolve_dev_path(const char *spec, char *out, size_t out_size)
{
  int n;

  if (spec == NULL || spec[0] == '\0')
    {
      spec = DTB_TOOL_DEFAULT_PATH;
    }

  if (spec[0] == '/')
    {
      n = snprintf(out, out_size, "%s", spec);
    }
  else
    {
      n = snprintf(out, out_size, "%s%s", DTB_TOOL_PATH_PREFIX, spec);
    }

  return n > 0 && (size_t)n < out_size;
}

static int open_mtd_dev(const char *path,
                        os_mtd *out_mtd,
                        os_mtd_info *out_info,
                        uint32_t *out_write_align)
{
  uint32_t write_align;
  os_result res;

  *out_mtd = OS_MTD_INVALID;
  res = os_mtd_open_path(path, out_mtd);
  if (res.code != OS_OK)
    {
      printf("dtb_tool: os_mtd_open_path(\"%s\") failed "
             "(code=%u domain=%u detail=%lu)\n",
             path,
             (unsigned int)res.code,
             (unsigned int)res.domain,
             (unsigned long)res.detail);
      return EXIT_FAILURE;
    }

  memset(out_info, 0, sizeof(*out_info));
  res = os_mtd_get_info(*out_mtd, out_info);
  if (res.code != OS_OK)
    {
      printf("dtb_tool: os_mtd_get_info failed (code=%u detail=%lu)\n",
             (unsigned int)res.code,
             (unsigned long)res.detail);
      (void)os_mtd_close(*out_mtd, OS_DEADLINE_MS(2000));
      *out_mtd = OS_MTD_INVALID;
      return EXIT_FAILURE;
    }

  write_align = (out_info->page_size != 0u) ? out_info->page_size : 1u;
  if (out_info->erase_size == 0u ||
      out_info->total_bytes < (uint64_t)out_info->erase_size ||
      (out_info->erase_size % write_align) != 0u ||
      (out_info->total_bytes % (uint64_t)out_info->erase_size) != 0u)
    {
      printf("dtb_tool: invalid MTD geometry (total=%" PRIu64
             " erase=%" PRIu32 " page=%" PRIu32 ")\n",
             out_info->total_bytes,
             out_info->erase_size,
             out_info->page_size);
      (void)os_mtd_close(*out_mtd, OS_DEADLINE_MS(2000));
      *out_mtd = OS_MTD_INVALID;
      return EXIT_FAILURE;
    }

  if (out_write_align != NULL)
    {
      *out_write_align = write_align;
    }

  return EXIT_SUCCESS;
}

static bool mtd_read_stream(os_mtd mtd,
                            uint64_t offset,
                            uint8_t *dst,
                            uint32_t len)
{
  uint32_t done = 0u;

  while (done < len)
    {
      uint32_t chunk = len - done;
      os_result res;

      if (chunk > DTB_TOOL_CHUNK_BYTES)
        {
          chunk = DTB_TOOL_CHUNK_BYTES;
        }

      res = os_mtd_read(mtd,
                        offset + (uint64_t)done,
                        dst + done,
                        chunk,
                        OS_DEADLINE_MS(DTB_TOOL_IO_TIMEOUT_MS));
      if (res.code != OS_OK)
        {
          printf("dtb_tool: os_mtd_read failed at +0x%" PRIX64
                 " (code=%u detail=%lu)\n",
                 offset + (uint64_t)done,
                 (unsigned int)res.code,
                 (unsigned long)res.detail);
          return false;
        }

      done += chunk;
    }

  return true;
}

static bool mtd_erase_range(os_mtd mtd,
                            uint32_t erase_size,
                            uint64_t start_offset,
                            uint64_t erase_len)
{
  uint64_t pos = 0u;

  while (pos < erase_len)
    {
      os_result res = os_mtd_erase(mtd,
                                   start_offset + pos,
                                   (uint64_t)erase_size,
                                   OS_DEADLINE_MS(DTB_TOOL_ERASE_TIMEOUT_MS));
      if (res.code != OS_OK)
        {
          printf("dtb_tool: os_mtd_erase failed at 0x%" PRIX64
                 " (code=%u detail=%lu)\n",
                 start_offset + pos,
                 (unsigned int)res.code,
                 (unsigned long)res.detail);
          return false;
        }

      pos += (uint64_t)erase_size;
    }

  return true;
}

static dtb_part_status inspect_partition_dtb(
    os_mtd mtd,
    const os_mtd_info *info,
    const uint8_t expected_fp[OS_DTB_FINGERPRINT_BYTES],
    uint32_t *out_totalsize,
    uint32_t *out_flags)
{
  *out_totalsize = 0u;
  *out_flags     = 0u;

  if ((info->caps & OS_MTD_CAP_XIP) != 0u)
    {
      os_mtd_xip_view view;
      os_result res;
      uint32_t view_max;
      uint32_t magic;
      uint32_t totalsize;
      uint32_t flags = 0u;
      dtb_part_status st;

      memset(&view, 0, sizeof(view));
      res = os_mtd_xip_enter(mtd, &view, OS_DEADLINE_MS(2000));
      if (res.code != OS_OK)
        {
          printf("dtb_tool: os_mtd_xip_enter failed (code=%u detail=%lu)\n",
                 (unsigned int)res.code,
                 (unsigned long)res.detail);
          return DTB_PART_IO_ERROR;
        }

      if (view.base == NULL || view.size_bytes < DTB_TOOL_FDT_HDR_BYTES)
        {
          printf("dtb_tool: invalid XIP view (base=%p size=%" PRIu64 ")\n",
                 (const void *)view.base,
                 view.size_bytes);
          (void)os_mtd_xip_exit(mtd);
          return DTB_PART_IO_ERROR;
        }

      view_max = (view.size_bytes > (uint64_t)UINT32_MAX)
                     ? UINT32_MAX
                     : (uint32_t)view.size_bytes;

      if (is_all_ff(view.base, (size_t)view_max))
        {
          st = DTB_PART_BLANK;
        }
      else
        {
          magic     = read_be32(view.base);
          totalsize = read_be32(view.base + 4u);
          if (magic == OS_DTB_FDT_MAGIC)
            {
              *out_totalsize = totalsize;
            }

          if (os_dtb_check(view.base, view_max, expected_fp, &flags))
            {
              *out_flags = flags;
              st = DTB_PART_VALID;
            }
          else if ((flags & OS_BOOT_FLAG_FINGERPRINT_MISMATCH) != 0u)
            {
              *out_flags = flags;
              st = DTB_PART_FP_MISMATCH;
            }
          else
            {
              *out_flags = flags;
              st = DTB_PART_INVALID;
            }
        }

      (void)os_mtd_xip_exit(mtd);
      return st;
    }

  /* Non-XIP fallback (e.g. SPI NOR without memory-mapped XIP): os_mtd_read() */
  {
    uint8_t hdr[DTB_TOOL_FDT_HDR_BYTES];
    uint32_t magic;
    uint32_t totalsize;
    uint32_t flags = 0u;
    uint8_t *buf;
    bool ok;

    if (!mtd_read_stream(mtd, 0u, hdr, DTB_TOOL_FDT_HDR_BYTES))
      {
        return DTB_PART_IO_ERROR;
      }

    if (is_all_ff(hdr, sizeof(hdr)))
      {
        uint8_t *chunk_buf = (uint8_t *)malloc(DTB_TOOL_CHUNK_BYTES);
        uint64_t pos = 0u;
        bool blank = true;

        if (chunk_buf == NULL)
          {
            printf("dtb_tool: out of memory\n");
            return DTB_PART_IO_ERROR;
          }

        while (pos < info->total_bytes)
          {
            uint32_t step = DTB_TOOL_CHUNK_BYTES;
            if ((uint64_t)step > info->total_bytes - pos)
              {
                step = (uint32_t)(info->total_bytes - pos);
              }

            if (!mtd_read_stream(mtd, pos, chunk_buf, step))
              {
                free(chunk_buf);
                return DTB_PART_IO_ERROR;
              }

            if (!is_all_ff(chunk_buf, step))
              {
                blank = false;
                break;
              }

            pos += (uint64_t)step;
          }

        free(chunk_buf);
        return blank ? DTB_PART_BLANK : DTB_PART_INVALID;
      }

    magic     = read_be32(hdr);
    totalsize = read_be32(hdr + 4u);
    if (magic != OS_DTB_FDT_MAGIC ||
        totalsize < DTB_TOOL_FDT_HDR_BYTES ||
        (uint64_t)totalsize > info->total_bytes)
      {
        return DTB_PART_INVALID;
      }

    *out_totalsize = totalsize;
    buf = (uint8_t *)malloc(totalsize);
    if (buf == NULL)
      {
        printf("dtb_tool: out of memory (%" PRIu32 " B)\n", totalsize);
        return DTB_PART_IO_ERROR;
      }

    if (!mtd_read_stream(mtd, 0u, buf, totalsize))
      {
        free(buf);
        return DTB_PART_IO_ERROR;
      }

    ok = os_dtb_check(buf, totalsize, expected_fp, &flags);
    free(buf);
    *out_flags = flags;
    if (ok)
      {
        return DTB_PART_VALID;
      }

    if ((flags & OS_BOOT_FLAG_FINGERPRINT_MISMATCH) != 0u)
      {
        return DTB_PART_FP_MISMATCH;
      }

    return DTB_PART_INVALID;
  }
}

static bool validate_ram_dtb(const uint8_t *blob,
                             uint32_t blob_size,
                             uint64_t part_total_bytes,
                             const uint8_t expected_fp[OS_DTB_FINGERPRINT_BYTES],
                             const char *label)
{
  uint32_t magic;
  uint32_t totalsize;
  uint32_t flags = 0u;
  bool ok;

  if (blob == NULL ||
      blob_size < DTB_TOOL_FDT_HDR_BYTES ||
      (uint64_t)blob_size > part_total_bytes)
    {
      printf("dtb_tool: %s invalid size %" PRIu32 " B "
             "(must be [%u..%" PRIu64 "])\n",
             label, blob_size, DTB_TOOL_FDT_HDR_BYTES, part_total_bytes);
      return false;
    }

  magic     = read_be32(blob);
  totalsize = read_be32(blob + 4u);
  if (magic != OS_DTB_FDT_MAGIC)
    {
      printf("dtb_tool: %s bad FDT magic 0x%08" PRIX32
             " (expected 0x%08" PRIX32 ")\n",
             label, magic, (uint32_t)OS_DTB_FDT_MAGIC);
      return false;
    }

  if (totalsize != blob_size)
    {
      printf("dtb_tool: %s totalsize mismatch: header=%" PRIu32
             " B != file_size=%" PRIu32 " B (truncated or trailing garbage)\n",
             label, totalsize, blob_size);
      return false;
    }

  ok = os_dtb_check(blob, blob_size, expected_fp, &flags);
  if (!ok)
    {
      printf("dtb_tool: %s os_dtb_check FAILED (totalsize=%" PRIu32
             " B flags=0x%08" PRIX32 "%s)\n",
             label,
             totalsize,
             flags,
             (flags & OS_BOOT_FLAG_FINGERPRINT_MISMATCH) != 0u
                 ? " FINGERPRINT_MISMATCH"
                 : "");
      return false;
    }

  printf("dtb_tool: %s RAM verify PASS (totalsize=%" PRIu32
         " B, CRC32 & firmware-fingerprint match)\n",
         label, totalsize);
  return true;
}

/* Shared Commit-Word-Last programming & dual post-program verification pipeline */
static int program_dtb_commit_word_last(
    os_mtd mtd,
    const os_mtd_info *info,
    uint32_t write_align,
    const uint8_t *blob,
    uint32_t blob_size,
    const uint8_t expected_fp[OS_DTB_FINGERPRINT_BYTES],
    const char *label)
{
  uint64_t aligned_u64;
  uint32_t aligned_size;
  uint64_t erase_len;
  uint32_t write_chunk;
  uint8_t *image = NULL;
  uint8_t *rx_chunk = NULL;
  uint32_t pos;
  uint32_t check_totalsize = 0u;
  uint32_t check_flags = 0u;
  dtb_part_status part_st;
  os_result res;
  int ret = EXIT_FAILURE;

  /* 1. RAM full verification BEFORE erasing anything */
  if (!validate_ram_dtb(blob, blob_size, info->total_bytes, expected_fp, label))
    {
      printf("dtb_tool: ABORTED before erase; existing Flash partition untouched.\n");
      return EXIT_FAILURE;
    }

  /* 2. Align upward to write_align with 0xFF tail padding (totalsize untouched).
   *    Both blob_size and write_align are uint32_t, so 64-bit addition cannot overflow.
   */
  aligned_u64 = (((uint64_t)blob_size + (uint64_t)(write_align - 1u)) /
                 (uint64_t)write_align) * (uint64_t)write_align;
  if (aligned_u64 > info->total_bytes || aligned_u64 > (uint64_t)UINT32_MAX)
    {
      printf("dtb_tool: aligned image %" PRIu64 " B exceeds partition %" PRIu64 " B\n",
             aligned_u64, info->total_bytes);
      return EXIT_FAILURE;
    }

  aligned_size = (uint32_t)aligned_u64;
  erase_len = (((uint64_t)aligned_size + (uint64_t)(info->erase_size - 1u)) /
               (uint64_t)info->erase_size) * (uint64_t)info->erase_size;
  if (erase_len > info->total_bytes)
    {
      printf("dtb_tool: erase span %" PRIu64 " B exceeds partition %" PRIu64 " B\n",
             erase_len, info->total_bytes);
      return EXIT_FAILURE;
    }

  image = (uint8_t *)malloc(aligned_size);
  rx_chunk = (uint8_t *)malloc(DTB_TOOL_CHUNK_BYTES);
  if (image == NULL || rx_chunk == NULL)
    {
      printf("dtb_tool: out of memory (image=%" PRIu32 " B)\n", aligned_size);
      goto cleanup;
    }

  memset(image, 0xFF, aligned_size);
  memcpy(image, blob, blob_size);

  /* 3. Erase target sectors */
  printf("dtb_tool: erasing %" PRIu64 " B (erase_size=%" PRIu32 " B)...\n",
         erase_len, info->erase_size);
  if (!mtd_erase_range(mtd, info->erase_size, 0u, erase_len))
    {
      goto cleanup;
    }

  /* 4. Commit-Word-Last (Reverse-Commit Programming):
   *    Write body [write_align .. aligned_size) FIRST so offset 0 remains
   *    0xFFFFFFFF (uncommitted) throughout body programming; then commit
   *    [0 .. write_align) containing 0xd00dfeed LAST.
   */
  write_chunk = (write_align >= DTB_TOOL_CHUNK_BYTES)
                    ? write_align
                    : (DTB_TOOL_CHUNK_BYTES - (DTB_TOOL_CHUNK_BYTES % write_align));

  printf("dtb_tool: programming %" PRIu32 " B (raw=%" PRIu32
         " B, align=%" PRIu32 " B, Commit-Word-Last)...\n",
         aligned_size, blob_size, write_align);

  pos = write_align;
  while (pos < aligned_size)
    {
      uint32_t step = aligned_size - pos;
      if (step > write_chunk)
        {
          step = write_chunk;
        }

      res = os_mtd_write(mtd,
                         (uint64_t)pos,
                         image + pos,
                         step,
                         OS_DEADLINE_MS(DTB_TOOL_IO_TIMEOUT_MS));
      if (res.code != OS_OK)
        {
          printf("dtb_tool: body write failed at +0x%" PRIX32
                 " (code=%u detail=%lu)\n",
                 pos, (unsigned int)res.code, (unsigned long)res.detail);
          goto cleanup;
        }

      pos += step;
    }

  /* Final atomic commit word at offset 0 (0xd00dfeed FDT header) */
  res = os_mtd_write(mtd,
                     0u,
                     image,
                     write_align,
                     OS_DEADLINE_MS(DTB_TOOL_IO_TIMEOUT_MS));
  if (res.code != OS_OK)
    {
      printf("dtb_tool: commit-word write at offset 0 failed "
             "(code=%u detail=%lu)\n",
             (unsigned int)res.code, (unsigned long)res.detail);
      goto cleanup;
    }

  /* 5a. Post-program 4 KB streaming os_mtd_read() byte-for-byte verification */
  pos = 0u;
  while (pos < aligned_size)
    {
      uint32_t step = aligned_size - pos;
      if (step > DTB_TOOL_CHUNK_BYTES)
        {
          step = DTB_TOOL_CHUNK_BYTES;
        }

      if (!mtd_read_stream(mtd, (uint64_t)pos, rx_chunk, step))
        {
          goto cleanup;
        }

      if (memcmp(rx_chunk, image + pos, step) != 0)
        {
          printf("dtb_tool: FAIL: readback mismatch in chunk +0x%" PRIX32 "\n", pos);
          goto cleanup;
        }

      pos += step;
    }

  /* 5b. Post-program os_dtb_check() via XIP view (or non-XIP os_mtd_read()) */
  part_st = inspect_partition_dtb(mtd, info, expected_fp,
                                  &check_totalsize, &check_flags);
  if (part_st != DTB_PART_VALID || check_totalsize != blob_size || check_flags != 0u)
    {
      printf("dtb_tool: FAIL: post-program os_dtb_check failed "
             "(state=%u totalsize=%" PRIu32 " flags=0x%08" PRIX32 ")\n",
             (unsigned int)part_st, check_totalsize, check_flags);
      goto cleanup;
    }

  printf("dtb_tool: PASS: burned & verified %" PRIu32 " B (totalsize=%" PRIu32
         " B, aligned=%" PRIu32 " B)\n",
         blob_size, check_totalsize, aligned_size);
  ret = EXIT_SUCCESS;

cleanup:
  free(rx_chunk);
  free(image);
  return ret;
}

static int cmd_status(const char *dev_path)
{
  const os_platform_boot_desc *desc = get_boot_desc();
  uint32_t boot_flags = os_platform_get_boot_flags();
  const char *board_name = os_platform_board_name();
  os_mtd mtd;
  os_mtd_info info;
  uint32_t write_align = 1u;
  uint32_t part_totalsize = 0u;
  uint32_t part_flags = 0u;
  dtb_part_status part_st;

  printf("DTB boot status:\n");
  printf("  board       : %s\n", board_name != NULL ? board_name : "<unknown>");
  printf("  active      : %s (boot_flags=0x%08" PRIX32 "%s%s%s)\n",
         (boot_flags & OS_BOOT_FLAG_FALLBACK_DTB) != 0u
             ? "EMBEDDED_DEFAULT_DTB"
             : "EXTERNAL_DTB",
         boot_flags,
         (boot_flags & OS_BOOT_FLAG_FALLBACK_DTB) != 0u ? " FALLBACK_DTB" : "",
         (boot_flags & OS_BOOT_FLAG_FINGERPRINT_MISMATCH) != 0u
             ? " FINGERPRINT_MISMATCH"
             : "",
         (boot_flags & OS_BOOT_FLAG_OVERLAY_APPLIED) != 0u
             ? " OVERLAY_APPLIED"
             : "");
  printf("  default_dtb : %" PRIu32 " B\n", desc->default_dtb_size);
  printf("  fingerprint : ");
  print_fingerprint(desc->expected_fingerprint);
  printf("\n");

  if (open_mtd_dev(dev_path, &mtd, &info, &write_align) != EXIT_SUCCESS)
    {
      return EXIT_FAILURE;
    }

  printf("DTB partition (%s):\n", dev_path);
  printf("  geometry    : total=%" PRIu64 " B erase=%" PRIu32
         " B page=%" PRIu32 " B write_align=%" PRIu32 " B XIP=%s\n",
         info.total_bytes,
         info.erase_size,
         info.page_size,
         write_align,
         (info.caps & OS_MTD_CAP_XIP) != 0u ? "yes" : "no");

  part_st = inspect_partition_dtb(mtd, &info, desc->expected_fingerprint,
                                  &part_totalsize, &part_flags);
  switch (part_st)
    {
      case DTB_PART_BLANK:
        printf("  partition   : BLANK 0xFF\n");
        break;
      case DTB_PART_VALID:
        printf("  partition   : VALID FDT (totalsize=%" PRIu32 " B)\n",
               part_totalsize);
        break;
      case DTB_PART_FP_MISMATCH:
        printf("  partition   : FINGERPRINT MISMATCH (totalsize=%" PRIu32
               " B flags=0x%08" PRIX32 ")\n",
               part_totalsize, part_flags);
        break;
      case DTB_PART_INVALID:
        printf("  partition   : INVALID/CORRUPT (totalsize=%" PRIu32
               " B flags=0x%08" PRIX32 ")\n",
               part_totalsize, part_flags);
        break;
      case DTB_PART_IO_ERROR:
      default:
        printf("  partition   : IO_ERROR\n");
        (void)os_mtd_close(mtd, OS_DEADLINE_MS(2000));
        return EXIT_FAILURE;
    }

  (void)os_mtd_close(mtd, OS_DEADLINE_MS(2000));
  return EXIT_SUCCESS;
}

static int cmd_verify(const char *dev_path, const char *file_path)
{
  const os_platform_boot_desc *desc = get_boot_desc();
  os_mtd mtd;
  os_mtd_info info;
  uint8_t *buf = NULL;
  uint32_t file_size = 0u;
  bool ok;

  if (open_mtd_dev(dev_path, &mtd, &info, NULL) != EXIT_SUCCESS)
    {
      return EXIT_FAILURE;
    }

  (void)os_mtd_close(mtd, OS_DEADLINE_MS(2000));

  if (!load_file_to_ram(file_path, DTB_TOOL_FDT_HDR_BYTES, info.total_bytes,
                        &buf, &file_size))
    {
      return EXIT_FAILURE;
    }

  ok = validate_ram_dtb(buf, file_size, info.total_bytes,
                        desc->expected_fingerprint, file_path);
  free(buf);
  return ok ? EXIT_SUCCESS : EXIT_FAILURE;
}

static int cmd_burn(const char *dev_path, const char *file_path)
{
  const os_platform_boot_desc *desc = get_boot_desc();
  os_mtd mtd;
  os_mtd_info info;
  uint32_t write_align = 1u;
  uint8_t *buf = NULL;
  uint32_t file_size = 0u;
  int ret = EXIT_FAILURE;

  if (open_mtd_dev(dev_path, &mtd, &info, &write_align) != EXIT_SUCCESS)
    {
      return EXIT_FAILURE;
    }

  if (!load_file_to_ram(file_path, DTB_TOOL_FDT_HDR_BYTES, info.total_bytes,
                        &buf, &file_size))
    {
      goto cleanup;
    }

  ret = program_dtb_commit_word_last(mtd, &info, write_align,
                                     buf, file_size,
                                     desc->expected_fingerprint,
                                     file_path);

cleanup:
  free(buf);
  (void)os_mtd_close(mtd, OS_DEADLINE_MS(2000));
  return ret;
}

static int cmd_restore_default(const char *dev_path)
{
  const os_platform_boot_desc *desc = get_boot_desc();
  os_mtd mtd;
  os_mtd_info info;
  uint32_t write_align = 1u;
  int ret;

  if (desc->default_dtb == NULL ||
      desc->default_dtb_size < DTB_TOOL_FDT_HDR_BYTES)
    {
      printf("dtb_tool: embedded default_dtb unavailable (size=%" PRIu32 ")\n",
             desc->default_dtb_size);
      return EXIT_FAILURE;
    }

  if (open_mtd_dev(dev_path, &mtd, &info, &write_align) != EXIT_SUCCESS)
    {
      return EXIT_FAILURE;
    }

  ret = program_dtb_commit_word_last(mtd, &info, write_align,
                                     desc->default_dtb,
                                     desc->default_dtb_size,
                                     desc->expected_fingerprint,
                                     "embedded default_dtb");

  (void)os_mtd_close(mtd, OS_DEADLINE_MS(2000));
  return ret;
}

static int cmd_erase(const char *dev_path)
{
  os_mtd mtd;
  os_mtd_info info;
  uint8_t *rx_chunk = NULL;
  uint64_t pos = 0u;
  int ret = EXIT_FAILURE;

  if (open_mtd_dev(dev_path, &mtd, &info, NULL) != EXIT_SUCCESS)
    {
      return EXIT_FAILURE;
    }

  printf("dtb_tool: erasing full partition %s (%" PRIu64 " B)...\n",
         dev_path, info.total_bytes);
  if (!mtd_erase_range(mtd, info.erase_size, 0u, info.total_bytes))
    {
      goto cleanup;
    }

  rx_chunk = (uint8_t *)malloc(DTB_TOOL_CHUNK_BYTES);
  if (rx_chunk == NULL)
    {
      printf("dtb_tool: out of memory\n");
      goto cleanup;
    }

  while (pos < info.total_bytes)
    {
      uint32_t step = DTB_TOOL_CHUNK_BYTES;
      if ((uint64_t)step > info.total_bytes - pos)
        {
          step = (uint32_t)(info.total_bytes - pos);
        }

      if (!mtd_read_stream(mtd, pos, rx_chunk, step))
        {
          goto cleanup;
        }

      if (!is_all_ff(rx_chunk, step))
        {
          printf("dtb_tool: FAIL: post-erase non-0xFF at +0x%" PRIX64 "\n", pos);
          goto cleanup;
        }

      pos += (uint64_t)step;
    }

  printf("dtb_tool: PASS: partition erased (all 0xFF); next reboot will "
         "fall back to embedded default DTB.\n");
  ret = EXIT_SUCCESS;

cleanup:
  free(rx_chunk);
  (void)os_mtd_close(mtd, OS_DEADLINE_MS(2000));
  return ret;
}

#endif /* CONFIG_OS_MTD */

static void print_usage(void)
{
  printf("Usage:\n");
  printf("  dtb_tool apply <file>                       (max %" PRIu32 " B)\n",
         (uint32_t)OS_PLATFORM_OVERLAY_MAX_BYTES);
#ifdef CONFIG_OS_MTD
  printf("  dtb_tool [-d <alias-or-path>] status\n");
  printf("  dtb_tool [-d <alias-or-path>] verify <file>\n");
  printf("  dtb_tool [-d <alias-or-path>] burn <file>\n");
  printf("  dtb_tool [-d <alias-or-path>] restore-default\n");
  printf("  dtb_tool [-d <alias-or-path>] erase\n");
  printf("Default MTD device: %s\n", DTB_TOOL_DEFAULT_PATH);
#else
  printf("  (Flash partition commands require CONFIG_OS_MTD)\n");
#endif
}

int main(int argc, char *argv[])
{
  const char *cmd;
  int idx = 1;
#ifdef CONFIG_OS_MTD
  char dev_path[DTB_TOOL_PATH_MAX];
  const char *dev_spec = NULL;
#endif

  if (argc < 2 || argv == NULL || argv[1] == NULL)
    {
      print_usage();
      return EXIT_FAILURE;
    }

  if (strcmp(argv[1], "-h") == 0 || strcmp(argv[1], "--help") == 0 ||
      strcmp(argv[1], "help") == 0)
    {
      if (argc != 2)
        {
          print_usage();
          return EXIT_FAILURE;
        }

      print_usage();
      return EXIT_SUCCESS;
    }

  if (strcmp(argv[1], "apply") == 0)
    {
      if (argc != 3 || argv[2] == NULL || argv[2][0] == '\0')
        {
          print_usage();
          return EXIT_FAILURE;
        }

      return cmd_apply(argv[2]);
    }

#ifndef CONFIG_OS_MTD
  cmd = argv[idx];
  if (strcmp(cmd, "-d") == 0 ||
      strcmp(cmd, "status") == 0 ||
      strcmp(cmd, "verify") == 0 ||
      strcmp(cmd, "burn") == 0 ||
      strcmp(cmd, "restore-default") == 0 ||
      strcmp(cmd, "erase") == 0)
    {
      printf("dtb_tool: Flash partition commands require CONFIG_OS_MTD "
             "(only 'dtb_tool apply <file>' is available).\n");
      return EXIT_FAILURE;
    }

  print_usage();
  return EXIT_FAILURE;
#else
  if (argc >= 3 && strcmp(argv[1], "-d") == 0)
    {
      if (argv[2] == NULL || argv[2][0] == '\0')
        {
          print_usage();
          return EXIT_FAILURE;
        }

      dev_spec = argv[2];
      idx = 3;
    }

  if (!resolve_dev_path(dev_spec, dev_path, sizeof(dev_path)))
    {
      printf("dtb_tool: device path too long\n");
      return EXIT_FAILURE;
    }

  if (idx >= argc || argv[idx] == NULL)
    {
      print_usage();
      return EXIT_FAILURE;
    }

  cmd = argv[idx];
  if (strcmp(cmd, "apply") == 0)
    {
      printf("dtb_tool: '-d' does not apply to runtime overlay 'apply'\n");
      print_usage();
      return EXIT_FAILURE;
    }

  if (strcmp(cmd, "status") == 0)
    {
      if (idx + 1 != argc)
        {
          print_usage();
          return EXIT_FAILURE;
        }

      return cmd_status(dev_path);
    }

  if (strcmp(cmd, "verify") == 0)
    {
      if (idx + 2 != argc || argv[idx + 1] == NULL || argv[idx + 1][0] == '\0')
        {
          print_usage();
          return EXIT_FAILURE;
        }

      return cmd_verify(dev_path, argv[idx + 1]);
    }

  if (strcmp(cmd, "burn") == 0)
    {
      if (idx + 2 != argc || argv[idx + 1] == NULL || argv[idx + 1][0] == '\0')
        {
          print_usage();
          return EXIT_FAILURE;
        }

      return cmd_burn(dev_path, argv[idx + 1]);
    }

  if (strcmp(cmd, "restore-default") == 0)
    {
      if (idx + 1 != argc)
        {
          print_usage();
          return EXIT_FAILURE;
        }

      return cmd_restore_default(dev_path);
    }

  if (strcmp(cmd, "erase") == 0)
    {
      if (idx + 1 != argc)
        {
          print_usage();
          return EXIT_FAILURE;
        }

      return cmd_erase(dev_path);
    }

  print_usage();
  return EXIT_FAILURE;
#endif
}
