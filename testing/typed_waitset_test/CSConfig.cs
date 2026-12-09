using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedWaitsetTest;

internal sealed class TypedWaitsetTestMenu : Menu
{
    public Config<bool> TestingTypedWaitsetTest { get; private set; } = null!;
    public Config<string> TestingTypedWaitsetTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedWaitsetTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedWaitsetTestStacksize { get; private set; } = null!;

    internal TypedWaitsetTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedWaitsetTest = this.Config<bool>("TESTING_TYPED_WAITSET_TEST")
                .Prompt("Typed waitset I/O multiplexer verification test")
                .Default(false)
                .Help("Build the NSH command-line verification utility (waitset_test) for\nos_waitset: software signals, FIFO coalescing, wake priority, abort/reset,\nONESHOT rearm, multi-thread baton-pass relay, and real-silicon single-thread\nReactor multiplexing timer/GPIO/RTC/software events.");

            if (TestingTypedWaitsetTest.Value)
            {
                TestingTypedWaitsetTestProgname = this.Config<string>("TESTING_TYPED_WAITSET_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("waitset_test");

                TestingTypedWaitsetTestPriority = this.Config<int>("TESTING_TYPED_WAITSET_TEST_PRIORITY")
                    .Prompt("Typed waitset test task priority")
                    .Default(100);

                TestingTypedWaitsetTestStacksize = this.Config<int>("TESTING_TYPED_WAITSET_TEST_STACKSIZE")
                    .Prompt("Typed waitset test stack size")
                    .Default(4096);
            }
        }
    }
}
