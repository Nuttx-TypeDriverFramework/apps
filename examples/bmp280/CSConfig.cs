using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Bmp280;

internal sealed class Bmp280Menu : Menu
{
    public Config<Tristate> ExamplesBmp280 { get; private set; } = null!;
    public Config<string> ExamplesBmp280Progname { get; private set; } = null!;
    public Config<int> ExamplesBmp280Priority { get; private set; } = null!;
    public Config<int> ExamplesBmp280Stacksize { get; private set; } = null!;

    internal Bmp280Menu()
    {
        if (Symbols.SensorsBmp280.Value)
        {
            ExamplesBmp280 = this.Config<Tristate>("EXAMPLES_BMP280")
                .Prompt("BMP280 Barometer sensor example")
                .Default(static () => false)
                .Help("Enable the BMP280 example");
        }

        if (Symbols.ExamplesBmp280.Raw)
        {
            ExamplesBmp280Progname = this.Config<string>("EXAMPLES_BMP280_PROGNAME")
                .Prompt("Program name")
                .Default("bmp280")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesBmp280Priority = this.Config<int>("EXAMPLES_BMP280_PRIORITY")
                .Prompt("BMP280 task priority")
                .Default(100);

            ExamplesBmp280Stacksize = this.Config<int>("EXAMPLES_BMP280_STACKSIZE")
                .Prompt("BMP280 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
