using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Netcat;

internal sealed class NetcatMenu : Menu
{
    public Config<Tristate> NetutilsNetcat { get; private set; } = null!;
    public Config<string> NetutilsNetcatProgname { get; private set; } = null!;
    public Config<int> NetutilsNetcatPriority { get; private set; } = null!;
    public Config<int> NetutilsNetcatStacksize { get; private set; } = null!;
    public Config<bool> NetutilsNetcatSendfile { get; private set; } = null!;
    public Config<int> NetutilsNetcatBufsize { get; private set; } = null!;

    internal NetcatMenu()
    {
        if (Symbols.NetTcp.Value)
        {
            NetutilsNetcat = this.Config<Tristate>("NETUTILS_NETCAT")
                .Prompt("NetCat tool")
                .Default(static () => false)
                .Help("Enable the NetCat TCP/IP swiss army tool");
        }

        if (Symbols.NetutilsNetcat.Raw)
        {
            NetutilsNetcatProgname = this.Config<string>("NETUTILS_NETCAT_PROGNAME")
                .Prompt("Program name")
                .Default("netcat")
                .Help("This is the name of the program that will be use when the NSH ELF\nprogram is installed.");

            NetutilsNetcatPriority = this.Config<int>("NETUTILS_NETCAT_PRIORITY")
                .Prompt("netcat task priority")
                .Default(100);

            NetutilsNetcatStacksize = this.Config<int>("NETUTILS_NETCAT_STACKSIZE")
                .Prompt("netcat stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            if (Symbols.NetSendfile.Value)
            {
                NetutilsNetcatSendfile = this.Config<bool>("NETUTILS_NETCAT_SENDFILE")
                    .Prompt("Use sendfile() in netcat when possible")
                    .Default(true)
                    .Help("This option enables using sendfile() in netcat client mode\nif a normal file (not stdin) is sent. If the option is enabled\nbut stdin is sent rather than a normal file, netcat falls back\nto the combination of read() and write().\nUsing sendfile() provides a higher performance compared to\nthe combination of read() and write().");
            }

            NetutilsNetcatBufsize = this.Config<int>("NETUTILS_NETCAT_BUFSIZE")
                .Prompt("netcat I/O buffer size")
                .Default(256)
                .Help("The I/O buffer is used in the netcat server mode.\nThe I/O buffer is also used in the netcat client mode only if\nsendfile() is not applicable.");
        }
    }
}
