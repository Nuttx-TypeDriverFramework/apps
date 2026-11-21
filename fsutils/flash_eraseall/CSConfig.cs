using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Fsutils.FlashEraseall;

internal sealed class FlashEraseallMenu : Menu
{
    public Config<bool> FsutilsFlashEraseall { get; private set; } = null!;

    internal FlashEraseallMenu()
    {
        if (Symbols.Mtd.Value)
        {
            FsutilsFlashEraseall = this.Config<bool>("FSUTILS_FLASH_ERASEALL")
                .Prompt("flash_eraseall() function")
                .Default(false)
                .Help("Enables support for the callable flash_eraseall() function that can\nbe used to erase all FLASH backing up a block device driver.");
        }

        if (FsutilsFlashEraseall.Value)
        {
        }
    }
}
