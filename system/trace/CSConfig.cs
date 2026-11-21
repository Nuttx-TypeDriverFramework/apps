using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Trace;

internal sealed class TraceMenu : Menu
{
    public Config<Tristate> SystemTrace { get; private set; } = null!;
    public Config<string> SystemTraceProgname { get; private set; } = null!;
    public Config<int> SystemTracePriority { get; private set; } = null!;
    public Config<int> SystemTraceStacksize { get; private set; } = null!;

    internal TraceMenu()
    {
        if (Symbols.DriversNotectl.Value)
        {
            SystemTrace = this.Config<Tristate>("SYSTEM_TRACE")
                .Prompt("Trace command")
                .Default(static () => false)
                .Help("Enable support for the trace command.");
        }

        if (Symbols.SystemTrace.Raw)
        {
            SystemTraceProgname = this.Config<string>("SYSTEM_TRACE_PROGNAME")
                .Prompt("Trace program name")
                .Default("trace")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SystemTracePriority = this.Config<int>("SYSTEM_TRACE_PRIORITY")
                .Prompt("Trace task priority")
                .Default(100);

            SystemTraceStacksize = this.Config<int>("SYSTEM_TRACE_STACKSIZE")
                .Prompt("Trace stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
