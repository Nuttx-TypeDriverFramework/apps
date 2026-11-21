using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Sensortest;

internal sealed class SensortestMenu : Menu
{
    public Config<Tristate> SystemSensortest { get; private set; } = null!;
    public Config<string> SystemSensortestProgname { get; private set; } = null!;
    public Config<int> SystemSensortestPriority { get; private set; } = null!;
    public Config<int> SystemSensortestStacksize { get; private set; } = null!;

    internal SensortestMenu()
    {
        if (Symbols.Sensors.Value && Symbols.EnableAllSignals.Value)
        {
            SystemSensortest = this.Config<Tristate>("SYSTEM_SENSORTEST")
                .Prompt("Sensor driver test")
                .Default(static () => false)
                .Help("Enable the Sensor driver test");
        }

        if (Symbols.SystemSensortest.Raw)
        {
            SystemSensortestProgname = this.Config<string>("SYSTEM_SENSORTEST_PROGNAME")
                .Prompt("Program name")
                .Default("sensortest")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SystemSensortestPriority = this.Config<int>("SYSTEM_SENSORTEST_PRIORITY")
                .Prompt("Sensor driver test task priority")
                .Default(100);

            SystemSensortestStacksize = this.Config<int>("SYSTEM_SENSORTEST_STACKSIZE")
                .Prompt("Sensor driver test stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
