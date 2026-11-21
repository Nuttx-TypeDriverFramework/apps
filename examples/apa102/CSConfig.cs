using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Apa102;

internal sealed class Apa102Menu : Menu
{
    public Config<Tristate> ExamplesApa102 { get; private set; } = null!;
    public Config<string> ExamplesApa102Progname { get; private set; } = null!;

    internal Apa102Menu()
    {
        if (Symbols.LcdApa102.Value)
        {
            ExamplesApa102 = this.Config<Tristate>("EXAMPLES_APA102")
                .Prompt("APA102 LED Strip example")
                .Default(static () => false)
                .Help("Enable the APA102 example");
        }

        if (Symbols.ExamplesApa102.Raw)
        {
            ExamplesApa102Progname = this.Config<string>("EXAMPLES_APA102_PROGNAME")
                .Prompt("Program name")
                .Default("apa102")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");
        }
    }
}
