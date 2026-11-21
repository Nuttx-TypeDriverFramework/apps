using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Nxhello;

internal sealed class NxhelloMenu : Menu
{
    public Config<Tristate> ExamplesNxhello { get; private set; } = null!;
    public Config<string> ExamplesNxhelloProgname { get; private set; } = null!;
    public Config<int> ExamplesNxhelloPriority { get; private set; } = null!;
    public Config<int> ExamplesNxhelloStacksize { get; private set; } = null!;
    public Config<int> ExamplesNxhelloBpp { get; private set; } = null!;
    public Config<bool> ExamplesNxhelloDefaultColors { get; private set; } = null!;
    public Config<Hex> ExamplesNxhelloBgcolor { get; private set; } = null!;
    public Config<Hex> ExamplesNxhelloFontcolor { get; private set; } = null!;
    public Config<bool> ExamplesNxhelloDefaultFont { get; private set; } = null!;
    public Config<int> ExamplesNxhelloFontid { get; private set; } = null!;
    public Config<int> ExamplesNxhelloListenerStacksize { get; private set; } = null!;
    public Config<int> ExamplesNxhelloClientprio { get; private set; } = null!;
    public Config<int> ExamplesNxhelloServerprio { get; private set; } = null!;
    public Config<int> ExamplesNxhelloListenerprio { get; private set; } = null!;

    internal NxhelloMenu()
    {
        if (Symbols.Nx.Value)
        {
            ExamplesNxhello = this.Config<Tristate>("EXAMPLES_NXHELLO")
                .Prompt("NX graphics \"Hello, World!\" example")
                .Default(static () => false)
                .Help("Enable the NX graphics \\\"Hello, World!\\\" example");
            if (Symbols.ExamplesNxhello.Raw)
            {
                Symbols.Boardctl.Value = true;
            }
        }

        if (Symbols.ExamplesNxhello.Raw)
        {
            ExamplesNxhelloProgname = this.Config<string>("EXAMPLES_NXHELLO_PROGNAME")
                .Prompt("NX Hello Program name")
                .Default("nxhello")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesNxhelloPriority = this.Config<int>("EXAMPLES_NXHELLO_PRIORITY")
                .Prompt("NX Hello task priority")
                .Default(100);

            ExamplesNxhelloStacksize = this.Config<int>("EXAMPLES_NXHELLO_STACKSIZE")
                .Prompt("NX Hello stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesNxhelloBpp = this.Config<int>("EXAMPLES_NXHELLO_BPP")
                .Prompt("Bits-Per-Pixel")
                .Default(32)
                .Help("Pixels per pixel to use.  Valid options include 1, 2, 4, 8, 16, 24,\nand 32.  Default is 32.");

            this.Comment("Example Color Configuration");

            ExamplesNxhelloDefaultColors = this.Config<bool>("EXAMPLES_NXHELLO_DEFAULT_COLORS")
                .Prompt("Use Default Colors")
                .Default(true);

            if (!ExamplesNxhelloDefaultColors.Value)
            {
                ExamplesNxhelloBgcolor = this.Config<Hex>("EXAMPLES_NXHELLO_BGCOLOR")
                    .Prompt("Background color")
                    .Default(static () => RuleValue.From("0x0"))
                    .Help("The color of the background.  Default depends on config\nEXAMPLES_NXHELLO_BPP.");

                ExamplesNxhelloFontcolor = this.Config<Hex>("EXAMPLES_NXHELLO_FONTCOLOR")
                    .Prompt("Background font color")
                    .Default(static () => RuleValue.From("0x0"))
                    .Help("The color of the fonts used in the background window. Default\ndepends on config EXAMPLES_NXHELLO_BPP.");
            }

            this.Comment("Example Font Configuration");

            ExamplesNxhelloDefaultFont = this.Config<bool>("EXAMPLES_NXHELLO_DEFAULT_FONT")
                .Prompt("Use Default Font")
                .Default(true);

            if (!ExamplesNxhelloDefaultFont.Value)
            {
                ExamplesNxhelloFontid = this.Config<int>("EXAMPLES_NXHELLO_FONTID")
                    .Prompt("Background font ID")
                    .Default(0)
                    .Help("Selects the font used in the background window (see font ID numbers\nin include/nuttx/nx/nxfonts.h)");
            }

            this.Comment("NX Server Options");

            ExamplesNxhelloListenerStacksize = this.Config<int>("EXAMPLES_NXHELLO_LISTENER_STACKSIZE")
                .Prompt("NX Server/Listener Stack Size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The stacksize to use when creating the NX server.  Default 2048");

            ExamplesNxhelloClientprio = this.Config<int>("EXAMPLES_NXHELLO_CLIENTPRIO")
                .Prompt("Client Priority")
                .Default(100)
                .Help("The client priority.  Default: 100");

            ExamplesNxhelloServerprio = this.Config<int>("EXAMPLES_NXHELLO_SERVERPRIO")
                .Prompt("Server Priority")
                .Default(120)
                .Help("The server priority.  Default: 120");

            ExamplesNxhelloListenerprio = this.Config<int>("EXAMPLES_NXHELLO_LISTENERPRIO")
                .Prompt("Listener Priority")
                .Default(80)
                .Help("The priority of the event listener thread. Default 80.");
        }
    }
}
