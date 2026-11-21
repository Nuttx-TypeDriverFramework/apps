using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Pdcurs34;

internal sealed class Pdcurs34Menu : Menu
{
    public Config<bool> GraphicsPdcurses { get; private set; } = null!;

    internal Pdcurs34Menu()
    {
        GraphicsPdcurses = this.Config<bool>("GRAPHICS_PDCURSES", isMenu: true)
            .Prompt("pdcurses Text User Interface (TUI)")
            .Default(false)
            .Help("Enable support for the pdcurses Text User Interface (TUI) library.");
        if (Symbols.GraphicsPdcurses.Value)
        {
            Symbols.Nxfonts.Value = true;
            Symbols.NxfontsPackedmsfirst.Value = true;
            if (Symbols.Lcd.Value)
            {
                Symbols.LcdPackedmsfirst.Value = true;
            }
        }

        if (GraphicsPdcurses.Value)
        {
            this.Include<global::Nuttx.ConfigDescriptions.Apps.Graphics.Pdcurs34.Pdcurses.PdcursesMenu>();

            this.Include<global::Nuttx.ConfigDescriptions.Apps.Graphics.Pdcurs34.Nuttx.NuttxMenu>();
        }
    }
}
