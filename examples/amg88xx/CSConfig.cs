using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Amg88xx;

internal sealed class Amg88xxMenu : Menu
{
    public Config<Tristate> ExamplesAmg88xx { get; private set; } = null!;
    public Config<string> ExamplesAmg88xxProgname { get; private set; } = null!;
    public Config<int> ExamplesAmg88xxPriority { get; private set; } = null!;
    public Config<int> ExamplesAmg88xxStacksize { get; private set; } = null!;

    internal Amg88xxMenu()
    {
        if (Symbols.SensorsAmg88xx.Value)
        {
            ExamplesAmg88xx = this.Config<Tristate>("EXAMPLES_AMG88XX")
                .Prompt("AMG88xx sensor example")
                .Default(static () => false)
                .Help("Enable the AMG88xx sensor example");
        }

        if (Symbols.ExamplesAmg88xx.Raw)
        {
            ExamplesAmg88xxProgname = this.Config<string>("EXAMPLES_AMG88XX_PROGNAME")
                .Prompt("Program name")
                .Default("amg88xx")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesAmg88xxPriority = this.Config<int>("EXAMPLES_AMG88XX_PRIORITY")
                .Prompt("AMG88xx task priority")
                .Default(100);

            ExamplesAmg88xxStacksize = this.Config<int>("EXAMPLES_AMG88XX_STACKSIZE")
                .Prompt("AMG88xx stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
