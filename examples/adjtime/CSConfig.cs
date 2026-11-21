using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Adjtime;

internal sealed class AdjtimeMenu : Menu
{
    public Config<Tristate> ExamplesAdjtime { get; private set; } = null!;
    public Config<string> ExamplesAdjtimeProgname { get; private set; } = null!;
    public Config<int> ExamplesAdjtimePriority { get; private set; } = null!;
    public Config<int> ExamplesAdjtimeStacksize { get; private set; } = null!;

    internal AdjtimeMenu()
    {
        if (Symbols.ClockAdjtime.Value)
        {
            ExamplesAdjtime = this.Config<Tristate>("EXAMPLES_ADJTIME")
                .Prompt("Ajdtime function example")
                .Default(static () => false)
                .Help("Enable the adjtime example. This application demonstrates the usage\nof adjtime() interface used to synchronize system clock time if\nits value varies from real time (usually get by external RTC).");
        }

        if (Symbols.ExamplesAdjtime.Raw)
        {
            ExamplesAdjtimeProgname = this.Config<string>("EXAMPLES_ADJTIME_PROGNAME")
                .Prompt("Program name")
                .Default("adjtime")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesAdjtimePriority = this.Config<int>("EXAMPLES_ADJTIME_PRIORITY")
                .Prompt("Adjtime task priority")
                .Default(100);

            ExamplesAdjtimeStacksize = this.Config<int>("EXAMPLES_ADJTIME_STACKSIZE")
                .Prompt("Adjtime stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
