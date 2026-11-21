using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Ina226;

internal sealed class Ina226Menu : Menu
{
    public Config<Tristate> ExamplesIna226 { get; private set; } = null!;
    public Config<string> ExamplesIna226Progname { get; private set; } = null!;
    public Config<int> Ina226Shuntval { get; private set; } = null!;
    public Config<string> Ina226DevicePath { get; private set; } = null!;
    public Config<int> ExamplesIna226Priority { get; private set; } = null!;
    public Config<int> ExamplesIna226Stacksize { get; private set; } = null!;

    internal Ina226Menu()
    {
        if (Symbols.SensorsIna226.Value)
        {
            ExamplesIna226 = this.Config<Tristate>("EXAMPLES_INA226")
                .Prompt("INA226 example")
                .Default(static () => false)
                .Help("Enable the INA226 example");
        }

        if (Symbols.ExamplesIna226.Raw)
        {
            ExamplesIna226Progname = this.Config<string>("EXAMPLES_INA226_PROGNAME")
                .Prompt("Program name")
                .Default("ina226")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            Ina226Shuntval = this.Config<int>("INA226_SHUNTVAL")
                .Prompt("Shunt resistor value in micro-ohms")
                .Default(5000)
                .Help("The shunt resistor value in micro-ohms.");

            Ina226DevicePath = this.Config<string>("INA226_DEVICE_PATH")
                .Prompt("INA226 device name")
                .Default("/dev/ina226")
                .Help("This is the name of the timer device that will be tested.");

            ExamplesIna226Priority = this.Config<int>("EXAMPLES_INA226_PRIORITY")
                .Prompt("INA226 task priority")
                .Default(100);

            ExamplesIna226Stacksize = this.Config<int>("EXAMPLES_INA226_STACKSIZE")
                .Prompt("INA226 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
