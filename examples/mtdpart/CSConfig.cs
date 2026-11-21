using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Mtdpart;

internal sealed class MtdpartMenu : Menu
{
    public Config<Tristate> ExamplesMtdpart { get; private set; } = null!;
    public Config<bool> ExamplesMtdpartArchinit { get; private set; } = null!;
    public Config<int> ExamplesMtdpartNeblocks { get; private set; } = null!;
    public Config<int> ExamplesMtdpartNpartitions { get; private set; } = null!;

    internal MtdpartMenu()
    {
        if (Symbols.MtdPartition.Value && Symbols.BuildFlat.Value)
        {
            ExamplesMtdpart = this.Config<Tristate>("EXAMPLES_MTDPART")
                .Prompt("MTD partition test")
                .Default(static () => false)
                .Help("Enable the MTD partition test example.\n\nNOTE: This example uses some internal NuttX interfaces and, hence,\nis not available in the kernel build.");
            if (Symbols.ExamplesMtdpart.Raw)
            {
                Symbols.Bch.Value = true;
            }
        }

        if (Symbols.ExamplesMtdpart.Raw)
        {
            ExamplesMtdpartArchinit = this.Config<bool>("EXAMPLES_MTDPART_ARCHINIT")
                .Prompt("Architecture-specific initialization")
                .Default(false)
                .Help("The default is to use the RAM MTD device at drivers/mtd/rammtd.c.\nBut an architecture-specific MTD driver can be used instead by\ndefining EXAMPLES_MTDPART_ARCHINIT.  In this case, the\ninitialization logic will call mtdpart_archinitialize() to obtain\nthe MTD driver instance.");

            if (!ExamplesMtdpartArchinit.Value)
            {
                ExamplesMtdpartNeblocks = this.Config<int>("EXAMPLES_MTDPART_NEBLOCKS")
                    .Prompt("Number of erase blocks (simulated)")
                    .Default(32)
                    .Help("When EXAMPLES_MTDPART_ARCHINIT is not defined, this test will use\nthe RAM MTD device at drivers/mtd/rammtd.c to simulate FLASH.  In\nthis case, this value must be provided to give the number of erase\nblocks in MTD RAM device.\n\nThe size of the allocated RAM drive will be:\n\n        EXAMPLES_MTDPART_ERASESIZE * EXAMPLES_MTDPART_NEBLOCKS");
            }

            ExamplesMtdpartNpartitions = this.Config<int>("EXAMPLES_MTDPART_NPARTITIONS")
                .Prompt("Number of partitions")
                .Default(3)
                .Help("This setting provides the number of partitions to test.  The\ntest will divide the reported size of the MTD device into equal-\nsized sub-regions for each test partition.");
        }
    }
}
