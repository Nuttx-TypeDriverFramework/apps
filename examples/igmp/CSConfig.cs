using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Igmp;

internal sealed class IgmpMenu : Menu
{
    public Config<Tristate> ExamplesIgmp { get; private set; } = null!;
    public Config<Hex> ExamplesIgmpIpaddr { get; private set; } = null!;
    public Config<Hex> ExamplesIgmpDripaddr { get; private set; } = null!;
    public Config<Hex> ExamplesIgmpGrpaddr { get; private set; } = null!;
    public Config<Hex> ExamplesIgmpNetmask { get; private set; } = null!;

    internal IgmpMenu()
    {
        ExamplesIgmp = this.Config<Tristate>("EXAMPLES_IGMP")
            .Prompt("IGMP example")
            .Default(static () => false)
            .Help("Enable the IGMP example");

        if (Symbols.ExamplesIgmp.Raw)
        {
            ExamplesIgmpIpaddr = this.Config<Hex>("EXAMPLES_IGMP_IPADDR")
                .Prompt("Target IP address")
                .Default(static () => RuleValue.From("0xc0a80a10"));

            ExamplesIgmpDripaddr = this.Config<Hex>("EXAMPLES_IGMP_DRIPADDR")
                .Prompt("Default Router IP address (Gateway)")
                .Default(static () => RuleValue.From("0xc0a80aFA"));

            ExamplesIgmpGrpaddr = this.Config<Hex>("EXAMPLES_IGMP_GRPADDR")
                .Prompt("Group address")
                .Default(static () => RuleValue.From("0xE0000181"));

            ExamplesIgmpNetmask = this.Config<Hex>("EXAMPLES_IGMP_NETMASK")
                .Prompt("Network Mask")
                .Default(static () => RuleValue.From("0xffffff00"));
        }
    }
}
