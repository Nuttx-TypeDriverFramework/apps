using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Canutils.Libobd2;

internal sealed class Libobd2Menu : Menu
{
    public Config<bool> CanutilsLibobd2 { get; private set; } = null!;
    public Config<bool> Libobd2Multiframe { get; private set; } = null!;

    internal Libobd2Menu()
    {
        if (Symbols.Can.Value)
        {
            CanutilsLibobd2 = this.Config<bool>("CANUTILS_LIBOBD2")
                .Prompt("OBD-II Library")
                .Default(false)
                .Help("Enable the OBD-II Library");
        }

        if (CanutilsLibobd2.Value)
        {
            Libobd2Multiframe = this.Config<bool>("LIBOBD2_MULTIFRAME")
                .Prompt("Enable to Multi-Frame support (increases 4KB RAM)")
                .Default(false)
                .Help("Enable the support for multi-frames of the OBD-II protocol.\nIn the multi-frame mode the ECU can send frame up to 4096 bytes.");
        }
    }
}
