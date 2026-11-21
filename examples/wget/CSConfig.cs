using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Wget;

internal sealed class WgetMenu : Menu
{
    public Config<Tristate> ExamplesWget { get; private set; } = null!;
    public Config<int> ExamplesWgetStacksize { get; private set; } = null!;
    public Config<string> ExamplesWgetUrl { get; private set; } = null!;
    public Config<bool> ExamplesWgetNomac { get; private set; } = null!;
    public Config<Hex> ExamplesWgetIpaddr { get; private set; } = null!;
    public Config<Hex> ExamplesWgetDripaddr { get; private set; } = null!;
    public Config<Hex> ExamplesWgetNetmask { get; private set; } = null!;

    internal WgetMenu()
    {
        if (Symbols.NetTcp.Value)
        {
            ExamplesWget = this.Config<Tristate>("EXAMPLES_WGET")
                .Prompt("wget example")
                .Default(static () => false)
                .Help("Enable the wget example");
        }

        if (Symbols.ExamplesWget.Raw)
        {
            ExamplesWgetStacksize = this.Config<int>("EXAMPLES_WGET_STACKSIZE")
                .Prompt("wget stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("Stack size of \"wget\" command. If you use SSL connection,\nyou should increase this value around 8096.");

            ExamplesWgetUrl = this.Config<string>("EXAMPLES_WGET_URL")
                .Prompt("File URL")
                .Default("")
                .Help("The URL of the file to get");

            if (!Symbols.NshNetinit.Value)
            {
                ExamplesWgetNomac = this.Config<bool>("EXAMPLES_WGET_NOMAC")
                    .Prompt("Use Canned MAC Address")
                    .Default(false);
            }

            ExamplesWgetIpaddr = this.Config<Hex>("EXAMPLES_WGET_IPADDR")
                .Prompt("Target IP address")
                .Default(static () => RuleValue.From("0x0a000002"));

            ExamplesWgetDripaddr = this.Config<Hex>("EXAMPLES_WGET_DRIPADDR")
                .Prompt("Default Router IP address (Gateway)")
                .Default(static () => RuleValue.From("0x0a000001"));

            ExamplesWgetNetmask = this.Config<Hex>("EXAMPLES_WGET_NETMASK")
                .Prompt("Network Mask")
                .Default(static () => RuleValue.From("0xffffff00"));
        }
    }
}
