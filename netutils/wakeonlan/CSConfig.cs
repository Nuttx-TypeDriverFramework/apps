using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Wakeonlan;

internal sealed class WakeonlanMenu : Menu
{
    public Config<bool> NetutilsWakeonlan { get; private set; } = null!;
    public Config<string> NetutilsWakeonlanProgname { get; private set; } = null!;
    public Config<int> NetutilsWakeonlanPriority { get; private set; } = null!;
    public Config<int> NetutilsWakeonlanStacksize { get; private set; } = null!;

    internal WakeonlanMenu()
    {
        if (Symbols.NetUdp.Value && Symbols.NetSockopts.Value)
        {
            NetutilsWakeonlan = this.Config<bool>("NETUTILS_WAKEONLAN")
                .Prompt("WakeOnLAN support")
                .Default(false)
                .Help("Enable the wake on LAN command \"wol\".  This command\nsends a WakeOnLAN magic packet to target MAC address.");
        }

        if (NetutilsWakeonlan.Value)
        {
            NetutilsWakeonlanProgname = this.Config<string>("NETUTILS_WAKEONLAN_PROGNAME")
                .Prompt("Program name")
                .Default("wol")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            NetutilsWakeonlanPriority = this.Config<int>("NETUTILS_WAKEONLAN_PRIORITY")
                .Prompt("WakeOnLAN task priority")
                .Default(100);

            NetutilsWakeonlanStacksize = this.Config<int>("NETUTILS_WAKEONLAN_STACKSIZE")
                .Prompt("WakeOnLAN stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
