using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Max31855;

internal sealed class Max31855Menu : Menu
{
    public Config<Tristate> ExamplesMax31855 { get; private set; } = null!;
    public Config<string> ExamplesMax31855Progname { get; private set; } = null!;
    public Config<int> ExamplesMax31855Priority { get; private set; } = null!;
    public Config<int> ExamplesMax31855Stacksize { get; private set; } = null!;

    internal Max31855Menu()
    {
        ExamplesMax31855 = this.Config<Tristate>("EXAMPLES_MAX31855")
            .Prompt("\"max31855\" example")
            .Default(static () => false)
            .Help("Enable the \\\"max31855, World!\\\" example");

        if (Symbols.ExamplesMax31855.Raw)
        {
            ExamplesMax31855Progname = this.Config<string>("EXAMPLES_MAX31855_PROGNAME")
                .Prompt("Program name")
                .Default("max31855")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesMax31855Priority = this.Config<int>("EXAMPLES_MAX31855_PRIORITY")
                .Prompt("max31855 task priority")
                .Default(100);

            ExamplesMax31855Stacksize = this.Config<int>("EXAMPLES_MAX31855_STACKSIZE")
                .Prompt("max31855 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
