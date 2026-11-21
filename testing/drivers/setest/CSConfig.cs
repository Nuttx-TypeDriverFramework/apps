using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Drivers.Setest;

internal sealed class SetestMenu : Menu
{
    public Config<bool> TestingSetest { get; private set; } = null!;
    public Config<string> TestingSetestProgname { get; private set; } = null!;
    public Config<int> TestingSetestPriority { get; private set; } = null!;
    public Config<int> TestingSetestStacksize { get; private set; } = null!;

    internal SetestMenu()
    {
        if (Symbols.DevSe05x.Value)
        {
            TestingSetest = this.Config<bool>("TESTING_SETEST")
                .Prompt("Secure Element driver test")
                .Default(false)
                .Help("Enable the Secure Element driver test");
        }

        if (TestingSetest.Value)
        {
            TestingSetestProgname = this.Config<string>("TESTING_SETEST_PROGNAME")
                .Prompt("Program name")
                .Default("setest")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            TestingSetestPriority = this.Config<int>("TESTING_SETEST_PRIORITY")
                .Prompt("setest utility task priority")
                .Default(100);

            TestingSetestStacksize = this.Config<int>("TESTING_SETEST_STACKSIZE")
                .Prompt("setest utility stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
