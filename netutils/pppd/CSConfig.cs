using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Pppd;

internal sealed class PppdMenu : Menu
{
    public Config<bool> NetutilsPppd { get; private set; } = null!;
    public Config<bool> NetutilsPppdPap { get; private set; } = null!;

    internal PppdMenu()
    {
        if (Symbols.Net.Value && Symbols.NetUdp.Value)
        {
            NetutilsPppd = this.Config<bool>("NETUTILS_PPPD")
                .Prompt("PPP server")
                .Default(false)
                .Help("Enable support for the PPP daemon.");
            if (Symbols.NetutilsPppd.Value)
            {
                Symbols.NetutilsChat.Value = true;
                Symbols.NetTun.Value = true;
            }
        }

        if (NetutilsPppd.Value)
        {
            NetutilsPppdPap = this.Config<bool>("NETUTILS_PPPD_PAP")
                .Prompt("PPP PAP Authentication Support")
                .Default(false)
                .Help("Enable PAP Authentication for ppp connection, this requires\nauthentication credentials to be supplied.");
        }
    }
}
