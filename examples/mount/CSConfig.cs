using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Mount;

internal sealed class MountMenu : Menu
{
    public Config<Tristate> ExamplesMount { get; private set; } = null!;
    public Config<bool> ExamplesMountBlockdevice { get; private set; } = null!;
    public Config<string> ExamplesMountDevname { get; private set; } = null!;
    public Config<int> ExamplesMountNsectors { get; private set; } = null!;
    public Config<int> ExamplesMountSectorsize { get; private set; } = null!;
    public Config<int> ExamplesMountRamdevno { get; private set; } = null!;

    internal MountMenu()
    {
        ExamplesMount = this.Config<Tristate>("EXAMPLES_MOUNT")
            .Prompt("File system mount example")
            .Default(static () => false)
            .Help("Enable the file system mount example");
        if (Symbols.ExamplesMount.Raw)
        {
            if (!Symbols.ExamplesMountBlockdevice.Value)
            {
                Symbols.Boardctl.Value = true;
            }
            if (!Symbols.ExamplesMountBlockdevice.Value)
            {
                Symbols.BoardctlMkrd.Value = true;
            }
        }

        if (Symbols.ExamplesMount.Raw)
        {
            ExamplesMountBlockdevice = this.Config<bool>("EXAMPLES_MOUNT_BLOCKDEVICE")
                .Prompt("Use block device")
                .Default(false)
                .Help("Use an existing block device to mount. If EXAMPLES_MOUNT_BLOCKDEVICE\nis not selected, then a RAM disk will be configured for the test.");

            if (ExamplesMountBlockdevice.Value)
            {
                ExamplesMountDevname = this.Config<string>("EXAMPLES_MOUNT_DEVNAME")
                    .Prompt("Block device name")
                    .Default("/dev/mtdblock0")
                    .Help("The name of the user-provided block device to mount.  Must be\nprovided if EXAMPLES_MOUNT_BLOCKDEVICE is selected.");
            }

            if (!ExamplesMountBlockdevice.Value)
            {
                ExamplesMountNsectors = this.Config<int>("EXAMPLES_MOUNT_NSECTORS")
                    .Prompt("RAM disk number of sectors")
                    .Default(2048)
                    .Help("The number of \"sectors\" in the RAM disk used when\nEXAMPLES_MOUNT_BLOCKDEVICE is not selected.");

                ExamplesMountSectorsize = this.Config<int>("EXAMPLES_MOUNT_SECTORSIZE")
                    .Prompt("RAM disk sector size")
                    .Default(512)
                    .Help("The size of each sectors in the RAM disk used when\nEXAMPLES_MOUNT_BLOCKDEVICE is not selected.");

                ExamplesMountRamdevno = this.Config<int>("EXAMPLES_MOUNT_RAMDEVNO")
                    .Prompt("RAM disk device number")
                    .Default(0)
                    .Help("The RAM device minor number used to mount the RAM disk used when\nEXAMPLES_MOUNT_BLOCKDEVICE is not selected.  The default is zero\n(meaning that \"/dev/ram0\" will be used).");
            }
        }
    }
}
