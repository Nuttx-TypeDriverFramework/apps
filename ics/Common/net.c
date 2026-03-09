#include <net/if.h>
#include <sys/ioctl.h>
#include <string.h>
#include <unistd.h>

#include <netinet/in.h>
#include <nuttx/net/netconfig.h>
//[DllImport(LIB)] public static extern int GetIntrefaceIndex(string ifname);
int GetIntrefaceIndex(const char* ifname)
{
    return if_nametoindex(ifname);
}

//[DllImport(LIB)] public static extern int GetMacAddress(string ifname, byte[] mac);
int GetMacAddress(const char* ifname, uint8_t* mac)
{
    /*
    struct ifreq ifr;
    memset(&ifr, 0, sizeof(ifr));
    strncpy(ifr.ifr_name, ifname, IFNAMSIZ - 1);
    if (ioctl(raw_sock, SIOCGIFHWADDR, &ifr) < 0)
    {
        return -1;
    }
    memcpy(mac, ifr.ifr_hwaddr.sa_data, 6);
    */
    //获取ifname的mac地址
    int sockfd = socket(NET_SOCK_FAMILY, NET_SOCK_TYPE, NET_SOCK_PROTOCOL); 
    if (sockfd >= 0)
    {
        struct ifreq req;
        memset(&req, 0, sizeof(req));
        strncpy(req.ifr_name, ifname, IFNAMSIZ - 1);
        if (ioctl(sockfd, SIOCGIFHWADDR, (unsigned long)&req) >= 0)
        {
            memcpy(mac, req.ifr_hwaddr.sa_data, 6);
            close(sockfd);
            return 0;
        }
        close(sockfd);
    }
    return -1;
}

//[DllImport(LIB)] public static extern int GetIpV6Address(string ifname, byte[] ip);
int GetIpV6Address(const char* ifname, uint8_t* ip)
{
    int sockfd = socket(NET_SOCK_FAMILY, NET_SOCK_TYPE, NET_SOCK_PROTOCOL); 
    if (sockfd >= 0)
    {
        struct ifreq req;
        memset(&req, 0, sizeof(req));
        strncpy(req.ifr_name, ifname, IFNAMSIZ - 1);
        if (ioctl(sockfd, SIOCGLIFADDR , (unsigned long)&req) >= 0)
        {
            struct sockaddr_in6* addr = (struct sockaddr_in6*)&req.ifr_addr;
            memcpy(ip, &addr->sin6_addr, 16);
            close(sockfd);
            return 0;
        }
        close(sockfd);
    }
    return -1;
}
//ifname: eth0
//ip: 16 bytes : like:fe80::fccc:ffff:fead:f74b
/*
ipaddr[0]  = HTONS(0xfe80);
  ipaddr[1]  = 0;
  ipaddr[2]  = 0;
  ipaddr[3]  = 0;
  ipaddr[4]  = HTONS(mac[0] << 8 | mac[1]);
  ipaddr[5]  = HTONS(mac[2] << 8 | 0x00ff);
  ipaddr[6]  = HTONS(0x00fe << 8 | mac[3]);
  ipaddr[7]  = HTONS(mac[4] << 8 | mac[5]);
  ipaddr[4] ^= HTONS(0x0200);
*/
int SetIpV6Address(const char* ifname, const uint8_t* ip)
{
    int sockfd;
    struct lifreq lreq;
    struct sockaddr_in6 *addr6;
    
    sockfd = socket(AF_INET6, SOCK_DGRAM, 0);  // 使用 IPv6 套接字
    if (sockfd < 0) {
        return -1;
    }
    
    memset(&lreq, 0, sizeof(lreq));
    strncpy(lreq.lifr_name, ifname, IFNAMSIZ - 1);
    
    // 正确设置 IPv6 地址结构
    addr6 = (struct sockaddr_in6 *)&lreq.lifr_addr;
    addr6->sin6_family = AF_INET6;  // 关键：设置地址族
    memcpy(&addr6->sin6_addr, ip, 16);  // 复制 16 字节 IPv6 地址
    
    int ret = ioctl(sockfd, SIOCSLIFADDR, &lreq);  // 直接传递结构体指针
    close(sockfd);
    
    return (ret < 0) ? -1 : 0;
}