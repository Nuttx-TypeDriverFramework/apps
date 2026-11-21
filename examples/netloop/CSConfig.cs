using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Netloop;

internal sealed class NetloopMenu : Menu
{
    public Config<Tristate> ExamplesNetloop { get; private set; } = null!;
    public Config<bool> ExamplesNetloopKeepalive { get; private set; } = null!;
    public Config<int> ExamplesNetloopStacksize { get; private set; } = null!;
    public Config<int> ExamplesNetloopPriority { get; private set; } = null!;

    internal NetloopMenu()
    {
        if (Symbols.NetLoopback.Value && Symbols.NetTcp.Value && Symbols.NetTcpbacklog.Value && Symbols.NetTcpWriteBuffers.Value && Symbols.NetIpv4.Value)
        {
            ExamplesNetloop = this.Config<Tristate>("EXAMPLES_NETLOOP")
                .Prompt("Local loopback example")
                .Default(static () => false)
                .Help("Enable the local loopback example");
        }

        if (Symbols.ExamplesNetloop.Raw)
        {
            if (Symbols.NetTcpKeepalive.Value)
            {
                ExamplesNetloopKeepalive = this.Config<bool>("EXAMPLES_NETLOOP_KEEPALIVE")
                    .Prompt("Enable TCP KeepAlive test")
                    .Default(false);
            }

            ExamplesNetloopStacksize = this.Config<int>("EXAMPLES_NETLOOP_STACKSIZE")
                .Prompt("Loopback test stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesNetloopPriority = this.Config<int>("EXAMPLES_NETLOOP_PRIORITY")
                .Prompt("Loopback test task priority")
                .Default(100);
        }
    }
}
