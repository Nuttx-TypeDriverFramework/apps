using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Nrf24l01Btle;

internal sealed class Nrf24l01BtleMenu : Menu
{
    public Config<Tristate> ExamplesNrf24l01Btle { get; private set; } = null!;
    public Config<string> ExamplesNrf24l01BtleProgname { get; private set; } = null!;
    public Config<int> ExamplesNrf24l01BtlePriority { get; private set; } = null!;
    public Config<int> ExamplesNrf24l01BtleStacksize { get; private set; } = null!;
    public Config<bool> ExamplesNrf24l01BtleRandMac { get; private set; } = null!;
    public Config<Tristate> Nrf24l01BtleDht11 { get; private set; } = null!;

    internal Nrf24l01BtleMenu()
    {
        if (Symbols.DriversWireless.Value)
        {
            ExamplesNrf24l01Btle = this.Config<Tristate>("EXAMPLES_NRF24L01_BTLE")
                .Prompt("Use nRF24L01 emulates a nRF8001 temperature beacon")
                .Default(static () => false)
                .Help("Emulates a nRF8001 temperature beacon,reads temperature\nfrom a DHT11 and sends it via BTLE.Compatible with Nordic\nSemiconductor apps such as nRF Master Control Panel or\nnRF Temp 2.0.");
        }

        if (Symbols.ExamplesNrf24l01Btle.Raw)
        {
            ExamplesNrf24l01BtleProgname = this.Config<string>("EXAMPLES_NRF24L01_BTLE_PROGNAME")
                .Prompt("Program name")
                .Default("btle")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesNrf24l01BtlePriority = this.Config<int>("EXAMPLES_NRF24L01_BTLE_PRIORITY")
                .Prompt("Dhtxx task priority")
                .Default(100);

            ExamplesNrf24l01BtleStacksize = this.Config<int>("EXAMPLES_NRF24L01_BTLE_STACKSIZE")
                .Prompt("Dhtxx stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesNrf24l01BtleRandMac = this.Config<bool>("EXAMPLES_NRF24L01_BTLE_RAND_MAC")
                .Prompt("Use the Rand() to generate MAC")
                .Default(false);

            if (Symbols.SensorsDhtxx.Value)
            {
                Nrf24l01BtleDht11 = this.Config<Tristate>("NRF24L01_BTLE_DHT11")
                    .Prompt("Use the DHTxx humidity/temperature sensor.")
                    .Default(static () => false)
                    .Help("Enable driver support for the DHTxx humidity/temperature sensor.");
            }
        }
    }
}
