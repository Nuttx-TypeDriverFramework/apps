using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Mm.Ramtest;

internal sealed class RamtestMenu : Menu
{
    public Config<Tristate> TestingRamtest { get; private set; } = null!;
    public Config<string> TestingRamtestProgname { get; private set; } = null!;
    public Config<int> TestingRamtestPriority { get; private set; } = null!;
    public Config<int> TestingRamtestStacksize { get; private set; } = null!;

    internal RamtestMenu()
    {
        TestingRamtest = this.Config<Tristate>("TESTING_RAMTEST")
            .Prompt("RAM Test")
            .Default(static () => false)
            .Help("Enable a simple RAM test.");

        if (Symbols.TestingRamtest.Raw)
        {
            TestingRamtestProgname = this.Config<string>("TESTING_RAMTEST_PROGNAME")
                .Prompt("Program name")
                .Default("ramtest")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            TestingRamtestPriority = this.Config<int>("TESTING_RAMTEST_PRIORITY")
                .Prompt("RAM test task priority")
                .Default(90);

            TestingRamtestStacksize = this.Config<int>("TESTING_RAMTEST_STACKSIZE")
                .Prompt("RAM test stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
