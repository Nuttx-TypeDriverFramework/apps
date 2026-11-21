using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Nx;

internal sealed class NxMenu : Menu
{
    public Config<Tristate> ExamplesNx { get; private set; } = null!;
    public Config<bool> ExamplesNxDefaultColors { get; private set; } = null!;
    public Config<Hex> ExamplesNxBgcolor { get; private set; } = null!;
    public Config<Hex> ExamplesNxColor1 { get; private set; } = null!;
    public Config<Hex> ExamplesNxColor2 { get; private set; } = null!;
    public Config<Hex> ExamplesNxTbcolor { get; private set; } = null!;
    public Config<Hex> ExamplesNxFontcolor { get; private set; } = null!;
    public Config<bool> ExamplesNxDefaultFont { get; private set; } = null!;
    public Config<int> ExamplesNxFontid { get; private set; } = null!;
    public Config<int> ExamplesNxBpp { get; private set; } = null!;
    public Config<bool> ExamplesNxRawwindows { get; private set; } = null!;
    public Config<int> ExamplesNxToolbarHeight { get; private set; } = null!;
    public Config<int> ExamplesNxStacksize { get; private set; } = null!;
    public Config<int> ExamplesNxClientprio { get; private set; } = null!;
    public Config<int> ExamplesNxServerprio { get; private set; } = null!;
    public Config<int> ExamplesNxListenerprio { get; private set; } = null!;

    internal NxMenu()
    {
        if (Symbols.Nx.Value)
        {
            ExamplesNx = this.Config<Tristate>("EXAMPLES_NX")
                .Prompt("NX graphics example")
                .Default(static () => false)
                .Help("Enable the NX graphics example");
            if (Symbols.ExamplesNx.Raw)
            {
                Symbols.Boardctl.Value = true;
            }
        }

        if (Symbols.ExamplesNx.Raw)
        {
            ExamplesNxDefaultColors = this.Config<bool>("EXAMPLES_NX_DEFAULT_COLORS")
                .Prompt("Use Default Colors")
                .Default(true);

            if (!ExamplesNxDefaultColors.Value)
            {
                ExamplesNxBgcolor = this.Config<Hex>("EXAMPLES_NX_BGCOLOR")
                    .Prompt("Background Color")
                    .Help("The color of the background.  Default depends on config EXAMPLES_NX_BPP.");

                ExamplesNxColor1 = this.Config<Hex>("EXAMPLES_NX_COLOR1")
                    .Prompt("Color of Window 1")
                    .Help("The color of window 1. Default depends on config EXAMPLES_NX_BPP.");

                ExamplesNxColor2 = this.Config<Hex>("EXAMPLES_NX_COLOR2")
                    .Prompt("Color of Window 2")
                    .Help("The color of window 2. Default depends on config EXAMPLES_NX_BPP.");

                ExamplesNxTbcolor = this.Config<Hex>("EXAMPLES_NX_TBCOLOR")
                    .Prompt("Toolbar Color")
                    .Help("The color of the toolbar. Default depends on config EXAMPLES_NX_BPP.");

                ExamplesNxFontcolor = this.Config<Hex>("EXAMPLES_NX_FONTCOLOR")
                    .Prompt("Font Color")
                    .Help("The color of the fonts. Default depends on config EXAMPLES_NX_BPP.");
            }

            ExamplesNxDefaultFont = this.Config<bool>("EXAMPLES_NX_DEFAULT_FONT")
                .Prompt("Use Default Font")
                .Default(true);

            if (!ExamplesNxDefaultFont.Value)
            {
                ExamplesNxFontid = this.Config<int>("EXAMPLES_NX_FONTID")
                    .Prompt("Font ID")
                    .Help("Selects the font (see font ID numbers in include/nuttx/nx/nxfonts.h)");
            }

            ExamplesNxBpp = this.Config<int>("EXAMPLES_NX_BPP")
                .Prompt("Bits-Per-Pixel")
                .Default(32)
                .Help("Pixels per pixel to use.  Valid options include 2, 4, 8, 16, 24,\nand 32.  Default is 32.");

            ExamplesNxRawwindows = this.Config<bool>("EXAMPLES_NX_RAWWINDOWS")
                .Prompt("Use Raw Windows")
                .Default(false)
                .Help("Use raw windows;  Default is to use pretty, framed NXTK windows with\ntoolbars.");

            if (!ExamplesNxRawwindows.Value)
            {
                ExamplesNxToolbarHeight = this.Config<int>("EXAMPLES_NX_TOOLBAR_HEIGHT")
                    .Prompt("Tool bar height")
                    .Default(16)
                    .Help("The height of the toolbar in the NXTK framed windows");
            }

            this.Comment("NX Server Options");

            ExamplesNxStacksize = this.Config<int>("EXAMPLES_NX_STACKSIZE")
                .Prompt("NX Server Stack Size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The stacksize to use when creating the NX server.  Default 2048");

            ExamplesNxClientprio = this.Config<int>("EXAMPLES_NX_CLIENTPRIO")
                .Prompt("Client Priority")
                .Default(100)
                .Help("The client priority.  Default: 100");

            ExamplesNxServerprio = this.Config<int>("EXAMPLES_NX_SERVERPRIO")
                .Prompt("Server Priority")
                .Default(120)
                .Help("The server priority.  Default: 120");

            ExamplesNxListenerprio = this.Config<int>("EXAMPLES_NX_LISTENERPRIO")
                .Prompt("Listener Priority")
                .Default(80)
                .Help("The priority of the event listener thread. Default 80.");
        }
    }
}
