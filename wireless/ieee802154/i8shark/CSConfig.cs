using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Wireless.Ieee802154.I8shark;

internal sealed class I8sharkMenu : Menu
{
    public Config<Tristate> Ieee802154I8shark { get; private set; } = null!;
    public Config<int> Ieee802154I8sharkDaemonPriority { get; private set; } = null!;
    public Config<int> Ieee802154I8sharkDaemonStacksize { get; private set; } = null!;
    public Config<string> Ieee802154I8sharkDevpath { get; private set; } = null!;
    public Config<Hex> Ieee802154I8sharkHostIpaddr { get; private set; } = null!;
    public Config<bool> Ieee802154I8sharkSuppressFcs { get; private set; } = null!;
    public Config<bool> Ieee802154I8sharkXbeeApphdr { get; private set; } = null!;

    internal I8sharkMenu()
    {
        if (Symbols.Ieee802154Macdev.Value && Symbols.NetUdp.Value && Symbols.NetIpv4.Value)
        {
            Ieee802154I8shark = this.Config<Tristate>("IEEE802154_I8SHARK")
                .Prompt("IEEE 802.15.4 Wireshark adapter")
                .Default(static () => false);
            if (Symbols.Ieee802154I8shark.Raw)
            {
                Symbols.Ieee802154Libutils.Value = true;
                Symbols.Ieee802154Libmac.Value = true;
            }
        }

        if (Symbols.Ieee802154I8shark.Raw)
        {
            Ieee802154I8sharkDaemonPriority = this.Config<int>("IEEE802154_I8SHARK_DAEMON_PRIORITY")
                .Prompt("i8shark task priority")
                .Default(100);

            Ieee802154I8sharkDaemonStacksize = this.Config<int>("IEEE802154_I8SHARK_DAEMON_STACKSIZE")
                .Prompt("i8shark stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            Ieee802154I8sharkDevpath = this.Config<string>("IEEE802154_I8SHARK_DEVPATH")
                .Prompt("MAC char driver path")
                .Default("/dev/ieee0")
                .Help("The default path to MAC character driver. Default: /dev/ieee0");

            Ieee802154I8sharkHostIpaddr = this.Config<Hex>("IEEE802154_I8SHARK_HOST_IPADDR")
                .Prompt("Host IP address where Wireshark is running")
                .Default(static () => RuleValue.From("0x0a000001"));

            Ieee802154I8sharkSuppressFcs = this.Config<bool>("IEEE802154_I8SHARK_SUPPRESS_FCS")
                .Prompt("Suppress passing FCS to Wireshark")
                .Default(false)
                .Help("The current Wireshark disector does not continue processing a frame, aka\n6LoWPAN processing, if the FCS is incorrect. Furthermore, the FCS length\nin the disector is hard-coded to be 2 bytes. Some PHY implement different\nlength FCS. However, Wireshark will ignore the FCS checking if an FCS is\nnot provided. This option intentionally excludes the last n bytes of the\nframe where n is the FCS length of the current radio settings.");

            Ieee802154I8sharkXbeeApphdr = this.Config<bool>("IEEE802154_I8SHARK_XBEE_APPHDR")
                .Prompt("XBee App Header compensation")
                .Default(false)
                .Help("XBee radios use an optional \"application header\" to support duplicate\nframe detection. Wireshark does not know about this header and it causes\npackets not to be recognized appropriately (6LoWPAN etc.). This option\nblindly chops the first 2 bytes of payload from all incoming frames to\nremove the header. This option can only be used when sniffing XBee-only\nnetworks, as any frames not containing the application header will have\n2 arbitrary bytes removed from it.");
        }
    }
}
