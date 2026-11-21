using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Udgram;

internal sealed class UdgramMenu : Menu
{
    public Config<Tristate> ExamplesUdgram { get; private set; } = null!;
    public Config<string> ExamplesUdgramAddr { get; private set; } = null!;
    public Config<int> ExamplesUdgramServerStacksize { get; private set; } = null!;
    public Config<int> ExamplesUdgramServerPriority { get; private set; } = null!;
    public Config<string> ExamplesUdgramServerProgname { get; private set; } = null!;
    public Config<int> ExamplesUdgramClientStacksize { get; private set; } = null!;
    public Config<int> ExamplesUdgramClientPriority { get; private set; } = null!;
    public Config<string> ExamplesUdgramClientProgname { get; private set; } = null!;

    internal UdgramMenu()
    {
        if (Symbols.NetLocal.Value)
        {
            ExamplesUdgram = this.Config<Tristate>("EXAMPLES_UDGRAM")
                .Prompt("Unix domain datagram example")
                .Default(static () => false)
                .Help("Enable the Unix domain SOCK_DGRAM test example");
        }

        if (Symbols.ExamplesUdgram.Raw)
        {
            ExamplesUdgramAddr = this.Config<string>("EXAMPLES_UDGRAM_ADDR")
                .Prompt("Unix domain address")
                .Default("/dev/fifo");

            ExamplesUdgramServerStacksize = this.Config<int>("EXAMPLES_UDGRAM_SERVER_STACKSIZE")
                .Prompt("Server stack size")
                .Default(4096)
                .Help("This is the stack size allocated when the server task runs");

            ExamplesUdgramServerPriority = this.Config<int>("EXAMPLES_UDGRAM_SERVER_PRIORITY")
                .Prompt("Server task priority")
                .Default(100)
                .Help("This is the priority of the server task");

            ExamplesUdgramServerProgname = this.Config<string>("EXAMPLES_UDGRAM_SERVER_PROGNAME")
                .Prompt("Server program name")
                .Default("server")
                .Help("This is the name of the program that will be used when the NSH ELF\nserver program is installed.");

            ExamplesUdgramClientStacksize = this.Config<int>("EXAMPLES_UDGRAM_CLIENT_STACKSIZE")
                .Prompt("Client stack size")
                .Default(4096)
                .Help("This is the stack size allocated when the client task runs");

            ExamplesUdgramClientPriority = this.Config<int>("EXAMPLES_UDGRAM_CLIENT_PRIORITY")
                .Prompt("Client task priority")
                .Default(100)
                .Help("This is the priority of the client task");

            ExamplesUdgramClientProgname = this.Config<string>("EXAMPLES_UDGRAM_CLIENT_PROGNAME")
                .Prompt("Client program name")
                .Default("client")
                .Help("This is the name of the program that will be used when the NSH ELF\nclient program is installed.");
        }
    }
}
