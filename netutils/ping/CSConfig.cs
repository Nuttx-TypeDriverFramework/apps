using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Ping;

internal sealed class PingMenu : Menu
{
    public Config<bool> NetutilsPing { get; private set; } = null!;
    public Config<bool> NetutilsPing6 { get; private set; } = null!;

    internal PingMenu()
    {
        if (Symbols.NetIcmp.Value)
        {
            NetutilsPing = this.Config<bool>("NETUTILS_PING")
                .Prompt("ICMP ping support")
                .Default(false)
                .Help("Build in support for a IPv4 ping command.  This command ping will\nsend the ICMP ECHO_REQUEST and wait for the ICMP ECHO_RESPONSE from\nthe remote peer.");
        }

        if (Symbols.NetIcmpv6.Value)
        {
            NetutilsPing6 = this.Config<bool>("NETUTILS_PING6")
                .Prompt("ICMPv6 ping support")
                .Default(false)
                .Help("Build in support for a IPv6 ping command.  This command ping will\nsend the ICMPv6 ECHO_REQUEST and wait for the ICMPv6 ECHO_RESPONSE\nfrom the remote peer.");
        }
    }
}
