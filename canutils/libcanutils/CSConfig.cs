using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Canutils.Libcanutils;

internal sealed class LibcanutilsMenu : Menu
{
    public Config<bool> CanutilsLibcanutils { get; private set; } = null!;

    internal LibcanutilsMenu()
    {
        if (Symbols.NetCan.Value && Symbols.AllowBsdComponents.Value)
        {
            CanutilsLibcanutils = this.Config<bool>("CANUTILS_LIBCANUTILS")
                .Prompt("CAN-utils support library")
                .Default(false)
                .Help("Enable the CAN-utils support library ported from\nhttps://github.com/linux-can/can-utils");
        }

        if (CanutilsLibcanutils.Value)
        {
        }
    }
}
