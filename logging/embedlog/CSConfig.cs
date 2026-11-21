using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Logging.Embedlog;

internal sealed class EmbedlogMenu : Menu
{
    public Config<bool> LoggingEmbedlog { get; private set; } = null!;
    public Config<bool> EmbedlogEnablePthread { get; private set; } = null!;
    public Config<bool> EmbedlogEnableOutFile { get; private set; } = null!;
    public Config<bool> EmbedlogEnableBinaryLogs { get; private set; } = null!;
    public Config<bool> EmbedlogEnableOutStderr { get; private set; } = null!;
    public Config<bool> EmbedlogEnableOutTty { get; private set; } = null!;
    public Config<bool> EmbedlogEnableOutCustom { get; private set; } = null!;
    public Config<bool> EmbedlogEnableTimestamp { get; private set; } = null!;
    public Config<bool> EmbedlogEnableFractions { get; private set; } = null!;
    public Config<bool> EmbedlogEnablePrefix { get; private set; } = null!;
    public Config<int> EmbedlogPrefixMax { get; private set; } = null!;
    public Config<bool> EmbedlogEnableFinfo { get; private set; } = null!;
    public Config<int> EmbedlogFlenMax { get; private set; } = null!;
    public Config<bool> EmbedlogEnableFuncinfo { get; private set; } = null!;
    public Config<int> EmbedlogFunclenMax { get; private set; } = null!;
    public Config<bool> EmbedlogEnableColors { get; private set; } = null!;
    public Config<int> EmbedlogLogMax { get; private set; } = null!;
    public Config<int> EmbedlogMemLineSize { get; private set; } = null!;
    public Config<bool> EmbedlogDemoPrograms { get; private set; } = null!;
    public Config<int> EmbedlogDemoProgramsPriority { get; private set; } = null!;
    public Config<int> EmbedlogDemoProgramsStacksize { get; private set; } = null!;

    internal EmbedlogMenu()
    {
        LoggingEmbedlog = this.Config<bool>("LOGGING_EMBEDLOG", isMenu: true)
            .Prompt("embedlog library")
            .Default(false)
            .Help("Highly configurable logger for embedded devices. Documentation and\nmore info available on: https://embedlog.bofc.pl (don't worry,\nit's in english). Note: none of the options define how embedlog\nwill behave, it will simply configure whether given feature can be\nenabled in runtime or no. So enabling CONFIG_EMBEDLOG_ENABLE_TIMESTAMP\nwon't make logger to add timestamp to every message - you will have to\nalso enable timestamp in runtime object. But when\nCONFIG_EMBEDLOG_ENABLE_TIMESTAMP is disabled, setting timestamp print\nin runtime will make no difference and timestamp still will not be\nprinted.\n\nLibrary is licensed under BSD 2-clause license. See LICENSE file in\nthe downloaded code for license details");

        if (LoggingEmbedlog.Value)
        {
            if (!Symbols.DisablePthread.Value)
            {
                EmbedlogEnablePthread = this.Config<bool>("EMBEDLOG_ENABLE_PTHREAD")
                    .Prompt("Enable thread safety")
                    .Default(false)
                    .Help("When enabled, you will be able to configure embedlog to use\nEL_THREAD_SAFE option, which will provide full thread safety in all\ncircumstances. When printing to stdout or syslog, embedlog is\nhalf thread-safe. Buffer is allocated for each print call, so\ndifferent calls will not interfere with each other, but once\nbuffer is handed over to the kernel, logs might get mangled.\nTo make sure this does not happen, enable this and enable\nEL_THREAD_SAFE option in runtime.\n\nWhen multiple threads print to single file, this must be\nenabled, as there are global states in each 'el' object. If two\n'el' objects print into two separate files, you do not need\nthread safety.");
            }

            if (Symbols.DisablePthread.Value)
            {
                this.Comment("DISABLE_PTHREAD must be disabled to use thread safety");
            }

            EmbedlogEnableOutFile = this.Config<bool>("EMBEDLOG_ENABLE_OUT_FILE")
                .Prompt("Enable logging to file")
                .Default(false)
                .Help("If enabled, you will be able to store logs in a file (like on\nsdcard). Log rotation is available as well. Library automatically\nhandles cases when files are deleted or mountpoint disappears and\nappear again (like sd card switch). Disabling this will result in\nsmaller code.");

            if (EmbedlogEnableOutFile.Value)
            {
                EmbedlogEnableBinaryLogs = this.Config<bool>("EMBEDLOG_ENABLE_BINARY_LOGS")
                    .Prompt("Enable binary logs")
                    .Default(false)
                    .Help("When enabled, you will be able to print binary data into file\nto save space (on block device). Note: you will not be able to\nread such logs with tools like 'less' or 'grep'. You will need to\ncreate own reader or use 'hexdump'.");
            }

            EmbedlogEnableOutStderr = this.Config<bool>("EMBEDLOG_ENABLE_OUT_STDERR")
                .Prompt("Enable logging to standard error")
                .Default(true)
                .Help("If enabled, you will be able to log messages to standard error (stderr)\nand/or standard output (stdout).");

            EmbedlogEnableOutTty = this.Config<bool>("EMBEDLOG_ENABLE_OUT_TTY")
                .Prompt("Enable printing to tty device")
                .Default(true)
                .Help("If enabled, you will be able to configure logger to print directly\nto tty serial device (like /dev/ttyS1). This might be useful if you\nwant to have nsh in one tty and logs on the other. This is suitable\nif only one task will be printing logs to one tty, if you want\nmultiple tasks to print into one tty, it's better to enable syslog\nprinting and the syslog handle it.");

            EmbedlogEnableOutCustom = this.Config<bool>("EMBEDLOG_ENABLE_OUT_CUSTOM")
                .Prompt("Enable custom logging function")
                .Default(false)
                .Help("When enabled, you will be able to define own function that accepts\nfully constructed log message as 'const char *'");

            EmbedlogEnableTimestamp = this.Config<bool>("EMBEDLOG_ENABLE_TIMESTAMP")
                .Prompt("Enable timestamp in messages")
                .Default(true)
                .Help("If enabled, you will be able to configure logger to add timestamp to\nevery logged message.");

            if (EmbedlogEnableTimestamp.Value)
            {
                EmbedlogEnableFractions = this.Config<bool>("EMBEDLOG_ENABLE_FRACTIONS")
                    .Prompt("Enable fractions of seconds")
                    .Default(true)
                    .Help("If enabled, you will be able to configure logger to add fractions of\nseconds to timestamp");
            }

            EmbedlogEnablePrefix = this.Config<bool>("EMBEDLOG_ENABLE_PREFIX")
                .Prompt("Enable prefix")
                .Default(false)
                .Help("If enabled, you will be able to set prefix that will be added to\neach message logged by embedlog. Useful when multiple tasks print\nto one tty (via syslog) and you need an easy way to know which program\nprinted given log message.");

            if (EmbedlogEnablePrefix.Value)
            {
                EmbedlogPrefixMax = this.Config<int>("EMBEDLOG_PREFIX_MAX")
                    .Prompt("Max prefix length")
                    .Default(16)
                    .Help("Maximum length of prefix that can be printed. If prefix exceeds this\nvalue it will be truncated.");
            }

            EmbedlogEnableFinfo = this.Config<bool>("EMBEDLOG_ENABLE_FINFO")
                .Prompt("Enable file info")
                .Default(true)
                .Help("If enabled, you will be able to turn on information about location\nof the log. This uses __FILE__ and __LINE__ macros.");

            if (EmbedlogEnableFinfo.Value)
            {
                EmbedlogFlenMax = this.Config<int>("EMBEDLOG_FLEN_MAX")
                    .Prompt("Max file name in finfo")
                    .Default(16)
                    .Help("finfo look like this\n\n        [filename.c:123]\n\nthis parameter defines how long \"filename.c\" can be, if file name\nexceeds this value it will be truncated.");

                EmbedlogEnableFuncinfo = this.Config<bool>("EMBEDLOG_ENABLE_FUNCINFO")
                    .Prompt("Enable function info in log")
                    .Default(true)
                    .Help("When enabled, embedlog can be configured to add information\nabout function name from which log originated. This uses __func__\nmacro, so you need compiler that supports that. This macro was\nintroduced in c99 standard.");

                if (EmbedlogEnableFuncinfo.Value)
                {
                    EmbedlogFunclenMax = this.Config<int>("EMBEDLOG_FUNCLEN_MAX")
                        .Prompt("Max length of function to print")
                        .Default(16)
                        .Help("Max length of function name to print. If function is longer than\nthis value, it will be truncated. This directly impacts size of\nbuffer for each 'el' object allocated.");
                }
            }

            if (!EmbedlogEnableFinfo.Value)
            {
                this.Comment("Function info requires EMBEDLOG_ENABLE_FINFO");
            }

            EmbedlogEnableColors = this.Config<bool>("EMBEDLOG_ENABLE_COLORS")
                .Prompt("Enable output colors")
                .Default(false)
                .Help("If enabled, you will be able to turn on ANSI colors for messages\nwith different log severities. Disabling this will result in smaller\ncode.");

            EmbedlogLogMax = this.Config<int>("EMBEDLOG_LOG_MAX")
                .Prompt("Max length of log message")
                .Default(128)
                .Help("Maximum length of single log message. This defines length of finall\nmessage, so message \"foo() returned %s\" may consume for example\n200 bytes since '%s' may be a long string. Metadata like timestamp\nor file info uses this space too. Output log will be truncated if\nit exceeds this value. Lowering/increasing will result in\nappropriate higher/lower stack usage.");

            EmbedlogMemLineSize = this.Config<int>("EMBEDLOG_MEM_LINE_SIZE")
                .Prompt("Number of bytes in line")
                .Default(16)
                .Help("How many bytes of memory to print in a single line of el_pmemory call.\nCheck https://embedlog.bofc.pl/manuals/el_pmemory.3.html\nfor more information about this.");

            EmbedlogDemoPrograms = this.Config<bool>("EMBEDLOG_DEMO_PROGRAMS")
                .Prompt("Compile demo programs")
                .Default(false)
                .Help("Compile demo programs that visualise how embedlog works. Also good\nfor checking if embedlog behaves correctly.");

            if (EmbedlogDemoPrograms.Value)
            {
                EmbedlogDemoProgramsPriority = this.Config<int>("EMBEDLOG_DEMO_PROGRAMS_PRIORITY")
                    .Prompt("embedlog demo programs task priority")
                    .Default(100);

                EmbedlogDemoProgramsStacksize = this.Config<int>("EMBEDLOG_DEMO_PROGRAMS_STACKSIZE")
                    .Prompt("embedlog demo programs stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);
            }
        }
    }
}
