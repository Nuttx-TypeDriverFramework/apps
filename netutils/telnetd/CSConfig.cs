using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Telnetd;

internal sealed class TelnetdMenu : Menu
{
    public Config<bool> NetutilsTelnetd { get; private set; } = null!;

    internal TelnetdMenu()
    {
        if (Symbols.Net.Value && Symbols.NetTcp.Value)
        {
            NetutilsTelnetd = this.Config<bool>("NETUTILS_TELNETD")
                .Prompt("Telnet daemon")
                .Default(false)
                .Help("Enable support for the Telnet daemon.");
            if (Symbols.NetutilsTelnetd.Value)
            {
                Symbols.NetdevTelnet.Value = true;
            }
        }
    }
}
