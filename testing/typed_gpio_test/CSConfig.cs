using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedGpioTest;

internal sealed class TypedGpioTestMenu : Menu
{
    public Config<bool> TestingTypedGpioTest { get; private set; } = null!;
    public Config<string> TestingTypedGpioTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedGpioTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedGpioTestStacksize { get; private set; } = null!;

    internal TypedGpioTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedGpioTest = this.Config<bool>("TESTING_TYPED_GPIO_TEST")
                .Prompt("Typed GPIO board LED, button, and loopback test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for OS_FAMILY_GPIO:\nalias/info/state inspection, LED chase/toggle, button EXTI debounce wait,\nand PE6 <-> PE11 loopback listener/wait_edge regression.");

            if (TestingTypedGpioTest.Value)
            {
                TestingTypedGpioTestProgname = this.Config<string>("TESTING_TYPED_GPIO_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("typed_gpio_test");

                TestingTypedGpioTestPriority = this.Config<int>("TESTING_TYPED_GPIO_TEST_PRIORITY")
                    .Prompt("Typed GPIO test task priority")
                    .Default(100);

                TestingTypedGpioTestStacksize = this.Config<int>("TESTING_TYPED_GPIO_TEST_STACKSIZE")
                    .Prompt("Typed GPIO test stack size")
                    .Default(4096);
            }
        }
    }
}
