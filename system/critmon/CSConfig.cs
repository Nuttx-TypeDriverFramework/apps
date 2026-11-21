using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Critmon;

internal sealed class CritmonMenu : Menu
{
    public Config<Tristate> SystemCritmonitor { get; private set; } = null!;
    public Config<int> SystemCritmonitorStacksize { get; private set; } = null!;
    public Config<int> SystemCritmonitorPriority { get; private set; } = null!;
    public Config<int> SystemCritmonitorDaemonStacksize { get; private set; } = null!;
    public Config<int> SystemCritmonitorDaemonPriority { get; private set; } = null!;
    public Config<int> SystemCritmonitorInterval { get; private set; } = null!;
    public Config<string> SystemCritmonitorMountpoint { get; private set; } = null!;

    internal CritmonMenu()
    {
        if (Symbols.FsProcfs.Value && !Symbols.FsProcfsExcludeProcess.Value && Symbols.SchedCritmonitor.Value)
        {
            SystemCritmonitor = this.Config<Tristate>("SYSTEM_CRITMONITOR", isMenu: true)
                .Prompt("Critcal Section Monitor")
                .Default(static () => false)
                .Help("If the critical section monitor is enabled (CONFIGSCHED_CRITMONITOR)\nthis option will enable a critical section monitor daemon.  This daemon\nthat will periodically assess usage of critical sections by all tasks\nand threads in the system.");
        }

        if (Symbols.SystemCritmonitor.Raw)
        {
            SystemCritmonitorStacksize = this.Config<int>("SYSTEM_CRITMONITOR_STACKSIZE")
                .Prompt("Critical section monitor stop/stop stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The stack size to use the critmon_start/critmon_stop task.  Default: 2048");

            SystemCritmonitorPriority = this.Config<int>("SYSTEM_CRITMONITOR_PRIORITY")
                .Prompt("Critical section monitor stop/stop priority")
                .Default(100)
                .Help("The priority to use the critmon_start/critmon_stop task.  Default: 100");

            SystemCritmonitorDaemonStacksize = this.Config<int>("SYSTEM_CRITMONITOR_DAEMON_STACKSIZE")
                .Prompt("Critical section monitor daemon stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The stack size to use the critical section monitor daemon.  Default: 2048");

            SystemCritmonitorDaemonPriority = this.Config<int>("SYSTEM_CRITMONITOR_DAEMON_PRIORITY")
                .Prompt("Critical section monitor daemon priority")
                .Default(50)
                .Help("The priority to use the stack monitor daemon.  Default: 50");

            SystemCritmonitorInterval = this.Config<int>("SYSTEM_CRITMONITOR_INTERVAL")
                .Prompt("Critical section monitor dump frequency")
                .Default(2)
                .Help("The rate in seconds that the Critical section monitor will wait before\ndumping the next set Critical section information.  Default:  2 seconds.");

            SystemCritmonitorMountpoint = this.Config<string>("SYSTEM_CRITMONITOR_MOUNTPOINT")
                .Prompt("procfs mountpoint")
                .Default("/proc");
        }
    }
}
