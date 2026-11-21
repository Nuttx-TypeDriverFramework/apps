using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.FlashEraseall;

internal sealed class FlashEraseallMenu : Menu
{
    public Config<Tristate> SystemFlashEraseall { get; private set; } = null!;

    internal FlashEraseallMenu()
    {
        if (Symbols.Mtd.Value)
        {
            SystemFlashEraseall = this.Config<Tristate>("SYSTEM_FLASH_ERASEALL")
                .Prompt("FLASH Erase-all Command")
                .Default(static () => false)
                .Help("Enable support for the FLASH eraseall tool.");
            if (Symbols.SystemFlashEraseall.Raw)
            {
                Symbols.FsutilsFlashEraseall.Value = true;
            }
        }

        if (Symbols.SystemFlashEraseall.Raw)
        {
        }
    }
}
