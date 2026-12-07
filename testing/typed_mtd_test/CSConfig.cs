using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedMtdTest;

internal sealed class TypedMtdTestMenu : Menu
{
    public Config<bool> TestingTypedMtdTest { get; private set; } = null!;
    public Config<string> TestingTypedMtdTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedMtdTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedMtdTestStacksize { get; private set; } = null!;

    internal TypedMtdTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedMtdTest = this.Config<bool>("TESTING_TYPED_MTD_TEST")
                .Prompt("Typed generic MTD & XIP test (mtd_test)")
                .Default(false)
                .Help("Build the controller-agnostic NSH command-line verification utility\nfor any OS_FAMILY_MTD storage device (info, erase/write/read, unaligned\nodd-offset/odd-length & cross-page verification, and XIP arbitration,\ndirect-read integrity, empty-read exit regression, and throughput).");

            if (TestingTypedMtdTest.Value)
            {
                TestingTypedMtdTestProgname = this.Config<string>("TESTING_TYPED_MTD_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("mtd_test");

                TestingTypedMtdTestPriority = this.Config<int>("TESTING_TYPED_MTD_TEST_PRIORITY")
                    .Prompt("Typed MTD test task priority")
                    .Default(100);

                TestingTypedMtdTestStacksize = this.Config<int>("TESTING_TYPED_MTD_TEST_STACKSIZE")
                    .Prompt("Typed MTD test stack size")
                    .Default(4096);
            }
        }
    }
}
