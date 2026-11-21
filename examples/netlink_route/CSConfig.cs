using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.NetlinkRoute;

internal sealed class NetlinkRouteMenu : Menu
{
    public Config<Tristate> ExamplesNetlinkRoute { get; private set; } = null!;
    public Config<string> ExamplesNetlinkRouteProgname { get; private set; } = null!;
    public Config<int> ExamplesNetlinkRoutePriority { get; private set; } = null!;
    public Config<int> ExamplesNetlinkRouteStacksize { get; private set; } = null!;

    internal NetlinkRouteMenu()
    {
        if (Symbols.NetlinkRoute.Value)
        {
            ExamplesNetlinkRoute = this.Config<Tristate>("EXAMPLES_NETLINK_ROUTE")
                .Prompt("Netlink NETLINK_ROUTE test")
                .Default(static () => false)
                .Help("Enable the Netlink NETLINK_ROUTE test");
        }

        if (Symbols.ExamplesNetlinkRoute.Raw)
        {
            ExamplesNetlinkRouteProgname = this.Config<string>("EXAMPLES_NETLINK_ROUTE_PROGNAME")
                .Prompt("Program name")
                .Default("netlink_route")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesNetlinkRoutePriority = this.Config<int>("EXAMPLES_NETLINK_ROUTE_PRIORITY")
                .Prompt("Task priority")
                .Default(100);

            ExamplesNetlinkRouteStacksize = this.Config<int>("EXAMPLES_NETLINK_ROUTE_STACKSIZE")
                .Prompt("Stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
