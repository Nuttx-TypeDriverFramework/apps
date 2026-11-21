using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Bme680;

internal sealed class Bme680Menu : Menu
{
    public Config<Tristate> ExamplesBme680 { get; private set; } = null!;
    public Config<string> ExamplesBme680Progname { get; private set; } = null!;
    public Config<int> ExamplesBme680Priority { get; private set; } = null!;
    public Config<int> ExamplesBme680Stacksize { get; private set; } = null!;

    internal Bme680Menu()
    {
        if (Symbols.SensorsBme680.Value)
        {
            ExamplesBme680 = this.Config<Tristate>("EXAMPLES_BME680")
                .Prompt("BME680 sensor example")
                .Default(static () => false)
                .Help("Enable the BME680 example");
        }

        if (Symbols.ExamplesBme680.Raw)
        {
            ExamplesBme680Progname = this.Config<string>("EXAMPLES_BME680_PROGNAME")
                .Prompt("Program name")
                .Default("bme680")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesBme680Priority = this.Config<int>("EXAMPLES_BME680_PRIORITY")
                .Prompt("BME680 task priority")
                .Default(100);

            ExamplesBme680Stacksize = this.Config<int>("EXAMPLES_BME680_STACKSIZE")
                .Prompt("BME680 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
