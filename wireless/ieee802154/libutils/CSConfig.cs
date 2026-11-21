using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Wireless.Ieee802154.Libutils;

internal sealed class LibutilsMenu : Menu
{
    public Config<bool> Ieee802154Libutils { get; private set; } = null!;

    internal LibutilsMenu()
    {
        Ieee802154Libutils = this.Config<bool>("IEEE802154_LIBUTILS")
            .Prompt("Common IEEE 802.15.4 library routines")
            .Default(false)
            .Help("Some common library routines for ieee 802.15.4 apps");
    }
}
