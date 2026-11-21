using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Gprof;

internal sealed class GprofMenu : Menu
{
    public Config<Tristate> SystemGprof { get; private set; } = null!;
    public Config<int> SystemGprofPriority { get; private set; } = null!;
    public Config<int> SystemGprofStacksize { get; private set; } = null!;

    internal GprofMenu()
    {
        if ((RuleValue)(!Symbols.ProfileNone.Value) | Symbols.SimGprof.Raw)
        {
            SystemGprof = this.Config<Tristate>("SYSTEM_GPROF")
                .Prompt("gprof tool")
                .Default(static () => false)
                .Help("Enable support for the 'gprof' command.");
        }

        if (Symbols.SystemGprof.Raw)
        {
            SystemGprofPriority = this.Config<int>("SYSTEM_GPROF_PRIORITY")
                .Prompt("gprof task priority")
                .Default(100);

            SystemGprofStacksize = this.Config<int>("SYSTEM_GPROF_STACKSIZE")
                .Prompt("gprof stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
