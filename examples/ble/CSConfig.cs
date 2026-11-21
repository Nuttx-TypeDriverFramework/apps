using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Ble;

internal sealed class BleMenu : Menu
{
    public Config<Tristate> ExamplesBle { get; private set; } = null!;
    public Config<string> ExamplesBleProgname { get; private set; } = null!;
    public Config<int> ExamplesBlePriority { get; private set; } = null!;
    public Config<int> ExamplesBleStacksize { get; private set; } = null!;
    public Config<bool> ExamplesBleUseBme680 { get; private set; } = null!;

    internal BleMenu()
    {
        if (Symbols.WirelessBluetooth.Value)
        {
            ExamplesBle = this.Config<Tristate>("EXAMPLES_BLE")
                .Prompt("BLE sensor reading example")
                .Default(static () => false)
                .Help("Enable the BLE example");
        }

        if (Symbols.ExamplesBle.Raw)
        {
            ExamplesBleProgname = this.Config<string>("EXAMPLES_BLE_PROGNAME")
                .Prompt("Program name")
                .Default("ble")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesBlePriority = this.Config<int>("EXAMPLES_BLE_PRIORITY")
                .Prompt("BLE task priority")
                .Default(100);

            ExamplesBleStacksize = this.Config<int>("EXAMPLES_BLE_STACKSIZE")
                .Prompt("BLE stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            if (Symbols.SensorsBme680.Value)
            {
                ExamplesBleUseBme680 = this.Config<bool>("EXAMPLES_BLE_USE_BME680")
                    .Prompt("Use BME680 sensor data")
                    .Default(false)
                    .Help("If enabled, use real BME680 sensor data. If disabled, use dummy data.");
            }
        }
    }
}
