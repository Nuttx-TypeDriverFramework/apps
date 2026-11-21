using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Dhcpd;

internal sealed class DhcpdMenu : Menu
{
    public Config<bool> NetutilsDhcpd { get; private set; } = null!;
    public Config<bool> NetutilsDhcpdHost { get; private set; } = null!;
    public Config<bool> NetutilsDhcpdIgnorebroadcast { get; private set; } = null!;
    public Config<int> NetutilsDhcpdLeasetime { get; private set; } = null!;
    public Config<int> NetutilsDhcpdMinleasetime { get; private set; } = null!;
    public Config<int> NetutilsDhcpdMaxleasetime { get; private set; } = null!;
    public Config<int> NetutilsDhcpdMaxleases { get; private set; } = null!;
    public Config<Hex> NetutilsDhcpdStartip { get; private set; } = null!;
    public Config<Hex> NetutilsDhcpdRouterip { get; private set; } = null!;
    public Config<Hex> NetutilsDhcpdNetmask { get; private set; } = null!;
    public Config<Hex> NetutilsDhcpdDnsip { get; private set; } = null!;
    public Config<int> NetutilsDhcpdOffertime { get; private set; } = null!;
    public Config<int> NetutilsDhcpdDeclinetime { get; private set; } = null!;
    public Config<int> NetutilsDhcpdPriority { get; private set; } = null!;
    public Config<int> NetutilsDhcpdStacksize { get; private set; } = null!;
    public Config<int> NetutilsDhcpdSigwakeup { get; private set; } = null!;

    internal DhcpdMenu()
    {
        if (Symbols.NetUdp.Value)
        {
            NetutilsDhcpd = this.Config<bool>("NETUTILS_DHCPD")
                .Prompt("DHCP server")
                .Default(false)
                .Help("Enable support for the DHCP server.");
        }

        if (NetutilsDhcpd.Value)
        {
            if (Symbols.Experimental.Value)
            {
                NetutilsDhcpdHost = this.Config<bool>("NETUTILS_DHCPD_HOST")
                    .Prompt("Host-based DHCPD build")
                    .Default(false)
                    .Help("DHCPD supports a host based build for testing on a PC.  It is\nenabled by this configuration, however, it cannot really be used\nin the context to the NuttX build as it currently stands.");
            }

            NetutilsDhcpdIgnorebroadcast = this.Config<bool>("NETUTILS_DHCPD_IGNOREBROADCAST")
                .Prompt("Ignore client broadcast")
                .Default(true)
                .Help("This is a hack.  I've had problems with Windows machines responding\nto unicast.  I think this is associated with a Windows registry key in\nHKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\DHCPServer\\Parameters:\nThe IgnoreBroadcastFlag value controls this behavior:  A value of 1 will\ncause the server to ignore the client broadcast flag and always respond\nwith multicast; the value 0 to allows clients to request unicast.");

            NetutilsDhcpdLeasetime = this.Config<int>("NETUTILS_DHCPD_LEASETIME")
                .Prompt("Lease time (seconds)")
                .Default(864000)
                .Help("Default: 10 days");

            NetutilsDhcpdMinleasetime = this.Config<int>("NETUTILS_DHCPD_MINLEASETIME")
                .Prompt("Minimum lease time (seconds)")
                .Default(86400)
                .Help("Default: 1 days");

            NetutilsDhcpdMaxleasetime = this.Config<int>("NETUTILS_DHCPD_MAXLEASETIME")
                .Prompt("Maximum lease time (seconds)")
                .Default(2592000)
                .Help("Default: 30 days");

            NetutilsDhcpdMaxleases = this.Config<int>("NETUTILS_DHCPD_MAXLEASES")
                .Prompt("Maximum number of leases")
                .Default(6);

            NetutilsDhcpdStartip = this.Config<Hex>("NETUTILS_DHCPD_STARTIP")
                .Prompt("First IP address")
                .Default(static () => RuleValue.From("0x0a000002"));

            NetutilsDhcpdRouterip = this.Config<Hex>("NETUTILS_DHCPD_ROUTERIP")
                .Prompt("Router IP (0 to disable)")
                .Default(static () => RuleValue.From("0x0a000001"));

            NetutilsDhcpdNetmask = this.Config<Hex>("NETUTILS_DHCPD_NETMASK")
                .Prompt("Netmask (0 to disable)")
                .Default(static () => RuleValue.From("0xffffff00"));

            NetutilsDhcpdDnsip = this.Config<Hex>("NETUTILS_DHCPD_DNSIP")
                .Prompt("DNS (0 to disable)")
                .Default(static () => RuleValue.From("0x08080808"));

            NetutilsDhcpdOffertime = this.Config<int>("NETUTILS_DHCPD_OFFERTIME")
                .Prompt("Offer time (seconds)")
                .Default(3600)
                .Help("Default: 1 hour");

            NetutilsDhcpdDeclinetime = this.Config<int>("NETUTILS_DHCPD_DECLINETIME")
                .Prompt("Decline time (seconds)")
                .Default(3600)
                .Help("Default: 1 hour");

            NetutilsDhcpdPriority = this.Config<int>("NETUTILS_DHCPD_PRIORITY")
                .Prompt("DHCPD daemon priority")
                .Default(100);

            NetutilsDhcpdStacksize = this.Config<int>("NETUTILS_DHCPD_STACKSIZE")
                .Prompt("DHCPD daemon priority")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            NetutilsDhcpdSigwakeup = this.Config<int>("NETUTILS_DHCPD_SIGWAKEUP")
                .Prompt("DHCPD wakeup signal number")
                .Default(22);
        }
    }
}
