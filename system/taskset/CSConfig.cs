using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Taskset;

internal sealed class TasksetMenu : Menu
{
    public Config<Tristate> SystemTaskset { get; private set; } = null!;
    public Config<string> SystemTasksetProgname { get; private set; } = null!;
    public Config<int> SystemTasksetPriority { get; private set; } = null!;
    public Config<int> SystemTasksetStacksize { get; private set; } = null!;

    internal TasksetMenu()
    {
        if (Symbols.Smp.Value && Symbols.SystemSystem.Value)
        {
            SystemTaskset = this.Config<Tristate>("SYSTEM_TASKSET")
                .Prompt("Taskset Command")
                .Default(static () => false)
                .Help("Enable support for the taskset command.");
        }

        if (Symbols.SystemTaskset.Raw)
        {
            SystemTasksetProgname = this.Config<string>("SYSTEM_TASKSET_PROGNAME")
                .Prompt("Taskset program name")
                .Default("taskset")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SystemTasksetPriority = this.Config<int>("SYSTEM_TASKSET_PRIORITY")
                .Prompt("Taskset task priority")
                .Default(50);

            SystemTasksetStacksize = this.Config<int>("SYSTEM_TASKSET_STACKSIZE")
                .Prompt("Taskset stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
