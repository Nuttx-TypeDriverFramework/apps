#include "nshlib/nshlib.h"
#include "netutils/netlib.h"
#include "stdbool.h"
#include <errno.h>
#include <nuttx/config.h>
#include <sched.h>
#include <stdio.h>
#include <sys/boardctl.h>
#include <pthread.h>
#include <unistd.h>
#include <syslog.h>
#define DEVNAME "eth0"
static const uint16_t g_ipv6_hostaddr[8] =
{
  HTONS(0xFE80),
  HTONS(0x0000),
  HTONS(0x0000),
  HTONS(0x0000),
  HTONS(0xE453),
  HTONS(0xD6FF),
  HTONS(0xFEF5),
  HTONS(0x9F02),
};
static const uint16_t g_ipv6_netmask[8] =
{
  0xFFFF,  // 前64位全为1 = /64前缀
  0xFFFF,
  0xFFFF,
  0xFFFF,
  0x0000,  // 后64位全为0
  0x0000,
  0x0000,
  0x0000,
}; 
extern "C" int stm32_phy_boardinitialize(int intf);
void NetConfig(void)
{
  stm32_phy_boardinitialize(0);
  /*
  uint8_t mac[IFHWADDRLEN];
  mac[0] = 0x00;
  mac[1] = 0xe0;
  mac[2] = 0xde;
  mac[3] = 0xad;
  mac[4] = 0xbe;
  mac[5] = 0xef;
  netlib_setmacaddr(DEVNAME, mac);
  */
  struct in_addr addr;
  
  uint32_t ipv4Addr=0x0a000002; 
  addr.s_addr = HTONL(ipv4Addr); 
  netlib_set_ipv4addr(DEVNAME, &addr);

   addr.s_addr = HTONL(0x0a000001); //10.0.0.1
  netlib_set_dripv4addr(DEVNAME, &addr);

  addr.s_addr = HTONL(0xffffff00);
  netlib_set_ipv4netmask(DEVNAME, &addr);

  netlib_ifup(DEVNAME);

  netlib_icmpv6_autoconfiguration(DEVNAME);
}

int user_init(int argc, char *argv[])
{
  //NetConfig();
  return 0;
}
