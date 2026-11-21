using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Mm.Iob;

internal sealed class IobMenu : Menu
{
    public Config<Tristate> TestingIob { get; private set; } = null!;
    public Config<string> TestingIobProgname { get; private set; } = null!;
    public Config<int> TestingIobPriority { get; private set; } = null!;
    public Config<int> TestingIobStacksize { get; private set; } = null!;

    internal IobMenu()
    {
        if (Symbols.MmIob.Value)
        {
            TestingIob = this.Config<Tristate>("TESTING_IOB")
                .Prompt("\"Test iob\" testing")
                .Default(static () => false)
                .Help("Enable the \\\"Test iob!\\\" testing.");
        }

        if (Symbols.TestingIob.Raw)
        {
            TestingIobProgname = this.Config<string>("TESTING_IOB_PROGNAME")
                .Prompt("Program name")
                .Default("iob")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is iob.");

            TestingIobPriority = this.Config<int>("TESTING_IOB_PRIORITY")
                .Prompt("Iob task priority")
                .Default(100);

            TestingIobStacksize = this.Config<int>("TESTING_IOB_STACKSIZE")
                .Prompt("Iob stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
