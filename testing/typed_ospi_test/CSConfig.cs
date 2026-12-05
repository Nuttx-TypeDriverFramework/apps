using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedOspiTest;

internal sealed class TypedOspiTestMenu : Menu
{
    public Config<bool> TestingTypedOspiTest { get; private set; } = null!;
    public Config<string> TestingTypedOspiTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedOspiTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedOspiTestStacksize { get; private set; } = null!;

    internal TypedOspiTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedOspiTest = this.Config<bool>("TESTING_TYPED_OSPI_TEST")
                .Prompt("Typed OCTOSPI1 NOR Flash & XIP test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for external OCTOSPI1\nQuad-SPI NOR Flash (info, 4-Byte erase/write/read verification, and\nmemory-mapped XIP arbitration, direct-read integrity, and throughput).");

            if (TestingTypedOspiTest.Value)
            {
                TestingTypedOspiTestProgname = this.Config<string>("TESTING_TYPED_OSPI_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("typed_ospi_test");

                TestingTypedOspiTestPriority = this.Config<int>("TESTING_TYPED_OSPI_TEST_PRIORITY")
                    .Prompt("Typed OSPI test task priority")
                    .Default(100);

                TestingTypedOspiTestStacksize = this.Config<int>("TESTING_TYPED_OSPI_TEST_STACKSIZE")
                    .Prompt("Typed OSPI test stack size")
                    .Default(4096);
            }
        }
    }
}
