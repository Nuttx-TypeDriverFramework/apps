using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedTimerTest;

internal sealed class TypedTimerTestMenu : Menu
{
    public Config<bool> TestingTypedTimerTest { get; private set; } = null!;
    public Config<string> TestingTypedTimerTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedTimerTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedTimerTestStacksize { get; private set; } = null!;

    internal TypedTimerTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedTimerTest = this.Config<bool>("TESTING_TYPED_TIMER_TEST")
                .Prompt("Typed hardware timer verification test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for OS_FAMILY_TIMER\n(timer_test): Counter periodic/one-shot timing, live period updates,\nISR listener callbacks, 64-bit quadrature encoder, and input capture.");

            if (TestingTypedTimerTest.Value)
            {
                TestingTypedTimerTestProgname = this.Config<string>("TESTING_TYPED_TIMER_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("timer_test");

                TestingTypedTimerTestPriority = this.Config<int>("TESTING_TYPED_TIMER_TEST_PRIORITY")
                    .Prompt("Typed timer test task priority")
                    .Default(100);

                TestingTypedTimerTestStacksize = this.Config<int>("TESTING_TYPED_TIMER_TEST_STACKSIZE")
                    .Prompt("Typed timer test stack size")
                    .Default(4096);
            }
        }
    }
}
