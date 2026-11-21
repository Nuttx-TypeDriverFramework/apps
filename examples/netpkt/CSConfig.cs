using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Netpkt;

internal sealed class NetpktMenu : Menu
{
    public Config<Tristate> ExamplesNetpkt { get; private set; } = null!;

    internal NetpktMenu()
    {
        if (Symbols.NetPkt.Value)
        {
            ExamplesNetpkt = this.Config<Tristate>("EXAMPLES_NETPKT")
                .Prompt("Network packet socket example")
                .Default(static () => false)
                .Help("Enable the network packet socket example");
        }

        if (Symbols.ExamplesNetpkt.Raw)
        {
        }
    }
}
