using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Dhcp6c;

internal sealed class Dhcp6cMenu : Menu
{
    public Config<Tristate> SystemDhcpcRenew6 { get; private set; } = null!;
    public Config<string> DhcpcRenew6Progname { get; private set; } = null!;
    public Config<int> DhcpcRenew6Priority { get; private set; } = null!;
    public Config<int> DhcpcRenew6Stacksize { get; private set; } = null!;

    internal Dhcp6cMenu()
    {
        if (Symbols.NetUdp.Value && Symbols.NetIpv6.Value && Symbols.NetIcmpv6Autoconf.Value)
        {
            SystemDhcpcRenew6 = this.Config<Tristate>("SYSTEM_DHCPC_RENEW6")
                .Prompt("DHCP IPv6 Address Renewal")
                .Default(static () => false)
                .Help("Enable the DHCP client 'renew6' command");
            if (Symbols.SystemDhcpcRenew6.Raw)
            {
                Symbols.NetutilsDhcp6c.Value = true;
            }
        }

        if (Symbols.SystemDhcpcRenew6.Raw)
        {
            DhcpcRenew6Progname = this.Config<string>("DHCPC_RENEW6_PROGNAME")
                .Prompt("Program dhcpv6 name")
                .Default("renew6")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            DhcpcRenew6Priority = this.Config<int>("DHCPC_RENEW6_PRIORITY")
                .Prompt("DHCPC6 task priority")
                .Default(100);

            DhcpcRenew6Stacksize = this.Config<int>("DHCPC_RENEW6_STACKSIZE")
                .Prompt("DHCPC6 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
