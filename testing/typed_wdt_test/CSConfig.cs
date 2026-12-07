using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedWdtTest;

internal sealed class TypedWdtTestMenu : Menu
{
    public Config<bool> TestingTypedWdtTest { get; private set; } = null!;
    public Config<string> TestingTypedWdtTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedWdtTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedWdtTestStacksize { get; private set; } = null!;

    internal TypedWdtTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedWdtTest = this.Config<bool>("TESTING_TYPED_WDT_TEST")
                .Prompt("Typed hardware watchdog verification test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for OS_FAMILY_WDT (wdt_test):\nread-only info/state introspection, guarded feed and handoff, pre-timeout ISR\nreentrant feed, and confirmed hardware reset-cause verification.");

            if (TestingTypedWdtTest.Value)
            {
                TestingTypedWdtTestProgname = this.Config<string>("TESTING_TYPED_WDT_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("wdt_test");

                TestingTypedWdtTestPriority = this.Config<int>("TESTING_TYPED_WDT_TEST_PRIORITY")
                    .Prompt("Typed WDT test task priority")
                    .Default(100);

                TestingTypedWdtTestStacksize = this.Config<int>("TESTING_TYPED_WDT_TEST_STACKSIZE")
                    .Prompt("Typed WDT test stack size")
                    .Default(4096);
            }
        }
    }
}
