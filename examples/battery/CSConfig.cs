using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Battery;

internal sealed class BatteryMenu : Menu
{
    public Config<Tristate> ExamplesBattery { get; private set; } = null!;
    public Config<string> ExamplesBatteryProgname { get; private set; } = null!;
    public Config<string> ExamplesBatteryDevname { get; private set; } = null!;
    public Config<int> ExamplesBatteryPriority { get; private set; } = null!;
    public Config<int> ExamplesBatteryStacksize { get; private set; } = null!;

    internal BatteryMenu()
    {
        if (Symbols.BatteryCharger.Value || Symbols.BatteryGauge.Value || Symbols.BatteryMonitor.Value)
        {
            ExamplesBattery = this.Config<Tristate>("EXAMPLES_BATTERY")
                .Prompt("Battery monitor example")
                .Default(static () => false)
                .Help("Enable the battery monitor example");
        }

        if (Symbols.ExamplesBattery.Raw)
        {
            ExamplesBatteryProgname = this.Config<string>("EXAMPLES_BATTERY_PROGNAME")
                .Prompt("Program name")
                .Default("batt")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesBatteryDevname = this.Config<string>("EXAMPLES_BATTERY_DEVNAME")
                .Prompt("Battery charger device name")
                .Default("/dev/batt0");

            ExamplesBatteryPriority = this.Config<int>("EXAMPLES_BATTERY_PRIORITY")
                .Prompt("Battery task priority")
                .Default(100);

            ExamplesBatteryStacksize = this.Config<int>("EXAMPLES_BATTERY_STACKSIZE")
                .Prompt("Battery stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
