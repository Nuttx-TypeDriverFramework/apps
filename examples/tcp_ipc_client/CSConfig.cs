using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.TcpIpcClient;

internal sealed class TcpIpcClientMenu : Menu
{
    public Config<bool> ExamplesTcpIpcClient { get; private set; } = null!;
    public Config<string> ExamplesTcpIpcClientProgname { get; private set; } = null!;
    public Config<int> ExamplesTcpIpcClientPriority { get; private set; } = null!;
    public Config<int> ExamplesTcpIpcClientStacksize { get; private set; } = null!;

    internal TcpIpcClientMenu()
    {
        ExamplesTcpIpcClient = this.Config<bool>("EXAMPLES_TCP_IPC_CLIENT")
            .Prompt("Client for TCP IPC NuttX")
            .Default(false)
            .Help("Enable the Client for TCP IPC NuttX example");
        if (Symbols.ExamplesTcpIpcClient.Value)
        {
            Symbols.ArchHaveNet.Value = true;
            Symbols.ArchHaveNetdevStatistics.Value = true;
            Symbols.NetReadahead.Value = true;
            Symbols.NetTcp.Value = true;
            Symbols.Net.Value = true;
            Symbols.NetSockopts.Value = true;
            Symbols.NetLoopback.Value = true;
            Symbols.NetdevLateinit.Value = true;
            Symbols.SchedHpwork.Value = true;
        }

        if (ExamplesTcpIpcClient.Value)
        {
            ExamplesTcpIpcClientProgname = this.Config<string>("EXAMPLES_TCP_IPC_CLIENT_PROGNAME")
                .Prompt("Program name")
                .Default("CLIENT")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");
        }

        if (ExamplesTcpIpcClient.Value)
        {
            ExamplesTcpIpcClientPriority = this.Config<int>("EXAMPLES_TCP_IPC_CLIENT_PRIORITY")
                .Prompt("CLIENT task priority")
                .Default(100);
        }

        if (ExamplesTcpIpcClient.Value)
        {
            ExamplesTcpIpcClientStacksize = this.Config<int>("EXAMPLES_TCP_IPC_CLIENT_STACKSIZE")
                .Prompt("CLIENT stack size")
                .Default(8192);
        }
    }
}
