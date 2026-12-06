/* NSH verification utility for the Typed USB Driver Framework (Scheme B).
 * Strictly uses public typed headers only; zero vendor HAL or storage headers.
 */
#include <nuttx/config.h>
#include <nuttx/typed/platform.h>
#include <nuttx/typed/types.h>
#include <nuttx/typed/usb_dev.h>
#include <nuttx/typed/usb_spec.h>
#ifdef CONFIG_OS_BLOCK
#  include <nuttx/typed/block.h>
#endif
#ifdef CONFIG_OS_USB_SERIAL
#  include <nuttx/typed/usb_serial.h>
#endif
#ifdef CONFIG_OS_USB_BULK
#  include <nuttx/typed/usb_bulk.h>
#endif
#ifdef CONFIG_OS_USB_MSC
#  include <nuttx/typed/usb_msc.h>
#endif
#ifdef CONFIG_OS_USB_NET
#  include <nuttx/typed/usb_net.h>
#endif

#include <inttypes.h>
#include <stdbool.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#ifdef __NuttX__
#  include <sched.h>
#  include <semaphore.h>
#  include <sys/types.h>
#  if defined(CONFIG_OS_USB_NET) && defined(CONFIG_NET) && \
      defined(CONFIG_NETUTILS_NETLIB)
#    ifdef CONFIG_NET_IPv4
#      include <arpa/inet.h>
#      include <netinet/in.h>
#    endif
#    include <netutils/netlib.h>
#  endif
#endif

#define USB_TEST_IO_BUF_BYTES 2048u

static uint8_t g_usb_io_buf[USB_TEST_IO_BUF_BYTES];

static const char *usb_state_str(os_usb_device_state s)
{
  switch (s)
    {
      case OS_USB_STATE_DETACHED:
        return "DETACHED";
      case OS_USB_STATE_ATTACHED:
        return "ATTACHED";
      case OS_USB_STATE_POWERED:
        return "POWERED";
      case OS_USB_STATE_DEFAULT:
        return "DEFAULT";
      case OS_USB_STATE_ADDRESS:
        return "ADDRESS";
      case OS_USB_STATE_CONFIGURED:
        return "CONFIGURED";
      case OS_USB_STATE_SUSPENDED:
        return "SUSPENDED";
      default:
        return "UNKNOWN";
    }
}

static const char *usb_speed_str(os_usb_speed sp)
{
  switch (sp)
    {
      case OS_USB_SPEED_LOW:
        return "LS (1.5M)";
      case OS_USB_SPEED_FULL:
        return "FS (12M)";
      case OS_USB_SPEED_HIGH:
        return "HS (480M)";
      default:
        return "UNKNOWN";
    }
}

static const os_device_desc *find_first_family_device(os_family_kind fam)
{
  uint32_t n = os_platform_device_count();
  uint32_t i;

  for (i = 0u; i < n; i++)
    {
      const os_device_desc *d = os_platform_device_at(i);
      if (d != NULL && d->family == fam &&
          d->state == OS_DEVICE_STATE_READY)
        {
          return d;
        }
    }

  return NULL;
}

static bool format_dev_path(const os_device_desc *dev,
                            char *buf,
                            size_t cap)
{
  int n;

  if (dev == NULL || dev->name == NULL || buf == NULL || cap == 0u)
    {
      return false;
    }

  n = snprintf(buf, cap, "/dev/typed/%s", dev->name);
  return n > 0 && (size_t)n < cap;
}

static uint32_t parse_timeout_ms(int argc, char *argv[], int idx,
                                 uint32_t default_ms)
{
  if (argc <= idx || argv[idx] == NULL)
    {
      return default_ms;
    }

  unsigned long v = strtoul(argv[idx], NULL, 0);
  if (v == 0ul || v > 3600000ul)
    {
      return default_ms;
    }

  return (uint32_t)v;
}

static void print_usage(const char *prog)
{
  printf("Usage: %s <command> [args...]\n"
         "Commands:\n"
         "  status                   Show USB controller state, speed & functions\n"
         "  connect [serial]         Soft-connect USB (auto-enables USB net if present)\n"
         "  disconnect               Soft-disconnect USB controller\n"
         "  serial-echo [timeout_ms] Run CDC-ACM virtual COM loopback echo\n"
         "  bulk-echo [timeout_ms]   Run Vendor Bulk (WinUSB) packet echo\n"
         "  msc status               Show MSC card reader & automount status\n"
         "  msc attach [ro] [force]  Suspend automount & attach SD card to MSC\n"
         "  msc detach               Detach MSC media & resume automount\n"
         "  msc auto start           Start auto-preempt card reader policy\n"
         "  msc auto stop            Stop auto-preempt card reader policy\n"
         "  net status               Show CDC-NCM virtual Ethernet status & stats\n"
         "  net up [ip] [mask]       Bring up USB net (default: MAC-derived 169.254.x.y/16)\n",
         prog);
}

static int cmd_status(void)
{
  const os_device_desc *usb_dev = find_first_family_device(OS_FAMILY_USB_DEV);
  char path[64];
  os_usb_dev_state_info info;
  os_result res;
  uint32_t n;
  uint32_t i;

  if (!format_dev_path(usb_dev, path, sizeof(path)))
    {
      printf("[usb] No READY OS_FAMILY_USB_DEV device found.\n");
      return 1;
    }

  res = os_usb_dev_get_state_path(path, &info);
  if (res.code != OS_OK)
    {
      printf("[usb] get_state(%s) failed: code=%u domain=%u\n",
             path, (unsigned int)res.code, (unsigned int)res.domain);
      return 1;
    }

  printf("[usb] %s: state=%s speed=%s soft_connected=%d cfg=%u funcs=%u\n",
         path,
         usb_state_str(info.state),
         usb_speed_str(info.speed),
         info.soft_connected ? 1 : 0,
         (unsigned int)info.configuration,
         (unsigned int)info.function_count);
  printf("[usb] counters: event_seq=%" PRIu32 " resets=%" PRIu32
         " ep0_setup=%" PRIu32 " ep0_stall=%" PRIu32 "\n",
         info.event_seq, info.reset_count,
         info.ep0_setup_count, info.ep0_stall_count);

  n = os_platform_device_count();
  for (i = 0u; i < n; i++)
    {
      const os_device_desc *d = os_platform_device_at(i);
      if (d == NULL)
        {
          continue;
        }
      if (d->family == OS_FAMILY_USB_SERIAL ||
          d->family == OS_FAMILY_USB_BULK ||
          d->family == OS_FAMILY_USB_MSC ||
          d->family == OS_FAMILY_USB_NET)
        {
          printf("  fn: /dev/typed/%s (family=%u state=%u)\n",
                 d->name != NULL ? d->name : "?",
                 (unsigned int)d->family,
                 (unsigned int)d->state);
        }
    }

  return 0;
}

#if defined(__NuttX__) && defined(CONFIG_OS_USB_NET) && \
    defined(CONFIG_NET) && defined(CONFIG_NETUTILS_NETLIB)
static int usb_net_bring_up(const char *ip_override,
                            const char *mask_override,
                            bool silent_if_absent)
{
  const os_device_desc *net_dev = find_first_family_device(OS_FAMILY_USB_NET);
  char net_path[64];
  os_usb_net net = OS_USB_NET_INVALID;
  os_usb_net_info info;
  os_usb_net_state state;
  os_result res;
  int ret;

  if (!format_dev_path(net_dev, net_path, sizeof(net_path)))
    {
      if (!silent_if_absent)
        {
          printf("[net] No READY OS_FAMILY_USB_NET device found.\n");
        }
      return 1;
    }

  res = os_usb_net_open_path(net_path, &net);
  if (res.code != OS_OK)
    {
      if (!silent_if_absent)
        {
          printf("[net] open(%s) failed: code=%u\n",
                 net_path, (unsigned int)res.code);
        }
      return 1;
    }

  memset(&info, 0, sizeof(info));
  memset(&state, 0, sizeof(state));
  res = os_usb_net_get_info(net, &info);
  if (res.code == OS_OK)
    {
      res = os_usb_net_get_state(net, &state);
    }
  (void)os_usb_net_close(net, OS_DEADLINE_MS(500u));
  if (res.code != OS_OK || !state.netdev_registered ||
      info.ifname[0] == '\0')
    {
      if (!silent_if_absent)
        {
          printf("[net] %s netdev is not registered.\n", net_path);
        }
      return 1;
    }

#ifdef CONFIG_NET_IPv4
  {
    struct in_addr addr;
    struct in_addr mask;

    memset(&addr, 0, sizeof(addr));
    memset(&mask, 0, sizeof(mask));

    if (ip_override != NULL)
      {
        const uint8_t *octets;
        const char *mask_str;

        if (inet_pton(AF_INET, ip_override, &addr) != 1)
          {
            printf("[net] invalid IPv4 address: %s\n", ip_override);
            return 1;
          }

        octets = (const uint8_t *)&addr.s_addr;
        mask_str = mask_override != NULL
                   ? mask_override
                   : ((octets[0] == 169u && octets[1] == 254u)
                      ? "255.255.0.0" : "255.255.255.0");

        if (inet_pton(AF_INET, mask_str, &mask) != 1)
          {
            printf("[net] invalid IPv4 netmask: %s\n", mask_str);
            return 1;
          }

        ret = netlib_set_ipv4addr(info.ifname, &addr);
        if (ret < 0)
          {
            printf("[net] set IPv4 address on %s failed: %d\n",
                   info.ifname, ret);
            return 1;
          }

        ret = netlib_set_ipv4netmask(info.ifname, &mask);
        if (ret < 0)
          {
            printf("[net] set IPv4 netmask on %s failed: %d\n",
                   info.ifname, ret);
            return 1;
          }
      }
    else if (netlib_get_ipv4addr(info.ifname, &addr) < 0 ||
             addr.s_addr == 0u)
      {
        uint8_t o3 = (info.mac[4] == 0u || info.mac[4] == 255u)
                     ? 83u : info.mac[4];
        uint8_t o4 = (info.mac[5] == 0u || info.mac[5] == 255u)
                     ? 118u : info.mac[5];
        char default_ip[INET_ADDRSTRLEN];

        snprintf(default_ip, sizeof(default_ip), "169.254.%u.%u",
                 (unsigned int)o3, (unsigned int)o4);
        if (inet_pton(AF_INET, default_ip, &addr) == 1 &&
            inet_pton(AF_INET, "255.255.0.0", &mask) == 1)
          {
            (void)netlib_set_ipv4addr(info.ifname, &addr);
            (void)netlib_set_ipv4netmask(info.ifname, &mask);
          }
      }
  }
#else
  if (ip_override != NULL || mask_override != NULL)
    {
      printf("[net] CONFIG_NET_IPv4 is not enabled; ignoring IP/mask args.\n");
    }
#endif

  ret = netlib_ifup(info.ifname);
  if (ret == 0)
    {
#ifdef CONFIG_NET_IPv4
      struct in_addr cur_ip;
      struct in_addr cur_mask;
      char ip_buf[INET_ADDRSTRLEN];
      char mask_buf[INET_ADDRSTRLEN];

      memset(&cur_ip, 0, sizeof(cur_ip));
      memset(&cur_mask, 0, sizeof(cur_mask));
      if (netlib_get_ipv4addr(info.ifname, &cur_ip) == 0 &&
          inet_ntop(AF_INET, &cur_ip, ip_buf, sizeof(ip_buf)) != NULL)
        {
          if (netlib_get_ipv4netmask(info.ifname, &cur_mask) == 0 &&
              inet_ntop(AF_INET, &cur_mask, mask_buf, sizeof(mask_buf)) != NULL)
            {
              printf("[%s] %s %s (UP, ip=%s mask=%s).\n",
                     silent_if_absent ? "usb" : "net",
                     silent_if_absent ? "auto-enabled" : "enabled",
                     info.ifname, ip_buf, mask_buf);
            }
          else
            {
              printf("[%s] %s %s (UP, ip=%s).\n",
                     silent_if_absent ? "usb" : "net",
                     silent_if_absent ? "auto-enabled" : "enabled",
                     info.ifname, ip_buf);
            }
        }
      else
#endif
        {
          printf("[%s] %s %s (UP).\n",
                 silent_if_absent ? "usb" : "net",
                 silent_if_absent ? "auto-enabled" : "enabled",
                 info.ifname);
        }
      return 0;
    }

  printf("[%s] %s %s failed: %d\n",
         silent_if_absent ? "usb" : "net",
         silent_if_absent ? "auto-enable" : "enable",
         info.ifname, ret);
  return 1;
}
#endif

static void auto_enable_usb_net(void)
{
#if defined(__NuttX__) && defined(CONFIG_OS_USB_NET) && \
    defined(CONFIG_NET) && defined(CONFIG_NETUTILS_NETLIB)
  (void)usb_net_bring_up(NULL, NULL, true);
#endif
}

static int cmd_connect(const char *serial_override)
{
  const os_device_desc *usb_dev = find_first_family_device(OS_FAMILY_USB_DEV);
  char path[64];
  os_usb_dev handle = OS_USB_DEV_INVALID;
  os_result res;

  if (!format_dev_path(usb_dev, path, sizeof(path)))
    {
      printf("[usb] No READY OS_FAMILY_USB_DEV device found.\n");
      return 1;
    }

  res = os_usb_dev_open_path(path, &handle);
  if (res.code != OS_OK)
    {
      printf("[usb] open(%s) failed: code=%u\n",
             path, (unsigned int)res.code);
      return 1;
    }

  if (serial_override != NULL)
    {
      res = os_usb_dev_set_serial_string(handle, serial_override);
      if (res.code != OS_OK)
        {
          printf("[usb] set_serial_string failed: code=%u\n",
                 (unsigned int)res.code);
          (void)os_usb_dev_close(handle, OS_DEADLINE_MS(500u));
          return 1;
        }
    }

  res = os_usb_dev_connect(handle);
  (void)os_usb_dev_close(handle, OS_DEADLINE_MS(500u));
  if (res.code != OS_OK)
    {
      printf("[usb] connect failed: code=%u\n", (unsigned int)res.code);
      return 1;
    }

  printf("[usb] %s soft-connected%s%s.\n",
         path,
         serial_override != NULL ? " with serial=" : "",
         serial_override != NULL ? serial_override : "");
  auto_enable_usb_net();
  return 0;
}

static int cmd_disconnect(void)
{
  const os_device_desc *usb_dev = find_first_family_device(OS_FAMILY_USB_DEV);
  char path[64];
  os_usb_dev handle = OS_USB_DEV_INVALID;
  os_result res;

  if (!format_dev_path(usb_dev, path, sizeof(path)))
    {
      printf("[usb] No READY OS_FAMILY_USB_DEV device found.\n");
      return 1;
    }

  res = os_usb_dev_open_path(path, &handle);
  if (res.code != OS_OK)
    {
      printf("[usb] open(%s) failed: code=%u\n",
             path, (unsigned int)res.code);
      return 1;
    }

  res = os_usb_dev_disconnect(handle);
  (void)os_usb_dev_close(handle, OS_DEADLINE_MS(500u));
  if (res.code != OS_OK)
    {
      printf("[usb] disconnect failed: code=%u\n", (unsigned int)res.code);
      return 1;
    }

  printf("[usb] %s soft-disconnected.\n", path);
  return 0;
}

static int cmd_serial_echo(uint32_t timeout_ms)
{
#ifdef CONFIG_OS_USB_SERIAL
  const os_device_desc *dev = find_first_family_device(OS_FAMILY_USB_SERIAL);
  char path[64];
  os_usb_serial ser = OS_USB_SERIAL_INVALID;
  os_usb_serial_state st;
  os_deadline end_dl;
  uint64_t total_echo = 0u;
  os_result res;

  if (!format_dev_path(dev, path, sizeof(path)))
    {
      printf("[usb] No READY OS_FAMILY_USB_SERIAL device found.\n");
      return 1;
    }

  res = os_usb_serial_open_path(path, &ser);
  if (res.code != OS_OK)
    {
      printf("[usb] serial open(%s) failed: code=%u\n",
             path, (unsigned int)res.code);
      return 1;
    }

  printf("[usb] serial-echo running on %s for %" PRIu32 " ms...\n",
         path, timeout_ms);
  end_dl = OS_DEADLINE_MS(timeout_ms);

  for (;;)
    {
      uint32_t nread = 0u;
      uint32_t nwritten = 0u;

      res = os_usb_serial_read(ser, g_usb_io_buf, sizeof(g_usb_io_buf),
                               end_dl, &nread);
      if (res.code == OS_TIMEOUT)
        {
          break;
        }
      if (res.code != OS_OK)
        {
          printf("[usb] serial read stopped: code=%u\n",
                 (unsigned int)res.code);
          break;
        }

      if (nread > 0u)
        {
          res = os_usb_serial_write(ser, g_usb_io_buf, nread,
                                    end_dl, &nwritten);
          if (res.code != OS_OK)
            {
              printf("[usb] serial write stopped: code=%u (wrote %" PRIu32
                     "/%" PRIu32 ")\n",
                     (unsigned int)res.code, nwritten, nread);
              break;
            }
          total_echo += nwritten;
        }
    }

  if (os_usb_serial_get_state(ser, &st).code == OS_OK)
    {
      printf("[usb] serial-echo done: echoed=%" PRIu64 " B rx=%" PRIu64
             " B tx=%" PRIu64 " B backpressure=%" PRIu32
             " dtr=%d rts=%d baud=%" PRIu32 "\n",
             total_echo, st.rx_bytes, st.tx_bytes, st.rx_backpressure_count,
             st.dtr ? 1 : 0, st.rts ? 1 : 0, st.line.baudrate);
    }

  (void)os_usb_serial_close(ser, OS_DEADLINE_MS(500u));
  return 0;
#else
  (void)timeout_ms;
  printf("[usb] CONFIG_OS_USB_SERIAL is not enabled in this firmware.\n");
  return 1;
#endif
}

static int cmd_bulk_echo(uint32_t timeout_ms)
{
#ifdef CONFIG_OS_USB_BULK
  const os_device_desc *dev = find_first_family_device(OS_FAMILY_USB_BULK);
  char path[64];
  os_usb_bulk bulk = OS_USB_BULK_INVALID;
  os_deadline end_dl;
  uint64_t total_bytes = 0u;
  uint32_t total_pkts = 0u;
  os_result res;

  if (!format_dev_path(dev, path, sizeof(path)))
    {
      printf("[usb] No READY OS_FAMILY_USB_BULK device found.\n");
      return 1;
    }

  res = os_usb_bulk_open_path(path, &bulk);
  if (res.code != OS_OK)
    {
      printf("[usb] bulk open(%s) failed: code=%u\n",
             path, (unsigned int)res.code);
      return 1;
    }

  printf("[usb] bulk-echo running on %s for %" PRIu32 " ms...\n",
         path, timeout_ms);
  end_dl = OS_DEADLINE_MS(timeout_ms);

  for (;;)
    {
      uint32_t rx_len = 0u;
      uint32_t tx_len = 0u;

      res = os_usb_bulk_recv_packet(bulk, g_usb_io_buf, sizeof(g_usb_io_buf),
                                    end_dl, &rx_len);
      if (res.code == OS_TIMEOUT)
        {
          break;
        }
      if (res.code == OS_NO_MEMORY)
        {
          printf("[usb] bulk recv packet exceeded %u B cap (resynced).\n",
                 (unsigned int)sizeof(g_usb_io_buf));
          continue;
        }
      if (res.code != OS_OK)
        {
          printf("[usb] bulk recv stopped: code=%u\n",
                 (unsigned int)res.code);
          break;
        }

      res = os_usb_bulk_send_packet(bulk, g_usb_io_buf, rx_len,
                                    OS_USB_BULK_TX_AUTO_ZLP,
                                    end_dl, &tx_len);
      if (res.code != OS_OK)
        {
          printf("[usb] bulk send stopped: code=%u\n",
                 (unsigned int)res.code);
          break;
        }

      total_pkts++;
      total_bytes += tx_len;
    }

  {
    os_usb_bulk_state bst;
    if (os_usb_bulk_get_state(bulk, &bst).code == OS_OK)
      {
        printf("[usb] bulk-echo done: packets=%" PRIu32 " echoed=%" PRIu64
               " B rx=%" PRIu64 " B tx=%" PRIu64 " B cfg=%d mps=%u\n",
               total_pkts, total_bytes, bst.rx_bytes, bst.tx_bytes,
               bst.configured ? 1 : 0, (unsigned int)bst.active_mps);
      }
    else
      {
        printf("[usb] bulk-echo done: packets=%" PRIu32 " bytes=%" PRIu64 "\n",
               total_pkts, total_bytes);
      }
  }
  (void)os_usb_bulk_close(bulk, OS_DEADLINE_MS(500u));
  return 0;
#else
  (void)timeout_ms;
  printf("[usb] CONFIG_OS_USB_BULK is not enabled in this firmware.\n");
  return 1;
#endif
}

/* =========================================================================
 * MSC Card Reader Subcommands & Auto-Preempt Policy (Business Policy Layer)
 * ========================================================================= */

#if defined(CONFIG_OS_USB_MSC) && defined(CONFIG_OS_BLOCK)

#define MSC_AUTO_EV_USB_CONFIGURED   (1u << 0)
#define MSC_AUTO_EV_USB_DISCONNECTED (1u << 1)
#define MSC_AUTO_EV_BLK_INSERTED     (1u << 2)
#define MSC_AUTO_EV_BLK_REMOVED      (1u << 3)
#define MSC_AUTO_EV_MSC_EJECTED      (1u << 4)
#define MSC_AUTO_EV_MSC_MEDIA_LOST   (1u << 5)
#define MSC_AUTO_EV_STOP             (1u << 6)

typedef struct msc_auto_policy_ctx
{
  bool                running;
  bool                stop_req;
  bool                usb_configured;
  bool                card_present;
  bool                reader_active;
  bool                media_attached;
  bool                ejected_until_replug;
  uint32_t            pending_flags;
  char                usb_path[64];
  char                msc_path[64];
  char                blk_path[64];
  os_usb_msc          msc;
  os_usb_dev_listener usb_listener;
  os_block_listener   blk_listener;
  os_usb_msc_listener msc_listener;
#ifdef __NuttX__
  pid_t               task_pid;
  sem_t               wake_sem;
  sem_t               stopped_sem;
  bool                sems_initialized;
#endif
} msc_auto_policy_ctx;

static os_usb_msc g_manual_msc = OS_USB_MSC_INVALID;
static char g_manual_blk_path[64];
static msc_auto_policy_ctx g_msc_auto;

static void msc_auto_destroy_sems(msc_auto_policy_ctx *ctx)
{
#ifdef __NuttX__
  if (ctx->sems_initialized)
    {
      (void)sem_destroy(&ctx->wake_sem);
      (void)sem_destroy(&ctx->stopped_sem);
      ctx->sems_initialized = false;
    }
#else
  (void)ctx;
#endif
}

static bool resolve_default_block_path(char *buf, size_t cap)
{
  const os_device_desc *dev = NULL;

  if (os_platform_resolve_path("/dev/typed/sdcard",
                               OS_FAMILY_BLOCK, &dev).code == OS_OK &&
      dev != NULL)
    {
      int n = snprintf(buf, cap, "/dev/typed/sdcard");
      return n > 0 && (size_t)n < cap;
    }

  dev = find_first_family_device(OS_FAMILY_BLOCK);
  return format_dev_path(dev, buf, cap);
}

static void msc_auto_post_flag(msc_auto_policy_ctx *ctx, uint32_t bit)
{
  (void)__atomic_fetch_or(&ctx->pending_flags, bit, __ATOMIC_RELEASE);
#ifdef __NuttX__
  if (ctx->sems_initialized)
    {
      (void)sem_post(&ctx->wake_sem);
    }
#endif
}

static void msc_auto_on_usb_event(os_usb_dev_listener *self, uint32_t events)
{
  msc_auto_policy_ctx *ctx =
    OS_CONTAINER_OF(self, msc_auto_policy_ctx, usb_listener);
  uint32_t bits = 0u;

  if ((events & OS_USB_DEV_EV_CONFIGURED) != 0u)
    {
      bits |= MSC_AUTO_EV_USB_CONFIGURED;
    }
  if ((events & (OS_USB_DEV_EV_DISCONNECTED | OS_USB_DEV_EV_RESET)) != 0u)
    {
      bits |= MSC_AUTO_EV_USB_DISCONNECTED;
    }
  if (bits != 0u)
    {
      msc_auto_post_flag(ctx, bits);
    }
}

static void msc_auto_on_block_event(os_block_listener *self, uint32_t events)
{
  msc_auto_policy_ctx *ctx =
    OS_CONTAINER_OF(self, msc_auto_policy_ctx, blk_listener);
  uint32_t bits = 0u;

  if ((events & OS_BLOCK_EV_MEDIA_INSERTED) != 0u)
    {
      bits |= MSC_AUTO_EV_BLK_INSERTED;
    }
  if ((events & OS_BLOCK_EV_MEDIA_REMOVED) != 0u)
    {
      bits |= MSC_AUTO_EV_BLK_REMOVED;
    }
  if (bits != 0u)
    {
      msc_auto_post_flag(ctx, bits);
    }
}

static void msc_auto_on_msc_event(os_usb_msc_listener *self, uint32_t events)
{
  msc_auto_policy_ctx *ctx =
    OS_CONTAINER_OF(self, msc_auto_policy_ctx, msc_listener);
  uint32_t bits = 0u;

  if ((events & OS_USB_MSC_EV_EJECTED) != 0u)
    {
      bits |= MSC_AUTO_EV_MSC_EJECTED;
    }
  if ((events & OS_USB_MSC_EV_MEDIA_LOST) != 0u)
    {
      bits |= MSC_AUTO_EV_MSC_MEDIA_LOST;
    }
  if ((events & OS_USB_MSC_EV_DISCONNECTED) != 0u)
    {
      bits |= MSC_AUTO_EV_USB_DISCONNECTED;
    }
  if (bits != 0u)
    {
      msc_auto_post_flag(ctx, bits);
    }
}

static void msc_auto_release_to_local(msc_auto_policy_ctx *ctx,
                                      const char *reason)
{
  if (ctx->reader_active || ctx->media_attached)
    {
      (void)os_usb_msc_detach_media(ctx->msc, OS_DEADLINE_MS(1000u));
      ctx->media_attached = false;
      ctx->reader_active = false;
      (void)os_block_automount_resume_path(ctx->blk_path);
      printf("[usb-msc-auto] %s -> detached MSC & resumed local automount (%s).\n",
             reason, ctx->blk_path);
    }
}

static void msc_auto_try_preempt_and_attach(msc_auto_policy_ctx *ctx,
                                            const char *reason)
{
  os_result res;

  if (!ctx->usb_configured || !ctx->card_present || ctx->ejected_until_replug)
    {
      return;
    }

  if (!ctx->reader_active)
    {
      res = os_block_automount_suspend_path(ctx->blk_path, false);
      if (res.code == OS_BUSY)
        {
          printf("[usb-msc-auto] %s: local files busy on %s (OS_BUSY), "
                 "skipping auto-preempt.\n",
                 reason, ctx->blk_path);
          return;
        }
      if (res.code != OS_OK)
        {
          printf("[usb-msc-auto] %s: automount_suspend(%s) failed: code=%u\n",
                 reason, ctx->blk_path, (unsigned int)res.code);
          return;
        }
      ctx->reader_active = true;
    }

  if (!ctx->media_attached)
    {
      res = os_usb_msc_attach_media_path(ctx->msc, ctx->blk_path, false);
      if (res.code == OS_OK)
        {
          ctx->media_attached = true;
          printf("[usb-msc-auto] %s -> attached %s to %s (PC card reader active).\n",
                 reason, ctx->blk_path, ctx->msc_path);
        }
      else
        {
          printf("[usb-msc-auto] %s: attach_media(%s) failed: code=%u\n",
                 reason, ctx->blk_path, (unsigned int)res.code);
        }
    }
}

static void msc_auto_process_flags(msc_auto_policy_ctx *ctx, uint32_t ev)
{
  if ((ev & MSC_AUTO_EV_USB_DISCONNECTED) != 0u)
    {
      ctx->usb_configured = false;
      ctx->ejected_until_replug = false;
      msc_auto_release_to_local(ctx, "USB disconnected/reset");
    }

  if ((ev & MSC_AUTO_EV_MSC_EJECTED) != 0u)
    {
      ctx->ejected_until_replug = true;
      msc_auto_release_to_local(ctx, "Host safe-ejected");
    }

  if ((ev & (MSC_AUTO_EV_MSC_MEDIA_LOST | MSC_AUTO_EV_BLK_REMOVED)) != 0u)
    {
      if ((ev & MSC_AUTO_EV_BLK_REMOVED) != 0u)
        {
          ctx->card_present = false;
        }
      if (ctx->media_attached)
        {
          /* Kernel usb_msc.c already released the stale os_block handle and
           * switched to empty slot; keep reader_active & automount suspended
           * so inserting a new (e.g. 2G) card immediately re-attaches to PC!
           */
          ctx->media_attached = false;
          printf("[usb-msc-auto] Card removed during reader mode "
                 "(awaiting card swap or USB disconnect).\n");
        }
    }

  if ((ev & MSC_AUTO_EV_BLK_INSERTED) != 0u)
    {
      ctx->card_present = true;
      ctx->ejected_until_replug = false;
      if (ctx->usb_configured)
        {
          msc_auto_try_preempt_and_attach(ctx, "New card inserted (hot-swap)");
        }
    }

  if ((ev & MSC_AUTO_EV_USB_CONFIGURED) != 0u)
    {
      ctx->usb_configured = true;
      ctx->ejected_until_replug = false;
      msc_auto_try_preempt_and_attach(ctx, "USB configured");
    }
}

static void msc_auto_teardown(msc_auto_policy_ctx *ctx)
{
  (void)os_usb_dev_unwatch_path(ctx->usb_path, &ctx->usb_listener);
  (void)os_block_unwatch_media_path(ctx->blk_path, &ctx->blk_listener);

  if (ctx->msc.v != 0u)
    {
      (void)os_usb_msc_set_listener(ctx->msc, NULL, 0u);
      (void)os_usb_msc_service_stop(ctx->msc, OS_DEADLINE_MS(1000u));
      msc_auto_release_to_local(ctx, "Auto policy stopped");
      (void)os_usb_msc_close(ctx->msc, OS_DEADLINE_MS(1000u));
      ctx->msc = OS_USB_MSC_INVALID;
    }

  ctx->running = false;
  __atomic_store_n(&ctx->stop_req, false, __ATOMIC_RELEASE);
}

#ifdef __NuttX__
static int msc_auto_policy_task(int argc, char *argv[])
{
  msc_auto_policy_ctx *ctx = &g_msc_auto;
  (void)argc;
  (void)argv;

  if (ctx->usb_configured && ctx->card_present)
    {
      msc_auto_try_preempt_and_attach(ctx, "Initial state");
    }

  while (!__atomic_load_n(&ctx->stop_req, __ATOMIC_ACQUIRE))
    {
      uint32_t ev = __atomic_exchange_n(&ctx->pending_flags, 0u,
                                        __ATOMIC_ACQ_REL);

      if (ev == 0u)
        {
          (void)sem_wait(&ctx->wake_sem);
          continue;
        }

      if ((ev & MSC_AUTO_EV_STOP) != 0u ||
          __atomic_load_n(&ctx->stop_req, __ATOMIC_ACQUIRE))
        {
          break;
        }

      msc_auto_process_flags(ctx, ev);
    }

  msc_auto_teardown(ctx);
  (void)sem_post(&ctx->stopped_sem);
  return 0;
}
#endif

static int cmd_msc_status(void)
{
  const os_device_desc *msc_dev = find_first_family_device(OS_FAMILY_USB_MSC);
  char msc_path[64];
  char am_dev_buf[64];
  char am_mp_buf[64];
  os_usb_msc_state mst;
  os_block_automount_info am;
  os_result res;
  bool temp_opened = false;
  os_usb_msc handle = OS_USB_MSC_INVALID;

  memset(&am, 0, sizeof(am));
  res = os_block_automount_get_info_at(0u, &am,
                                       am_dev_buf, sizeof(am_dev_buf),
                                       am_mp_buf, sizeof(am_mp_buf));
  printf("[msc] automount: rc=%u running=%d present=%d mounted=%d suspended=%d "
         "ins=%" PRIu32 " rem=%" PRIu32 " ok=%" PRIu32 " fail=%" PRIu32
         " dev=%s mp=%s\n",
         (unsigned int)res.code,
         am.running ? 1 : 0,
         am.present ? 1 : 0,
         am.mounted ? 1 : 0,
         am.suspended ? 1 : 0,
         am.insert_count,
         am.remove_count,
         am.mount_ok_count,
         am.mount_fail_count,
         (am.dev_path != NULL && am.dev_path[0] != '\0') ? am.dev_path : "",
         (am.mount_point != NULL && am.mount_point[0] != '\0')
           ? am.mount_point : "");

  if (g_msc_auto.running && g_msc_auto.msc.v != 0u)
    {
      handle = g_msc_auto.msc;
    }
  else if (g_manual_msc.v != 0u)
    {
      handle = g_manual_msc;
    }
  else if (format_dev_path(msc_dev, msc_path, sizeof(msc_path)))
    {
      if (os_usb_msc_open_path(msc_path, &handle).code == OS_OK)
        {
          temp_opened = true;
        }
    }

  if (handle.v == 0u)
    {
      printf("[msc] No READY/available OS_FAMILY_USB_MSC device found.\n");
      return 1;
    }

  memset(&mst, 0, sizeof(mst));
  res = os_usb_msc_get_state(handle, &mst);
  if (temp_opened)
    {
      (void)os_usb_msc_close(handle, OS_DEADLINE_MS(200u));
    }

  if (res.code != OS_OK)
    {
      printf("[msc] get_state failed: code=%u\n", (unsigned int)res.code);
      return 1;
    }

  printf("[msc] policy=%s configured=%d mps=%u media=%d ro=%d ejected=%d "
         "svc=%d sectors=%" PRIu64 "x%" PRIu32 " rd=%" PRIu64 " wr=%" PRIu64
         " cmds=%" PRIu32 " errs=%" PRIu32 " resets=%" PRIu32 "\n",
         g_msc_auto.running ? "auto" : (g_manual_msc.v != 0u ? "manual" : "idle"),
         mst.configured ? 1 : 0,
         (unsigned int)mst.active_mps,
         mst.media_attached ? 1 : 0,
         mst.read_only ? 1 : 0,
         mst.host_ejected ? 1 : 0,
         mst.service_running ? 1 : 0,
         mst.sector_count,
         mst.sector_bytes,
         mst.read_sectors,
         mst.write_sectors,
         mst.cmd_count,
         mst.error_count,
         mst.reset_count);
  return 0;
}

static int cmd_msc_attach(int argc, char *argv[])
{
  const os_device_desc *msc_dev = find_first_family_device(OS_FAMILY_USB_MSC);
  char msc_path[64];
  char blk_path[64];
  bool read_only = false;
  bool force = false;
  os_result res;
  int i;

  if (g_msc_auto.running)
    {
      printf("[msc] auto policy is running; run 'msc auto stop' first.\n");
      return 1;
    }

  for (i = 3; i < argc; i++)
    {
      if (strcmp(argv[i], "ro") == 0)
        {
          read_only = true;
        }
      else if (strcmp(argv[i], "force") == 0)
        {
          force = true;
        }
    }

  if (!format_dev_path(msc_dev, msc_path, sizeof(msc_path)))
    {
      printf("[msc] No READY OS_FAMILY_USB_MSC device found.\n");
      return 1;
    }

  if (!resolve_default_block_path(blk_path, sizeof(blk_path)))
    {
      printf("[msc] No READY OS_FAMILY_BLOCK device found.\n");
      return 1;
    }

  res = os_block_automount_suspend_path(blk_path, force);
  if (res.code == OS_BUSY)
    {
      printf("[msc] automount_suspend(%s) returned OS_BUSY "
             "(close open files on /mnt/sd or retry with 'force').\n",
             blk_path);
      return 1;
    }
  if (res.code != OS_OK)
    {
      printf("[msc] automount_suspend(%s) failed: code=%u\n",
             blk_path, (unsigned int)res.code);
      return 1;
    }

  if (g_manual_msc.v == 0u)
    {
      res = os_usb_msc_open_path(msc_path, &g_manual_msc);
      if (res.code != OS_OK)
        {
          printf("[msc] open(%s) failed: code=%u\n",
                 msc_path, (unsigned int)res.code);
          (void)os_block_automount_resume_path(blk_path);
          return 1;
        }
    }

  res = os_usb_msc_attach_media_path(g_manual_msc, blk_path, read_only);
  if (res.code != OS_OK)
    {
      printf("[msc] attach_media(%s) failed: code=%u\n",
             blk_path, (unsigned int)res.code);
      (void)os_usb_msc_close(g_manual_msc, OS_DEADLINE_MS(500u));
      g_manual_msc = OS_USB_MSC_INVALID;
      (void)os_block_automount_resume_path(blk_path);
      return 1;
    }

  res = os_usb_msc_service_start(g_manual_msc, NULL);
  if (res.code != OS_OK && res.code != OS_BUSY)
    {
      printf("[msc] service_start failed: code=%u\n", (unsigned int)res.code);
      (void)os_usb_msc_detach_media(g_manual_msc, OS_DEADLINE_MS(500u));
      (void)os_usb_msc_close(g_manual_msc, OS_DEADLINE_MS(500u));
      g_manual_msc = OS_USB_MSC_INVALID;
      (void)os_block_automount_resume_path(blk_path);
      return 1;
    }

  snprintf(g_manual_blk_path, sizeof(g_manual_blk_path), "%s", blk_path);
  printf("[msc] Attached %s -> %s (ro=%d, force=%d); service started.\n",
         blk_path, msc_path, read_only ? 1 : 0, force ? 1 : 0);
  return 0;
}

static int cmd_msc_detach(void)
{
  char blk_path[64];

  if (g_msc_auto.running)
    {
      printf("[msc] auto policy is running; run 'msc auto stop' first.\n");
      return 1;
    }

  if (g_manual_blk_path[0] != '\0')
    {
      snprintf(blk_path, sizeof(blk_path), "%s", g_manual_blk_path);
    }
  else if (!resolve_default_block_path(blk_path, sizeof(blk_path)))
    {
      blk_path[0] = '\0';
    }

  if (g_manual_msc.v != 0u)
    {
      (void)os_usb_msc_service_stop(g_manual_msc, OS_DEADLINE_MS(1000u));
      (void)os_usb_msc_detach_media(g_manual_msc, OS_DEADLINE_MS(1000u));
      (void)os_usb_msc_close(g_manual_msc, OS_DEADLINE_MS(1000u));
      g_manual_msc = OS_USB_MSC_INVALID;
    }

  if (blk_path[0] != '\0')
    {
      (void)os_block_automount_resume_path(blk_path);
    }
  g_manual_blk_path[0] = '\0';

  printf("[msc] Detached MSC media & resumed local automount.\n");
  return 0;
}

static int cmd_msc_auto_start(void)
{
  const os_device_desc *usb_dev = find_first_family_device(OS_FAMILY_USB_DEV);
  const os_device_desc *msc_dev = find_first_family_device(OS_FAMILY_USB_MSC);
  os_usb_dev_state_info usb_init;
  os_block_media_state blk_init;
  os_result res;

  if (g_msc_auto.running)
    {
      printf("[usb-msc-auto] Already running.\n");
      return 0;
    }

  if (g_manual_msc.v != 0u)
    {
      printf("[usb-msc-auto] Manual MSC session active; run 'msc detach' first.\n");
      return 1;
    }

  memset(&g_msc_auto, 0, sizeof(g_msc_auto));
#ifdef __NuttX__
  g_msc_auto.task_pid = -1;
#endif

  if (!format_dev_path(usb_dev, g_msc_auto.usb_path, sizeof(g_msc_auto.usb_path)) ||
      !format_dev_path(msc_dev, g_msc_auto.msc_path, sizeof(g_msc_auto.msc_path)) ||
      !resolve_default_block_path(g_msc_auto.blk_path, sizeof(g_msc_auto.blk_path)))
    {
      printf("[usb-msc-auto] Missing READY usb_dev / usb_msc / block device.\n");
      return 1;
    }

#ifdef __NuttX__
  if (sem_init(&g_msc_auto.wake_sem, 0, 0) != 0)
    {
      printf("[usb-msc-auto] wake_sem init failed.\n");
      return 1;
    }
  if (sem_init(&g_msc_auto.stopped_sem, 0, 0) != 0)
    {
      (void)sem_destroy(&g_msc_auto.wake_sem);
      printf("[usb-msc-auto] stopped_sem init failed.\n");
      return 1;
    }
  (void)sem_setprotocol(&g_msc_auto.wake_sem, SEM_PRIO_NONE);
  (void)sem_setprotocol(&g_msc_auto.stopped_sem, SEM_PRIO_NONE);
  g_msc_auto.sems_initialized = true;
#endif

  res = os_usb_msc_open_path(g_msc_auto.msc_path, &g_msc_auto.msc);
  if (res.code != OS_OK)
    {
      msc_auto_destroy_sems(&g_msc_auto);
      printf("[usb-msc-auto] open(%s) failed: code=%u\n",
             g_msc_auto.msc_path, (unsigned int)res.code);
      return 1;
    }

  g_msc_auto.usb_listener.on_event = msc_auto_on_usb_event;
  g_msc_auto.blk_listener.on_event = msc_auto_on_block_event;
  g_msc_auto.msc_listener.on_event = msc_auto_on_msc_event;

  res = os_usb_msc_set_listener(g_msc_auto.msc,
                                &g_msc_auto.msc_listener,
                                OS_USB_MSC_EV_EJECTED |
                                OS_USB_MSC_EV_MEDIA_LOST |
                                OS_USB_MSC_EV_DISCONNECTED);
  if (res.code != OS_OK)
    {
      (void)os_usb_msc_close(g_msc_auto.msc, OS_DEADLINE_MS(500u));
      g_msc_auto.msc = OS_USB_MSC_INVALID;
      msc_auto_destroy_sems(&g_msc_auto);
      printf("[usb-msc-auto] set_listener failed: code=%u\n",
             (unsigned int)res.code);
      return 1;
    }

  memset(&usb_init, 0, sizeof(usb_init));
  res = os_usb_dev_watch_path(g_msc_auto.usb_path,
                              &g_msc_auto.usb_listener,
                              OS_USB_DEV_EV_CONFIGURED |
                              OS_USB_DEV_EV_DISCONNECTED |
                              OS_USB_DEV_EV_RESET,
                              &usb_init);
  if (res.code != OS_OK)
    {
      (void)os_usb_msc_set_listener(g_msc_auto.msc, NULL, 0u);
      (void)os_usb_msc_close(g_msc_auto.msc, OS_DEADLINE_MS(500u));
      g_msc_auto.msc = OS_USB_MSC_INVALID;
      msc_auto_destroy_sems(&g_msc_auto);
      printf("[usb-msc-auto] usb watch failed: code=%u\n",
             (unsigned int)res.code);
      return 1;
    }

  memset(&blk_init, 0, sizeof(blk_init));
  res = os_block_watch_media_path(g_msc_auto.blk_path,
                                  &g_msc_auto.blk_listener,
                                  OS_BLOCK_EV_MEDIA_INSERTED |
                                  OS_BLOCK_EV_MEDIA_REMOVED,
                                  &blk_init);
  if (res.code != OS_OK)
    {
      (void)os_usb_dev_unwatch_path(g_msc_auto.usb_path,
                                    &g_msc_auto.usb_listener);
      (void)os_usb_msc_set_listener(g_msc_auto.msc, NULL, 0u);
      (void)os_usb_msc_close(g_msc_auto.msc, OS_DEADLINE_MS(500u));
      g_msc_auto.msc = OS_USB_MSC_INVALID;
      msc_auto_destroy_sems(&g_msc_auto);
      printf("[usb-msc-auto] block watch failed: code=%u\n",
             (unsigned int)res.code);
      return 1;
    }

  res = os_usb_msc_service_start(g_msc_auto.msc, NULL);
  if (res.code != OS_OK)
    {
      msc_auto_teardown(&g_msc_auto);
      msc_auto_destroy_sems(&g_msc_auto);
      printf("[usb-msc-auto] service_start failed: code=%u\n",
             (unsigned int)res.code);
      return 1;
    }

  g_msc_auto.usb_configured = (usb_init.state == OS_USB_STATE_CONFIGURED);
  g_msc_auto.card_present = blk_init.present;
  g_msc_auto.running = true;

#ifdef __NuttX__
  g_msc_auto.task_pid = task_create("usb_msc_auto", 100, 4096,
                                    msc_auto_policy_task, NULL);
  if (g_msc_auto.task_pid < 0)
    {
      msc_auto_teardown(&g_msc_auto);
      msc_auto_destroy_sems(&g_msc_auto);
      printf("[usb-msc-auto] failed to spawn policy task.\n");
      return 1;
    }
  printf("[usb-msc-auto] Auto-preempt card reader policy started "
         "(pid=%d usb=%s msc=%s blk=%s).\n",
         (int)g_msc_auto.task_pid,
         g_msc_auto.usb_path, g_msc_auto.msc_path, g_msc_auto.blk_path);
#else
  /* Non-NuttX build fallback: exercise single policy evaluation step */
  if (g_msc_auto.usb_configured && g_msc_auto.card_present)
    {
      msc_auto_try_preempt_and_attach(&g_msc_auto, "Initial state");
    }
  msc_auto_process_flags(&g_msc_auto,
                         __atomic_exchange_n(&g_msc_auto.pending_flags, 0u,
                                             __ATOMIC_ACQ_REL));
  printf("[usb-msc-auto] Auto-preempt policy initialized (foreground build).\n");
#endif

  return 0;
}

static int cmd_msc_auto_stop(void)
{
  if (!g_msc_auto.running)
    {
      printf("[usb-msc-auto] Not running.\n");
      return 0;
    }

  __atomic_store_n(&g_msc_auto.stop_req, true, __ATOMIC_RELEASE);
  msc_auto_post_flag(&g_msc_auto, MSC_AUTO_EV_STOP);
#ifdef __NuttX__
  while (sem_wait(&g_msc_auto.stopped_sem) < 0)
    {
      /* Retry if interrupted by signal */
    }
  msc_auto_destroy_sems(&g_msc_auto);
  g_msc_auto.task_pid = -1;
#else
  msc_auto_teardown(&g_msc_auto);
#endif

  printf("[usb-msc-auto] Auto-preempt card reader policy stopped.\n");
  return 0;
}

static int cmd_msc(int argc, char *argv[])
{
  if (argc < 3 || argv[2] == NULL)
    {
      printf("Usage: typed_usb_test msc <status | attach [ro] [force] | "
             "detach | auto start | auto stop>\n");
      return 1;
    }

  if (strcmp(argv[2], "status") == 0)
    {
      return cmd_msc_status();
    }

  if (strcmp(argv[2], "attach") == 0)
    {
      return cmd_msc_attach(argc, argv);
    }

  if (strcmp(argv[2], "detach") == 0)
    {
      return cmd_msc_detach();
    }

  if (strcmp(argv[2], "auto") == 0)
    {
      if (argc >= 4 && strcmp(argv[3], "start") == 0)
        {
          return cmd_msc_auto_start();
        }
      if (argc >= 4 && strcmp(argv[3], "stop") == 0)
        {
          return cmd_msc_auto_stop();
        }
      printf("Usage: typed_usb_test msc auto <start | stop>\n");
      return 1;
    }

  printf("[msc] Unknown msc subcommand: %s\n", argv[2]);
  return 1;
}

#else

static int cmd_msc(int argc, char *argv[])
{
  (void)argc;
  (void)argv;
  printf("[usb] CONFIG_OS_USB_MSC / CONFIG_OS_BLOCK is not enabled in this firmware.\n");
  return 1;
}

#endif /* CONFIG_OS_USB_MSC && CONFIG_OS_BLOCK */

static int cmd_net(int argc, char *argv[])
{
#ifdef CONFIG_OS_USB_NET
  const os_device_desc *dev;
  char path[64];
  os_usb_net net = OS_USB_NET_INVALID;
  os_usb_net_info info;
  os_usb_net_state state;
  os_result res;

  if (argc >= 3 && argv[2] != NULL && strcmp(argv[2], "up") == 0)
    {
      if (argc > 5)
        {
          printf("Usage: typed_usb_test net <status | up [ip] [mask]>\n");
          return 1;
        }
#if defined(__NuttX__) && defined(CONFIG_NET) && \
    defined(CONFIG_NETUTILS_NETLIB)
      return usb_net_bring_up(argc >= 4 ? argv[3] : NULL,
                              argc >= 5 ? argv[4] : NULL,
                              false);
#else
      printf("[net] CONFIG_NET / CONFIG_NETUTILS_NETLIB is not enabled in this firmware.\n");
      return 1;
#endif
    }

  if (argc >= 3 && argv[2] != NULL && strcmp(argv[2], "status") != 0)
    {
      printf("Usage: typed_usb_test net <status | up [ip] [mask]>\n");
      return 1;
    }

  dev = find_first_family_device(OS_FAMILY_USB_NET);
  if (!format_dev_path(dev, path, sizeof(path)))
    {
      printf("[net] No READY OS_FAMILY_USB_NET device found.\n");
      return 1;
    }

  res = os_usb_net_open_path(path, &net);
  if (res.code != OS_OK)
    {
      printf("[net] open(%s) failed: code=%u\n",
             path, (unsigned int)res.code);
      return 1;
    }

  memset(&info, 0, sizeof(info));
  memset(&state, 0, sizeof(state));
  res = os_usb_net_get_info(net, &info);
  if (res.code == OS_OK)
    {
      res = os_usb_net_get_state(net, &state);
    }
  (void)os_usb_net_close(net, OS_DEADLINE_MS(500u));

  if (res.code != OS_OK)
    {
      printf("[net] query failed: code=%u\n", (unsigned int)res.code);
      return 1;
    }

  printf("[net] %s: ifname=%s reg=%d cfg=%d link_up=%d mps=%u mtu=%u "
         "mac=%02x:%02x:%02x:%02x:%02x:%02x ntb_in=%" PRIu32
         " ntb_out=%" PRIu32 "\n",
         path,
         info.ifname[0] != '\0' ? info.ifname : "<none>",
         state.netdev_registered ? 1 : 0,
         state.configured ? 1 : 0,
         state.link_up ? 1 : 0,
         (unsigned int)state.active_mps,
         (unsigned int)info.mtu,
         info.mac[0], info.mac[1], info.mac[2],
         info.mac[3], info.mac[4], info.mac[5],
         state.active_ntb_in_max,
         info.ntb_out_max_bytes);
  printf("[net] stats: rx=%" PRIu64 " pkts (%" PRIu64 " B, %" PRIu32 " NTB) "
         "tx=%" PRIu64 " pkts (%" PRIu64 " B, %" PRIu32 " NTB) "
         "malformed=%" PRIu32 " rx_drop=%" PRIu32 " tx_drop=%" PRIu32
         " tx_busy=%" PRIu32 " link_chg=%" PRIu32 "\n",
         state.rx_frames, state.rx_bytes, state.rx_ntb_count,
         state.tx_frames, state.tx_bytes, state.tx_ntb_count,
         state.rx_malformed_ntb, state.rx_dropped_frames,
         state.tx_dropped_frames, state.tx_busy_count, state.link_changes);
  return 0;
#else
  (void)argc;
  (void)argv;
  printf("[net] CONFIG_OS_USB_NET is not enabled in this firmware.\n");
  return 1;
#endif
}

int main(int argc, char *argv[])
{
  const char *prog = argc > 0 && argv[0] != NULL ? argv[0] : "typed_usb_test";

  if (argc < 2)
    {
      print_usage(prog);
      return 1;
    }

  if (strcmp(argv[1], "status") == 0)
    {
      return cmd_status();
    }

  if (strcmp(argv[1], "connect") == 0)
    {
      return cmd_connect(argc >= 3 ? argv[2] : NULL);
    }

  if (strcmp(argv[1], "disconnect") == 0)
    {
      return cmd_disconnect();
    }

  if (strcmp(argv[1], "serial-echo") == 0)
    {
      return cmd_serial_echo(parse_timeout_ms(argc, argv, 2, 10000u));
    }

  if (strcmp(argv[1], "bulk-echo") == 0)
    {
      return cmd_bulk_echo(parse_timeout_ms(argc, argv, 2, 10000u));
    }

  if (strcmp(argv[1], "msc") == 0)
    {
      return cmd_msc(argc, argv);
    }

  if (strcmp(argv[1], "net") == 0)
    {
      return cmd_net(argc, argv);
    }

  print_usage(prog);
  return 1;
}
