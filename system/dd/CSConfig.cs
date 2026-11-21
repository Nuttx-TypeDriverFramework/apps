using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Dd;

internal sealed class DdMenu : Menu
{
    public Config<Tristate> SystemDd { get; private set; } = null!;
    public Config<string> SystemDdProgname { get; private set; } = null!;
    public Config<int> SystemDdPriority { get; private set; } = null!;
    public Config<int> SystemDdStacksize { get; private set; } = null!;
    public Config<bool> SystemDdStats { get; private set; } = null!;

    internal DdMenu()
    {
        SystemDd = this.Config<Tristate>("SYSTEM_DD")
            .Prompt("system 'dd' command")
            .Default(static () => !Symbols.DefaultSmall.Value)
            .Help("Enable support for the system 'dd' command.");

        if (Symbols.SystemDd.Raw)
        {
            SystemDdProgname = this.Config<string>("SYSTEM_DD_PROGNAME")
                .Prompt("dd program name")
                .Default("dd")
                .Help("This is the name of the program that will be used when the dd\nprogram is installed.");

            SystemDdPriority = this.Config<int>("SYSTEM_DD_PRIORITY")
                .Prompt("dd task priority")
                .Default(100);

            SystemDdStacksize = this.Config<int>("SYSTEM_DD_STACKSIZE")
                .Prompt("dd stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SystemDdStats = this.Config<bool>("SYSTEM_DD_STATS")
                .Prompt("dd: Support transfer statistics")
                .Default(true);
        }
    }
}
