using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Dhcp6c;

internal sealed class Dhcp6cMenu : Menu
{
    public Config<bool> NetutilsDhcp6c { get; private set; } = null!;
    public Config<int> NetutilsDhcp6cRequestTimeout { get; private set; } = null!;

    internal Dhcp6cMenu()
    {
        if (Symbols.NetIpv6.Value)
        {
            if (Symbols.NetUdp.Value && Symbols.NetUdpChecksums.Value)
            {
                NetutilsDhcp6c = this.Config<bool>("NETUTILS_DHCP6C")
                    .Prompt("DHCPv6 client")
                    .Default(false);
            }
        }

        if (NetutilsDhcp6c.Value)
        {
            NetutilsDhcp6cRequestTimeout = this.Config<int>("NETUTILS_DHCP6C_REQUEST_TIMEOUT")
                .Prompt("Default single request timeout in second")
                .Default(6);
        }
    }
}
