using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Mdio;

internal sealed class MdioMenu : Menu
{
    public Config<Tristate> SystemMdio { get; private set; } = null!;

    internal MdioMenu()
    {
        if (Symbols.NetdevPhyIoctl.Value)
        {
            SystemMdio = this.Config<Tristate>("SYSTEM_MDIO")
                .Prompt("PHY Tool")
                .Default(static () => false)
                .Help("Enable the PHY MDIO tool");
        }

        if (Symbols.SystemMdio.Raw)
        {
        }
    }
}
