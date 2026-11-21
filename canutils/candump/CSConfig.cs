using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Canutils.Candump;

internal sealed class CandumpMenu : Menu
{
    public Config<Tristate> CanutilsCandump { get; private set; } = null!;
    public Config<int> CanutilsCandumpStacksize { get; private set; } = null!;

    internal CandumpMenu()
    {
        if (Symbols.NetCan.Value && Symbols.CanutilsLibcanutils.Value && Symbols.EnableAllSignals.Value)
        {
            CanutilsCandump = this.Config<Tristate>("CANUTILS_CANDUMP")
                .Prompt("SocketCAN candump tool")
                .Default(static () => false)
                .Help("Enable the SocketCAN candump tool ported from\nhttps://github.com/linux-can/can-utils");
        }

        if (Symbols.CanutilsCandump.Raw)
        {
            CanutilsCandumpStacksize = this.Config<int>("CANUTILS_CANDUMP_STACKSIZE")
                .Prompt("SocketCAN candump stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
