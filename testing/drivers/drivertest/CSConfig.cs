using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Drivers.Drivertest;

internal sealed class DrivertestMenu : Menu
{
    public Config<Tristate> TestingDriverTest { get; private set; } = null!;
    public Config<int> TestingDriverTestPriority { get; private set; } = null!;
    public Config<int> TestingDriverTestStacksize { get; private set; } = null!;
    public Config<bool> TestingDriverTestSimple { get; private set; } = null!;
    public Config<bool> TestingOneshotTest { get; private set; } = null!;

    internal DrivertestMenu()
    {
        if (Symbols.TestingCmocka.Value)
        {
            TestingDriverTest = this.Config<Tristate>("TESTING_DRIVER_TEST")
                .Prompt("cmocka driver test")
                .Default(static () => false)
                .Help("Enable the cmocka driver test");
        }

        if (Symbols.TestingDriverTest.Raw)
        {
            TestingDriverTestPriority = this.Config<int>("TESTING_DRIVER_TEST_PRIORITY")
                .Prompt("Task priority")
                .Default(100);

            TestingDriverTestStacksize = this.Config<int>("TESTING_DRIVER_TEST_STACKSIZE")
                .Prompt("Stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            TestingDriverTestSimple = this.Config<bool>("TESTING_DRIVER_TEST_SIMPLE")
                .Prompt("Enable cmocka driver simple test")
                .Default(false);

            if (Symbols.Oneshot.Value)
            {
                TestingOneshotTest = this.Config<bool>("TESTING_ONESHOT_TEST")
                    .Prompt("Enable cmocka oneshot test")
                    .Default(false);
            }
        }
    }
}
