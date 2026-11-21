using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Enet;

internal sealed class EnetMenu : Menu
{
    public Config<Tristate> EnetTest { get; private set; } = null!;
    public Config<string> EnetTestProgname { get; private set; } = null!;
    public Config<int> EnetTestPriority { get; private set; } = null!;
    public Config<int> EnetTestStacksize { get; private set; } = null!;
    public Config<string> EnetTestDev { get; private set; } = null!;

    internal EnetMenu()
    {
        if (Symbols.TestingCmocka.Value)
        {
            EnetTest = this.Config<Tristate>("ENET_TEST")
                .Prompt("cmocka enet test")
                .Default(static () => false)
                .Help("Enable the cmocka enet test");
        }

        if (Symbols.EnetTest.Raw)
        {
            EnetTestProgname = this.Config<string>("ENET_TEST_PROGNAME")
                .Prompt("Program name")
                .Default("enet_test")
                .Help("This is the name of the cmocka program that will be used as enet test.");

            EnetTestPriority = this.Config<int>("ENET_TEST_PRIORITY")
                .Prompt("Task priority")
                .Default(100);

            EnetTestStacksize = this.Config<int>("ENET_TEST_STACKSIZE")
                .Prompt("Stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            EnetTestDev = this.Config<string>("ENET_TEST_DEV")
                .Prompt("Dev Node")
                .Default("eth0");
        }
    }
}
