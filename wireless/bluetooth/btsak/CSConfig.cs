using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Wireless.Bluetooth.Btsak;

internal sealed class BtsakMenu : Menu
{
    public Config<Tristate> Btsak { get; private set; } = null!;
    public Config<string> BtsakProgname { get; private set; } = null!;
    public Config<int> BtsakPriority { get; private set; } = null!;
    public Config<int> BtsakStacksize { get; private set; } = null!;
    public Config<int> BtsakDefaultPort { get; private set; } = null!;

    internal BtsakMenu()
    {
        if (Symbols.WirelessBluetoothHost.Value)
        {
            Btsak = this.Config<Tristate>("BTSAK")
                .Prompt("Bluetooth Swiss Army Knife")
                .Default(static () => false)
                .Help("Enable the Bluetooth Swiss Army Knife");
        }

        if (Symbols.Btsak.Raw)
        {
            BtsakProgname = this.Config<string>("BTSAK_PROGNAME")
                .Prompt("Program name")
                .Default("bt")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            BtsakPriority = this.Config<int>("BTSAK_PRIORITY")
                .Prompt("btsak task priority")
                .Default(100);

            BtsakStacksize = this.Config<int>("BTSAK_STACKSIZE")
                .Prompt("btsak stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            if (Symbols.Net6Lowpan.Value && !Symbols.NetBluetooth.Value)
            {
                BtsakDefaultPort = this.Config<int>("BTSAK_DEFAULT_PORT")
                    .Prompt("Default Port")
                    .Default(61616)
                    .Help("The default port to be used for commands when using btsak through a\nPv6 network interface (ex. wpan0). Port is 61616 because 6LoWPAN has\nspecial compression for port 61616-61631");
            }
        }
    }
}
