using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Sensorscope;

internal sealed class SensorscopeMenu : Menu
{
    public Config<bool> SystemSensorscope { get; private set; } = null!;
    public Config<string> SystemSensorscopeProgname { get; private set; } = null!;
    public Config<int> SystemSensorscopePriority { get; private set; } = null!;
    public Config<int> SystemSensorscopeStacksize { get; private set; } = null!;
    public Config<string> SystemSensorscopeSerialPath { get; private set; } = null!;
    public Config<int> SystemSensorscopeSerialBaud { get; private set; } = null!;
    public Config<bool> SystemSensorscopeCdcacm { get; private set; } = null!;
    public Config<bool> SystemSensorscopeForceEnable { get; private set; } = null!;
    public Config<int> SystemSensorscopeStreambufLen { get; private set; } = null!;
    public Config<int> SystemSensorscopeRxbufLen { get; private set; } = null!;
    public Config<int> SystemSensorscopeRxPadding { get; private set; } = null!;
    public Config<int> SystemSensorscopeMainInterval { get; private set; } = null!;
    public Config<int> SystemSensorscopeFetchInterval { get; private set; } = null!;

    internal SensorscopeMenu()
    {
        if (Symbols.LoggingNxscope.Value)
        {
            SystemSensorscope = this.Config<bool>("SYSTEM_SENSORSCOPE", isMenu: true)
                .Prompt("NxScope sensors stream app")
                .Default(false);
            if (Symbols.SystemSensorscope.Value)
            {
                Symbols.LoggingNxscopeIntfSerial.Value = true;
                Symbols.LoggingNxscopeProtoSer.Value = true;
            }
        }

        if (SystemSensorscope.Value)
        {
            SystemSensorscopeProgname = this.Config<string>("SYSTEM_SENSORSCOPE_PROGNAME")
                .Prompt("Program name")
                .Default("sensorscope");

            SystemSensorscopePriority = this.Config<int>("SYSTEM_SENSORSCOPE_PRIORITY")
                .Prompt("nxscope task priority")
                .Default(100);

            SystemSensorscopeStacksize = this.Config<int>("SYSTEM_SENSORSCOPE_STACKSIZE")
                .Prompt("nxscope stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SystemSensorscopeSerialPath = this.Config<string>("SYSTEM_SENSORSCOPE_SERIAL_PATH")
                .Prompt("nxscope serial path")
                .Default("/dev/ttyUSB0");

            SystemSensorscopeSerialBaud = this.Config<int>("SYSTEM_SENSORSCOPE_SERIAL_BAUD")
                .Prompt("nxscope serial baud")
                .Default(115200)
                .Help("Ignored if set to 0 (for example for RTT interface)");

            if (Symbols.Cdcacm.Value)
            {
                SystemSensorscopeCdcacm = this.Config<bool>("SYSTEM_SENSORSCOPE_CDCACM")
                    .Prompt("nxscope CDCACM device support")
                    .Default(false);
            }

            SystemSensorscopeForceEnable = this.Config<bool>("SYSTEM_SENSORSCOPE_FORCE_ENABLE")
                .Prompt("nxscope force enable")
                .Default(false);

            SystemSensorscopeStreambufLen = this.Config<int>("SYSTEM_SENSORSCOPE_STREAMBUF_LEN")
                .Prompt("nxscope stream buffer length")
                .Default(512);

            SystemSensorscopeRxbufLen = this.Config<int>("SYSTEM_SENSORSCOPE_RXBUF_LEN")
                .Prompt("nxscope RX buffer length")
                .Default(32);

            SystemSensorscopeRxPadding = this.Config<int>("SYSTEM_SENSORSCOPE_RX_PADDING")
                .Prompt("nxscope RX padding")
                .Default(0);

            SystemSensorscopeMainInterval = this.Config<int>("SYSTEM_SENSORSCOPE_MAIN_INTERVAL")
                .Prompt("nxscope main interval (microseconds)")
                .Default(100000)
                .Help("This value is responsible for the frequency at which stream\nframes will be sent and incoming frames will be received.");

            SystemSensorscopeFetchInterval = this.Config<int>("SYSTEM_SENSORSCOPE_FETCH_INTERVAL")
                .Prompt("nxscope sensor fetch interval (microseconds)")
                .Default(1000)
                .Help("This value is responsible for the frequency at which the sensors\nare read");
        }
    }
}
