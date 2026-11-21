using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Gcov;

internal sealed class GcovMenu : Menu
{
    public Config<Tristate> SystemGcov { get; private set; } = null!;
    public Config<string> SystemGcovProgname { get; private set; } = null!;
    public Config<int> SystemGcovPriority { get; private set; } = null!;
    public Config<int> SystemGcovStacksize { get; private set; } = null!;

    internal GcovMenu()
    {
        if (!Symbols.CoverageNone.Value)
        {
            SystemGcov = this.Config<Tristate>("SYSTEM_GCOV")
                .Prompt("gcov tool")
                .Help("Enable support for the 'gcov' command.");
        }

        if (Symbols.SystemGcov.Raw)
        {
            SystemGcovProgname = this.Config<string>("SYSTEM_GCOV_PROGNAME")
                .Prompt("gcov program name")
                .Default("gcov")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SystemGcovPriority = this.Config<int>("SYSTEM_GCOV_PRIORITY")
                .Prompt("gcov task priority")
                .Default(100);

            SystemGcovStacksize = this.Config<int>("SYSTEM_GCOV_STACKSIZE")
                .Prompt("gcov stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
