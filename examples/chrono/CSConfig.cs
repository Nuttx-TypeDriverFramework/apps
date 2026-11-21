using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Chrono;

internal sealed class ChronoMenu : Menu
{
    public Config<Tristate> ExamplesChrono { get; private set; } = null!;
    public Config<string> ExamplesChronoProgname { get; private set; } = null!;
    public Config<int> ExamplesChronoPriority { get; private set; } = null!;
    public Config<int> ExamplesChronoStacksize { get; private set; } = null!;

    internal ChronoMenu()
    {
        if (Symbols.Slcd.Value && Symbols.EnableAllSignals.Value)
        {
            ExamplesChrono = this.Config<Tristate>("EXAMPLES_CHRONO")
                .Prompt("Chronometer example to use with STM32LDiscover")
                .Default(static () => false)
                .Help("Enable the Chronometer example");
        }

        if (Symbols.ExamplesChrono.Raw)
        {
            ExamplesChronoProgname = this.Config<string>("EXAMPLES_CHRONO_PROGNAME")
                .Prompt("Program name")
                .Default("chrono")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesChronoPriority = this.Config<int>("EXAMPLES_CHRONO_PRIORITY")
                .Prompt("Chrono task priority")
                .Default(100);

            ExamplesChronoStacksize = this.Config<int>("EXAMPLES_CHRONO_STACKSIZE")
                .Prompt("Chrono stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
