using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Stackmonitor;

internal sealed class StackmonitorMenu : Menu
{
    public Config<Tristate> SystemStackmonitor { get; private set; } = null!;
    public Config<int> SystemStackmonitorStacksize { get; private set; } = null!;
    public Config<int> SystemStackmonitorPriority { get; private set; } = null!;
    public Config<int> SystemStackmonitorInterval { get; private set; } = null!;
    public Config<string> SystemStackmonitorMountpoint { get; private set; } = null!;

    internal StackmonitorMenu()
    {
        if (Symbols.FsProcfs.Value && !Symbols.FsProcfsExcludeProcess.Value && Symbols.StackColoration.Value)
        {
            SystemStackmonitor = this.Config<Tristate>("SYSTEM_STACKMONITOR", isMenu: true)
                .Prompt("Stack Monitor")
                .Default(static () => false)
                .Help("If the stack coloration feature is enabled (STACK_COLORATION) this\noption will select the Stack Monitor.  The stack monitor is a daemon\nthat will periodically assess stack usage by all tasks and threads\nin the system.");
        }

        if (Symbols.SystemStackmonitor.Raw)
        {
            SystemStackmonitorStacksize = this.Config<int>("SYSTEM_STACKMONITOR_STACKSIZE")
                .Prompt("Stack monitor daemon stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The stack size to use the stack monitor daemon.  Default: 2048");

            SystemStackmonitorPriority = this.Config<int>("SYSTEM_STACKMONITOR_PRIORITY")
                .Prompt("Stack monitor daemon priority")
                .Default(50)
                .Help("The priority to use the stack monitor daemon.  Default: 50");

            SystemStackmonitorInterval = this.Config<int>("SYSTEM_STACKMONITOR_INTERVAL")
                .Prompt("Stack monitor dump frequency")
                .Default(2)
                .Help("The rate in seconds that the stack monitor will wait before dumping\nthe next set stack usage information.  Default:  2 seconds.");

            SystemStackmonitorMountpoint = this.Config<string>("SYSTEM_STACKMONITOR_MOUNTPOINT")
                .Prompt("procfs mountpoint")
                .Default("/proc");
        }
    }
}
