using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Mlearning.TfliteMicro;

internal sealed class TfliteMicroMenu : Menu
{
    public Config<bool> Tflitemicro { get; private set; } = null!;
    public Config<bool> TflitemicroDebug { get; private set; } = null!;
    public Config<bool> TflitemicroTool { get; private set; } = null!;
    public Config<bool> TflitemicroSyslog { get; private set; } = null!;
    public Config<int> TflitemicroSyslogLevel { get; private set; } = null!;
    public Config<int> TflitemicroToolPriority { get; private set; } = null!;
    public Config<int> TflitemicroToolStacksize { get; private set; } = null!;
    public Config<bool> TflitemicroHelloworld { get; private set; } = null!;
    public Config<int> TflitemicroHelloworldPriority { get; private set; } = null!;
    public Config<int> TflitemicroHelloworldStacksize { get; private set; } = null!;

    internal TfliteMicroMenu()
    {
        if (Symbols.SystemFlatbuffers.Value && Symbols.MathGemmlowp.Value && Symbols.MathKissfft.Value && Symbols.MathRuy.Value)
        {
            Tflitemicro = this.Config<bool>("TFLITEMICRO")
                .Prompt("TFLiteMicro")
                .Default(false);
        }

        if (Tflitemicro.Value)
        {
            TflitemicroDebug = this.Config<bool>("TFLITEMICRO_DEBUG")
                .Prompt("Print tflite-micro's debug message")
                .Default(false);

            TflitemicroTool = this.Config<bool>("TFLITEMICRO_TOOL")
                .Prompt("tflite-micro cmdline tool")
                .Default(false);

            TflitemicroSyslog = this.Config<bool>("TFLITEMICRO_SYSLOG")
                .Prompt("tflite-micro syslog backend")
                .Default(false);

            if (TflitemicroSyslog.Value)
            {
                TflitemicroSyslogLevel = this.Config<int>("TFLITEMICRO_SYSLOG_LEVEL")
                    .Prompt("tflite-micro syslog level")
                    .Default(6)
                    .Help("Syslog level mapping of tflm, This log level mapping is consistent\nwith the nuttx syslog level, please refer to syslog.h:\n\ndefine LOG_EMERG     0  /* System is unusable */\ndefine LOG_ALERT     1  /* Action must be taken immediately */\ndefine LOG_CRIT      2  /* Critical conditions */\ndefine LOG_ERR       3  /* Error conditions */\ndefine LOG_WARNING   4  /* Warning conditions */\ndefine LOG_NOTICE    5  /* Normal, but significant, condition */\ndefine LOG_INFO      6  /* Informational message */\ndefine LOG_DEBUG     7  /* Debug-level message */");
            }

            if (TflitemicroTool.Value)
            {
                TflitemicroToolPriority = this.Config<int>("TFLITEMICRO_TOOL_PRIORITY")
                    .Prompt("tflite-micro tool priority")
                    .Default(100);

                TflitemicroToolStacksize = this.Config<int>("TFLITEMICRO_TOOL_STACKSIZE")
                    .Prompt("tflite-micro tool stacksize")
                    .Default(4096);
            }

            TflitemicroHelloworld = this.Config<bool>("TFLITEMICRO_HELLOWORLD")
                .Prompt("Enable Tflite-micro hello world example")
                .Default(false);

            if (TflitemicroHelloworld.Value)
            {
                TflitemicroHelloworldPriority = this.Config<int>("TFLITEMICRO_HELLOWORLD_PRIORITY")
                    .Prompt("Tflite-micro hello world priority")
                    .Default(100);

                TflitemicroHelloworldStacksize = this.Config<int>("TFLITEMICRO_HELLOWORLD_STACKSIZE")
                    .Prompt("Tflite-micro hello world stacksize")
                    .Default(4096);
            }
        }
    }
}
