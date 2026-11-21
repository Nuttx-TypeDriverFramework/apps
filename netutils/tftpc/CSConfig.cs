using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Tftpc;

internal sealed class TftpcMenu : Menu
{
    public Config<bool> NetutilsTftpc { get; private set; } = null!;

    internal TftpcMenu()
    {
        if (Symbols.NetUdp.Value && Symbols.NetIpv4.Value)
        {
            NetutilsTftpc = this.Config<bool>("NETUTILS_TFTPC")
                .Prompt("TFTP client")
                .Default(false)
                .Help("Enable support for the TFTP client.");
        }

        if (NetutilsTftpc.Value)
        {
        }
    }
}
