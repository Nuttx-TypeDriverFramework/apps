using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Wireless.Ieee802154.Libmac;

internal sealed class LibmacMenu : Menu
{
    public Config<bool> Ieee802154Libmac { get; private set; } = null!;

    internal LibmacMenu()
    {
        Ieee802154Libmac = this.Config<bool>("IEEE802154_LIBMAC")
            .Prompt("IEEE 802.15.4 MAC library routines")
            .Default(false)
            .Help("Some MAC library routines for ieee 802.15.4 apps");
    }
}
