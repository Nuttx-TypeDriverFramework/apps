using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.TcpIpcServer;

internal sealed class TcpIpcServerMenu : Menu
{
    public Config<bool> ExamplesTcpIpcServer { get; private set; } = null!;
    public Config<string> ExamplesTcpIpcServerProgname { get; private set; } = null!;
    public Config<int> ExamplesTcpIpcServerPriority { get; private set; } = null!;
    public Config<int> ExamplesTcpIpcServerStacksize { get; private set; } = null!;

    internal TcpIpcServerMenu()
    {
        ExamplesTcpIpcServer = this.Config<bool>("EXAMPLES_TCP_IPC_SERVER")
            .Prompt("Server for TCP IPC NuttX")
            .Default(false)
            .Help("Enable the TCP SERVER example");
        if (Symbols.ExamplesTcpIpcServer.Value)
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

        if (ExamplesTcpIpcServer.Value)
        {
            ExamplesTcpIpcServerProgname = this.Config<string>("EXAMPLES_TCP_IPC_SERVER_PROGNAME")
                .Prompt("Program name")
                .Default("SERVER")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");
        }

        if (ExamplesTcpIpcServer.Value)
        {
            ExamplesTcpIpcServerPriority = this.Config<int>("EXAMPLES_TCP_IPC_SERVER_PRIORITY")
                .Prompt("SERVER task priority")
                .Default(100);
        }

        if (ExamplesTcpIpcServer.Value)
        {
            ExamplesTcpIpcServerStacksize = this.Config<int>("EXAMPLES_TCP_IPC_SERVER_STACKSIZE")
                .Prompt("SERVER stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
