using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedRtcTest;

internal sealed class TypedRtcTestMenu : Menu
{
    public Config<bool> TestingTypedRtcTest { get; private set; } = null!;
    public Config<string> TestingTypedRtcTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedRtcTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedRtcTestStacksize { get; private set; } = null!;

    internal TypedRtcTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedRtcTest = this.Config<bool>("TESTING_TYPED_RTC_TEST")
                .Prompt("Typed RTC verification test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for OS_FAMILY_RTC:\ninspect RTC info/state, read/set UTC calendar time and verify POSIX\nCLOCK_REALTIME sync, test hardware alarms (ONCE_AT + watcher +\nwait_alarm + cancel), read/write 32-bit backup registers, test smooth\nfrequency calibration, and measure RTC clock drift vs CLOCK_MONOTONIC.");

            if (TestingTypedRtcTest.Value)
            {
                TestingTypedRtcTestProgname = this.Config<string>("TESTING_TYPED_RTC_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("rtc_test");

                TestingTypedRtcTestPriority = this.Config<int>("TESTING_TYPED_RTC_TEST_PRIORITY")
                    .Prompt("Typed RTC test task priority")
                    .Default(100);

                TestingTypedRtcTestStacksize = this.Config<int>("TESTING_TYPED_RTC_TEST_STACKSIZE")
                    .Prompt("Typed RTC test stack size")
                    .Default(4096);
            }
        }
    }
}
