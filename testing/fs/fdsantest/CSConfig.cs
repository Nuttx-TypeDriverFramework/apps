using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Fs.Fdsantest;

internal sealed class FdsantestMenu : Menu
{
    public Config<Tristate> TestingFdsanTest { get; private set; } = null!;
    public Config<int> TestingFdsanTestPriority { get; private set; } = null!;
    public Config<int> TestingFdsanTestStacksize { get; private set; } = null!;
    public Config<bool> TestingFdsanTestSimple { get; private set; } = null!;

    internal FdsantestMenu()
    {
        if (Symbols.TestingCmocka.Value)
        {
            TestingFdsanTest = this.Config<Tristate>("TESTING_FDSAN_TEST")
                .Prompt("Nuttx cmocka fdsan test")
                .Default(static () => false)
                .Help("Enable the cmocka fdsan test");
        }

        if (Symbols.TestingFdsanTest.Raw)
        {
            TestingFdsanTestPriority = this.Config<int>("TESTING_FDSAN_TEST_PRIORITY")
                .Prompt("Task priority")
                .Default(100);

            TestingFdsanTestStacksize = this.Config<int>("TESTING_FDSAN_TEST_STACKSIZE")
                .Prompt("Stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            TestingFdsanTestSimple = this.Config<bool>("TESTING_FDSAN_TEST_SIMPLE")
                .Prompt("Enable cmocka fdsan simple test")
                .Default(true);
        }
    }
}
