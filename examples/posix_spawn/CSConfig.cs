using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.PosixSpawn;

internal sealed class PosixSpawnMenu : Menu
{
    public Config<Tristate> ExamplesPosixspawn { get; private set; } = null!;
    public Config<int> ExamplesPosixspawnDevminor { get; private set; } = null!;
    public Config<string> ExamplesPosixspawnDevpath { get; private set; } = null!;

    internal PosixSpawnMenu()
    {
        if (!Symbols.BinfmtDisable.Value)
        {
            if (!Symbols.DisableMountpoint.Value)
            {
                if (Symbols.Boardctl.Value)
                {
                    if (Symbols.BoardctlAppSymtab.Value)
                    {
                        if (Symbols.Elf.Value)
                        {
                            if (Symbols.FsRomfs.Value)
                            {
                                ExamplesPosixspawn = this.Config<Tristate>("EXAMPLES_POSIXSPAWN")
                                    .Prompt("posix_spawn Unit Test")
                                    .Default(static () => false)
                                    .Help("Enable the posix_spawn() unit test");
                            }
                        }
                    }
                }
            }
        }

        if (Symbols.ExamplesPosixspawn.Raw)
        {
            ExamplesPosixspawnDevminor = this.Config<int>("EXAMPLES_POSIXSPAWN_DEVMINOR")
                .Prompt("ROMFS Minor Device Number")
                .Default(0)
                .Help("The minor device number of the ROMFS block. For example, the N in /dev/ramN.\nUsed for registering the RAM block driver that will hold the ROMFS file system\ncontaining the ELF executables to be tested.  Default: 0");

            ExamplesPosixspawnDevpath = this.Config<string>("EXAMPLES_POSIXSPAWN_DEVPATH")
                .Prompt("ROMFS Devie Path")
                .Default("/dev/ram0")
                .Help("The path to the ROMFS block driver device.  This must match EXAMPLES_POSIXSPAWN_DEVMINOR.\nUsed for registering the RAM block driver that will hold the ROMFS file system\ncontaining the ELF executables to be tested.  Default: \"/dev/ram0\"");
        }
    }
}
