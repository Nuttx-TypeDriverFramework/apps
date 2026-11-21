using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Tcpdump;

internal sealed class TcpdumpMenu : Menu
{
    public Config<Tristate> SystemTcpdump { get; private set; } = null!;
    public Config<string> SystemTcpdumpProgname { get; private set; } = null!;
    public Config<int> SystemTcpdumpPriority { get; private set; } = null!;
    public Config<int> SystemTcpdumpStacksize { get; private set; } = null!;

    internal TcpdumpMenu()
    {
        if (Symbols.NetPkt.Value)
        {
            SystemTcpdump = this.Config<Tristate>("SYSTEM_TCPDUMP")
                .Prompt("tcpdump command")
                .Default(static () => false)
                .Help("Enable support for the 'tcpdump' command.");
            if (Symbols.SystemTcpdump.Raw)
            {
                Symbols.SystemArgtable3.Value = true;
            }
        }

        if (Symbols.SystemTcpdump.Raw)
        {
            SystemTcpdumpProgname = this.Config<string>("SYSTEM_TCPDUMP_PROGNAME")
                .Prompt("tcpdump program name")
                .Default("tcpdump")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SystemTcpdumpPriority = this.Config<int>("SYSTEM_TCPDUMP_PRIORITY")
                .Prompt("tcpdump task priority")
                .Default(100);

            SystemTcpdumpStacksize = this.Config<int>("SYSTEM_TCPDUMP_STACKSIZE")
                .Prompt("tcpdump stack size")
                .Default(4096);
        }
    }
}
