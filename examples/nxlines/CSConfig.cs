using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Nxlines;

internal sealed class NxlinesMenu : Menu
{
    public Config<Tristate> ExamplesNxlines { get; private set; } = null!;
    public Config<string> ExamplesNxlinesProgname { get; private set; } = null!;
    public Config<int> ExamplesNxlinesPriority { get; private set; } = null!;
    public Config<int> ExamplesNxlinesStacksize { get; private set; } = null!;
    public Config<bool> ExamplesNxlinesDefaultColors { get; private set; } = null!;
    public Config<Hex> ExamplesNxlinesBgcolor { get; private set; } = null!;
    public Config<int> ExamplesNxlinesLinewidth { get; private set; } = null!;
    public Config<Hex> ExamplesNxlinesLinecolor { get; private set; } = null!;
    public Config<int> ExamplesNxlinesBorderwidth { get; private set; } = null!;
    public Config<Hex> ExamplesNxlinesBordercolor { get; private set; } = null!;
    public Config<Hex> ExamplesNxlinesCirclecolor { get; private set; } = null!;
    public Config<int> ExamplesNxlinesBpp { get; private set; } = null!;
    public Config<int> ExamplesNxlinesListenerStacksize { get; private set; } = null!;
    public Config<int> ExamplesNxlinesClientprio { get; private set; } = null!;
    public Config<int> ExamplesNxlinesServerprio { get; private set; } = null!;
    public Config<int> ExamplesNxlinesListenerprio { get; private set; } = null!;

    internal NxlinesMenu()
    {
        if (Symbols.Nx.Value)
        {
            ExamplesNxlines = this.Config<Tristate>("EXAMPLES_NXLINES")
                .Prompt("NX graphics lines example")
                .Default(static () => false)
                .Help("Enable the X graphics lines example");
            if (Symbols.ExamplesNxlines.Raw)
            {
                Symbols.Boardctl.Value = true;
            }
        }

        if (Symbols.ExamplesNxlines.Raw)
        {
            ExamplesNxlinesProgname = this.Config<string>("EXAMPLES_NXLINES_PROGNAME")
                .Prompt("NX lines program name")
                .Default("nxlines")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesNxlinesPriority = this.Config<int>("EXAMPLES_NXLINES_PRIORITY")
                .Prompt("NX lines task priority")
                .Default(100);

            ExamplesNxlinesStacksize = this.Config<int>("EXAMPLES_NXLINES_STACKSIZE")
                .Prompt("NX lines stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesNxlinesDefaultColors = this.Config<bool>("EXAMPLES_NXLINES_DEFAULT_COLORS")
                .Prompt("Use default colors")
                .Default(true)
                .Help("Select this option to let the NXLINES example pick the colors.  Otherwise,\nyou may select the exact colors to use in hex format.");

            if (!ExamplesNxlinesDefaultColors.Value)
            {
                ExamplesNxlinesBgcolor = this.Config<Hex>("EXAMPLES_NXLINES_BGCOLOR")
                    .Prompt("Background Color")
                    .Default(static () => RuleValue.From("0x00"))
                    .Help("The color of the background.  Default depends on EXAMPLES_NXLINES_BPP.");
            }

            ExamplesNxlinesLinewidth = this.Config<int>("EXAMPLES_NXLINES_LINEWIDTH")
                .Prompt("Line Width")
                .Default(16)
                .Help("Selects the width of the lines in pixels (default: 16)");

            if (!ExamplesNxlinesDefaultColors.Value)
            {
                ExamplesNxlinesLinecolor = this.Config<Hex>("EXAMPLES_NXLINES_LINECOLOR")
                    .Prompt("Line Color")
                    .Default(static () => RuleValue.From("0x00"))
                    .Help("The color of the central lines drawn in the background window. Default\ndepends on EXAMPLES_NXLINES_BPP (there really is no meaningful default).");
            }

            ExamplesNxlinesBorderwidth = this.Config<int>("EXAMPLES_NXLINES_BORDERWIDTH")
                .Prompt("Border Width")
                .Default(16)
                .Help("The width of the circular border drawn in the background window. (default: 16).");

            if (!ExamplesNxlinesDefaultColors.Value)
            {
                ExamplesNxlinesBordercolor = this.Config<Hex>("EXAMPLES_NXLINES_BORDERCOLOR")
                    .Prompt("Border Color")
                    .Default(static () => RuleValue.From("0x00"))
                    .Help("The color of the circular border drawn in the background window. Default\ndepends on EXAMPLES_NXLINES_BPP (there really is no meaningful default).");
            }

            if (!ExamplesNxlinesDefaultColors.Value)
            {
                ExamplesNxlinesCirclecolor = this.Config<Hex>("EXAMPLES_NXLINES_CIRCLECOLOR")
                    .Prompt("Circle Color")
                    .Default(static () => RuleValue.From("0x00"))
                    .Help("The color of the circular region filled in the background window. Default\ndepends on EXAMPLES_NXLINES_BPP (there really is no meaningful default).");
            }

            ExamplesNxlinesBpp = this.Config<int>("EXAMPLES_NXLINES_BPP")
                .Prompt("Bits Per Pixel")
                .Default(8)
                .Help("Pixels per pixel to use.  Valid options include 2, 4, 8, 16, 24, and 32.\nDefault is 16.");

            this.Comment("NX Server Options");

            ExamplesNxlinesListenerStacksize = this.Config<int>("EXAMPLES_NXLINES_LISTENER_STACKSIZE")
                .Prompt("NX Server/Listener Stack Size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The stacksize to use when creating the NX server.  Default 2048");

            ExamplesNxlinesClientprio = this.Config<int>("EXAMPLES_NXLINES_CLIENTPRIO")
                .Prompt("Client Priority")
                .Default(100)
                .Help("The client priority.  Default: 100");

            ExamplesNxlinesServerprio = this.Config<int>("EXAMPLES_NXLINES_SERVERPRIO")
                .Prompt("Server Priority")
                .Default(120)
                .Help("The server priority.  Default: 120");

            ExamplesNxlinesListenerprio = this.Config<int>("EXAMPLES_NXLINES_LISTENERPRIO")
                .Prompt("Listener Priority")
                .Default(80)
                .Help("The priority of the event listener thread. Default 80.");
        }
    }
}
