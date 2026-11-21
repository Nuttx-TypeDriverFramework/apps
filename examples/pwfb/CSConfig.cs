using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Pwfb;

internal sealed class PwfbMenu : Menu
{
    public Config<Tristate> ExamplesPwfb { get; private set; } = null!;
    public Config<int> ExamplesPwfbNwindows { get; private set; } = null!;
    public Config<bool> ExamplesPwfbDefaultColors { get; private set; } = null!;
    public Config<Hex> ExamplesPwfbBgcolor { get; private set; } = null!;
    public Config<Hex> ExamplesPwfbColor1 { get; private set; } = null!;
    public Config<Hex> ExamplesPwfbColor2 { get; private set; } = null!;
    public Config<Hex> ExamplesPwfbColor3 { get; private set; } = null!;
    public Config<Hex> ExamplesPwfbTbcolor { get; private set; } = null!;
    public Config<Hex> ExamplesPwfbFontcolor { get; private set; } = null!;
    public Config<bool> ExamplesPwfbDefaultFont { get; private set; } = null!;
    public Config<int> ExamplesPwfbFontid { get; private set; } = null!;
    public Config<int> ExamplesPwfbBpp { get; private set; } = null!;
    public Config<int> ExamplesPwfbRatecontrol { get; private set; } = null!;
    public Config<bool> ExamplesPwfbVerbose { get; private set; } = null!;
    public Config<string> ExamplesPwfbProgname { get; private set; } = null!;
    public Config<int> ExamplesPwfbClientStacksize { get; private set; } = null!;
    public Config<int> ExamplesPwfbClientPrio { get; private set; } = null!;
    public Config<int> ExamplesPwfbListenerStacksize { get; private set; } = null!;
    public Config<int> ExamplesPwfbListenerPrio { get; private set; } = null!;

    internal PwfbMenu()
    {
        if (Symbols.Nx.Value)
        {
            ExamplesPwfb = this.Config<Tristate>("EXAMPLES_PWFB")
                .Prompt("NX Per-Window Framebuffer Text Example")
                .Default(static () => false)
                .Help("Enable the NX per-window framebuffer example\n\nWARNING:  Verbose graphics debug output interferes with this\ntest because it introduces some weird timing.  The test probably\nshould use nx_synchronize() to keep syncrhonization even with the\nadded delays.");
            if (Symbols.ExamplesPwfb.Raw)
            {
                Symbols.Boardctl.Value = true;
                Symbols.NxRambacked.Value = true;
            }
        }

        if (Symbols.ExamplesPwfb.Raw)
        {
            ExamplesPwfbNwindows = this.Config<int>("EXAMPLES_PWFB_NWINDOWS")
                .Prompt("Number of Windows")
                .Default(3)
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("3"), when: static () => Symbols.NxSwcursor.Value)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("3"), when: static () => !Symbols.NxSwcursor.Value);

            ExamplesPwfbDefaultColors = this.Config<bool>("EXAMPLES_PWFB_DEFAULT_COLORS")
                .Prompt("Use Default Colors")
                .Default(true);

            if (!ExamplesPwfbDefaultColors.Value)
            {
                ExamplesPwfbBgcolor = this.Config<Hex>("EXAMPLES_PWFB_BGCOLOR")
                    .Prompt("Background Color")
                    .Help("The color of the background.  Default depends on config EXAMPLES_PWFB_BPP.");

                ExamplesPwfbColor1 = this.Config<Hex>("EXAMPLES_PWFB_COLOR1")
                    .Prompt("Color of Window 1")
                    .Help("The color of window 1. Default depends on config EXAMPLES_PWFB_BPP.");

                ExamplesPwfbColor2 = this.Config<Hex>("EXAMPLES_PWFB_COLOR2")
                    .Prompt("Color of Window 2")
                    .Help("The color of window 2. Default depends on config EXAMPLES_PWFB_BPP.");

                ExamplesPwfbColor3 = this.Config<Hex>("EXAMPLES_PWFB_COLOR3")
                    .Prompt("Color of Window 3")
                    .Help("The color of window 3. Default depends on config EXAMPLES_PWFB_BPP.");

                ExamplesPwfbTbcolor = this.Config<Hex>("EXAMPLES_PWFB_TBCOLOR")
                    .Prompt("Toolbar Color")
                    .Help("The color of the toolbar. Default depends on config EXAMPLES_PWFB_BPP.");

                ExamplesPwfbFontcolor = this.Config<Hex>("EXAMPLES_PWFB_FONTCOLOR")
                    .Prompt("Font Color")
                    .Help("The color of the fonts. Default depends on config EXAMPLES_PWFB_BPP.");
            }

            ExamplesPwfbDefaultFont = this.Config<bool>("EXAMPLES_PWFB_DEFAULT_FONT")
                .Prompt("Use Default Font")
                .Default(true);

            if (!ExamplesPwfbDefaultFont.Value)
            {
                ExamplesPwfbFontid = this.Config<int>("EXAMPLES_PWFB_FONTID")
                    .Prompt("Font ID")
                    .Help("Selects the font (see font ID numbers in include/nuttx/nx/nxfonts.h)");
            }

            ExamplesPwfbBpp = this.Config<int>("EXAMPLES_PWFB_BPP")
                .Prompt("Bits-Per-Pixel")
                .Default(32)
                .Help("Pixels per pixel to use.  Valid options include 2, 4, 8, 16, 24,\nand 32.  Default is 32.");

            ExamplesPwfbRatecontrol = this.Config<int>("EXAMPLES_PWFB_RATECONTROL")
                .Prompt("Frame rate control")
                .Default(100)
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("1000"))
                .Help("This is the inter-frame period in milliseconds that is used to\ncontrol the framerate.  A value of zero will disable frame controls\nand the rendering will occur as fast as is possible.\n\nIf you run this example with high frame rates, it becomes unstable.\nThis is probably a bug in the example:  It may not be accounting\nfor for some asynchronous behaviors.");

            ExamplesPwfbVerbose = this.Config<bool>("EXAMPLES_PWFB_VERBOSE")
                .Prompt("Verbose output")
                .Default(false);

            this.Comment("Tasking options");

            ExamplesPwfbProgname = this.Config<string>("EXAMPLES_PWFB_PROGNAME")
                .Prompt("Program name")
                .Default("pwfb")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesPwfbClientStacksize = this.Config<int>("EXAMPLES_PWFB_CLIENT_STACKSIZE")
                .Prompt("Example Main Stack Size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The stacksize to use when starting the example main().\nDefault 2048");

            ExamplesPwfbClientPrio = this.Config<int>("EXAMPLES_PWFB_CLIENT_PRIO")
                .Prompt("Client Priority")
                .Default(90)
                .Help("The priority to use when staring the example main().  This priority\nshould be lower than both the listener and server priorities (See\nCONFIG_NXSTART_SERVERPRIO).  Default: 90");

            ExamplesPwfbListenerStacksize = this.Config<int>("EXAMPLES_PWFB_LISTENER_STACKSIZE")
                .Prompt("Listener Stack Size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The stacksize to use when creating the NX server.  Default 2048");

            ExamplesPwfbListenerPrio = this.Config<int>("EXAMPLES_PWFB_LISTENER_PRIO")
                .Prompt("Listener Priority")
                .Default(100)
                .Help("The priority of the event listener thread.  This priority should be\nabove the client priority but below the server priority (See\nCONFIG_NXSTART_SERVERPRIO).  Default 100.");
        }
    }
}
