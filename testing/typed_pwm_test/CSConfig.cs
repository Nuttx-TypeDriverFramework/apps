using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedPwmTest;

internal sealed class TypedPwmTestMenu : Menu
{
    public Config<bool> TestingTypedPwmTest { get; private set; } = null!;
    public Config<string> TestingTypedPwmTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedPwmTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedPwmTestStacksize { get; private set; } = null!;

    internal TypedPwmTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedPwmTest = this.Config<bool>("TESTING_TYPED_PWM_TEST")
                .Prompt("Typed PWM verification and duty/frequency sweep test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for OS_FAMILY_PWM:\nalias/info/state inspection, duty/frequency run, automated sweep, and clamped stop.");

            if (TestingTypedPwmTest.Value)
            {
                TestingTypedPwmTestProgname = this.Config<string>("TESTING_TYPED_PWM_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("typed_pwm_test");

                TestingTypedPwmTestPriority = this.Config<int>("TESTING_TYPED_PWM_TEST_PRIORITY")
                    .Prompt("Typed PWM test task priority")
                    .Default(100);

                TestingTypedPwmTestStacksize = this.Config<int>("TESTING_TYPED_PWM_TEST_STACKSIZE")
                    .Prompt("Typed PWM test stack size")
                    .Default(4096);
            }
        }
    }
}
