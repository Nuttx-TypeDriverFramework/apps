using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Configdata;

internal sealed class ConfigdataMenu : Menu
{
    public Config<Tristate> ExamplesConfigdata { get; private set; } = null!;
    public Config<bool> ExamplesConfigdataArchinit { get; private set; } = null!;
    public Config<int> ExamplesConfigdataNeblocks { get; private set; } = null!;
    public Config<int> ExamplesConfigdataNloops { get; private set; } = null!;
    public Config<bool> ExamplesConfigdataVerbose { get; private set; } = null!;
    public Config<bool> ExamplesConfigdataSilent { get; private set; } = null!;

    internal ConfigdataMenu()
    {
        ExamplesConfigdata = this.Config<Tristate>("EXAMPLES_CONFIGDATA")
            .Prompt("Config Data example / unit test")
            .Default(static () => false)
            .Help("Enable the Config Data example");

        if (Symbols.ExamplesConfigdata.Raw)
        {
            ExamplesConfigdataArchinit = this.Config<bool>("EXAMPLES_CONFIGDATA_ARCHINIT")
                .Prompt("Architecture-specific initialization")
                .Default(false)
                .Help("The default is to use the RAM MTD device at drivers/mtd/rammtd.c.\nBut an architecture-specific MTD driver can be used instead by\ndefining EXAMPLES_CONFIGDATA_ARCHINIT.  In this case, the\ninitialization logic will call configdata_archinitialize() to obtain\nthe MTD driver instance.");

            if (!ExamplesConfigdataArchinit.Value)
            {
                ExamplesConfigdataNeblocks = this.Config<int>("EXAMPLES_CONFIGDATA_NEBLOCKS")
                    .Prompt("Number of erase blocks (simulated)")
                    .Default(4)
                    .Help("When EXAMPLES_CONFIGDATA_ARCHINIT is not defined, this test will use\nthe RAM MTD device at drivers/mtd/rammtd.c to simulate FLASH.  In\nthis case, this value must be provided to give the number of erase\nblocks in the MTD RAM device.\n\nThe size of the allocated RAM drive will be:\n\n        RAMMTD_ERASESIZE * EXAMPLES_CONFIGDATA_NEBLOCKS");
            }

            ExamplesConfigdataNloops = this.Config<int>("EXAMPLES_CONFIGDATA_NLOOPS")
                .Prompt("Number of test loops")
                .Default(1000);

            ExamplesConfigdataVerbose = this.Config<bool>("EXAMPLES_CONFIGDATA_VERBOSE")
                .Prompt("Verbose output")
                .Default(false);

            ExamplesConfigdataSilent = this.Config<bool>("EXAMPLES_CONFIGDATA_SILENT")
                .Prompt("Silence the test details")
                .Default(false);
        }
    }
}
