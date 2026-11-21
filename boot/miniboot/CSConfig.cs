using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Boot.Miniboot;

internal sealed class MinibootMenu : Menu
{
    public Config<bool> BootMiniboot { get; private set; } = null!;
    public Config<string> MinibootSlotPath { get; private set; } = null!;
    public Config<Hex> MinibootHeaderSize { get; private set; } = null!;

    internal MinibootMenu()
    {
        BootMiniboot = this.Config<bool>("BOOT_MINIBOOT", isMenu: true)
            .Prompt("Minimal bootloader")
            .Default(false)
            .Help("Enable support for the minimal NuttX based bootloader.");
        if (Symbols.BootMiniboot.Value)
        {
            Symbols.BoardctlBootImage.Value = true;
        }

        if (BootMiniboot.Value)
        {
            MinibootSlotPath = this.Config<string>("MINIBOOT_SLOT_PATH")
                .Prompt("Application firmware image slot path")
                .Default("/dev/ota0")
                .Help("The path to the application firmware image slot character\ndevice driver.\nDefault: /dev/ota0");

            MinibootHeaderSize = this.Config<Hex>("MINIBOOT_HEADER_SIZE")
                .Prompt("Application firmware image header size")
                .Default(static () => RuleValue.From("0x200"));
        }
    }
}
