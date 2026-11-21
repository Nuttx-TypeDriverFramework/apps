using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Webserver;

internal sealed class WebserverMenu : Menu
{
    public Config<Tristate> ExamplesWebserver { get; private set; } = null!;
    public Config<Hex> ExamplesWebserverIpaddr { get; private set; } = null!;
    public Config<Hex> ExamplesWebserverDripaddr { get; private set; } = null!;
    public Config<Hex> ExamplesWebserverNetmask { get; private set; } = null!;
    public Config<bool> ExamplesWebserverDhcpc { get; private set; } = null!;
    public Config<bool> ExamplesWebserverNomac { get; private set; } = null!;

    internal WebserverMenu()
    {
        ExamplesWebserver = this.Config<Tristate>("EXAMPLES_WEBSERVER")
            .Prompt("uIP web server example")
            .Default(static () => false)
            .Help("Enable the uIP web server example");

        if (Symbols.ExamplesWebserver.Raw)
        {
            ExamplesWebserverIpaddr = this.Config<Hex>("EXAMPLES_WEBSERVER_IPADDR")
                .Prompt("Device IP")
                .Default(static () => RuleValue.From("0x0a000002"))
                .Help("This is the IP address of your board.");

            ExamplesWebserverDripaddr = this.Config<Hex>("EXAMPLES_WEBSERVER_DRIPADDR")
                .Prompt("Default Router IP")
                .Default(static () => RuleValue.From("0x0a000001"))
                .Help("This is the IP address of your router/gateway.");

            ExamplesWebserverNetmask = this.Config<Hex>("EXAMPLES_WEBSERVER_NETMASK")
                .Prompt("Network Mask")
                .Default(static () => RuleValue.From("0xffffff00"))
                .Help("This is the network mask to use on this device.");

            ExamplesWebserverDhcpc = this.Config<bool>("EXAMPLES_WEBSERVER_DHCPC")
                .Prompt("Enable DHCPC")
                .Default(false)
                .Help("Enable DHCP client.");

            ExamplesWebserverNomac = this.Config<bool>("EXAMPLES_WEBSERVER_NOMAC")
                .Prompt("No hardware MAC")
                .Default(true)
                .Help("Some devices don't have hardware MAC then we need to define a\nsoftware MAC.");
        }
    }
}
