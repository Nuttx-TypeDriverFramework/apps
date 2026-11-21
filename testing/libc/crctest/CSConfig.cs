using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Libc.Crctest;

internal sealed class CrctestMenu : Menu
{
    public Config<Tristate> TestingCrcTest { get; private set; } = null!;
    public Config<int> TestingCrcTestPriority { get; private set; } = null!;
    public Config<int> TestingCrcTestStacksize { get; private set; } = null!;

    internal CrctestMenu()
    {
        if (Symbols.TestingCmocka.Value)
        {
            TestingCrcTest = this.Config<Tristate>("TESTING_CRC_TEST")
                .Prompt("vela cmocka CRC test")
                .Default(static () => false)
                .Help("Enable the cmocka CRC test");
        }

        if (Symbols.TestingCrcTest.Raw)
        {
            TestingCrcTestPriority = this.Config<int>("TESTING_CRC_TEST_PRIORITY")
                .Prompt("Task priority")
                .Default(100);

            TestingCrcTestStacksize = this.Config<int>("TESTING_CRC_TEST_STACKSIZE")
                .Prompt("Stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
