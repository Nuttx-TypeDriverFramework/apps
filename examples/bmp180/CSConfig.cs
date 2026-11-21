using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Bmp180;

internal sealed class Bmp180Menu : Menu
{
    public Config<Tristate> ExamplesBmp180 { get; private set; } = null!;
    public Config<string> ExamplesBmp180Progname { get; private set; } = null!;
    public Config<int> ExamplesBmp180Priority { get; private set; } = null!;
    public Config<int> ExamplesBmp180Stacksize { get; private set; } = null!;

    internal Bmp180Menu()
    {
        if (Symbols.SensorsBmp180.Value)
        {
            ExamplesBmp180 = this.Config<Tristate>("EXAMPLES_BMP180")
                .Prompt("BMP180 Barometer sensor example")
                .Default(static () => false)
                .Help("Enable the BMP180 example");
        }

        if (Symbols.ExamplesBmp180.Raw)
        {
            ExamplesBmp180Progname = this.Config<string>("EXAMPLES_BMP180_PROGNAME")
                .Prompt("Program name")
                .Default("bmp180")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesBmp180Priority = this.Config<int>("EXAMPLES_BMP180_PRIORITY")
                .Prompt("BMP180 task priority")
                .Default(100);

            ExamplesBmp180Stacksize = this.Config<int>("EXAMPLES_BMP180_STACKSIZE")
                .Prompt("BMP180 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
