using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Nxscope;

internal sealed class NxscopeMenu : Menu
{
    public Config<Tristate> ExamplesNxscope { get; private set; } = null!;
    public Config<string> ExamplesNxscopeProgname { get; private set; } = null!;
    public Config<int> ExamplesNxscopePriority { get; private set; } = null!;
    public Config<int> ExamplesNxscopeStacksize { get; private set; } = null!;
    public Config<string> ExamplesNxscopeSerialPath { get; private set; } = null!;
    public Config<int> ExamplesNxscopeSerialBaud { get; private set; } = null!;
    public Config<bool> ExamplesNxscopeCdcacm { get; private set; } = null!;
    public Config<int> ExamplesNxscopeUdpPort { get; private set; } = null!;
    public Config<bool> ExamplesNxscopeForceEnable { get; private set; } = null!;
    public Config<int> ExamplesNxscopeStreambufLen { get; private set; } = null!;
    public Config<int> ExamplesNxscopeRxbufLen { get; private set; } = null!;
    public Config<bool> ExamplesNxscopeCharlog { get; private set; } = null!;
    public Config<int> ExamplesNxscopeCribufLen { get; private set; } = null!;
    public Config<int> ExamplesNxscopeRxPadding { get; private set; } = null!;
    public Config<bool> ExamplesNxscopeTimer { get; private set; } = null!;
    public Config<int> ExamplesNxscopeMainInterval { get; private set; } = null!;
    public Config<string> ExamplesNxscopeTimerPath { get; private set; } = null!;
    public Config<int> ExamplesNxscopeTimerSigno { get; private set; } = null!;
    public Config<int> ExamplesNxscopeTimerInterval { get; private set; } = null!;

    internal NxscopeMenu()
    {
        if (Symbols.LoggingNxscope.Value)
        {
            ExamplesNxscope = this.Config<Tristate>("EXAMPLES_NXSCOPE")
                .Prompt("nxscope example")
                .Default(static () => false)
                .Help("Enable the nxscope example");
        }

        if (Symbols.ExamplesNxscope.Raw)
        {
            ExamplesNxscopeProgname = this.Config<string>("EXAMPLES_NXSCOPE_PROGNAME")
                .Prompt("Program name")
                .Default("nxscope");

            ExamplesNxscopePriority = this.Config<int>("EXAMPLES_NXSCOPE_PRIORITY")
                .Prompt("nxscope task priority")
                .Default(100);

            ExamplesNxscopeStacksize = this.Config<int>("EXAMPLES_NXSCOPE_STACKSIZE")
                .Prompt("nxscope stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            if (Symbols.LoggingNxscopeIntfSerial.Value)
            {
                ExamplesNxscopeSerialPath = this.Config<string>("EXAMPLES_NXSCOPE_SERIAL_PATH")
                    .Prompt("nxscope serial path")
                    .Default("/dev/ttyUSB0");

                ExamplesNxscopeSerialBaud = this.Config<int>("EXAMPLES_NXSCOPE_SERIAL_BAUD")
                    .Prompt("nxscope serial baud")
                    .Default(115200)
                    .Help("Ignored if set to 0 (for example for RTT interface)");

                if (Symbols.Cdcacm.Value)
                {
                    ExamplesNxscopeCdcacm = this.Config<bool>("EXAMPLES_NXSCOPE_CDCACM")
                        .Prompt("nxscope CDCACM device support")
                        .Default(false);
                }
            }

            if (Symbols.LoggingNxscopeIntfUdp.Value)
            {
                ExamplesNxscopeUdpPort = this.Config<int>("EXAMPLES_NXSCOPE_UDP_PORT")
                    .Prompt("nxscope UDP local port")
                    .Default(50000)
                    .Range(static () => RuleValue.From("1"), static () => RuleValue.From("65535"));
            }

            ExamplesNxscopeForceEnable = this.Config<bool>("EXAMPLES_NXSCOPE_FORCE_ENABLE")
                .Prompt("nxscope force enable")
                .Default(false);

            ExamplesNxscopeStreambufLen = this.Config<int>("EXAMPLES_NXSCOPE_STREAMBUF_LEN")
                .Prompt("nxscope stream buffer length")
                .Default(512);

            ExamplesNxscopeRxbufLen = this.Config<int>("EXAMPLES_NXSCOPE_RXBUF_LEN")
                .Prompt("nxscope RX buffer length")
                .Default(32);

            ExamplesNxscopeCharlog = this.Config<bool>("EXAMPLES_NXSCOPE_CHARLOG")
                .Prompt("nxscope send text message over channel 19")
                .Default(false);

            if (Symbols.LoggingNxscopeCrichannels.Value)
            {
                ExamplesNxscopeCribufLen = this.Config<int>("EXAMPLES_NXSCOPE_CRIBUF_LEN")
                    .Prompt("nxscope critical channels buffer length")
                    .Default(32);
            }

            ExamplesNxscopeRxPadding = this.Config<int>("EXAMPLES_NXSCOPE_RX_PADDING")
                .Prompt("nxscope RX padding")
                .Default(0);

            ExamplesNxscopeTimer = this.Config<bool>("EXAMPLES_NXSCOPE_TIMER")
                .Prompt("nxscope use timer to wake up samples thread")
                .Default(false);

            ExamplesNxscopeMainInterval = this.Config<int>("EXAMPLES_NXSCOPE_MAIN_INTERVAL")
                .Prompt("nxscope main interval (microseconds)")
                .Default(100000)
                .Help("This value is responsible for the frequency at which stream\nframes will be sent and incoming frames will be received.");

            if (ExamplesNxscopeTimer.Value)
            {
                ExamplesNxscopeTimerPath = this.Config<string>("EXAMPLES_NXSCOPE_TIMER_PATH")
                    .Prompt("nxscope timer path")
                    .Default("/dev/timer0");

                ExamplesNxscopeTimerSigno = this.Config<int>("EXAMPLES_NXSCOPE_TIMER_SIGNO")
                    .Prompt("nxscope notification signal number")
                    .Default(32);

                ExamplesNxscopeTimerInterval = this.Config<int>("EXAMPLES_NXSCOPE_TIMER_INTERVAL")
                    .Prompt("nxscope timer interval (microseconds)")
                    .Default(100);
            }
        }
    }
}
