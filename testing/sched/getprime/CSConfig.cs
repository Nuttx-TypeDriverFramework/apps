using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Sched.Getprime;

internal sealed class GetprimeMenu : Menu
{
    public Config<Tristate> TestingGetprime { get; private set; } = null!;
    public Config<string> TestingGetprimeProgname { get; private set; } = null!;
    public Config<int> TestingGetprimePriority { get; private set; } = null!;
    public Config<int> TestingGetprimeStacksize { get; private set; } = null!;
    public Config<int> TestingGetprimeThreadPriority { get; private set; } = null!;

    internal GetprimeMenu()
    {
        TestingGetprime = this.Config<Tristate>("TESTING_GETPRIME")
            .Prompt("getprime example")
            .Default(static () => false)
            .Help("Enable the getprime example. This program is used to check multi\nthread performance mainly for SMP (but not limited to)");

        if (Symbols.TestingGetprime.Raw)
        {
            TestingGetprimeProgname = this.Config<string>("TESTING_GETPRIME_PROGNAME")
                .Prompt("Program name")
                .Default("getprime")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            TestingGetprimePriority = this.Config<int>("TESTING_GETPRIME_PRIORITY")
                .Prompt("getprime task priority")
                .Default(50);

            TestingGetprimeStacksize = this.Config<int>("TESTING_GETPRIME_STACKSIZE")
                .Prompt("getprime stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            TestingGetprimeThreadPriority = this.Config<int>("TESTING_GETPRIME_THREAD_PRIORITY")
                .Prompt("getprime thread priority")
                .Default(10);
        }
    }
}
