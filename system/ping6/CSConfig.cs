using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Ping6;

internal sealed class Ping6Menu : Menu
{
    public Config<Tristate> SystemPing6 { get; private set; } = null!;
    public Config<string> SystemPing6Progname { get; private set; } = null!;
    public Config<int> SystemPing6Priority { get; private set; } = null!;
    public Config<int> SystemPing6Stacksize { get; private set; } = null!;

    internal Ping6Menu()
    {
        SystemPing6 = this.Config<Tristate>("SYSTEM_PING6")
            .Prompt("ICMPv6 'ping6' command")
            .Default(static () => false)
            .Help("Enable support for the ICMP 'ping' command.");
        if (Symbols.SystemPing6.Raw)
        {
            Symbols.NetutilsPing6.Value = true;
        }

        if (Symbols.SystemPing6.Raw)
        {
            SystemPing6Progname = this.Config<string>("SYSTEM_PING6_PROGNAME")
                .Prompt("Ping program name")
                .Default("ping6")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SystemPing6Priority = this.Config<int>("SYSTEM_PING6_PRIORITY")
                .Prompt("Ping task priority")
                .Default(100);

            SystemPing6Stacksize = this.Config<int>("SYSTEM_PING6_STACKSIZE")
                .Prompt("Ping stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
