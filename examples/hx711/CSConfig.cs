using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Hx711;

internal sealed class Hx711Menu : Menu
{
    public Config<Tristate> ExamplesHx711 { get; private set; } = null!;
    public Config<string> ExamplesHx711Progname { get; private set; } = null!;
    public Config<int> ExamplesHx711Priority { get; private set; } = null!;
    public Config<int> ExamplesHx711Stacksize { get; private set; } = null!;

    internal Hx711Menu()
    {
        ExamplesHx711 = this.Config<Tristate>("EXAMPLES_HX711")
            .Prompt("HX711 driver example")
            .Default(static () => false)
            .Help("Enable the HX711 example. This program is also useful during\ndevelopment as it's possible to manipulate and dump hx711\nsettings, as well as print conversions to terminal.");
        if (Symbols.ExamplesHx711.Raw)
        {
            Symbols.AdcHx711.Value = true;
        }

        if (Symbols.ExamplesHx711.Raw)
        {
            ExamplesHx711Progname = this.Config<string>("EXAMPLES_HX711_PROGNAME")
                .Prompt("Program name")
                .Default("hx711")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesHx711Priority = this.Config<int>("EXAMPLES_HX711_PRIORITY")
                .Prompt("hx711 task priority")
                .Default(100);

            ExamplesHx711Stacksize = this.Config<int>("EXAMPLES_HX711_STACKSIZE")
                .Prompt("hx711 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
