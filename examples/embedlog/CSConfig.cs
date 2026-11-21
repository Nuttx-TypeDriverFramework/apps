using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Embedlog;

internal sealed class EmbedlogMenu : Menu
{
    public Config<Tristate> ExamplesEmbedlog { get; private set; } = null!;
    public Config<bool> ExamplesEmbedlogStripAllStrings { get; private set; } = null!;
    public Config<string> ExamplesEmbedlogProgname { get; private set; } = null!;
    public Config<int> ExamplesEmbedlogPriority { get; private set; } = null!;
    public Config<int> ExamplesEmbedlogStacksize { get; private set; } = null!;

    internal EmbedlogMenu()
    {
        if (Symbols.LoggingEmbedlog.Value)
        {
            ExamplesEmbedlog = this.Config<Tristate>("EXAMPLES_EMBEDLOG")
                .Prompt("embedlog example")
                .Default(static () => false)
                .Help("Enable the \"embedlog\" example.");
            if (Symbols.ExamplesEmbedlog.Raw)
            {
                Symbols.EmbedlogEnableOutFile.Value = true;
                Symbols.EmbedlogEnableOutStderr.Value = true;
                Symbols.EmbedlogEnableOutTty.Value = true;
                Symbols.EmbedlogEnableOutCustom.Value = true;
                Symbols.EmbedlogEnableBinaryLogs.Value = true;
                Symbols.EmbedlogEnableTimestamp.Value = true;
                Symbols.EmbedlogEnableFractions.Value = true;
                Symbols.EmbedlogEnablePrefix.Value = true;
                Symbols.EmbedlogEnableFinfo.Value = true;
                Symbols.EmbedlogEnableColors.Value = true;
            }

            if (Symbols.ExamplesEmbedlog.Raw)
            {
                ExamplesEmbedlogStripAllStrings = this.Config<bool>("EXAMPLES_EMBEDLOG_STRIP_ALL_STRINGS")
                    .Prompt("Disable embedlog (strip)")
                    .Default(false)
                    .Help("Enabled embedlog so you can disable it... sounds about right.\n\nEnable this to replace all embedlog function calls with stub\nfunctions that always return OK. This will effectively strip\nfinal binary from all log strings making code considerably\nsmaller.\n\nThis may be useful in two cases (at least):\n\n1) You develop your app on bigger version of target MCU, on\nwhich you have a lot of memory. So on that version of the\nbuild you can afford to enable good diagnostic logs. But\nfinal image may be run on smaller version, on which logs\nwould not fit. In that case you can strip binary in final\nproduction image. Thanks to that you will get logs in dev\nenv, but still maintain small footprint on production build.\n\n2) You want to hide implementation details that could be\nleaked with debug logs from final image.\n\nIt only makes sense to enable this on production type builds.\nLinker will optimize out embedlog and remove all unused\nfunctions, just as if embedlog was never built.\n\nEnabling this will render embedlog example useless - it\nwill not print anything, but example will stil compile\nand final image will be about 15kB smaller. But YMMV\ndepending how much strings you have in project.");

                ExamplesEmbedlogProgname = this.Config<string>("EXAMPLES_EMBEDLOG_PROGNAME")
                    .Prompt("Program name")
                    .Default("embedlog")
                    .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

                ExamplesEmbedlogPriority = this.Config<int>("EXAMPLES_EMBEDLOG_PRIORITY")
                    .Prompt("embedlog example task priority")
                    .Default(100);

                ExamplesEmbedlogStacksize = this.Config<int>("EXAMPLES_EMBEDLOG_STACKSIZE")
                    .Prompt("embedlog example stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);
            }
        }
    }
}
