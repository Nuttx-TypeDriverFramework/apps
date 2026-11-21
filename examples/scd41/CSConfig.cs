using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Scd41;

internal sealed class Scd41Menu : Menu
{
    public Config<Tristate> ExamplesScd41 { get; private set; } = null!;
    public Config<string> ExamplesScd41Progname { get; private set; } = null!;
    public Config<string> ExamplesScd41Devpath { get; private set; } = null!;
    public Config<int> ExamplesScd41Priority { get; private set; } = null!;
    public Config<int> ExamplesScd41Stacksize { get; private set; } = null!;

    internal Scd41Menu()
    {
        if (Symbols.SensorsScd41.Value)
        {
            ExamplesScd41 = this.Config<Tristate>("EXAMPLES_SCD41")
                .Prompt("SCD41 CO2 sensor example")
                .Default(static () => false)
                .Help("Enable the SCD41 CO2 sensor example");
        }

        if (Symbols.ExamplesScd41.Raw)
        {
            ExamplesScd41Progname = this.Config<string>("EXAMPLES_SCD41_PROGNAME")
                .Prompt("Program name")
                .Default("scd41")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesScd41Devpath = this.Config<string>("EXAMPLES_SCD41_DEVPATH")
                .Prompt("Device path")
                .Default("/dev/co2")
                .Help("The device path");

            ExamplesScd41Priority = this.Config<int>("EXAMPLES_SCD41_PRIORITY")
                .Prompt("scd41 task priority")
                .Default(100);

            ExamplesScd41Stacksize = this.Config<int>("EXAMPLES_SCD41_STACKSIZE")
                .Prompt("scd41 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
