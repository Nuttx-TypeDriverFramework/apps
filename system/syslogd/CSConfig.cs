using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Syslogd;

internal sealed class SyslogdMenu : Menu
{
    public Config<bool> SystemSyslogd { get; private set; } = null!;
    public Config<string> SystemSyslogdProgname { get; private set; } = null!;
    public Config<int> SystemSyslogdPriority { get; private set; } = null!;
    public Config<int> SystemSyslogdStacksize { get; private set; } = null!;
    public Config<int> SystemSyslogdEntrysize { get; private set; } = null!;
    public Config<int> SystemSyslogdPort { get; private set; } = null!;
    public Config<string> SystemSyslogdAddr { get; private set; } = null!;

    internal SyslogdMenu()
    {
        if (Symbols.NetUdp.Value && Symbols.SyslogRfc5424.Value)
        {
            SystemSyslogd = this.Config<bool>("SYSTEM_SYSLOGD")
                .Prompt("syslogd utility")
                .Default(false)
                .Help("Enable support for the 'syslogd' utility. This utility will read syslog\nmessages from the syslog device and transmit them over UDP in RFC 5424\ncompatible format. Ensure the syslog device being used is capable of being\nread from.");
        }

        if (SystemSyslogd.Value)
        {
            SystemSyslogdProgname = this.Config<string>("SYSTEM_SYSLOGD_PROGNAME")
                .Prompt("syslogd progname")
                .Default("syslogd")
                .Help("This is the name of the program that will be used when the syslogd\nprogram is installed.");

            SystemSyslogdPriority = this.Config<int>("SYSTEM_SYSLOGD_PRIORITY")
                .Prompt("syslogd task priority")
                .Default(100);

            SystemSyslogdStacksize = this.Config<int>("SYSTEM_SYSLOGD_STACKSIZE")
                .Prompt("syslogd stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SystemSyslogdEntrysize = this.Config<int>("SYSTEM_SYSLOGD_ENTRYSIZE")
                .Prompt("Max entry size")
                .Default(480)
                .Help("The maximum size (in bytes) of the UDP message buffer for sending syslog\nentries. Set this value to the expected maximum length of a syslog entry. RFC\n5424 specifies a minimum maximum of 480.");

            SystemSyslogdPort = this.Config<int>("SYSTEM_SYSLOGD_PORT")
                .Prompt("syslogd port")
                .Default(514)
                .Help("The default port for syslogd to send UDP traffic to.");

            SystemSyslogdAddr = this.Config<string>("SYSTEM_SYSLOGD_ADDR")
                .Prompt("Log server address")
                .Default("127.0.0.1")
                .Help("The network address for syslogd to send UDP traffic to.");
        }
    }
}
