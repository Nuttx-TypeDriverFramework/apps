using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Fbcon;

internal sealed class FbconMenu : Menu
{
    public enum ExamplesFbconBppSelection { BppNxDefault, CustomBpp }
    public enum ExamplesFbconCustomBpp { Value1bpp, Value2bpp, Value4bpp, Value8bpp, Value16bpp, Value24bpp, Value32bpp }
    public enum ExamplesFbconFont { DefaultFont, CustomFontid }
    public Config<Tristate> ExamplesFbcon { get; private set; } = null!;
    public Config<bool> ExamplesFbconPipeStdout { get; private set; } = null!;
    public Config<bool> ExamplesFbconPipeStderr { get; private set; } = null!;
    public Config<bool> ExamplesFbconPipeStdin { get; private set; } = null!;
    public Config<string> ExamplesFbconDefFb { get; private set; } = null!;
    public Choice<ExamplesFbconBppSelection> SelectedExamplesFbconBppSelection { get; private set; } = null!;
    public Choice<ExamplesFbconCustomBpp> SelectedExamplesFbconCustomBpp { get; private set; } = null!;
    public Config<bool> ExamplesFbconShowWelcome { get; private set; } = null!;
    public Config<bool> ExamplesFbconDefaultColors { get; private set; } = null!;
    public Config<Hex> ExamplesFbconBgcolor { get; private set; } = null!;
    public Config<Hex> ExamplesFbconFcolor { get; private set; } = null!;
    public Config<int> ExamplesFbconLinespacing { get; private set; } = null!;
    public Config<bool> ExamplesFbconNowrap { get; private set; } = null!;
    public Choice<ExamplesFbconFont> SelectedExamplesFbconFont { get; private set; } = null!;
    public Config<int> ExamplesFbconFontid { get; private set; } = null!;
    public Config<int> ExamplesFbconCursorchar { get; private set; } = null!;
    public Config<bool> ExamplesFbconVt100Decode { get; private set; } = null!;
    public Config<string> ExamplesFbconSpawnTask { get; private set; } = null!;
    public Config<int> ExamplesFbconStacksize { get; private set; } = null!;
    public Config<int> ExamplesFbconPriority { get; private set; } = null!;
    public Config<int> ExamplesFbconGlcache { get; private set; } = null!;

    internal FbconMenu()
    {
        ExamplesFbcon = this.Config<Tristate>("EXAMPLES_FBCON")
            .Prompt("Framebuffer console example")
            .Default(static () => false)
            .Help("Enable the Framebuffer console example.\nThis example allows STDOUT and/or STDERR to be redirected and displayed\non a framebuffer character device.\n\nA chosen builtin app can be spawned - such as \"nsh\" - to create a\nconsole and, if required, STDIN can be intercepted to allow input\ncharacters to be interpreted and pre-processed before passing them\non to the spawned app.\n\nRelies on and uses NX and NXFONTS");

        if (Symbols.ExamplesFbcon.Raw)
        {
            this.Comment("Console STDIN and/or STDOUT setup");

            ExamplesFbconPipeStdout = this.Config<bool>("EXAMPLES_FBCON_PIPE_STDOUT")
                .Prompt("Pipe stdout to this console")
                .Default(true);

            ExamplesFbconPipeStderr = this.Config<bool>("EXAMPLES_FBCON_PIPE_STDERR")
                .Prompt("Pipe stderr to this console")
                .Default(true);

            ExamplesFbconPipeStdin = this.Config<bool>("EXAMPLES_FBCON_PIPE_STDIN")
                .Prompt("Pipe stdin via this console")
                .Default(true)
                .Help("This is usually needed if the spawned App is \"nsh\" as we need to\nintercept input characters in some cases");

            this.Comment("Console Framebuffer setup");

            ExamplesFbconDefFb = this.Config<string>("EXAMPLES_FBCON_DEF_FB")
                .Prompt("Default framebuffer driver")
                .Default("/dev/fb0")
                .Help("Default framebuffer drivers.  This selection can be overridden from\nthe command line.");

            this.Comment("BPP setup");

            SelectedExamplesFbconBppSelection = this.Choice<ExamplesFbconBppSelection>("EXAMPLES_FBCON_BPP_SELECTION", choice =>
            {
                choice.Prompt("BPP Configuration");
                choice.Default(ExamplesFbconBppSelection.BppNxDefault);

                choice.Option(ExamplesFbconBppSelection.BppNxDefault, "EXAMPLES_FBCON_BPP_NX_DEFAULT", "Use smallest BPP as enabled via NXFONTS setup");

                choice.Option(ExamplesFbconBppSelection.CustomBpp, "EXAMPLES_FBCON_CUSTOM_BPP", "Choose custom BPP (must not be disabled in NX)");
            });

            if (SelectedExamplesFbconBppSelection.Is(ExamplesFbconBppSelection.CustomBpp))
            {
                SelectedExamplesFbconCustomBpp = this.Choice<ExamplesFbconCustomBpp>("EXAMPLES_FBCON_CUSTOM_BPP", choice =>
                {
                    choice.Prompt("Custom Font pixel depth (BPP - Bits Per Pixel)");
                    choice.Help("Note: The required BPP must not be disabled via the NXFONT setup");

                    if (!Symbols.NxDisable1Bpp.Value)
                    {
                        choice.Option(ExamplesFbconCustomBpp.Value1bpp, "EXAMPLES_FBCON_1BPP", "1 BPP");
                    }

                    if (!Symbols.NxDisable2Bpp.Value)
                    {
                        choice.Option(ExamplesFbconCustomBpp.Value2bpp, "EXAMPLES_FBCON_2BPP", "2 BPP");
                    }

                    if (!Symbols.NxDisable4Bpp.Value)
                    {
                        choice.Option(ExamplesFbconCustomBpp.Value4bpp, "EXAMPLES_FBCON_4BPP", "4 BPP");
                    }

                    if (!Symbols.NxDisable8Bpp.Value)
                    {
                        choice.Option(ExamplesFbconCustomBpp.Value8bpp, "EXAMPLES_FBCON_8BPP", "8 BPP");
                    }

                    if (!Symbols.NxDisable16Bpp.Value)
                    {
                        choice.Option(ExamplesFbconCustomBpp.Value16bpp, "EXAMPLES_FBCON_16BPP", "16 BPP");
                    }

                    if (!Symbols.NxDisable24Bpp.Value)
                    {
                        choice.Option(ExamplesFbconCustomBpp.Value24bpp, "EXAMPLES_FBCON_24BPP", "24 BPP");
                    }

                    if (!Symbols.NxDisable32Bpp.Value)
                    {
                        choice.Option(ExamplesFbconCustomBpp.Value32bpp, "EXAMPLES_FBCON_32BPP", "32 BPP");
                    }
                });
            }

            this.Comment("Console appearance");

            ExamplesFbconShowWelcome = this.Config<bool>("EXAMPLES_FBCON_SHOW_WELCOME")
                .Prompt("Display welcome messages on stdout and/or stdin")
                .Default(true);

            ExamplesFbconDefaultColors = this.Config<bool>("EXAMPLES_FBCON_DEFAULT_COLORS")
                .Prompt("Use Default Colors (white characters on black background)")
                .Default(true);

            if (!ExamplesFbconDefaultColors.Value)
            {
                ExamplesFbconBgcolor = this.Config<Hex>("EXAMPLES_FBCON_BGCOLOR")
                    .Prompt("Background color")
                    .Default(static () => RuleValue.From("0x0"))
                    .Help("The color of the background.  Default depends on config\nEXAMPLES_FBCON_BPP.");

                ExamplesFbconFcolor = this.Config<Hex>("EXAMPLES_FBCON_FCOLOR")
                    .Prompt("Console font color")
                    .Default(static () => RuleValue.From("0x0"))
                    .Help("The color of the fonts used by the console.");
            }

            ExamplesFbconLinespacing = this.Config<int>("EXAMPLES_FBCON_LINESPACING")
                .Prompt("Line spacing")
                .Default(0)
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("4"))
                .Help("The vertical distance between lines is the sum of (1) the vertical\nbounding box dimension of the font, and (2) this additional line\nspace.  This value may be zero, but not negative.");

            ExamplesFbconNowrap = this.Config<bool>("EXAMPLES_FBCON_NOWRAP")
                .Prompt("No wrap")
                .Default(false)
                .Help("By default, lines will wrap when the test reaches the right hand side\nof the window. This setting can be defining to change this behavior so\nthat the text is simply truncated until a new line is encountered.");

            SelectedExamplesFbconFont = this.Choice<ExamplesFbconFont>("EXAMPLES_FBCON_FONT", choice =>
            {
                choice.Prompt("Font Configuration");
                choice.Default(ExamplesFbconFont.DefaultFont);

                choice.Option(ExamplesFbconFont.DefaultFont, "EXAMPLES_FBCON_DEFAULT_FONT", "Use Default Font");

                choice.Option(ExamplesFbconFont.CustomFontid, "EXAMPLES_FBCON_CUSTOM_FONTID", "Use Custom Font ID");

                if (choice.Is(ExamplesFbconFont.CustomFontid))
                {
                    ExamplesFbconFontid = choice.Config<int>("EXAMPLES_FBCON_FONTID")
                        .Prompt("Custom font ID")
                        .Default(0)
                        .Help("Selects the font used by the console (see font ID numbers\nin include/nuttx/nx/nxfonts.h)");
                }
            });

            ExamplesFbconCursorchar = this.Config<int>("EXAMPLES_FBCON_CURSORCHAR")
                .Prompt("Character code to use as the cursor")
                .Default(95)
                .Help("The bitmap code to use as the cursor.  Default '_' (95)");

            this.Comment("FB Console App Escape code decoding");

            ExamplesFbconVt100Decode = this.Config<bool>("EXAMPLES_FBCON_VT100_DECODE")
                .Prompt("Decode VT100 Escape Codes")
                .Default(true)
                .Help("Decode VT100 ESC codes - only minimal supporting functions");

            this.Comment("FB Console spawn task configuration");

            ExamplesFbconSpawnTask = this.Config<string>("EXAMPLES_FBCON_SPAWN_TASK")
                .Prompt("Built-in application, or task, to spawn after console setup")
                .Default("nsh")
                .Help("The required App must be enabled in the configuration, of course. Its\npriority and stack size will be determined by this example and passed\non during the spawn of the chosen app.");

            this.Comment("FB Console App stack and priority options and glyph cache size");

            ExamplesFbconStacksize = this.Config<int>("EXAMPLES_FBCON_STACKSIZE")
                .Prompt("Stack Size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The stacksize to use when starting the example.");

            ExamplesFbconPriority = this.Config<int>("EXAMPLES_FBCON_PRIORITY")
                .Prompt("Task Priority")
                .Default(100)
                .Help("The priority of the example.");

            ExamplesFbconGlcache = this.Config<int>("EXAMPLES_FBCON_GLCACHE")
                .Prompt("Glyph cache size")
                .Default(94)
                .Help("Size of the glyph cache. Default allows all usual ASCII characters to be cached");
        }
    }
}
