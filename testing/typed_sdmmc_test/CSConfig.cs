using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedSdmmcTest;

internal sealed class TypedSdmmcTestMenu : Menu
{
    public Config<bool> TestingTypedSdmmcTest { get; private set; } = null!;
    public Config<string> TestingTypedSdmmcTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedSdmmcTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedSdmmcTestStacksize { get; private set; } = null!;

    internal TypedSdmmcTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedSdmmcTest = this.Config<bool>("TESTING_TYPED_SDMMC_TEST")
                .Prompt("Typed SDMMC & block device verification test")
                .Default(false)
                .Help("Build the NSH command-line board verification, unaligned DMA/bounce\ncanary check, and multi-threaded VFS FAT32 test utility for\nOS_FAMILY_BLOCK and OS_SDMMC.");

            if (TestingTypedSdmmcTest.Value)
            {
                TestingTypedSdmmcTestProgname = this.Config<string>("TESTING_TYPED_SDMMC_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("typed_sdmmc_test");

                TestingTypedSdmmcTestPriority = this.Config<int>("TESTING_TYPED_SDMMC_TEST_PRIORITY")
                    .Prompt("Typed SDMMC test task priority")
                    .Default(100);

                TestingTypedSdmmcTestStacksize = this.Config<int>("TESTING_TYPED_SDMMC_TEST_STACKSIZE")
                    .Prompt("Typed SDMMC test stack size")
                    .Default(8192);
            }
        }
    }
}
