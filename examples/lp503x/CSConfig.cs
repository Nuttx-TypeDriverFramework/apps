using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Lp503x;

internal sealed class Lp503xMenu : Menu
{
    public Config<Tristate> ExamplesLp503x { get; private set; } = null!;
    public Config<string> ExamplesLp503xProgname { get; private set; } = null!;
    public Config<string> ExamplesLp503xDevpath { get; private set; } = null!;
    public Config<int> ExamplesLp503xPriority { get; private set; } = null!;
    public Config<int> ExamplesLp503xStacksize { get; private set; } = null!;

    internal Lp503xMenu()
    {
        if (Symbols.Lp503x.Value)
        {
            ExamplesLp503x = this.Config<Tristate>("EXAMPLES_LP503X")
                .Prompt("LP503X PWM LED example")
                .Default(static () => false)
                .Help("Enable the LP503X example");
        }

        if (Symbols.ExamplesLp503x.Raw)
        {
            ExamplesLp503xProgname = this.Config<string>("EXAMPLES_LP503X_PROGNAME")
                .Prompt("Program name")
                .Default("lp503x")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesLp503xDevpath = this.Config<string>("EXAMPLES_LP503X_DEVPATH")
                .Prompt("LP503X device path")
                .Default("/dev/leddrv0");

            ExamplesLp503xPriority = this.Config<int>("EXAMPLES_LP503X_PRIORITY")
                .Prompt("lp503x task priority")
                .Default(100);

            ExamplesLp503xStacksize = this.Config<int>("EXAMPLES_LP503X_STACKSIZE")
                .Prompt("lp503x stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
