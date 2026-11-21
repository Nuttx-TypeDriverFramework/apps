using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Wiegand;

internal sealed class WiegandMenu : Menu
{
    public Config<Tristate> ExamplesWiegand { get; private set; } = null!;
    public Config<string> ExamplesWiegandProgname { get; private set; } = null!;
    public Config<int> ExamplesWiegandPriority { get; private set; } = null!;
    public Config<int> ExamplesWiegandStacksize { get; private set; } = null!;

    internal WiegandMenu()
    {
        ExamplesWiegand = this.Config<Tristate>("EXAMPLES_WIEGAND")
            .Prompt("Wiegand example")
            .Default(static () => false)
            .Help("Enable the wiegand example");

        if (Symbols.ExamplesWiegand.Raw)
        {
            ExamplesWiegandProgname = this.Config<string>("EXAMPLES_WIEGAND_PROGNAME")
                .Prompt("Program name")
                .Default("wiegand")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesWiegandPriority = this.Config<int>("EXAMPLES_WIEGAND_PRIORITY")
                .Prompt("wiegand task priority")
                .Default(100);

            ExamplesWiegandStacksize = this.Config<int>("EXAMPLES_WIEGAND_STACKSIZE")
                .Prompt("wiegand stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
