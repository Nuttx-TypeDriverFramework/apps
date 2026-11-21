using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Canutils.Cansend;

internal sealed class CansendMenu : Menu
{
    public Config<Tristate> CanutilsCansend { get; private set; } = null!;
    public Config<int> CanutilsCansendStacksize { get; private set; } = null!;

    internal CansendMenu()
    {
        if (Symbols.NetCan.Value && Symbols.CanutilsLibcanutils.Value)
        {
            CanutilsCansend = this.Config<Tristate>("CANUTILS_CANSEND")
                .Prompt("SocketCAN cansend tool")
                .Default(static () => false)
                .Help("Enable the SocketCAN cansend tool ported from\nhttps://github.com/linux-can/can-utils");
        }

        if (Symbols.CanutilsCansend.Raw)
        {
            CanutilsCansendStacksize = this.Config<int>("CANUTILS_CANSEND_STACKSIZE")
                .Prompt("SocketCAN cansend stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
