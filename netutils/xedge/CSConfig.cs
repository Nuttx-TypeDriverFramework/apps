using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Xedge;

internal sealed class XedgeMenu : Menu
{
    public Config<Tristate> NetutilsXedge { get; private set; } = null!;

    internal XedgeMenu()
    {
        if (Symbols.AllowGplComponents.Value)
        {
            NetutilsXedge = this.Config<Tristate>("NETUTILS_XEDGE")
                .Prompt("Xedge IoT Toolkit Dependencies")
                .Default(static () => false)
                .Help("Download and prepare Xedge IoT Toolkit dependencies (BAS and BAS-Resources).\n\nXedge is an embedded software toolkit designed to enable high-level developers\n(e.g., web and Lua programmers) to create sophisticated, secure IoT and industrial\ndevice applications. It abstracts low-level embedded development through a lightweight\nruntime built on top of the Barracuda App Server and Lua.\n\nThis option will download the required Barracuda App Server and BAS-Resources\nrepositories during the build process, making them available for applications\nthat want to use Xedge.\n\nAfter enabling this, you can use the examples/xedge_demo as a reference\nfor integrating Xedge into your own applications.");
        }
    }
}
