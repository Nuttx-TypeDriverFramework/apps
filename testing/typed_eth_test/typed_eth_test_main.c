/* NSH built-in board verification utility for OS_FAMILY_ETH:
 *   - info [alias]        : print os_eth_info, os_eth_state, and live DMA heap stats (D2_SRAM)
 *   - phy [reg]           : read YT8512H key registers (BMCR/BMSR/PHYID1/PHYID2/PHYSTS) or single reg
 *   - watch [sec]         : subscribe os_eth_listener and print real-time cable hotplug events
 *
 * Strictly zero vendor HAL headers, zero parent-relative includes, zero bare
 * void* interfaces, zero floating point, and zero large stack buffers.
 */
#include <nuttx/config.h>
#include <generated/typed/devices.h>
#include <nuttx/typed/dma.h>
#include <nuttx/typed/eth.h>
#include <nuttx/typed/types.h>

#include <errno.h>
#include <inttypes.h>
#include <semaphore.h>
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <time.h>

#define ETH_TEST_DEFAULT_WATCH_SEC 15u

#ifdef CONFIG_OS_ETH

typedef struct eth_named_alias
{
  const char         *label;
  const os_eth_alias *alias;
} eth_named_alias;

static const eth_named_alias g_board_eths[] =
{
#ifdef OS_ALIAS_ETH0
  { "eth0", OS_ALIAS_ETH0 },
#endif
  { NULL, NULL }
};

typedef struct eth_watch_ctx
{
  os_eth_listener listener;
  sem_t           sem;
  uint32_t        pending_events;
  uint32_t        event_count;
} eth_watch_ctx;

static eth_watch_ctx g_watch_ctx;

static os_result open_eth_target(const char *target, os_eth *out)
{
  size_t i;

  if (out == NULL)
    {
      return (os_result){ OS_INVALID_ARGUMENT, OS_DOMAIN_NET, 0u, 0u };
    }

  if (target == NULL || target[0] == '\0')
    {
      if (g_board_eths[0].alias != NULL)
        {
          return os_eth_open(g_board_eths[0].alias, out);
        }

      return os_eth_open_path("/dev/typed/eth0", out);
    }

  if (target[0] == '/')
    {
      return os_eth_open_path(target, out);
    }

  for (i = 0u; g_board_eths[i].label != NULL; i++)
    {
      if (strcmp(g_board_eths[i].label, target) == 0)
        {
          return os_eth_open(g_board_eths[i].alias, out);
        }
    }

  return os_eth_open_path(target, out);
}

static void print_dma_heaps(void)
{
#ifdef CONFIG_OS_DMA
  uint32_t count = os_dma_heap_count();
  uint32_t i;

  printf("=== Independent DMA Heaps (count=%" PRIu32 ") ===\n", count);
  for (i = 0u; i < count; i++)
    {
      os_dma_heap_info hinfo;
      char hname[64];
      if (os_dma_get_heap_info(i, &hinfo, hname, sizeof(hname)).code == OS_OK)
        {
          printf("  [%s] base=0x%08" PRIXPTR " total=%zu B used=%zu B free=%zu B "
                 "largest=%zu B allocs=%" PRIu32 " masters=0x%" PRIX64 "\n",
                 hinfo.window_name != NULL ? hinfo.window_name : "?",
                 hinfo.cpu_base,
                 hinfo.total_bytes,
                 hinfo.used_bytes,
                 hinfo.free_bytes,
                 hinfo.largest_free_bytes,
                 hinfo.alloc_count,
                 hinfo.master_mask);
        }
    }
#endif
}

static void print_eth_info_and_state(const char *label,
                                     const os_eth_info *info,
                                     const os_eth_state *st)
{
  printf("[%s] ifname=%s mac=%02X:%02X:%02X:%02X:%02X:%02X mode=%s mtu=%u\n",
         label,
         info->ifname,
         (unsigned)info->mac[0], (unsigned)info->mac[1],
         (unsigned)info->mac[2], (unsigned)info->mac[3],
         (unsigned)info->mac[4], (unsigned)info->mac[5],
         info->rmii ? "RMII" : "MII",
         (unsigned)info->mtu);
  printf("       phy_addr=%u phy_id=0x%08" PRIX32 " desc(tx=%u rx=%u)\n",
         (unsigned)info->phy_addr,
         info->phy_id,
         (unsigned)info->tx_desc_count,
         (unsigned)info->rx_desc_count);
  printf("       ifup=%s link=%s speed=%uMbps duplex=%s link_changes=%" PRIu32 "\n",
         st->ifup ? "UP" : "DOWN",
         st->link_up ? "UP" : "DOWN",
         (unsigned)st->speed_mbps,
         st->link_up ? (st->full_duplex ? "FULL" : "HALF") : "N/A",
         st->link_changes);
  printf("       rx=%" PRIu64 " frames (%" PRIu64 " B) drops=%" PRIu32
         " | tx=%" PRIu64 " frames (%" PRIu64 " B) errs=%" PRIu32 "\n",
         st->rx_frames,
         st->rx_bytes,
         st->rx_drops,
         st->tx_frames,
         st->tx_bytes,
         st->tx_errors);
}

static int cmd_info(const char *target)
{
  os_eth h = OS_ETH_INVALID;
  os_eth_info info;
  os_eth_state st;
  os_result rc;
  const char *label = (target != NULL && target[0] != '\0') ? target : "eth0";

  rc = open_eth_target(target, &h);
  if (rc.code != OS_OK)
    {
      printf("typed_eth_test info: open '%s' failed (code=%u detail=%u)\n",
             label, (unsigned)rc.code, (unsigned)rc.detail);
      print_dma_heaps();
      return 1;
    }

  rc = os_eth_get_info(h, &info);
  if (rc.code == OS_OK)
    {
      rc = os_eth_get_state(h, &st);
    }

  if (rc.code == OS_OK)
    {
      print_eth_info_and_state(label, &info, &st);
    }
  else
    {
      printf("typed_eth_test info: query '%s' failed (code=%u detail=%u)\n",
             label, (unsigned)rc.code, (unsigned)rc.detail);
    }

  (void)os_eth_close(h, OS_DEADLINE_MS(500));
  print_dma_heaps();
  return rc.code == OS_OK ? 0 : 1;
}

static int cmd_phy(int argc, char *argv[])
{
  os_eth h = OS_ETH_INVALID;
  os_eth_info info;
  os_result rc;
  uint16_t val = 0u;

  rc = open_eth_target(NULL, &h);
  if (rc.code != OS_OK)
    {
      printf("typed_eth_test phy: open eth0 failed (code=%u detail=%u)\n",
             (unsigned)rc.code, (unsigned)rc.detail);
      return 1;
    }

  if (os_eth_get_info(h, &info).code == OS_OK)
    {
      printf("PHY MDIO (if=%s addr=%u cached_id=0x%08" PRIX32 "):\n",
             info.ifname, (unsigned)info.phy_addr, info.phy_id);
    }

  if (argc >= 3)
    {
      unsigned long reg_ul = strtoul(argv[2], NULL, 0);
      if (reg_ul > 31UL)
        {
          printf("[FAIL] register index %lu out of range (0..31)\n", reg_ul);
          (void)os_eth_close(h, OS_DEADLINE_MS(500));
          return 1;
        }

      rc = os_eth_phy_read(h, (uint8_t)reg_ul, &val);
      (void)os_eth_close(h, OS_DEADLINE_MS(500));
      if (rc.code != OS_OK)
        {
          printf("[FAIL] reg 0x%02lX read failed (code=%u detail=%u)\n",
                 reg_ul, (unsigned)rc.code, (unsigned)rc.detail);
          return 1;
        }

      printf("  reg[0x%02lX] = 0x%04X\n", reg_ul, (unsigned)val);
      return 0;
    }

  /* Dump key IEEE 802.3 + Motorcomm YT8512H registers */
  {
    uint16_t bmcr = 0u;
    uint16_t bmsr1 = 0u;
    uint16_t bmsr2 = 0u;
    uint16_t id1 = 0u;
    uint16_t id2 = 0u;
    uint16_t physts = 0u;
    int failures = 0;

    if (os_eth_phy_read(h, 0x00u, &bmcr).code != OS_OK)
      {
        printf("  [FAIL] BMCR (0x00) read error\n");
        failures++;
      }
    else
      {
        printf("  BMCR   (0x00) = 0x%04X [AN=%u 100M=%u FD=%u]\n",
               (unsigned)bmcr,
               (unsigned)((bmcr >> 12) & 1u),
               (unsigned)((bmcr >> 13) & 1u),
               (unsigned)((bmcr >> 8) & 1u));
      }

    if (os_eth_phy_read(h, 0x01u, &bmsr1).code != OS_OK ||
        os_eth_phy_read(h, 0x01u, &bmsr2).code != OS_OK)
      {
        printf("  [FAIL] BMSR (0x01) read error\n");
        failures++;
      }
    else
      {
        printf("  BMSR   (0x01) = 0x%04X (latch=0x%04X) [LINK=%u AN_DONE=%u]\n",
               (unsigned)bmsr2,
               (unsigned)bmsr1,
               (unsigned)((bmsr2 >> 2) & 1u),
               (unsigned)((bmsr2 >> 5) & 1u));
      }

    if (os_eth_phy_read(h, 0x02u, &id1).code != OS_OK ||
        os_eth_phy_read(h, 0x03u, &id2).code != OS_OK)
      {
        printf("  [FAIL] PHYID1/2 (0x02/0x03) read error\n");
        failures++;
      }
    else
      {
        uint32_t full_id = ((uint32_t)id1 << 16) | (uint32_t)id2;
        printf("  PHYID1 (0x02) = 0x%04X | PHYID2 (0x03) = 0x%04X -> ID=0x%08" PRIX32 "\n",
               (unsigned)id1, (unsigned)id2, full_id);
      }

    if (os_eth_phy_read(h, 0x11u, &physts).code != OS_OK)
      {
        printf("  [FAIL] PHYSTS (0x11) read error\n");
        failures++;
      }
    else
      {
        unsigned spd = (((physts >> 14) & 3u) == 1u) ? 100u : 10u;
        unsigned fd  = (physts >> 13) & 1u;
        unsigned rt_link = (physts >> 10) & 1u;
        printf("  PHYSTS (0x11) = 0x%04X [RT_LINK=%u %uMbps %s]\n",
               (unsigned)physts,
               rt_link,
               spd,
               fd != 0u ? "FULL" : "HALF");
      }

    (void)os_eth_close(h, OS_DEADLINE_MS(500));
    return failures == 0 ? 0 : 1;
  }
}

static void eth_watch_on_event(os_eth_listener *self, uint32_t events)
{
  eth_watch_ctx *ctx = OS_CONTAINER_OF(self, eth_watch_ctx, listener);

  (void)__atomic_fetch_or(&ctx->pending_events, events, __ATOMIC_RELEASE);
  (void)__atomic_fetch_add(&ctx->event_count, 1u, __ATOMIC_RELAXED);
  (void)sem_post(&ctx->sem);
}

static int cmd_watch(int argc, char *argv[])
{
  uint32_t duration_sec = ETH_TEST_DEFAULT_WATCH_SEC;
  os_eth h = OS_ETH_INVALID;
  os_eth_state st;
  os_result rc;
  struct timespec end_ts;

  if (argc >= 3)
    {
      unsigned long sec_ul = strtoul(argv[2], NULL, 0);
      if (sec_ul > 0UL && sec_ul <= 3600UL)
        {
          duration_sec = (uint32_t)sec_ul;
        }
    }

  rc = open_eth_target(NULL, &h);
  if (rc.code != OS_OK)
    {
      printf("typed_eth_test watch: open eth0 failed (code=%u detail=%u)\n",
             (unsigned)rc.code, (unsigned)rc.detail);
      return 1;
    }

  memset(&g_watch_ctx, 0, sizeof(g_watch_ctx));
  g_watch_ctx.listener.on_event = eth_watch_on_event;
  (void)sem_init(&g_watch_ctx.sem, 0, 0);

  rc = os_eth_set_listener(h, &g_watch_ctx.listener, OS_ETH_EV_ALL);
  if (rc.code != OS_OK)
    {
      printf("typed_eth_test watch: set_listener failed (code=%u detail=%u)\n",
             (unsigned)rc.code, (unsigned)rc.detail);
      (void)sem_destroy(&g_watch_ctx.sem);
      (void)os_eth_close(h, OS_DEADLINE_MS(500));
      return 1;
    }

  if (os_eth_get_state(h, &st).code == OS_OK)
    {
      printf("Watching eth0 link events for %" PRIu32 " s (initial: link=%s %uMbps %s)...\n",
             duration_sec,
             st.link_up ? "UP" : "DOWN",
             (unsigned)st.speed_mbps,
             st.link_up ? (st.full_duplex ? "FULL" : "HALF") : "N/A");
    }

  (void)clock_gettime(CLOCK_REALTIME, &end_ts);
  end_ts.tv_sec += (time_t)duration_sec;

  for (;;)
    {
      int wret = sem_timedwait(&g_watch_ctx.sem, &end_ts);
      if (wret < 0)
        {
          if (errno == EINTR)
            {
              continue;
            }
          break;
        }

      {
        uint32_t ev = __atomic_exchange_n(&g_watch_ctx.pending_events,
                                          0u,
                                          __ATOMIC_ACQ_REL);
        uint32_t ev_cnt = __atomic_load_n(&g_watch_ctx.event_count,
                                          __ATOMIC_RELAXED);
        if (os_eth_get_state(h, &st).code == OS_OK)
          {
            printf("[EVENT #%" PRIu32 "] mask=0x%" PRIX32 " (%s%s) -> link=%s %uMbps %s (changes=%" PRIu32 ")\n",
                   ev_cnt,
                   ev,
                   (ev & OS_ETH_EV_LINK_UP) != 0u ? "LINK_UP " : "",
                   (ev & OS_ETH_EV_LINK_DOWN) != 0u ? "LINK_DOWN" : "",
                   st.link_up ? "UP" : "DOWN",
                   (unsigned)st.speed_mbps,
                   st.link_up ? (st.full_duplex ? "FULL" : "HALF") : "N/A",
                   st.link_changes);
          }
      }
    }

  (void)os_eth_set_listener(h, NULL, 0u);
  (void)sem_destroy(&g_watch_ctx.sem);
  (void)os_eth_close(h, OS_DEADLINE_MS(500));
  printf("Watch finished (total events=%" PRIu32 ").\n",
         __atomic_load_n(&g_watch_ctx.event_count, __ATOMIC_RELAXED));
  return 0;
}

static void print_usage(void)
{
  printf("Usage: typed_eth_test <cmd> [args]\n");
  printf("  info [alias]  : show os_eth_info, os_eth_state, and D2_SRAM DMA heap stats\n");
  printf("  phy [reg]     : dump YT8512H BMCR/BMSR/PHYID1/PHYID2/PHYSTS or read reg 0..31\n");
  printf("  watch [sec]   : listen for os_eth_listener link hotplug events (default 15s)\n");
}

int main(int argc, char *argv[])
{
  if (argc < 2 || strcmp(argv[1], "info") == 0)
    {
      return cmd_info(argc >= 3 ? argv[2] : NULL);
    }

  if (strcmp(argv[1], "phy") == 0)
    {
      return cmd_phy(argc, argv);
    }

  if (strcmp(argv[1], "watch") == 0)
    {
      return cmd_watch(argc, argv);
    }

  print_usage();
  return 1;
}

#else

int main(int argc, char *argv[])
{
  (void)argc;
  (void)argv;
  printf("typed_eth_test: CONFIG_OS_ETH is not enabled in this build.\n");
  return 1;
}

#endif /* CONFIG_OS_ETH */
