using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Slcd;

internal sealed class SlcdMenu : Menu
{
    public Config<bool> GraphicsSlcd { get; private set; } = null!;

    internal SlcdMenu()
    {
        if (Symbols.Nx.Value && Symbols.HaveCxx.Value)
        {
            GraphicsSlcd = this.Config<bool>("GRAPHICS_SLCD", isMenu: true)
                .Prompt("Segment LCD Emulaton")
                .Default(false)
                .Help("Enable the CLcd class which implements an NX LCD simulation.");
            if (Symbols.GraphicsSlcd.Value)
            {
                Symbols.Nxwidgets.Value = true;
            }
        }

        if (GraphicsSlcd.Value)
        {
        }
    }
}
