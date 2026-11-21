using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Lm75;

internal sealed class Lm75Menu : Menu
{
    public enum TemperatureUnits { Fahrenheit, Celsius }
    public Config<Tristate> SystemLm75 { get; private set; } = null!;
    public Config<string> SystemLm75Devname { get; private set; } = null!;
    public Choice<TemperatureUnits> SelectedTemperatureUnits { get; private set; } = null!;
    public Config<int> SystemLm75Stacksize { get; private set; } = null!;
    public Config<int> SystemLm75Priority { get; private set; } = null!;

    internal Lm75Menu()
    {
        if (Symbols.Lm75I2c.Value)
        {
            SystemLm75 = this.Config<Tristate>("SYSTEM_LM75", isMenu: true)
                .Prompt("Temperature")
                .Default(static () => false)
                .Help("Enable support for the NSH temp command.  This command will read the\ncurrent temperature from an LM-75 (or compatible) temperature sensor\nand show the temperature on stdout.");
        }

        if (Symbols.SystemLm75.Raw)
        {
            SystemLm75Devname = this.Config<string>("SYSTEM_LM75_DEVNAME")
                .Prompt("Temperature sensing device")
                .Default("/dev/temp");

            SelectedTemperatureUnits = this.Choice<TemperatureUnits>(choice =>
            {
                choice.Prompt("Temperature units");
                choice.Default(TemperatureUnits.Fahrenheit);

                choice.Option(TemperatureUnits.Fahrenheit, "SYSTEM_LM75_FAHRENHEIT", "Fahrenheit");

                choice.Option(TemperatureUnits.Celsius, "SYSTEM_LM75_CELSIUS", "Celsius");
            });

            SystemLm75Stacksize = this.Config<int>("SYSTEM_LM75_STACKSIZE")
                .Prompt("Stack size (bytes)")
                .Default(1024);

            SystemLm75Priority = this.Config<int>("SYSTEM_LM75_PRIORITY")
                .Prompt("Command priority")
                .Default(100);
        }
    }
}
