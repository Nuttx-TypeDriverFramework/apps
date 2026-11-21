using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Dhcpd;

internal sealed class DhcpdMenu : Menu
{
    public Config<Tristate> ExamplesDhcpd { get; private set; } = null!;
    public Config<bool> ExamplesDhcpdNomac { get; private set; } = null!;

    internal DhcpdMenu()
    {
        ExamplesDhcpd = this.Config<Tristate>("EXAMPLES_DHCPD")
            .Prompt("DHCP server example")
            .Default(static () => false)
            .Help("Enable the DHCP server example");

        if (Symbols.ExamplesDhcpd.Raw)
        {
            ExamplesDhcpdNomac = this.Config<bool>("EXAMPLES_DHCPD_NOMAC")
                .Prompt("Use Canned MAC Address")
                .Default(false);
        }
    }
}
