using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Esp8266;

internal sealed class Esp8266Menu : Menu
{
    public Config<bool> NetutilsEsp8266 { get; private set; } = null!;
    public Config<string> NetutilsEsp8266DevPath { get; private set; } = null!;
    public Config<int> NetutilsEsp8266Baudrate { get; private set; } = null!;
    public Config<int> NetutilsEsp8266Maxtxlen { get; private set; } = null!;
    public Config<int> NetutilsEsp8266Maxrxlen { get; private set; } = null!;
    public Config<int> NetutilsEsp8266WorkerBufLen { get; private set; } = null!;
    public Config<int> NetutilsEsp8266Threadprio { get; private set; } = null!;

    internal Esp8266Menu()
    {
        NetutilsEsp8266 = this.Config<bool>("NETUTILS_ESP8266")
            .Prompt("ESP8266")
            .Default(false)
            .Help("Enable support for ESP8266 application interface.");
        if (Symbols.NetutilsEsp8266.Value)
        {
            Symbols.ArchHaveNet.Value = true;
        }

        if (NetutilsEsp8266.Value)
        {
            NetutilsEsp8266DevPath = this.Config<string>("NETUTILS_ESP8266_DEV_PATH")
                .Prompt("Serial device path")
                .Default("/dev/ttyS1");

            NetutilsEsp8266Baudrate = this.Config<int>("NETUTILS_ESP8266_BAUDRATE")
                .Prompt("Serial BAUD rate")
                .Default(115200);

            NetutilsEsp8266Maxtxlen = this.Config<int>("NETUTILS_ESP8266_MAXTXLEN")
                .Prompt("Max. TX length")
                .Default(256);

            NetutilsEsp8266Maxrxlen = this.Config<int>("NETUTILS_ESP8266_MAXRXLEN")
                .Prompt("Max. RX length")
                .Default(256);

            NetutilsEsp8266WorkerBufLen = this.Config<int>("NETUTILS_ESP8266_WORKER_BUF_LEN")
                .Prompt("Max. Worker RX length")
                .Default(256);

            NetutilsEsp8266Threadprio = this.Config<int>("NETUTILS_ESP8266_THREADPRIO")
                .Prompt("Worker thread priority")
                .Default(100);
        }
    }
}
