using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Mtdrwb;

internal sealed class MtdrwbMenu : Menu
{
    public Config<Tristate> ExamplesMtdrwb { get; private set; } = null!;
    public Config<string> ExamplesMtdrwbProgname { get; private set; } = null!;
    public Config<bool> ExamplesMtdrwbArchinit { get; private set; } = null!;
    public Config<int> ExamplesMtdrwbErasesize { get; private set; } = null!;
    public Config<int> ExamplesMtdrwbNeblocks { get; private set; } = null!;

    internal MtdrwbMenu()
    {
        if ((Symbols.MtdWrbuffer.Value || Symbols.MtdReadahead.Value) && Symbols.BuildFlat.Value)
        {
            ExamplesMtdrwb = this.Config<Tristate>("EXAMPLES_MTDRWB")
                .Prompt("MTD R/W buffer test")
                .Default(static () => false)
                .Help("Enable the MTD R/W buffer test example.\n\nNOTE: This example uses some internal NuttX interfaces and, hence,\nis not available in the kernel build.");
            if (Symbols.ExamplesMtdrwb.Raw)
            {
                Symbols.Bch.Value = true;
            }
        }

        if (Symbols.ExamplesMtdrwb.Raw)
        {
            ExamplesMtdrwbProgname = this.Config<string>("EXAMPLES_MTDRWB_PROGNAME")
                .Prompt("Program name")
                .Default("mtdrwb")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesMtdrwbArchinit = this.Config<bool>("EXAMPLES_MTDRWB_ARCHINIT")
                .Prompt("Architecture-specific initialization")
                .Default(false)
                .Help("The default is to use the RAM MTD device at drivers/mtd/rammtd.c.\nBut an architecture-specific MTD driver can be used instead by\ndefining EXAMPLES_MTDRWB_ARCHINIT.  In this case, the\ninitialization logic will call mtdrwb_archinitialize() to obtain\nthe MTD driver instance.");

            if (!ExamplesMtdrwbArchinit.Value)
            {
                if (!ExamplesMtdrwbArchinit.Value)
                {
                    ExamplesMtdrwbErasesize = this.Config<int>("EXAMPLES_MTDRWB_ERASESIZE")
                        .Prompt("Size of one erase blocks (simulated)")
                        .Default(4096)
                        .Help("When EXAMPLES_MTDRWB_ARCHINIT is not defined, this test will use\nthe RAM MTD device at drivers/mtd/rammtd.c to simulate FLASH.  In\nthis case, this value must be provided to give the size of one erase\nsimulated erase blocks one MTD RAM device.\n\nThe size of the allocated RAM drive will be:\n\n        EXAMPLES_MTDRWB_ERASESIZE * EXAMPLES_MTDRWB_NEBLOCKS");
                }

                if (!ExamplesMtdrwbArchinit.Value)
                {
                    ExamplesMtdrwbNeblocks = this.Config<int>("EXAMPLES_MTDRWB_NEBLOCKS")
                        .Prompt("Number of erase blocks (simulated)")
                        .Default(32)
                        .Help("When EXAMPLES_MTDRWB_ARCHINIT is not defined, this test will use\nthe RAM MTD device at drivers/mtd/rammtd.c to simulate FLASH.  In\nthis case, this value must be provided to give the number of erase\nblocks in MTD RAM device.\n\nThe size of the allocated RAM drive will be:\n\n        EXAMPLES_MTDRWB_ERASESIZE * EXAMPLES_MTDRWB_NEBLOCKS");
                }
            }
        }
    }
}
