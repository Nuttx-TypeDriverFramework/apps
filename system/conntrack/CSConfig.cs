using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Conntrack;

internal sealed class ConntrackMenu : Menu
{
    public Config<Tristate> SystemConntrack { get; private set; } = null!;
    public Config<string> SystemConntrackProgname { get; private set; } = null!;
    public Config<int> SystemConntrackPriority { get; private set; } = null!;
    public Config<int> SystemConntrackStacksize { get; private set; } = null!;

    internal ConntrackMenu()
    {
        if (Symbols.NetlinkNetfilter.Value)
        {
            SystemConntrack = this.Config<Tristate>("SYSTEM_CONNTRACK")
                .Prompt("conntrack command")
                .Default(static () => false)
                .Help("Enable support for the 'conntrack' command, a simple tool like\nLinux's 'conntrack', only supports printing NAT connections now.");
            if (Symbols.SystemConntrack.Raw)
            {
                Symbols.SystemArgtable3.Value = true;
            }
        }

        if (Symbols.SystemConntrack.Raw)
        {
            SystemConntrackProgname = this.Config<string>("SYSTEM_CONNTRACK_PROGNAME")
                .Prompt("conntrack program name")
                .Default("conntrack")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SystemConntrackPriority = this.Config<int>("SYSTEM_CONNTRACK_PRIORITY")
                .Prompt("conntrack task priority")
                .Default(100);

            SystemConntrackStacksize = this.Config<int>("SYSTEM_CONNTRACK_STACKSIZE")
                .Prompt("conntrack stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
