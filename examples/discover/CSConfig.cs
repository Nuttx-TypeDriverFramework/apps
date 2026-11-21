using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Discover;

internal sealed class DiscoverMenu : Menu
{
    public Config<Tristate> ExamplesDiscover { get; private set; } = null!;
    public Config<bool> ExamplesDiscoverDhcpc { get; private set; } = null!;
    public Config<bool> ExamplesDiscoverNomac { get; private set; } = null!;
    public Config<Hex> ExamplesDiscoverIpaddr { get; private set; } = null!;
    public Config<Hex> ExamplesDiscoverDripaddr { get; private set; } = null!;
    public Config<Hex> ExamplesDiscoverNetmask { get; private set; } = null!;

    internal DiscoverMenu()
    {
        if (Symbols.NetUdp.Value)
        {
            ExamplesDiscover = this.Config<Tristate>("EXAMPLES_DISCOVER")
                .Prompt("UDP Discovery Example")
                .Default(static () => false)
                .Help("Enable the netutils/discover utility.  This example initializes and\nstarts the UDP discover daemon. This daemon is useful for\ndiscovering devices in local networks, especially with DHCP\nconfigured devices.  It listens for UDP broadcasts which also can\ninclude a device class so that groups of devices can be discovered.\nIt is also possible to address all classes with a kind of broadcast\ndiscover.");
            if (Symbols.ExamplesDiscover.Raw)
            {
                Symbols.NetutilsDiscover.Value = true;
            }
        }

        if (Symbols.ExamplesDiscover.Raw & (RuleValue)(!Symbols.NshNetinit.Value))
        {
            ExamplesDiscoverDhcpc = this.Config<bool>("EXAMPLES_DISCOVER_DHCPC")
                .Prompt("DHCP Client")
                .Default(false);
            if (Symbols.ExamplesDiscoverDhcpc.Value)
            {
                Symbols.NetutilsDhcpc.Value = true;
                Symbols.NetdbDnsclient.Value = true;
            }
        }

        if (Symbols.ExamplesDiscover.Raw & (RuleValue)(!Symbols.NshNetinit.Value))
        {
            ExamplesDiscoverNomac = this.Config<bool>("EXAMPLES_DISCOVER_NOMAC")
                .Prompt("Use Canned MAC Address")
                .Default(false);
        }

        if (Symbols.ExamplesDiscover.Raw & (RuleValue)(!Symbols.NshNetinit.Value) & (RuleValue)(!ExamplesDiscoverDhcpc.Value))
        {
            ExamplesDiscoverIpaddr = this.Config<Hex>("EXAMPLES_DISCOVER_IPADDR")
                .Prompt("Target IP address")
                .Default(static () => RuleValue.From("0x0a000002"));
        }

        if (Symbols.ExamplesDiscover.Raw & (RuleValue)(!Symbols.NshNetinit.Value))
        {
            ExamplesDiscoverDripaddr = this.Config<Hex>("EXAMPLES_DISCOVER_DRIPADDR")
                .Prompt("Default Router IP address (Gateway)")
                .Default(static () => RuleValue.From("0x0a000001"));
        }

        if (Symbols.ExamplesDiscover.Raw & (RuleValue)(!Symbols.NshNetinit.Value))
        {
            ExamplesDiscoverNetmask = this.Config<Hex>("EXAMPLES_DISCOVER_NETMASK")
                .Prompt("Network Mask")
                .Default(static () => RuleValue.From("0xffffff00"));
        }
    }
}
