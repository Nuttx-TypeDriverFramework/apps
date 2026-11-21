using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Canutils.Slcan;

internal sealed class SlcanMenu : Menu
{
    public Config<Tristate> CanutilsSlcan { get; private set; } = null!;
    public Config<int> CanutilsSlcanStacksize { get; private set; } = null!;
    public Config<bool> SlcanTrace { get; private set; } = null!;

    internal SlcanMenu()
    {
        if (Symbols.NetCan.Value)
        {
            CanutilsSlcan = this.Config<Tristate>("CANUTILS_SLCAN")
                .Prompt("SocketCAN slcan tool")
                .Default(static () => false)
                .Help("Enable the SocketCAN slcan tool");
        }

        if (Symbols.CanutilsSlcan.Raw)
        {
            CanutilsSlcanStacksize = this.Config<int>("CANUTILS_SLCAN_STACKSIZE")
                .Prompt("SocketCAN slcan stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SlcanTrace = this.Config<bool>("SLCAN_TRACE")
                .Prompt("Print trace output")
                .Default(true)
                .Help("Debug trace output");
        }
    }
}
