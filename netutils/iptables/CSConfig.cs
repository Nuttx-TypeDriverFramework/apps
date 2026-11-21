using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Iptables;

internal sealed class IptablesMenu : Menu
{
    public Config<bool> NetutilsIptables { get; private set; } = null!;

    internal IptablesMenu()
    {
        NetutilsIptables = this.Config<bool>("NETUTILS_IPTABLES")
            .Prompt("iptables libary")
            .Default(false)
            .Help("iptable libary support.");
    }
}
