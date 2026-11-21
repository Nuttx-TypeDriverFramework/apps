using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Sht3x;

internal sealed class Sht3xMenu : Menu
{
    public Config<Tristate> ExamplesSht3x { get; private set; } = null!;
    public Config<string> ExamplesSht3xProgname { get; private set; } = null!;
    public Config<int> ExamplesSht3xPriority { get; private set; } = null!;
    public Config<int> ExamplesSht3xStacksize { get; private set; } = null!;

    internal Sht3xMenu()
    {
        if (Symbols.SensorsSht3x.Value)
        {
            ExamplesSht3x = this.Config<Tristate>("EXAMPLES_SHT3X")
                .Prompt("SHT3x sensor example")
                .Default(static () => false)
                .Help("Enable the SHT3x sensor example");
        }

        if (Symbols.ExamplesSht3x.Raw)
        {
            ExamplesSht3xProgname = this.Config<string>("EXAMPLES_SHT3X_PROGNAME")
                .Prompt("Program name")
                .Default("sht3x")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesSht3xPriority = this.Config<int>("EXAMPLES_SHT3X_PRIORITY")
                .Prompt("SHT3x task priority")
                .Default(100);

            ExamplesSht3xStacksize = this.Config<int>("EXAMPLES_SHT3X_STACKSIZE")
                .Prompt("SHT3X stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
