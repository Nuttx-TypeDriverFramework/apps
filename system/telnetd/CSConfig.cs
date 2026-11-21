using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Telnetd;

internal sealed class TelnetdMenu : Menu
{
    public Config<Tristate> SystemTelnetd { get; private set; } = null!;
    public Config<string> SystemTelnetdProgname { get; private set; } = null!;
    public Config<int> SystemTelnetdPriority { get; private set; } = null!;
    public Config<int> SystemTelnetdStacksize { get; private set; } = null!;
    public Config<int> SystemTelnetdPort { get; private set; } = null!;
    public Config<int> SystemTelnetdSessionPriority { get; private set; } = null!;
    public Config<int> SystemTelnetdSessionStacksize { get; private set; } = null!;

    internal TelnetdMenu()
    {
        if (Symbols.NetutilsTelnetd.Value)
        {
            SystemTelnetd = this.Config<Tristate>("SYSTEM_TELNETD")
                .Prompt("Telnet daemon application")
                .Default(static () => !Symbols.DefaultSmall.Value)
                .Help("Enable the Telnet daemon application");
        }

        if (Symbols.SystemTelnetd.Raw)
        {
            SystemTelnetdProgname = this.Config<string>("SYSTEM_TELNETD_PROGNAME")
                .Prompt("Telnetd program name")
                .Default("telnetd")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SystemTelnetdPriority = this.Config<int>("SYSTEM_TELNETD_PRIORITY")
                .Prompt("Telnetd task priority")
                .Default(100);

            SystemTelnetdStacksize = this.Config<int>("SYSTEM_TELNETD_STACKSIZE")
                .Prompt("Telnetd task stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SystemTelnetdPort = this.Config<int>("SYSTEM_TELNETD_PORT")
                .Prompt("Telnetd port number")
                .Default(23)
                .Help("The telnet daemon will listen on this TCP port number for connections.\nDefault: 23");

            SystemTelnetdSessionPriority = this.Config<int>("SYSTEM_TELNETD_SESSION_PRIORITY")
                .Prompt("Telnetd session task priority")
                .Default(100);

            SystemTelnetdSessionStacksize = this.Config<int>("SYSTEM_TELNETD_SESSION_STACKSIZE")
                .Prompt("Telnetd session task stack size")
                .Default(static () => Symbols.SystemNshStacksize.Raw, when: static () => Symbols.SystemNsh.Raw)
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
