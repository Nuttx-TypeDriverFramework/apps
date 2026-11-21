using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Wireless.Ieee802154.I8sak;

internal sealed class I8sakMenu : Menu
{
    public Config<Tristate> Ieee802154I8sak { get; private set; } = null!;
    public Config<string> Ieee802154I8sakProgname { get; private set; } = null!;
    public Config<int> Ieee802154I8sakPriority { get; private set; } = null!;
    public Config<int> Ieee802154I8sakStacksize { get; private set; } = null!;
    public Config<int> Ieee802154I8sakDefaultPort { get; private set; } = null!;

    internal I8sakMenu()
    {
        Ieee802154I8sak = this.Config<Tristate>("IEEE802154_I8SAK")
            .Prompt("IEEE 802.15.4 Swiss Army Knife")
            .Default(static () => false)
            .Help("Enable the IEEE 802.15.4 Swiss Army Knife");
        if (Symbols.Ieee802154I8sak.Raw)
        {
            Symbols.Ieee802154Libutils.Value = true;
            Symbols.Ieee802154Libmac.Value = true;
        }

        if (Symbols.Ieee802154I8sak.Raw)
        {
            Ieee802154I8sakProgname = this.Config<string>("IEEE802154_I8SAK_PROGNAME")
                .Prompt("Program name")
                .Default("i8")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            Ieee802154I8sakPriority = this.Config<int>("IEEE802154_I8SAK_PRIORITY")
                .Prompt("i8sak task priority")
                .Default(100);

            Ieee802154I8sakStacksize = this.Config<int>("IEEE802154_I8SAK_STACKSIZE")
                .Prompt("i8sak stack size")
                .Default(4096);

            if (Symbols.Net6Lowpan.Value)
            {
                Ieee802154I8sakDefaultPort = this.Config<int>("IEEE802154_I8SAK_DEFAULT_PORT")
                    .Prompt("Default Port")
                    .Default(61616)
                    .Help("The default port to be used for blaster/tx/sniffer commands when using\ni8sak through a network interface (ex. wpan0). Port is 61616 because\n6LoWPAN has special compression for port 61616-61631");
            }
        }
    }
}
