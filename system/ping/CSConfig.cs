using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Ping;

internal sealed class PingMenu : Menu
{
    public Config<Tristate> SystemPing { get; private set; } = null!;
    public Config<string> SystemPingProgname { get; private set; } = null!;
    public Config<int> SystemPingPriority { get; private set; } = null!;
    public Config<int> SystemPingStacksize { get; private set; } = null!;

    internal PingMenu()
    {
        if (Symbols.NetIpv4.Value)
        {
            SystemPing = this.Config<Tristate>("SYSTEM_PING")
                .Prompt("ICMP 'ping' command")
                .Default(static () => false)
                .Help("Enable support for the ICMP 'ping' command.");
            if (Symbols.SystemPing.Raw)
            {
                Symbols.NetutilsPing.Value = true;
            }
        }

        if (Symbols.SystemPing.Raw)
        {
            SystemPingProgname = this.Config<string>("SYSTEM_PING_PROGNAME")
                .Prompt("Ping program name")
                .Default("ping")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SystemPingPriority = this.Config<int>("SYSTEM_PING_PRIORITY")
                .Prompt("Ping task priority")
                .Default(100);

            SystemPingStacksize = this.Config<int>("SYSTEM_PING_STACKSIZE")
                .Prompt("Ping stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
