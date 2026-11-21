using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Canutils.Canlib;

internal sealed class CanlibMenu : Menu
{
    public Config<bool> CanutilsCanlib { get; private set; } = null!;

    internal CanlibMenu()
    {
        if (Symbols.Can.Value)
        {
            CanutilsCanlib = this.Config<bool>("CANUTILS_CANLIB")
                .Prompt("CAN utility library")
                .Default(false)
                .Help("Enable the CAN utility library");
        }

        if (CanutilsCanlib.Value)
        {
        }
    }
}
