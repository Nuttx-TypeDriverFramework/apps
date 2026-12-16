/* NSH built-in read-only inspector for /dev/typed devices, topology tree,
 * firmware aliases, POSIX VFS bridges, boot metadata, and memory windows.
 * Family-agnostic, zero-heap, zero-recursion, zero-float, ISA-neutral C11.
 */

#ifdef __NuttX__
#  include <nuttx/config.h>
#endif
#include <nuttx/typed/platform.h>
#if !defined(__NuttX__) || defined(CONFIG_OS_DMA)
#  include <nuttx/typed/dma.h>
#endif

#include <inttypes.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <string.h>

#define LSDEV_TREE_MAX_DEPTH 16u
#define LSDEV_IDX_NONE       UINT32_MAX

typedef struct lsdev_tree_frame
{
  uint32_t parent_idx;
  uint32_t next_idx;
} lsdev_tree_frame;

_Static_assert(LSDEV_TREE_MAX_DEPTH <= 32u,
               "branch_mask requires <= 32 levels");

typedef enum lsdev_root_kind
{
  LSDEV_ROOT_NONE   = 0u,
  LSDEV_ROOT_NORMAL = 1u,
  LSDEV_ROOT_ORPHAN = 2u,
  LSDEV_ROOT_CYCLE  = 3u
} lsdev_root_kind;

int lsdev_run(int argc, char *const argv[], FILE *out, FILE *err);

static size_t clamp_col_width(size_t current, size_t len, size_t cap)
{
  size_t bounded = len < cap ? len : cap;

  return bounded > current ? bounded : current;
}

static size_t u32_decimal_len(uint32_t value)
{
  size_t len = 1u;

  while (value >= 10u)
    {
      value /= 10u;
      len++;
    }

  return len;
}

static void print_spaces(FILE *out, size_t count)
{
  while (count > 0u)
    {
      fputc(' ', out);
      count--;
    }
}

static void print_padded(FILE *out, const char *str, size_t width)
{
  size_t len = strlen(str);

  fputs(str, out);
  if (len < width)
    {
      print_spaces(out, width - len);
    }
}

static void print_typed_path_padded(FILE *out, const char *name, size_t width)
{
  const char *safe = (name != NULL && name[0] != '\0') ? name : "?";
  size_t len = 11u + strlen(safe);

  fprintf(out, "/dev/typed/%s", safe);
  if (len < width)
    {
      print_spaces(out, width - len);
    }
}

static const char *safe_name(const char *name)
{
  return (name != NULL && name[0] != '\0') ? name : "?";
}

static const char *state_label(os_device_state state)
{
  switch (state)
    {
      case OS_DEVICE_STATE_UNPROBED:
        return "UNPROBED";
      case OS_DEVICE_STATE_READY:
        return "READY";
      case OS_DEVICE_STATE_FAILED:
        return "FAILED";
      default:
        return "UNKNOWN";
    }
}

static const char *stage_label(os_init_level level)
{
  switch (level)
    {
      case OS_INIT_LEVEL_SOC_CORE:
        return "soc_core";
      case OS_INIT_LEVEL_SOC_INFRA:
        return "soc_infra";
      case OS_INIT_LEVEL_BUS:
        return "bus";
      case OS_INIT_LEVEL_EXTERNAL:
        return "external";
      case OS_INIT_LEVEL_FILESYSTEM:
        return "filesystem";
      case OS_INIT_LEVEL_SERVICE:
        return "service";
      default:
        return "unknown";
    }
}

static const char *resource_kind_label(os_resource_kind kind,
                                       char *buf,
                                       size_t buf_size)
{
  switch (kind)
    {
      case OS_RESOURCE_CLOCK:
        return "clock";
      case OS_RESOURCE_PIN:
        return "pin";
      case OS_RESOURCE_IRQ:
        return "irq";
      case OS_RESOURCE_DMA:
        return "dma";
      default:
        snprintf(buf, buf_size, "kind#%u", (unsigned int)kind);
        return buf;
    }
}

static const char *cache_policy_label(uint8_t policy)
{
  switch (policy)
    {
      case OS_CACHE_POLICY_NONE:
        return "nc";
      case OS_CACHE_POLICY_WRITE_THROUGH:
        return "wt";
      case OS_CACHE_POLICY_WRITE_BACK:
        return "wb";
      default:
        return "?";
    }
}

static void format_access(uint8_t access, char out[4])
{
  out[0] = (access & (uint8_t)OS_MEMORY_ACCESS_READ) != 0u ? 'r' : '-';
  out[1] = (access & (uint8_t)OS_MEMORY_ACCESS_WRITE) != 0u ? 'w' : '-';
  out[2] = (access & (uint8_t)OS_MEMORY_ACCESS_EXECUTE) != 0u ? 'x' : '-';
  out[3] = '\0';
}

static const char *resolve_family_name(os_family_kind family,
                                       char *buf,
                                       size_t buf_size)
{
  const os_family_entry *fam;

  if (family == OS_FAMILY_NONE)
    {
      return "none";
    }

  fam = os_platform_find_family(family);
  if (fam != NULL && fam->name != NULL && fam->name[0] != '\0')
    {
      return fam->name;
    }

  snprintf(buf, buf_size, "fam#%u", (unsigned int)family);
  return buf;
}

static const char *device_posix_bridge_path(const os_device_desc *dev)
{
  const os_family_entry *fam;
  const char *path;

  if (dev == NULL || dev->family == OS_FAMILY_NONE)
    {
      return NULL;
    }

  fam = os_platform_find_family(dev->family);
  if (fam == NULL || fam->posix_bridge_path == NULL)
    {
      return NULL;
    }

  path = fam->posix_bridge_path(dev);
  if (path == NULL || path[0] == '\0')
    {
      return NULL;
    }

  return path;
}

/* Linear pointer-equality scan only (C11 6.5.6/6.5.8); never dereferences
 * target so dangling/out-of-table parent pointers remain safe under ASan/MPU.
 */
static uint32_t find_device_index(const os_device_desc *target,
                                  uint32_t count)
{
  uint32_t i;

  if (target == NULL)
    {
      return LSDEV_IDX_NONE;
    }

  for (i = 0u; i < count; i++)
    {
      if (os_platform_device_at(i) == target)
        {
          return i;
        }
    }

  return LSDEV_IDX_NONE;
}

static bool alias_table_unavailable(uint32_t alias_count)
{
  os_alias_entry probe;

  return alias_count > 0u && !os_platform_alias_at(0u, &probe);
}

static bool has_device_notes(const os_device_desc *dev,
                             const os_device_desc *con,
                             const char *bridge_path,
                             bool mark_orphan)
{
  uint32_t alias_count;
  uint32_t i;

  if (dev == con || bridge_path != NULL || mark_orphan)
    {
      return true;
    }

  alias_count = os_platform_alias_count();
  for (i = 0u; i < alias_count; i++)
    {
      os_alias_entry ae;

      if (os_platform_alias_at(i, &ae) &&
          ae.target == dev &&
          ae.alias != NULL &&
          ae.alias[0] != '\0')
        {
          return true;
        }
    }

  return false;
}

static void print_device_notes(FILE *out,
                               const os_device_desc *dev,
                               const os_device_desc *con,
                               const char *bridge_path,
                               bool mark_orphan)
{
  uint32_t alias_count = os_platform_alias_count();
  bool first_alias = true;
  bool printed = false;
  uint32_t i;

  for (i = 0u; i < alias_count; i++)
    {
      os_alias_entry ae;

      if (os_platform_alias_at(i, &ae) &&
          ae.target == dev &&
          ae.alias != NULL &&
          ae.alias[0] != '\0')
        {
          fprintf(out, "%s%s", first_alias ? "alias=" : ",", ae.alias);
          first_alias = false;
          printed = true;
        }
    }

  if (dev == con)
    {
      fprintf(out, "%s%s", printed ? " " : "",
              os_device_state_load_acq(dev) == OS_DEVICE_STATE_READY ?
                "-> /dev/console" : "console(not-ready)");
      printed = true;
    }

  if (bridge_path != NULL)
    {
      fprintf(out, "%s-> %s", printed ? " " : "", bridge_path);
      printed = true;
    }

  if (mark_orphan)
    {
      fprintf(out, "%s[orphan]", printed ? " " : "");
    }
}

static void print_usage(FILE *out)
{
  fprintf(out,
          "Usage:\n"
          "  lsdev                  List all typed devices in tabular overview\n"
          "  lsdev tree             Display ASCII parent-child device hierarchy\n"
          "  lsdev aliases          List all firmware aliases and current bindings\n"
          "  lsdev info             Show board, clock, DTB boot state, fingerprint, memory windows\n"
          "  lsdev [--] <target>    Inspect one device by <name>, <alias>, or /dev/typed/<name>\n"
          "  lsdev -h|--help|help   Show this usage message\n"
          "Exit: 0=ok, 1=runtime/not-found, 2=usage\n");
}

static void report_not_booted(FILE *err)
{
  const char *berr = os_platform_last_boot_error();

  if (berr != NULL && berr[0] != '\0')
    {
      fprintf(err, "lsdev: typed platform not booted (%s)\n", berr);
    }
  else
    {
      fprintf(err, "lsdev: typed platform not booted\n");
    }
}

static const char *parse_target_leaf(const char *arg)
{
  static const char prefix[] = "/dev/typed/";
  const size_t prefix_len = sizeof(prefix) - 1u;
  const char *leaf;

  if (arg == NULL || arg[0] == '\0')
    {
      return NULL;
    }

  if (strncmp(arg, prefix, prefix_len) == 0)
    {
      leaf = arg + prefix_len;
    }
  else if (strchr(arg, '/') != NULL)
    {
      return NULL;
    }
  else
    {
      leaf = arg;
    }

  if (leaf[0] == '\0' || strchr(leaf, '/') != NULL)
    {
      return NULL;
    }

  return leaf;
}

static int cmd_list(FILE *out)
{
  const os_device_desc *con = os_platform_chosen_console();
  uint32_t count = os_platform_device_count();
  size_t widths[6] = { 4u, 6u, 5u, 5u, 6u, 6u };
  uint32_t ready = 0u;
  uint32_t failed = 0u;
  uint32_t unprobed = 0u;
  char fam_buf[16];
  uint32_t i;

  for (i = 0u; i < count; i++)
    {
      const os_device_desc *d = os_platform_device_at(i);
      const char *fam_str;
      const char *parent_str;
      const char *drv_str;

      if (d == NULL)
        {
          continue;
        }

      fam_str = resolve_family_name(d->family, fam_buf, sizeof(fam_buf));
      if (d->parent == NULL)
        {
          parent_str = "-";
        }
      else if (find_device_index(d->parent, count) != LSDEV_IDX_NONE)
        {
          parent_str = safe_name(d->parent->name);
        }
      else
        {
          parent_str = "?";
        }

      drv_str = (d->driver != NULL && d->driver->name != NULL &&
                 d->driver->name[0] != '\0') ? d->driver->name : "-";

      widths[0] = clamp_col_width(widths[0], 11u + strlen(safe_name(d->name)), 24u);
      widths[1] = clamp_col_width(widths[1], strlen(fam_str), 12u);
      widths[2] = clamp_col_width(widths[2],
                                  strlen(state_label(os_device_state_load_acq(d))), 8u);
      widths[3] = clamp_col_width(widths[3], u32_decimal_len((uint32_t)d->init_level), 5u);
      widths[4] = clamp_col_width(widths[4], strlen(parent_str), 12u);
      widths[5] = clamp_col_width(widths[5], strlen(drv_str), 24u);
    }

  print_padded(out, "PATH", widths[0]);
  fputs("  ", out);
  print_padded(out, "FAMILY", widths[1]);
  fputs("  ", out);
  print_padded(out, "STATE", widths[2]);
  fputs("  ", out);
  print_padded(out, "STAGE", widths[3]);
  fputs("  ", out);
  print_padded(out, "PARENT", widths[4]);
  fputs("  ", out);
  print_padded(out, "DRIVER", widths[5]);
  fputs("  NOTES\n", out);

  if (count == 0u)
    {
      fputs("(no devices)\n", out);
      fprintf(out, "Total: 0 devices (0 ready, 0 failed, 0 unprobed)\n");
      return 0;
    }

  for (i = 0u; i < count; i++)
    {
      const os_device_desc *d = os_platform_device_at(i);
      os_device_state dev_state;
      const char *fam_str;
      const char *parent_str;
      const char *drv_str;
      const char *bridge_path;
      size_t stage_len;
      bool is_orphan = false;
      bool notes;

      if (d == NULL)
        {
          continue;
        }

      dev_state = os_device_state_load_acq(d);
      if (dev_state == OS_DEVICE_STATE_READY)
        {
          ready++;
        }
      else if (dev_state == OS_DEVICE_STATE_FAILED)
        {
          failed++;
        }
      else if (dev_state == OS_DEVICE_STATE_UNPROBED)
        {
          unprobed++;
        }

      fam_str = resolve_family_name(d->family, fam_buf, sizeof(fam_buf));
      if (d->parent == NULL)
        {
          parent_str = "-";
        }
      else if (find_device_index(d->parent, count) != LSDEV_IDX_NONE)
        {
          parent_str = safe_name(d->parent->name);
        }
      else
        {
          parent_str = "?";
          is_orphan = true;
        }

      drv_str = (d->driver != NULL && d->driver->name != NULL &&
                 d->driver->name[0] != '\0') ? d->driver->name : "-";
      bridge_path = device_posix_bridge_path(d);
      notes = has_device_notes(d, con, bridge_path, is_orphan);

      print_typed_path_padded(out, d->name, widths[0]);
      fputs("  ", out);
      print_padded(out, fam_str, widths[1]);
      fputs("  ", out);
      print_padded(out, state_label(dev_state), widths[2]);
      fputs("  ", out);
      fprintf(out, "%" PRIu32, (uint32_t)d->init_level);
      stage_len = u32_decimal_len((uint32_t)d->init_level);
      if (stage_len < widths[3])
        {
          print_spaces(out, widths[3] - stage_len);
        }
      fputs("  ", out);
      print_padded(out, parent_str, widths[4]);
      fputs("  ", out);

      if (notes)
        {
          print_padded(out, drv_str, widths[5]);
          fputs("  ", out);
          print_device_notes(out, d, con, bridge_path, is_orphan);
        }
      else
        {
          fputs(drv_str, out);
        }

      fputc('\n', out);
    }

  fprintf(out, "Total: %" PRIu32 " devices (%" PRIu32 " ready, %" PRIu32
          " failed, %" PRIu32 " unprobed)\n",
          count, ready, failed, unprobed);
  return 0;
}

static uint32_t parent_index_of(uint32_t idx, uint32_t count)
{
  const os_device_desc *d;

  if (idx >= count)
    {
      return LSDEV_IDX_NONE;
    }

  d = os_platform_device_at(idx);
  if (d == NULL || d->parent == NULL)
    {
      return LSDEV_IDX_NONE;
    }

  return find_device_index(d->parent, count);
}

static lsdev_root_kind classify_root(uint32_t idx, uint32_t count)
{
  const os_device_desc *d;
  uint32_t slow;
  uint32_t fast;
  uint32_t f1;
  uint32_t step;
  uint32_t cur;
  uint32_t min_idx;
  bool saw_idx;

  if (idx >= count)
    {
      return LSDEV_ROOT_NONE;
    }

  d = os_platform_device_at(idx);
  if (d == NULL)
    {
      return LSDEV_ROOT_NONE;
    }

  if (d->parent == NULL)
    {
      return LSDEV_ROOT_NORMAL;
    }

  if (find_device_index(d->parent, count) == LSDEV_IDX_NONE)
    {
      return LSDEV_ROOT_ORPHAN;
    }

  slow = idx;
  fast = idx;
  for (step = 0u; step < count; step++)
    {
      slow = parent_index_of(slow, count);
      f1 = parent_index_of(fast, count);
      fast = (f1 == LSDEV_IDX_NONE) ? LSDEV_IDX_NONE : parent_index_of(f1, count);
      if (slow == LSDEV_IDX_NONE || fast == LSDEV_IDX_NONE)
        {
          return LSDEV_ROOT_NONE;
        }
      if (slow == fast)
        {
          break;
        }
    }

  if (slow == LSDEV_IDX_NONE || slow != fast)
    {
      return LSDEV_ROOT_NONE;
    }

  min_idx = slow;
  saw_idx = (slow == idx);
  cur = parent_index_of(slow, count);
  for (step = 0u; step < count && cur != slow && cur != LSDEV_IDX_NONE; step++)
    {
      if (cur < min_idx)
        {
          min_idx = cur;
        }
      if (cur == idx)
        {
          saw_idx = true;
        }
      cur = parent_index_of(cur, count);
    }

  return (saw_idx && idx == min_idx) ? LSDEV_ROOT_CYCLE : LSDEV_ROOT_NONE;
}

static uint32_t find_next_child(uint32_t parent_idx,
                                uint32_t start_idx,
                                uint32_t count,
                                lsdev_root_kind *out_rkind)
{
  uint32_t j;

  for (j = start_idx; j < count; j++)
    {
      if (parent_idx == LSDEV_IDX_NONE)
        {
          lsdev_root_kind rk = classify_root(j, count);
          if (rk != LSDEV_ROOT_NONE)
            {
              if (out_rkind != NULL)
                {
                  *out_rkind = rk;
                }
              return j;
            }
        }
      else if (parent_index_of(j, count) == parent_idx)
        {
          if (out_rkind != NULL)
            {
              *out_rkind = LSDEV_ROOT_NONE;
            }
          return j;
        }
    }

  return LSDEV_IDX_NONE;
}

static bool is_tree_ancestor(const lsdev_tree_frame *stack,
                             uint32_t depth,
                             uint32_t idx)
{
  uint32_t k;

  for (k = 1u; k <= depth; k++)
    {
      if (stack[k].parent_idx == idx)
        {
          return true;
        }
    }

  return false;
}

static void print_tree_indent(FILE *out, uint32_t branch_mask, uint32_t levels)
{
  uint32_t k;

  for (k = 0u; k < levels; k++)
    {
      fputs(((branch_mask & (UINT32_C(1) << k)) != 0u) ? "|   " : "    ", out);
    }
}

static int cmd_tree(FILE *out)
{
  const os_device_desc *con = os_platform_chosen_console();
  uint32_t count = os_platform_device_count();
  lsdev_tree_frame stack[LSDEV_TREE_MAX_DEPTH];
  uint32_t depth = 0u;
  uint32_t branch_mask = 0u;
  char fam_buf[16];

  fputs("/dev/typed\n", out);
  if (count == 0u)
    {
      fputs("(no devices)\n", out);
      return 0;
    }

  stack[0].parent_idx = LSDEV_IDX_NONE;
  stack[0].next_idx = 0u;

  for (;;)
    {
      lsdev_root_kind rkind = LSDEV_ROOT_NONE;
      uint32_t cur = find_next_child(stack[depth].parent_idx,
                                     stack[depth].next_idx,
                                     count, &rkind);
      const os_device_desc *d;
      uint32_t next_start;
      bool has_more;
      bool has_child;

      if (cur == LSDEV_IDX_NONE)
        {
          if (depth == 0u)
            {
              break;
            }
          depth--;
          continue;
        }

      next_start = (cur < count - 1u) ? (cur + 1u) : count;
      stack[depth].next_idx = next_start;
      has_more = (find_next_child(stack[depth].parent_idx,
                                  next_start, count, NULL) != LSDEV_IDX_NONE);

      d = os_platform_device_at(cur);
      if (d == NULL)
        {
          continue;
        }

      print_tree_indent(out, branch_mask, depth);
      fputs(has_more ? "|-- " : "`-- ", out);

      if (depth > 0u && is_tree_ancestor(stack, depth, cur))
        {
          const char *nm = safe_name(d->name);
          fprintf(out, "%s [cycle -> %s]\n", nm, nm);
          continue;
        }

      fprintf(out, "%s (%s, %s, stage=%" PRIu32 ")",
              safe_name(d->name),
              resolve_family_name(d->family, fam_buf, sizeof(fam_buf)),
              state_label(os_device_state_load_acq(d)),
              (uint32_t)d->init_level);

      if (depth == 0u && rkind == LSDEV_ROOT_ORPHAN)
        {
          fprintf(out, " [orphan parent=0x%" PRIxPTR "]",
                  (uintptr_t)d->parent);
        }
      else if (depth == 0u && rkind == LSDEV_ROOT_CYCLE)
        {
          fputs(" [cycle]", out);
        }

      {
        const char *bridge_path = device_posix_bridge_path(d);

        if (has_device_notes(d, con, bridge_path, false))
          {
            fputc(' ', out);
            print_device_notes(out, d, con, bridge_path, false);
          }
      }
      fputc('\n', out);

      has_child = (find_next_child(cur, 0u, count, NULL) != LSDEV_IDX_NONE);
      if (has_child)
        {
          if (has_more)
            {
              branch_mask |= (UINT32_C(1) << depth);
            }
          else
            {
              branch_mask &= ~(UINT32_C(1) << depth);
            }

          if (depth + 1u < LSDEV_TREE_MAX_DEPTH)
            {
              depth++;
              stack[depth].parent_idx = cur;
              stack[depth].next_idx = 0u;
            }
          else
            {
              print_tree_indent(out, branch_mask, depth + 1u);
              fprintf(out, "`-- ... (max depth %u reached)\n",
                      (unsigned int)LSDEV_TREE_MAX_DEPTH);
            }
        }
    }

  return 0;
}

static int cmd_aliases(FILE *out)
{
  uint32_t alias_count = os_platform_alias_count();
  size_t widths[4] = { 5u, 6u, 8u, 9u };
  uint32_t bound = 0u;
  uint32_t unbound = 0u;
  char fam_buf[16];
  uint32_t i;

  if (alias_count == 0u)
    {
      fputs("ALIAS  FAMILY  KIND      TARGET     STATE\n", out);
      fputs("(no aliases)\n", out);
      fputs("Total: 0 aliases (0 bound, 0 unbound)\n", out);
      return 0;
    }

  if (alias_table_unavailable(alias_count))
    {
      fputs("ALIAS  FAMILY  KIND      TARGET     STATE\n", out);
      fputs("(table unavailable)\n", out);
      return 0;
    }

  for (i = 0u; i < alias_count; i++)
    {
      os_alias_entry ae;
      const char *fam_str;
      size_t target_len;

      if (!os_platform_alias_at(i, &ae))
        {
          continue;
        }

      fam_str = resolve_family_name(ae.family, fam_buf, sizeof(fam_buf));
      target_len = (ae.target != NULL)
                     ? (11u + strlen(safe_name(ae.target->name)))
                     : 9u;

      widths[0] = clamp_col_width(widths[0], strlen(safe_name(ae.alias)), 20u);
      widths[1] = clamp_col_width(widths[1], strlen(fam_str), 12u);
      widths[3] = clamp_col_width(widths[3], target_len, 24u);
    }

  print_padded(out, "ALIAS", widths[0]);
  fputs("  ", out);
  print_padded(out, "FAMILY", widths[1]);
  fputs("  ", out);
  print_padded(out, "KIND", widths[2]);
  fputs("  ", out);
  print_padded(out, "TARGET", widths[3]);
  fputs("  STATE\n", out);

  for (i = 0u; i < alias_count; i++)
    {
      os_alias_entry ae;
      const char *fam_str;

      if (!os_platform_alias_at(i, &ae))
        {
          continue;
        }

      fam_str = resolve_family_name(ae.family, fam_buf, sizeof(fam_buf));

      print_padded(out, safe_name(ae.alias), widths[0]);
      fputs("  ", out);
      print_padded(out, fam_str, widths[1]);
      fputs("  ", out);
      print_padded(out, ae.optional ? "optional" : "required", widths[2]);
      fputs("  ", out);

      if (ae.target != NULL)
        {
          bound++;
          print_typed_path_padded(out, ae.target->name, widths[3]);
          fprintf(out, "  %s\n", state_label(os_device_state_load_acq(ae.target)));
        }
      else
        {
          unbound++;
          print_padded(out, "(unbound)", widths[3]);
          fputs("  -\n", out);
        }
    }

  fprintf(out, "Total: %" PRIu32 " aliases (%" PRIu32 " bound, %" PRIu32
          " unbound)\n",
          bound + unbound, bound, unbound);
  return 0;
}

static void format_window_size(size_t sz, char *buf, size_t buf_size)
{
  uint64_t u = (uint64_t)sz;
  const uint64_t gib = UINT64_C(1) << 30;
  const uint64_t mib = UINT64_C(1) << 20;
  const uint64_t kib = UINT64_C(1) << 10;

  if (u == 0u)
    {
      snprintf(buf, buf_size, "0x00000000 (0 B)");
    }
  else if ((u % gib) == 0u)
    {
      snprintf(buf, buf_size, "0x%08" PRIx64 " (%" PRIu64 " GiB)", u, u / gib);
    }
  else if ((u % mib) == 0u)
    {
      snprintf(buf, buf_size, "0x%08" PRIx64 " (%" PRIu64 " MiB)", u, u / mib);
    }
  else if ((u % kib) == 0u)
    {
      snprintf(buf, buf_size, "0x%08" PRIx64 " (%" PRIu64 " KiB)", u, u / kib);
    }
  else
    {
      snprintf(buf, buf_size, "0x%08" PRIx64 " (%" PRIu64 " B)", u, u);
    }
}

static int cmd_info(const os_platform_boot_desc *bd, FILE *out)
{
  const char *board = os_platform_board_name();
  uint64_t clk_hz = os_platform_system_clock_hz();
  uint32_t flags = os_platform_get_boot_flags();
  const os_device_desc *con = os_platform_chosen_console();
  const char *berr = os_platform_last_boot_error();
  uint32_t dev_count = os_platform_device_count();
  uint32_t alias_count = os_platform_alias_count();
  bool aliases_unavail = alias_table_unavailable(alias_count);
  uint32_t ready = 0u;
  uint32_t failed = 0u;
  uint32_t unprobed = 0u;
  uint32_t bound = 0u;
  uint32_t unbound = 0u;
  const os_memory_window *windows = NULL;
  uint32_t win_count = 0u;
  const char *win_source = "boot";
  uint32_t i;

  for (i = 0u; i < dev_count; i++)
    {
      const os_device_desc *d = os_platform_device_at(i);
      os_device_state dev_state;

      if (d == NULL)
        {
          continue;
        }
      dev_state = os_device_state_load_acq(d);
      if (dev_state == OS_DEVICE_STATE_READY)
        {
          ready++;
        }
      else if (dev_state == OS_DEVICE_STATE_FAILED)
        {
          failed++;
        }
      else if (dev_state == OS_DEVICE_STATE_UNPROBED)
        {
          unprobed++;
        }
    }

  if (!aliases_unavail)
    {
      for (i = 0u; i < alias_count; i++)
        {
          os_alias_entry ae;

          if (!os_platform_alias_at(i, &ae))
            {
              continue;
            }
          if (ae.target != NULL)
            {
              bound++;
            }
          else
            {
              unbound++;
            }
        }
    }

  fprintf(out, "Board           : %s\n",
          (board != NULL && board[0] != '\0') ? board : "(unknown)");

  fprintf(out, "System clock    : %" PRIu64 " Hz", clk_hz);
  if (clk_hz > 0u && (clk_hz % UINT64_C(1000000)) == 0u)
    {
      fprintf(out, " (%" PRIu64 " MHz)", clk_hz / UINT64_C(1000000));
    }
  else if (clk_hz > 0u && (clk_hz % UINT64_C(1000)) == 0u)
    {
      fprintf(out, " (%" PRIu64 " kHz)", clk_hz / UINT64_C(1000));
    }
  fputc('\n', out);

  fprintf(out, "DTB source      : %s%s%s (flags=0x%08" PRIx32 ")\n",
          (flags & (uint32_t)OS_BOOT_FLAG_FALLBACK_DTB) != 0u ?
            "fallback (embedded default)" : "external flash",
          (flags & (uint32_t)OS_BOOT_FLAG_FINGERPRINT_MISMATCH) != 0u ?
            " [fingerprint-mismatch]" : "",
          (flags & (uint32_t)OS_BOOT_FLAG_OVERLAY_APPLIED) != 0u ?
            " [OVERLAY_APPLIED]" : "",
          flags);

  fputs("Fingerprint     : ", out);
  for (i = 0u; i < OS_DTB_FINGERPRINT_BYTES; i++)
    {
      fprintf(out, "%02x", (unsigned int)bd->expected_fingerprint[i]);
    }
  fputc('\n', out);

  if (con == NULL)
    {
      fputs("Console         : (none)\n", out);
    }
  else
    {
      fprintf(out, "Console         : /dev/typed/%s -> /dev/console%s\n",
              safe_name(con->name),
              os_device_state_load_acq(con) == OS_DEVICE_STATE_READY ?
                "" : " (not-ready)");
    }

  fprintf(out, "Devices         : %" PRIu32 " (ready=%" PRIu32 ", failed=%"
          PRIu32 ", unprobed=%" PRIu32 ")\n",
          dev_count, ready, failed, unprobed);

  if (aliases_unavail)
    {
      fprintf(out, "Aliases         : %" PRIu32 " (table unavailable)\n",
              alias_count);
    }
  else
    {
      fprintf(out, "Aliases         : %" PRIu32 " (bound=%" PRIu32
              ", unbound=%" PRIu32 ")\n",
              bound + unbound, bound, unbound);
    }

  fprintf(out, "Tables          : drivers=%" PRIu32 ", providers=%" PRIu32
          ", families=%" PRIu32 "\n",
          bd->driver_count, bd->provider_count, bd->family_count);

  if (berr != NULL && berr[0] != '\0')
    {
      fprintf(out, "Last boot err   : %s\n", berr);
    }

  {
    char ov_err[128];

    ov_err[0] = '\0';
    if (os_platform_last_overlay_error(ov_err, sizeof(ov_err)) > 0u &&
        ov_err[0] != '\0')
      {
        fprintf(out, "Last overlay err: %s\n", ov_err);
      }
  }

#if !defined(__NuttX__) || defined(CONFIG_OS_DMA)
  {
    const os_memory_topology *topo = os_dma_get_memory_topology();
    if (topo != NULL)
      {
        win_source = "live";
        windows = topo->windows;
        win_count = topo->window_count;
      }
    else
      {
        win_source = "boot";
        windows = os_platform_memory_windows(&win_count);
      }
  }
#else
  windows = os_platform_memory_windows(&win_count);
#endif

  fprintf(out, "Memory windows (%s, %" PRIu32 "):\n", win_source, win_count);
  if (win_count == 0u)
    {
      fputs("  (none)\n", out);
      return 0;
    }

  if (windows == NULL)
    {
      fputs("  (table unavailable)\n", out);
      return 0;
    }

  {
    const int hex_w = (int)(sizeof(uintptr_t) * 2u);
    const size_t addr_w = (size_t)hex_w + 2u;
    size_t w_name = 4u;
    size_t w_size = 4u;
    char size_buf[40];
    char line_buf[16];
    char access_str[4];

    for (i = 0u; i < win_count; i++)
      {
        format_window_size(windows[i].size, size_buf, sizeof(size_buf));
        w_name = clamp_col_width(w_name, strlen(safe_name(windows[i].name)), 16u);
        w_size = clamp_col_width(w_size, strlen(size_buf), 28u);
      }

    fputs("  ", out);
    print_padded(out, "NAME", w_name);
    fputs("  ", out);
    print_padded(out, "CPU_BASE", addr_w);
    fputs("  ", out);
    print_padded(out, "DMA_BASE", addr_w);
    fputs("  ", out);
    print_padded(out, "SIZE", w_size);
    fputs("  ACCESS  CACHE  LINE  MASTERS\n", out);

    for (i = 0u; i < win_count; i++)
      {
        const os_memory_window *w = &windows[i];

        format_window_size(w->size, size_buf, sizeof(size_buf));
        format_access(w->access, access_str);
        snprintf(line_buf, sizeof(line_buf), "%u B",
                 (unsigned int)w->cache_line_bytes);

        fputs("  ", out);
        print_padded(out, safe_name(w->name), w_name);
        fprintf(out, "  0x%0*" PRIxPTR "  0x%0*" PRIxPTR "  ",
                hex_w, w->cpu_base, hex_w, w->dma_base);
        print_padded(out, size_buf, w_size);
        fputs("  ", out);
        print_padded(out, access_str, 6u);
        fputs("  ", out);
        print_padded(out, cache_policy_label(w->cache_policy), 5u);
        fputs("  ", out);
        print_padded(out, line_buf, 4u);
        fprintf(out, "  0x%016" PRIx64 "\n", w->master_mask);
      }
  }

  return 0;
}

static int cmd_detail(const char *raw_arg,
                      const char *leaf,
                      FILE *out,
                      FILE *err)
{
  const os_device_desc *dev = NULL;
  const os_device_desc *con = os_platform_chosen_console();
  const char *bridge_path;
  uint32_t count = os_platform_device_count();
  uint32_t alias_count = os_platform_alias_count();
  bool aliases_unavail = alias_table_unavailable(alias_count);
  os_device_state dev_state;
  char fam_buf[16];
  char kbuf[16];
  uint32_t i;

  if (!aliases_unavail)
    {
      for (i = 0u; i < alias_count; i++)
        {
          os_alias_entry ae;

          if (!os_platform_alias_at(i, &ae))
            {
              continue;
            }
          if (ae.alias != NULL && strcmp(ae.alias, leaf) == 0)
            {
              if (ae.target != NULL)
                {
                  dev = ae.target;
                  break;
                }

              fprintf(err, "lsdev: alias '%s' (family=%s, %s) is unbound\n",
                      leaf,
                      resolve_family_name(ae.family, fam_buf, sizeof(fam_buf)),
                      ae.optional ? "optional" : "required");
              return 1;
            }
        }
    }

  if (dev == NULL)
    {
      dev = os_platform_find_by_name(leaf);
    }

  if (dev == NULL)
    {
      fprintf(err, "lsdev: device '%s' not found\n", raw_arg);
      return 1;
    }

  dev_state = os_device_state_load_acq(dev);

  fprintf(out, "Path          : /dev/typed/%s\n", safe_name(dev->name));
  fprintf(out, "Compatible    : %s\n",
          (dev->compatible != NULL && dev->compatible[0] != '\0') ?
            dev->compatible : "(none)");
  fprintf(out, "Family        : %s (id=%u)\n",
          resolve_family_name(dev->family, fam_buf, sizeof(fam_buf)),
          (unsigned int)dev->family);
  fprintf(out, "State         : %s\n", state_label(dev_state));
  fprintf(out, "Stage         : %" PRIu32 " (%s)\n",
          (uint32_t)dev->init_level, stage_label(dev->init_level));

  if (dev->parent == NULL)
    {
      fputs("Parent        : (root)\n", out);
    }
  else if (find_device_index(dev->parent, count) != LSDEV_IDX_NONE)
    {
      fprintf(out, "Parent        : /dev/typed/%s\n", safe_name(dev->parent->name));
    }
  else
    {
      fprintf(out, "Parent        : (orphan 0x%" PRIxPTR ")\n",
              (uintptr_t)dev->parent);
    }

  if (dev->driver == NULL)
    {
      fputs("Driver        : (none)\n", out);
    }
  else
    {
      fprintf(out, "Driver        : %s (hw_cfg=%" PRIu64 " B, priv=%" PRIu64
              " B)\n",
              safe_name(dev->driver->name),
              (uint64_t)dev->driver->hw_config_size,
              (uint64_t)dev->driver->priv_size);
    }

  fputs("Aliases       : ", out);
  if (aliases_unavail)
    {
      fputs("(table unavailable)\n", out);
    }
  else
    {
      bool found = false;

      for (i = 0u; i < alias_count; i++)
        {
          os_alias_entry ae;

          if (os_platform_alias_at(i, &ae) &&
              ae.target == dev &&
              ae.alias != NULL &&
              ae.alias[0] != '\0')
            {
              fprintf(out, "%s%s (%s)", found ? ", " : "", ae.alias,
                      ae.optional ? "optional" : "required");
              found = true;
            }
        }
      fputs(found ? "\n" : "(none)\n", out);
    }

  bridge_path = device_posix_bridge_path(dev);
  fputs("POSIX         : ", out);
  if (dev != con && bridge_path == NULL)
    {
      fputs("(none)\n", out);
    }
  else
    {
      if (dev == con)
        {
          fputs(dev_state == OS_DEVICE_STATE_READY ?
                  "/dev/console" : "/dev/console (not-ready)", out);
        }
      if (dev == con && bridge_path != NULL)
        {
          fputs(", ", out);
        }
      if (bridge_path != NULL)
        {
          fputs(bridge_path, out);
        }
      fputc('\n', out);
    }

  fputs("Children      : ", out);
  {
    bool found = false;

    for (i = 0u; i < count; i++)
      {
        const os_device_desc *child = os_platform_device_at(i);
        if (child != NULL && child->parent == dev)
          {
            fprintf(out, "%s%s", found ? ", " : "", safe_name(child->name));
            found = true;
          }
      }
    fputs(found ? "\n" : "(none)\n", out);
  }

  if (dev->resource_count == 0u)
    {
      fputs("Resources     : 0 (clock=0, pin=0, irq=0, dma=0)\n", out);
    }
  else if (dev->resources == NULL)
    {
      fprintf(out, "Resources     : %" PRIu32 " (table unavailable)\n",
              dev->resource_count);
    }
  else
    {
      uint32_t res_counts[4] = { 0u, 0u, 0u, 0u };
      uint32_t res_other = 0u;
      size_t w_kind = 5u;
      size_t w_prov = 1u;

      for (i = 0u; i < dev->resource_count; i++)
        {
          const os_resource *r = &dev->resources[i];
          const char *kstr = resource_kind_label(r->kind, kbuf, sizeof(kbuf));
          const char *prov = (r->provider != NULL &&
                              r->provider->symbol != NULL &&
                              r->provider->symbol[0] != '\0')
                               ? r->provider->symbol : "?";

          if ((uint32_t)r->kind < 4u)
            {
              res_counts[(uint32_t)r->kind]++;
            }
          else
            {
              res_other++;
            }

          w_kind = clamp_col_width(w_kind, strlen(kstr), 12u);
          w_prov = clamp_col_width(w_prov, strlen(prov), 24u);
        }

      fprintf(out, "Resources     : %" PRIu32 " (clock=%" PRIu32 ", pin=%"
              PRIu32 ", irq=%" PRIu32 ", dma=%" PRIu32,
              dev->resource_count, res_counts[0], res_counts[1],
              res_counts[2], res_counts[3]);
      if (res_other > 0u)
        {
          fprintf(out, ", other=%" PRIu32, res_other);
        }
      fputs(")\n", out);

      for (i = 0u; i < dev->resource_count; i++)
        {
          const os_resource *r = &dev->resources[i];
          const char *kstr = resource_kind_label(r->kind, kbuf, sizeof(kbuf));
          const char *prov = (r->provider != NULL &&
                              r->provider->symbol != NULL &&
                              r->provider->symbol[0] != '\0')
                               ? r->provider->symbol : "?";

          fprintf(out, "  [%" PRIu32 "] ", i);
          print_padded(out, kstr, w_kind);
          fputs("  provider=", out);
          print_padded(out, prov, w_prov);
          fprintf(out, "  cfg=%" PRIu32 " B\n", r->config_size);
        }
    }

  if (dev_state != OS_DEVICE_STATE_READY)
    {
      const char *berr = os_platform_last_boot_error();
      char ov_err[128];

      if (berr != NULL && berr[0] != '\0')
        {
          fprintf(out, "Last boot err : %s (global)\n", berr);
        }

      ov_err[0] = '\0';
      if (os_platform_last_overlay_error(ov_err, sizeof(ov_err)) > 0u &&
          ov_err[0] != '\0')
        {
          fprintf(out, "Overlay err   : %s (global)\n", ov_err);
        }
    }

  return 0;
}

int lsdev_run(int argc, char *const argv[], FILE *out, FILE *err)
{
  const os_platform_boot_desc *bd;
  const char *arg1;
  int i;

  if (out == NULL || err == NULL || argc <= 0 || argv == NULL)
    {
      if (err != NULL)
        {
          fputs("lsdev: invalid arguments\n", err);
        }
      return 2;
    }

  for (i = 1; i < argc; i++)
    {
      if (argv[i] == NULL)
        {
          fputs("lsdev: invalid arguments\n", err);
          return 2;
        }
    }

  if (argc == 1)
    {
      bd = os_platform_current_boot_desc();
      if (bd == NULL)
        {
          report_not_booted(err);
          return 1;
        }
      return cmd_list(out);
    }

  arg1 = argv[1];

  if (strcmp(arg1, "-h") == 0 || strcmp(arg1, "--help") == 0 ||
      strcmp(arg1, "help") == 0)
    {
      if (argc != 2)
        {
          fprintf(err, "lsdev: unexpected argument '%s'\n", argv[2]);
          return 2;
        }
      print_usage(out);
      return 0;
    }

  if (strcmp(arg1, "--") == 0)
    {
      const char *leaf;

      if (argc != 3)
        {
          fputs("lsdev: '--' requires exactly one target\n", err);
          return 2;
        }

      leaf = parse_target_leaf(argv[2]);
      if (leaf == NULL)
        {
          fprintf(err, "lsdev: invalid target '%s'\n", argv[2]);
          return 2;
        }

      bd = os_platform_current_boot_desc();
      if (bd == NULL)
        {
          report_not_booted(err);
          return 1;
        }
      return cmd_detail(argv[2], leaf, out, err);
    }

  if (arg1[0] == '-')
    {
      fprintf(err, "lsdev: unknown option '%s' (try 'lsdev -h')\n", arg1);
      return 2;
    }

  if (strcmp(arg1, "tree") == 0 || strcmp(arg1, "aliases") == 0 ||
      strcmp(arg1, "info") == 0)
    {
      if (argc != 2)
        {
          fprintf(err, "lsdev: '%s' takes no extra arguments\n", arg1);
          return 2;
        }

      bd = os_platform_current_boot_desc();
      if (bd == NULL)
        {
          report_not_booted(err);
          return 1;
        }

      if (strcmp(arg1, "tree") == 0)
        {
          return cmd_tree(out);
        }
      if (strcmp(arg1, "aliases") == 0)
        {
          return cmd_aliases(out);
        }
      return cmd_info(bd, out);
    }

  if (argc != 2)
    {
      fprintf(err, "lsdev: unexpected argument '%s'\n", argv[2]);
      return 2;
    }

  {
    const char *leaf = parse_target_leaf(arg1);
    if (leaf == NULL)
      {
        fprintf(err, "lsdev: invalid target '%s'\n", arg1);
        return 2;
      }

    bd = os_platform_current_boot_desc();
    if (bd == NULL)
      {
        report_not_booted(err);
        return 1;
      }
    return cmd_detail(arg1, leaf, out, err);
  }
}

#ifndef LSDEV_HOST_TEST
int main(int argc, char *argv[])
{
  return lsdev_run(argc, argv, stdout, stderr);
}
#endif
