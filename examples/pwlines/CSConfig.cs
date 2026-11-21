using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Pwlines;

internal sealed class PwlinesMenu : Menu
{
    public Config<Tristate> ExamplesPwlines { get; private set; } = null!;
    public Config<bool> ExamplesPwlinesDefaultColors { get; private set; } = null!;
    public Config<Hex> ExamplesPwlinesBgcolor { get; private set; } = null!;
    public Config<Hex> ExamplesPwlinesColor1 { get; private set; } = null!;
    public Config<Hex> ExamplesPwlinesColor2 { get; private set; } = null!;
    public Config<Hex> ExamplesPwlinesColor3 { get; private set; } = null!;
    public Config<Hex> ExamplesPwlinesBordercolor { get; private set; } = null!;
    public Config<Hex> ExamplesPwlinesFacecolor { get; private set; } = null!;
    public Config<Hex> ExamplesPwlinesLinecolor { get; private set; } = null!;
    public Config<int> ExamplesPwlinesBpp { get; private set; } = null!;
    public Config<int> ExamplesPwlinesLinewidth { get; private set; } = null!;
    public Config<int> ExamplesPwlinesBorderwidth { get; private set; } = null!;
    public Config<int> ExamplesPwlinesRatecontrol { get; private set; } = null!;
    public Config<bool> ExamplesPwlinesVerbose { get; private set; } = null!;
    public Config<string> ExamplesPwlinesProgname { get; private set; } = null!;
    public Config<int> ExamplesPwlinesClientStacksize { get; private set; } = null!;
    public Config<int> ExamplesPwlinesClientPrio { get; private set; } = null!;
    public Config<int> ExamplesPwlinesListenerStacksize { get; private set; } = null!;
    public Config<int> ExamplesPwlinesListenerPrio { get; private set; } = null!;

    internal PwlinesMenu()
    {
        if (Symbols.Nx.Value)
        {
            ExamplesPwlines = this.Config<Tristate>("EXAMPLES_PWLINES")
                .Prompt("NX Per-Window Framebuffer Graphics Example")
                .Default(static () => false)
                .Help("Enable the NX per-window framebuffer example");
            if (Symbols.ExamplesPwlines.Raw)
            {
                Symbols.Boardctl.Value = true;
                Symbols.NxRambacked.Value = true;
            }
        }

        if (Symbols.ExamplesPwlines.Raw)
        {
            ExamplesPwlinesDefaultColors = this.Config<bool>("EXAMPLES_PWLINES_DEFAULT_COLORS")
                .Prompt("Use Default Colors")
                .Default(true);

            if (!ExamplesPwlinesDefaultColors.Value)
            {
                ExamplesPwlinesBgcolor = this.Config<Hex>("EXAMPLES_PWLINES_BGCOLOR")
                    .Prompt("Background Color")
                    .Help("The color of the background.  Default depends on config EXAMPLES_PWLINES_BPP.");

                ExamplesPwlinesColor1 = this.Config<Hex>("EXAMPLES_PWLINES_COLOR1")
                    .Prompt("Color of Window 1")
                    .Help("The color of window 1. Default depends on config EXAMPLES_PWLINES_BPP.");

                ExamplesPwlinesColor2 = this.Config<Hex>("EXAMPLES_PWLINES_COLOR2")
                    .Prompt("Color of Window 2")
                    .Help("The color of window 2. Default depends on config EXAMPLES_PWLINES_BPP.");

                ExamplesPwlinesColor3 = this.Config<Hex>("EXAMPLES_PWLINES_COLOR3")
                    .Prompt("Color of Window 3")
                    .Help("The color of window 3. Default depends on config EXAMPLES_PWLINES_BPP.");

                ExamplesPwlinesBordercolor = this.Config<Hex>("EXAMPLES_PWLINES_BORDERCOLOR")
                    .Prompt("Circle border Color")
                    .Help("The color of the circular border drawn in the window.  Default depends\non EXAMPLES_PWLINES_BPP.");

                ExamplesPwlinesFacecolor = this.Config<Hex>("EXAMPLES_PWLINES_FACECOLOR")
                    .Prompt("Circle face Color")
                    .Help("The color of the circular region filled in the window. Default depends\non EXAMPLES_PWLINES_BPP.");

                ExamplesPwlinesLinecolor = this.Config<Hex>("EXAMPLES_PWLINES_LINECOLOR")
                    .Prompt("Line Color")
                    .Help("The color of the central lines drawn in the window.  Default depends\non EXAMPLES_PWLINES_BPP.");
            }

            ExamplesPwlinesBpp = this.Config<int>("EXAMPLES_PWLINES_BPP")
                .Prompt("Bits-Per-Pixel")
                .Default(32)
                .Help("Pixels per pixel to use.  Valid options include 2, 4, 8, 16, 24,\nand 32.  Default is 32.");

            ExamplesPwlinesLinewidth = this.Config<int>("EXAMPLES_PWLINES_LINEWIDTH")
                .Prompt("Line Width")
                .Default(8)
                .Help("Selects the width of the lines in pixels (default: 16)");

            ExamplesPwlinesBorderwidth = this.Config<int>("EXAMPLES_PWLINES_BORDERWIDTH")
                .Prompt("Border Width")
                .Default(8)
                .Help("The width of the circular border drawn in the background window. (default: 16).");

            ExamplesPwlinesRatecontrol = this.Config<int>("EXAMPLES_PWLINES_RATECONTROL")
                .Prompt("Frame rate control")
                .Default(100)
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("1000"))
                .Help("This is the inter-frame period in milliseconds that is used to\ncontrol the framerate.  A value of zero will disable frame controls\nand the rendering will occur as fast as is possible.\n\nIf you run this example with high frame rates, it becomes unstable.\nThis is probably a bug in the example:  It may not be accounting\nfor for some asynchronous behaviors.");

            ExamplesPwlinesVerbose = this.Config<bool>("EXAMPLES_PWLINES_VERBOSE")
                .Prompt("Verbose output")
                .Default(false);

            this.Comment("Tasking options");

            ExamplesPwlinesProgname = this.Config<string>("EXAMPLES_PWLINES_PROGNAME")
                .Prompt("Program name")
                .Default("pwlines")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesPwlinesClientStacksize = this.Config<int>("EXAMPLES_PWLINES_CLIENT_STACKSIZE")
                .Prompt("Example Main Stack Size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The stacksize to use when starting the example main().\nDefault 2048");

            ExamplesPwlinesClientPrio = this.Config<int>("EXAMPLES_PWLINES_CLIENT_PRIO")
                .Prompt("Client Priority")
                .Default(90)
                .Help("The priority to use when staring the example main().  This priority\nshould be lower than both the listener and server priorities (See\nCONFIG_NXSTART_SERVERPRIO).  Default: 90");

            ExamplesPwlinesListenerStacksize = this.Config<int>("EXAMPLES_PWLINES_LISTENER_STACKSIZE")
                .Prompt("Listener Stack Size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The stacksize to use when creating the NX server.  Default 2048");

            ExamplesPwlinesListenerPrio = this.Config<int>("EXAMPLES_PWLINES_LISTENER_PRIO")
                .Prompt("Listener Priority")
                .Default(100)
                .Help("The priority of the event listener thread.  This priority should be\nabove the client priority but below the server priority (See\nCONFIG_NXSTART_SERVERPRIO).  Default 100.");
        }
    }
}
