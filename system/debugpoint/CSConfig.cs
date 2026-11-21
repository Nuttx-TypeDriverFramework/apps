using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Debugpoint;

internal sealed class DebugpointMenu : Menu
{
    public Config<Tristate> SystemDebugpoint { get; private set; } = null!;
    public Config<string> SystemDebugpointProgname { get; private set; } = null!;
    public Config<int> SystemDebugpointPriority { get; private set; } = null!;
    public Config<int> SystemDebugpointStacksize { get; private set; } = null!;

    internal DebugpointMenu()
    {
        if (Symbols.ArchHaveDebug.Value)
        {
            if (Symbols.LibGdbstub.Raw)
            {
                SystemDebugpoint = this.Config<Tristate>("SYSTEM_DEBUGPOINT")
                    .Prompt("Debugpoint utility")
                    .Default(static () => false)
                    .Help("Enable the DEBUGPOINT test program. It is a simple\nutility for testing the debug point support and\nadd debug points to the system by command line.");
            }
        }

        if (Symbols.SystemDebugpoint.Raw)
        {
            SystemDebugpointProgname = this.Config<string>("SYSTEM_DEBUGPOINT_PROGNAME")
                .Prompt("Program name")
                .Default("debugpoint")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SystemDebugpointPriority = this.Config<int>("SYSTEM_DEBUGPOINT_PRIORITY")
                .Prompt("Task priority")
                .Default(100);

            SystemDebugpointStacksize = this.Config<int>("SYSTEM_DEBUGPOINT_STACKSIZE")
                .Prompt("Stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
