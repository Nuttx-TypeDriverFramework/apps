using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedDisplayTest;

internal sealed class TypedDisplayTestMenu : Menu
{
    public Config<bool> TestingTypedDisplayTest { get; private set; } = null!;
    public Config<string> TestingTypedDisplayTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedDisplayTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedDisplayTestStacksize { get; private set; } = null!;

    internal TypedDisplayTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedDisplayTest = this.Config<bool>("TESTING_TYPED_DISPLAY_TEST")
                .Prompt("Typed display scanout, color bars, flip, and backlight test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for OS_FAMILY_DISPLAY\n(e.g. STM32H7 LTDC): inspect panel geometry/state, render 8-bar SMPTE\ncolor bars (native and +64B padded stride), run tear-free SYNC/ASYNC\nVSync flip benchmarks, and control backlight/power states.");

            if (TestingTypedDisplayTest.Value)
            {
                TestingTypedDisplayTestProgname = this.Config<string>("TESTING_TYPED_DISPLAY_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("display_test");

                TestingTypedDisplayTestPriority = this.Config<int>("TESTING_TYPED_DISPLAY_TEST_PRIORITY")
                    .Prompt("Typed display test task priority")
                    .Default(100);

                TestingTypedDisplayTestStacksize = this.Config<int>("TESTING_TYPED_DISPLAY_TEST_STACKSIZE")
                    .Prompt("Typed display test stack size")
                    .Default(4096);
            }
        }
    }
}
