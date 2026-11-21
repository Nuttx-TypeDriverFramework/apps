using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Setlogmask;

internal sealed class SetlogmaskMenu : Menu
{
    public Config<Tristate> SystemSetlogmask { get; private set; } = null!;
    public Config<string> SystemSetlogmaskProgname { get; private set; } = null!;
    public Config<int> SystemSetlogmaskPriority { get; private set; } = null!;
    public Config<int> SystemSetlogmaskStacksize { get; private set; } = null!;

    internal SetlogmaskMenu()
    {
        SystemSetlogmask = this.Config<Tristate>("SYSTEM_SETLOGMASK")
            .Prompt("'setlogmask' command")
            .Default(static () => false)
            .Help("Enable support for 'setlogmask' command used to set syslog level.");

        if (Symbols.SystemSetlogmask.Raw)
        {
            SystemSetlogmaskProgname = this.Config<string>("SYSTEM_SETLOGMASK_PROGNAME")
                .Prompt("setlogmask program name")
                .Default("setlogmask")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SystemSetlogmaskPriority = this.Config<int>("SYSTEM_SETLOGMASK_PRIORITY")
                .Prompt("setlogmask task priority")
                .Default(100);

            SystemSetlogmaskStacksize = this.Config<int>("SYSTEM_SETLOGMASK_STACKSIZE")
                .Prompt("setlogmask stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
