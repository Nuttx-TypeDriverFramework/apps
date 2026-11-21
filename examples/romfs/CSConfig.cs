using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Romfs;

internal sealed class RomfsMenu : Menu
{
    public Config<Tristate> ExamplesRomfs { get; private set; } = null!;
    public Config<int> ExamplesRomfsRamdevno { get; private set; } = null!;

    internal RomfsMenu()
    {
        if (Symbols.FsRomfs.Value && Symbols.BuildFlat.Value && Symbols.BoardctlRomdisk.Value)
        {
            ExamplesRomfs = this.Config<Tristate>("EXAMPLES_ROMFS")
                .Prompt("ROMFS example")
                .Default(static () => false)
                .Help("Enable the ROMFS example");
        }

        if (Symbols.ExamplesRomfs.Raw)
        {
            ExamplesRomfsRamdevno = this.Config<int>("EXAMPLES_ROMFS_RAMDEVNO")
                .Prompt("ROMFS example ramdevno")
                .Default(10)
                .Help("Custom RAMDisk number");
        }
    }
}
