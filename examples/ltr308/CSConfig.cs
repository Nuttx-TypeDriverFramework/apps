using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Ltr308;

internal sealed class Ltr308Menu : Menu
{
    public Config<Tristate> ExamplesLtr308 { get; private set; } = null!;
    public Config<string> ExamplesLtr308Progname { get; private set; } = null!;
    public Config<int> ExamplesLtr308Priority { get; private set; } = null!;
    public Config<int> ExamplesLtr308Stacksize { get; private set; } = null!;

    internal Ltr308Menu()
    {
        if (Symbols.SensorsLtr308.Value)
        {
            ExamplesLtr308 = this.Config<Tristate>("EXAMPLES_LTR308")
                .Prompt("LTR308 ambient light sensor example")
                .Default(static () => false)
                .Help("Enable the LTR308 example");
        }

        if (Symbols.ExamplesLtr308.Raw)
        {
            ExamplesLtr308Progname = this.Config<string>("EXAMPLES_LTR308_PROGNAME")
                .Prompt("Program name")
                .Default("ltr308")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesLtr308Priority = this.Config<int>("EXAMPLES_LTR308_PRIORITY")
                .Prompt("LTR308 task priority")
                .Default(100);

            ExamplesLtr308Stacksize = this.Config<int>("EXAMPLES_LTR308_STACKSIZE")
                .Prompt("LTR308 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
