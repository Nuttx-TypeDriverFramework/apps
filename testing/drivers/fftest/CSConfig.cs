using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Drivers.Fftest;

internal sealed class FftestMenu : Menu
{
    public Config<bool> TestingFf { get; private set; } = null!;
    public Config<string> TestingFfProgname { get; private set; } = null!;
    public Config<int> TestingFfPriority { get; private set; } = null!;
    public Config<int> TestingFfStacksize { get; private set; } = null!;

    internal FftestMenu()
    {
        TestingFf = this.Config<bool>("TESTING_FF")
            .Prompt("Force feedback test")
            .Default(false);

        if (TestingFf.Value)
        {
            TestingFfProgname = this.Config<string>("TESTING_FF_PROGNAME")
                .Prompt("Program name")
                .Default("fftest");

            TestingFfPriority = this.Config<int>("TESTING_FF_PRIORITY")
                .Prompt("FF driver test task priority")
                .Default(100);

            TestingFfStacksize = this.Config<int>("TESTING_FF_STACKSIZE")
                .Prompt("FF driver test stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
