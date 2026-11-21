using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Dumpstack;

internal sealed class DumpstackMenu : Menu
{
    public Config<Tristate> SystemDumpstack { get; private set; } = null!;
    public Config<int> SystemDumpstackStacksize { get; private set; } = null!;
    public Config<int> SystemDumpstackPriority { get; private set; } = null!;

    internal DumpstackMenu()
    {
        if (Symbols.SchedBacktrace.Value)
        {
            SystemDumpstack = this.Config<Tristate>("SYSTEM_DUMPSTACK", isMenu: true)
                .Prompt("dumpstack tool for show the task backtrace")
                .Default(static () => false);
        }

        if (Symbols.SystemDumpstack.Raw)
        {
            SystemDumpstackStacksize = this.Config<int>("SYSTEM_DUMPSTACK_STACKSIZE")
                .Prompt("dumpstack stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("This is the stack size that will be used when starting the dumpstack.");

            SystemDumpstackPriority = this.Config<int>("SYSTEM_DUMPSTACK_PRIORITY")
                .Prompt("dumpstack priority")
                .Default(100)
                .Help("This is the task priority that will be used when starting the dumpstack.");
        }
    }
}
