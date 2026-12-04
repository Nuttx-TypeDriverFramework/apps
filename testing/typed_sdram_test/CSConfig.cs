using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedSdramTest;

internal sealed class TypedSdramTestMenu : Menu
{
    public Config<bool> TestingTypedSdramTest { get; private set; } = null!;
    public Config<string> TestingTypedSdramTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedSdramTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedSdramTestStacksize { get; private set; } = null!;

    internal TypedSdramTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedSdramTest = this.Config<bool>("TESTING_TYPED_SDRAM_TEST")
                .Prompt("Typed FMC SDRAM heap, bandwidth, and DMA coherency test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for external FMC SDRAM:\nheap region inspection, full-range address/bit/unaligned/bandwidth\nmemtest, and SDRAM <-> peripheral DMA cache-coherency verification.");

            if (TestingTypedSdramTest.Value)
            {
                TestingTypedSdramTestProgname = this.Config<string>("TESTING_TYPED_SDRAM_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("typed_sdram_test");

                TestingTypedSdramTestPriority = this.Config<int>("TESTING_TYPED_SDRAM_TEST_PRIORITY")
                    .Prompt("Typed SDRAM test task priority")
                    .Default(100);

                TestingTypedSdramTestStacksize = this.Config<int>("TESTING_TYPED_SDRAM_TEST_STACKSIZE")
                    .Prompt("Typed SDRAM test stack size")
                    .Default(4096);
            }
        }
    }
}
