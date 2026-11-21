using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Discover;

internal sealed class DiscoverMenu : Menu
{
    public Config<bool> NetutilsDiscover { get; private set; } = null!;
    public Config<int> DiscoverStackSize { get; private set; } = null!;
    public Config<int> DiscoverPriority { get; private set; } = null!;
    public Config<int> DiscoverPort { get; private set; } = null!;
    public Config<string> DiscoverInterface { get; private set; } = null!;
    public Config<Hex> DiscoverDeviceClass { get; private set; } = null!;
    public Config<string> DiscoverDescr { get; private set; } = null!;

    internal DiscoverMenu()
    {
        if (Symbols.NetUdp.Value)
        {
            NetutilsDiscover = this.Config<bool>("NETUTILS_DISCOVER")
                .Prompt("Network Discovery Utility")
                .Default(false)
                .Help("Tool for discovering devices on the local network per UDP broadcast.");
            if (Symbols.NetutilsDiscover.Value)
            {
                Symbols.NetutilsNetlib.Value = true;
            }
        }

        if (NetutilsDiscover.Value)
        {
            DiscoverStackSize = this.Config<int>("DISCOVER_STACK_SIZE")
                .Prompt("Discover Daemon Stack Size")
                .Default(1024);

            DiscoverPriority = this.Config<int>("DISCOVER_PRIORITY")
                .Prompt("Discover Daemon Priority")
                .Default(50);

            DiscoverPort = this.Config<int>("DISCOVER_PORT")
                .Prompt("Discover Daemon Port Number")
                .Default(96);

            DiscoverInterface = this.Config<string>("DISCOVER_INTERFACE")
                .Prompt("Network Interface Name")
                .Default("eth0");

            DiscoverDeviceClass = this.Config<Hex>("DISCOVER_DEVICE_CLASS")
                .Prompt("Network Discovery Class")
                .Default(static () => RuleValue.From("0xff"));

            DiscoverDescr = this.Config<string>("DISCOVER_DESCR")
                .Prompt("Discoverer Description")
                .Default("NuttX");
        }
    }
}
