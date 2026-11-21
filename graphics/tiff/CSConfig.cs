using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Tiff;

internal sealed class TiffMenu : Menu
{
    public Config<bool> Tiff { get; private set; } = null!;

    internal TiffMenu()
    {
        Tiff = this.Config<bool>("TIFF")
            .Prompt("TIFF file generation library")
            .Default(false)
            .Help("Enable support for the TIFF file generation program.");

        if (Tiff.Value)
        {
        }
    }
}
