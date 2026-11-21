using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Pdcurses;

internal sealed class PdcursesMenu : Menu
{
    public Config<Tristate> ExamplesPdcurses { get; private set; } = null!;
    public Config<int> ExamplesPdcursesPriority { get; private set; } = null!;
    public Config<int> ExamplesPdcursesStacksize { get; private set; } = null!;

    internal PdcursesMenu()
    {
        ExamplesPdcurses = this.Config<Tristate>("EXAMPLES_PDCURSES")
            .Prompt("pdcurses demos")
            .Default(static () => false)
            .Help("Enable build the pdcurses demo programs");

        if (Symbols.ExamplesPdcurses.Raw)
        {
            ExamplesPdcursesPriority = this.Config<int>("EXAMPLES_PDCURSES_PRIORITY")
                .Prompt("pdcurses task priority")
                .Default(100);

            ExamplesPdcursesStacksize = this.Config<int>("EXAMPLES_PDCURSES_STACKSIZE")
                .Prompt("pdcurses stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
