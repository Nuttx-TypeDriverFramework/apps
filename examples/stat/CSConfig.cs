using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Stat;

internal sealed class StatMenu : Menu
{
    public Config<Tristate> ExamplesStat { get; private set; } = null!;
    public Config<string> ExamplesStatProgname { get; private set; } = null!;
    public Config<int> ExamplesStatPriority { get; private set; } = null!;
    public Config<int> ExamplesStatStacksize { get; private set; } = null!;

    internal StatMenu()
    {
        ExamplesStat = this.Config<Tristate>("EXAMPLES_STAT")
            .Prompt("Test of stat(), fstat(), and statfs()")
            .Default(static () => false)
            .Help("Enable the test of stat(), fstat(), and statfs().");

        if (Symbols.ExamplesStat.Raw)
        {
            ExamplesStatProgname = this.Config<string>("EXAMPLES_STAT_PROGNAME")
                .Prompt("Program name")
                .Default("stat")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesStatPriority = this.Config<int>("EXAMPLES_STAT_PRIORITY")
                .Prompt("Stat task priority")
                .Default(100);

            ExamplesStatStacksize = this.Config<int>("EXAMPLES_STAT_STACKSIZE")
                .Prompt("Stat stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
