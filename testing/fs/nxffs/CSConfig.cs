using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Fs.Nxffs;

internal sealed class NxffsMenu : Menu
{
    public Config<Tristate> TestingNxffs { get; private set; } = null!;
    public Config<bool> TestingNxffsArchinit { get; private set; } = null!;
    public Config<int> TestingNxffsNeblocks { get; private set; } = null!;
    public Config<int> TestingNxffsMaxname { get; private set; } = null!;
    public Config<int> TestingNxffsMaxfile { get; private set; } = null!;
    public Config<int> TestingNxffsMaxio { get; private set; } = null!;
    public Config<int> TestingNxffsMaxopen { get; private set; } = null!;
    public Config<string> TestingNxffsMountpt { get; private set; } = null!;
    public Config<int> TestingNxffsNloops { get; private set; } = null!;
    public Config<bool> TestingNxffsVerbose { get; private set; } = null!;

    internal NxffsMenu()
    {
        if (Symbols.FsNxffs.Value && Symbols.Rammtd.Value)
        {
            TestingNxffs = this.Config<Tristate>("TESTING_NXFFS")
                .Prompt("NXFFS file system example")
                .Default(static () => false)
                .Help("Enable the NXFFS file system example");
        }

        if (Symbols.TestingNxffs.Raw)
        {
            TestingNxffsArchinit = this.Config<bool>("TESTING_NXFFS_ARCHINIT")
                .Prompt("Architecture-specific initialization")
                .Default(false)
                .Help("The default is to use the RAM MTD device at drivers/mtd/rammtd.c.\nBut an architecture-specific MTD driver can be used instead by\ndefining TESTING_NXFFS_ARCHINIT.  In this case, the\ninitialization logic will call mtdpart_archinitialize() to obtain\nthe MTD driver instance.");

            if (!TestingNxffsArchinit.Value)
            {
                TestingNxffsNeblocks = this.Config<int>("TESTING_NXFFS_NEBLOCKS")
                    .Prompt("Number of erase blocks (simulated)")
                    .Default(32)
                    .Help("When TESTING_NXFFS_ARCHINIT is not defined, this test will use\nthe RAM MTD device at drivers/mtd/rammtd.c to simulate FLASH.  In\nthis case, this value must be provided to give the number of erase\nblocks in MTD RAM device.\n\nThe size of the allocated RAM drive will be:\n\n        RAMMTD_ERASESIZE * TESTING_NXFFS_NEBLOCKS");
            }

            TestingNxffsMaxname = this.Config<int>("TESTING_NXFFS_MAXNAME")
                .Prompt("Max name size")
                .Default(128)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("255"))
                .Help("Determines the maximum size of names used in the filesystem");

            TestingNxffsMaxfile = this.Config<int>("TESTING_NXFFS_MAXFILE")
                .Prompt("Max file size")
                .Default(8192)
                .Help("Determines the maximum size of a file");

            TestingNxffsMaxio = this.Config<int>("TESTING_NXFFS_MAXIO")
                .Prompt("Max I/O")
                .Default(347);

            TestingNxffsMaxopen = this.Config<int>("TESTING_NXFFS_MAXOPEN")
                .Prompt("Max open files")
                .Default(512);

            TestingNxffsMountpt = this.Config<string>("TESTING_NXFFS_MOUNTPT")
                .Prompt("NXFFS mountpoint")
                .Default("/mnt/nxffs");

            TestingNxffsNloops = this.Config<int>("TESTING_NXFFS_NLOOPS")
                .Prompt("Number of test loops")
                .Default(100);

            TestingNxffsVerbose = this.Config<bool>("TESTING_NXFFS_VERBOSE")
                .Prompt("Verbose output")
                .Default(false);
        }
    }
}
