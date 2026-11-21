using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Wireless.Iwpan;

internal sealed class IwpanMenu : Menu
{
    public Config<Tristate> WirelessIwpan { get; private set; } = null!;
    public Config<string> WirelessIwpanProgname { get; private set; } = null!;
    public Config<int> WirelessIwpanStacksize { get; private set; } = null!;
    public Config<int> WirelessIwpanPriority { get; private set; } = null!;

    internal IwpanMenu()
    {
        if (Symbols.Net.Value && Symbols.DriversWireless.Value)
        {
            WirelessIwpan = this.Config<Tristate>("WIRELESS_IWPAN", isMenu: true)
                .Prompt("IEEE 802.15.4 Command Line Tool")
                .Default(static () => false)
                .Help("IWPAN is a tool similar to wapi and inspired by iwpan on Linux that can\nbe used to manage 802.15.4 PAN.");
            if (Symbols.WirelessIwpan.Raw)
            {
                Symbols.Ieee802154Libmac.Value = true;
                Symbols.Ieee802154Libutils.Value = true;
            }
        }

        if (Symbols.WirelessIwpan.Raw)
        {
            WirelessIwpanProgname = this.Config<string>("WIRELESS_IWPAN_PROGNAME")
                .Prompt("Program Name")
                .Default("iwpan")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            WirelessIwpanStacksize = this.Config<int>("WIRELESS_IWPAN_STACKSIZE")
                .Prompt("Stack Size (bytes)")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            WirelessIwpanPriority = this.Config<int>("WIRELESS_IWPAN_PRIORITY")
                .Prompt("Command Priority")
                .Default(100);
        }
    }
}
