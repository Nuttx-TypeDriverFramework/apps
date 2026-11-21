using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Fs.Smart;

internal sealed class SmartMenu : Menu
{
    public Config<Tristate> TestingSmart { get; private set; } = null!;
    public Config<bool> TestingSmartArchinit { get; private set; } = null!;
    public Config<int> TestingSmartNeblocks { get; private set; } = null!;
    public Config<int> TestingSmartMaxname { get; private set; } = null!;
    public Config<int> TestingSmartMaxfile { get; private set; } = null!;
    public Config<int> TestingSmartMaxio { get; private set; } = null!;
    public Config<int> TestingSmartMaxopen { get; private set; } = null!;
    public Config<string> TestingSmartMountpt { get; private set; } = null!;
    public Config<int> TestingSmartNloops { get; private set; } = null!;
    public Config<bool> TestingSmartVerbose { get; private set; } = null!;

    internal SmartMenu()
    {
        if (Symbols.SmartDevLoop.Value && Symbols.Rammtd.Value && Symbols.FsSmartfs.Value)
        {
            TestingSmart = this.Config<Tristate>("TESTING_SMART")
                .Prompt("SMART file system example")
                .Default(static () => false)
                .Help("Enable the SMART file system example");
        }

        if (Symbols.TestingSmart.Raw)
        {
            TestingSmartArchinit = this.Config<bool>("TESTING_SMART_ARCHINIT")
                .Prompt("Architecture-specific initialization")
                .Default(false)
                .Help("The default is to use the RAM MTD device at drivers/mtd/rammtd.c.\nBut an architecture-specific MTD driver can be used instead by\ndefining TESTING_SMART_ARCHINIT.  In this case, the\ninitialization logic will call smart_archinitialize() to obtain\nthe MTD driver instance.");

            if (!TestingSmartArchinit.Value)
            {
                TestingSmartNeblocks = this.Config<int>("TESTING_SMART_NEBLOCKS")
                    .Prompt("Number of erase blocks (simulated)")
                    .Default(32)
                    .Help("When TESTING_SMART_ARCHINIT is not defined, this test will use\nthe RAM MTD device at drivers/mtd/rammtd.c to simulate FLASH.  In\nthis case, this value must be provided to give the number of erase\nblocks in MTD RAM device.\n\nThe size of the allocated RAM drive will be:\n\n        RAMMTD_ERASESIZE * TESTING_SMART_NEBLOCKS");
            }

            TestingSmartMaxname = this.Config<int>("TESTING_SMART_MAXNAME")
                .Prompt("Max name size")
                .Default(32)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("255"))
                .Help("Determines the maximum size of names used in the filesystem");

            TestingSmartMaxfile = this.Config<int>("TESTING_SMART_MAXFILE")
                .Prompt("Max file size")
                .Default(8192)
                .Help("Determines the maximum size of a file");

            TestingSmartMaxio = this.Config<int>("TESTING_SMART_MAXIO")
                .Prompt("Max I/O")
                .Default(347);

            TestingSmartMaxopen = this.Config<int>("TESTING_SMART_MAXOPEN")
                .Prompt("Max open files")
                .Default(512);

            TestingSmartMountpt = this.Config<string>("TESTING_SMART_MOUNTPT")
                .Prompt("SMART mountpoint")
                .Default("/mnt/nxffs");

            TestingSmartNloops = this.Config<int>("TESTING_SMART_NLOOPS")
                .Prompt("Number of test loops")
                .Default(100);

            TestingSmartVerbose = this.Config<bool>("TESTING_SMART_VERBOSE")
                .Prompt("Verbose output")
                .Default(false);
        }
    }
}
