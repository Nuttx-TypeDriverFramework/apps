using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Dhcpc;

internal sealed class DhcpcMenu : Menu
{
    public Config<Tristate> SystemDhcpcRenew { get; private set; } = null!;
    public Config<string> DhcpcRenewProgname { get; private set; } = null!;
    public Config<int> DhcpcRenewPriority { get; private set; } = null!;
    public Config<int> DhcpcRenewStacksize { get; private set; } = null!;

    internal DhcpcMenu()
    {
        if (Symbols.NetUdp.Value)
        {
            SystemDhcpcRenew = this.Config<Tristate>("SYSTEM_DHCPC_RENEW")
                .Prompt("DHCP Address Renewal")
                .Default(static () => false)
                .Help("Enable the DHCP client 'renew' command");
            if (Symbols.SystemDhcpcRenew.Raw)
            {
                Symbols.NetutilsDhcpc.Value = true;
            }
        }

        if (Symbols.SystemDhcpcRenew.Raw)
        {
            DhcpcRenewProgname = this.Config<string>("DHCPC_RENEW_PROGNAME")
                .Prompt("Program name")
                .Default("renew")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            DhcpcRenewPriority = this.Config<int>("DHCPC_RENEW_PRIORITY")
                .Prompt("DHCPC task priority")
                .Default(100);

            DhcpcRenewStacksize = this.Config<int>("DHCPC_RENEW_STACKSIZE")
                .Prompt("DHCPC stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
