using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Nxterm;

internal sealed class NxtermMenu : Menu
{
    public Config<Tristate> ExamplesNxterm { get; private set; } = null!;
    public Config<string> ExamplesNxtermProgname { get; private set; } = null!;
    public Config<int> ExamplesNxtermPriority { get; private set; } = null!;
    public Config<int> ExamplesNxtermStacksize { get; private set; } = null!;
    public Config<int> ExamplesNxtermListenerprio { get; private set; } = null!;
    public Config<int> ExamplesNxtermClientprio { get; private set; } = null!;
    public Config<int> ExamplesNxtermServerprio { get; private set; } = null!;
    public Config<int> ExamplesNxtermBpp { get; private set; } = null!;
    public Config<Hex> ExamplesNxtermBgcolor { get; private set; } = null!;
    public Config<Hex> ExamplesNxtermWcolor { get; private set; } = null!;
    public Config<int> ExamplesNxtermToolbarHeight { get; private set; } = null!;
    public Config<Hex> ExamplesNxtermTbcolor { get; private set; } = null!;
    public Config<int> ExamplesNxtermFontid { get; private set; } = null!;
    public Config<Hex> ExamplesNxtermFontcolor { get; private set; } = null!;

    internal NxtermMenu()
    {
        if (Symbols.Nxterm.Value)
        {
            ExamplesNxterm = this.Config<Tristate>("EXAMPLES_NXTERM")
                .Prompt("NxTerm example")
                .Default(static () => false)
                .Help("Enable the NxTerm example");
            if (Symbols.ExamplesNxterm.Raw)
            {
                Symbols.Boardctl.Value = true;
            }
        }

        if (Symbols.ExamplesNxterm.Raw)
        {
            ExamplesNxtermProgname = this.Config<string>("EXAMPLES_NXTERM_PROGNAME")
                .Prompt("Program name")
                .Default("nxterm")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesNxtermPriority = this.Config<int>("EXAMPLES_NXTERM_PRIORITY")
                .Prompt("NxTerm task priority")
                .Default(100);

            ExamplesNxtermStacksize = this.Config<int>("EXAMPLES_NXTERM_STACKSIZE")
                .Prompt("NxTerm stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesNxtermListenerprio = this.Config<int>("EXAMPLES_NXTERM_LISTENERPRIO")
                .Prompt("Listener priority")
                .Default(100);

            ExamplesNxtermClientprio = this.Config<int>("EXAMPLES_NXTERM_CLIENTPRIO")
                .Prompt("Client priority")
                .Default(100);

            ExamplesNxtermServerprio = this.Config<int>("EXAMPLES_NXTERM_SERVERPRIO")
                .Prompt("Server priority")
                .Default(120);

            ExamplesNxtermBpp = this.Config<int>("EXAMPLES_NXTERM_BPP")
                .Prompt("Pixel width")
                .Default(16)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("32"))
                .Help("The only valid selections are 1, 2, 4, 8, 16, and 32.  The\ncorresponding NX disable selection (e.g., CONFIG_NX_DISABLE_16BPP),\nmust not be set.");

            ExamplesNxtermBgcolor = this.Config<Hex>("EXAMPLES_NXTERM_BGCOLOR")
                .Prompt("Background color")
                .Default(static () => RuleValue.From("0x2211"));

            ExamplesNxtermWcolor = this.Config<Hex>("EXAMPLES_NXTERM_WCOLOR")
                .Prompt("Window color")
                .Default(static () => RuleValue.From("0xcf1f"));

            ExamplesNxtermToolbarHeight = this.Config<int>("EXAMPLES_NXTERM_TOOLBAR_HEIGHT")
                .Prompt("Toolbar height")
                .Default(16);

            ExamplesNxtermTbcolor = this.Config<Hex>("EXAMPLES_NXTERM_TBCOLOR")
                .Prompt("Toolbar color")
                .Default(static () => RuleValue.From("0xbdf7"));

            ExamplesNxtermFontid = this.Config<int>("EXAMPLES_NXTERM_FONTID")
                .Prompt("Font ID")
                .Default(16);

            ExamplesNxtermFontcolor = this.Config<Hex>("EXAMPLES_NXTERM_FONTCOLOR")
                .Prompt("Font color")
                .Default(static () => RuleValue.From("0x0000"));
        }
    }
}
