using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Netlib;

internal sealed class NetlibMenu : Menu
{
    public Config<bool> NetutilsNetlib { get; private set; } = null!;
    public Config<bool> NetutilsNetlibGenericurlparser { get; private set; } = null!;

    internal NetlibMenu()
    {
        if (Symbols.Net.Value)
        {
            NetutilsNetlib = this.Config<bool>("NETUTILS_NETLIB")
                .Prompt("Network support library")
                .Default(false)
                .Help("Enable support for the network support library.");
            if (Symbols.NetutilsNetlib.Value)
            {
                if (Symbols.WirelessIeee802154.Value)
                {
                    Symbols.Ieee802154Libmac.Value = true;
                }
            }
        }

        if (NetutilsNetlib.Value)
        {
            NetutilsNetlibGenericurlparser = this.Config<bool>("NETUTILS_NETLIB_GENERICURLPARSER")
                .Prompt("Build the generic URL parser")
                .Default(false)
                .Help("If this option is selected, a generic URL parser\nis included in the build. It is more flexible than\nthe basic netlib_parsehttpurl routine.");
        }
    }
}
