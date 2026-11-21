using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Sched.Timerjitter;

internal sealed class TimerjitterMenu : Menu
{
    public Config<bool> TestingTimerjitter { get; private set; } = null!;
    public Config<int> TestingTimerjitterPriority { get; private set; } = null!;
    public Config<int> TestingTimerjitterStacksize { get; private set; } = null!;

    internal TimerjitterMenu()
    {
        TestingTimerjitter = this.Config<bool>("TESTING_TIMERJITTER")
            .Prompt("timerjitter testing")
            .Default(false)
            .Help("timerjitter helps profiling timer accuracy and real-time performance.");

        if (TestingTimerjitter.Value)
        {
            TestingTimerjitterPriority = this.Config<int>("TESTING_TIMERJITTER_PRIORITY")
                .Prompt("Priority of timerjitter process")
                .Default(100);

            TestingTimerjitterStacksize = this.Config<int>("TESTING_TIMERJITTER_STACKSIZE")
                .Prompt("Stack size of timerjitter process")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
