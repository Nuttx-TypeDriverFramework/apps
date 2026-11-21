using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Thttpd;

internal sealed class ThttpdMenu : Menu
{
    public Config<Tristate> ExamplesThttpd { get; private set; } = null!;
    public Config<bool> ExamplesThttpdNomac { get; private set; } = null!;
    public Config<Hex> ExamplesThttpdDripaddr { get; private set; } = null!;
    public Config<Hex> ExamplesThttpdNetmask { get; private set; } = null!;

    internal ThttpdMenu()
    {
        if (Symbols.FsRomfs.Value && Symbols.BuildFlat.Value)
        {
            ExamplesThttpd = this.Config<Tristate>("EXAMPLES_THTTPD")
                .Prompt("THTTPD web server example")
                .Default(static () => false)
                .Help("Enable the THTTPD web server example");
        }

        if (Symbols.ExamplesThttpd.Raw)
        {
            ExamplesThttpdNomac = this.Config<bool>("EXAMPLES_THTTPD_NOMAC")
                .Prompt("Use Canned MAC Address")
                .Default(false)
                .Help("May be defined to use a hard-coded, software assigned MAC of\n00:0e:de:ad:be:ef");

            ExamplesThttpdDripaddr = this.Config<Hex>("EXAMPLES_THTTPD_DRIPADDR")
                .Prompt("Default Router IP address (Gateway)")
                .Default(static () => RuleValue.From("0x0a000001"));

            ExamplesThttpdNetmask = this.Config<Hex>("EXAMPLES_THTTPD_NETMASK")
                .Prompt("Network Mask")
                .Default(static () => RuleValue.From("0xffffff00"));
        }
    }
}
