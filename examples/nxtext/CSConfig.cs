using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Nxtext;

internal sealed class NxtextMenu : Menu
{
    public Config<Tristate> ExamplesNxtext { get; private set; } = null!;
    public Config<int> ExamplesNxtextBpp { get; private set; } = null!;
    public Config<int> ExamplesNxtextBmcache { get; private set; } = null!;
    public Config<int> ExamplesNxtextGlcache { get; private set; } = null!;
    public Config<int> ExamplesNxtextLinespacing { get; private set; } = null!;
    public Config<bool> ExamplesNxtextDefaultColors { get; private set; } = null!;
    public Config<Hex> ExamplesNxtextBgcolor { get; private set; } = null!;
    public Config<Hex> ExamplesNxtextBgfontcolor { get; private set; } = null!;
    public Config<Hex> ExamplesNxtextPucolor { get; private set; } = null!;
    public Config<Hex> ExamplesNxtextPufontcolor { get; private set; } = null!;
    public Config<bool> ExamplesNxtextDefaultFont { get; private set; } = null!;
    public Config<int> ExamplesNxtextBgfontid { get; private set; } = null!;
    public Config<int> ExamplesNxtextPufontid { get; private set; } = null!;
    public Config<int> ExamplesNxtextStacksize { get; private set; } = null!;
    public Config<int> ExamplesNxtextListenerprio { get; private set; } = null!;
    public Config<int> ExamplesNxtextClientprio { get; private set; } = null!;

    internal NxtextMenu()
    {
        if (Symbols.Nx.Value)
        {
            ExamplesNxtext = this.Config<Tristate>("EXAMPLES_NXTEXT")
                .Prompt("NX graphics text example")
                .Default(static () => false)
                .Help("Enable the NX graphics text example");
        }

        if (Symbols.ExamplesNxtext.Raw)
        {
            this.Comment("Basic Configuration of the example");

            ExamplesNxtextBpp = this.Config<int>("EXAMPLES_NXTEXT_BPP")
                .Prompt("Bits-Per-Pixel")
                .Default(32)
                .Help("Pixels per pixel to use.  Valid options include 2, 4, 8, 16, 24,\nand 32.  Default is 32.");

            ExamplesNxtextBmcache = this.Config<int>("EXAMPLES_NXTEXT_BMCACHE")
                .Prompt("Character cache size")
                .Default(128)
                .Help("Size of the character cache.");

            ExamplesNxtextGlcache = this.Config<int>("EXAMPLES_NXTEXT_GLCACHE")
                .Prompt("Glyph cache size")
                .Default(16)
                .Help("Size of the glyph cache.");

            ExamplesNxtextLinespacing = this.Config<int>("EXAMPLES_NXTEXT_LINESPACING")
                .Prompt("Line spacing")
                .Default(2)
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("4"))
                .Help("The vertical distance between lines is the sum of (1) the vertical\nbounding box dimension of the font, and (2) this additional line\nspace.  This value may be zero, but not negative.");

            this.Comment("Example Color Configuration");

            ExamplesNxtextDefaultColors = this.Config<bool>("EXAMPLES_NXTEXT_DEFAULT_COLORS")
                .Prompt("Use Default Colors")
                .Default(true);

            if (!ExamplesNxtextDefaultColors.Value)
            {
                ExamplesNxtextBgcolor = this.Config<Hex>("EXAMPLES_NXTEXT_BGCOLOR")
                    .Prompt("Background color")
                    .Default(static () => RuleValue.From("0x0"))
                    .Help("The color of the background.  Default depends on config\nEXAMPLES_NXTEXT_BPP.");

                ExamplesNxtextBgfontcolor = this.Config<Hex>("EXAMPLES_NXTEXT_BGFONTCOLOR")
                    .Prompt("Background font color")
                    .Default(static () => RuleValue.From("0x0"))
                    .Help("The color of the fonts used in the background window. Default\ndepends on config EXAMPLES_NXTEXT_BPP.");

                ExamplesNxtextPucolor = this.Config<Hex>("EXAMPLES_NXTEXT_PUCOLOR")
                    .Prompt("Pop-up color")
                    .Default(static () => RuleValue.From("0x0"))
                    .Help("The color of the pop-up window.  Default depends on config\nEXAMPLES_NXTEXT_BPP.");

                ExamplesNxtextPufontcolor = this.Config<Hex>("EXAMPLES_NXTEXT_PUFONTCOLOR")
                    .Prompt("Pop-up font color")
                    .Default(static () => RuleValue.From("0x0"))
                    .Help("The color of the fonts used in the pop-up window. Default\ndepends on config EXAMPLES_NXTEXT_BPP.");
            }

            this.Comment("Example Font Configuration");

            ExamplesNxtextDefaultFont = this.Config<bool>("EXAMPLES_NXTEXT_DEFAULT_FONT")
                .Prompt("Use Default Font")
                .Default(true);

            if (!ExamplesNxtextDefaultFont.Value)
            {
                ExamplesNxtextBgfontid = this.Config<int>("EXAMPLES_NXTEXT_BGFONTID")
                    .Prompt("Background font ID")
                    .Default(0)
                    .Help("Selects the font used in the background window (see font ID numbers\nin include/nuttx/nx/nxfonts.h)");

                ExamplesNxtextPufontid = this.Config<int>("EXAMPLES_NXTEXT_PUFONTID")
                    .Prompt("Pop-up font ID")
                    .Default(0)
                    .Help("Selects the font used in the pop-up window (see font ID numbers\nin include/nuttx/nx/nxfonts.h)");
            }

            this.Comment("NX Server Options");

            ExamplesNxtextStacksize = this.Config<int>("EXAMPLES_NXTEXT_STACKSIZE")
                .Prompt("Listener Stack Size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The stacksize to use when starting the NX listener.  Default 2048");

            ExamplesNxtextListenerprio = this.Config<int>("EXAMPLES_NXTEXT_LISTENERPRIO")
                .Prompt("Listener Priority")
                .Default(80)
                .Help("The priority of the event listener thread. Default 100.");

            ExamplesNxtextClientprio = this.Config<int>("EXAMPLES_NXTEXT_CLIENTPRIO")
                .Prompt("Client Priority")
                .Default(100)
                .Help("The client priority.  Default: 100");
        }
    }
}
