using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Cwebsocket;

internal sealed class CwebsocketMenu : Menu
{
    public Config<bool> Cwebsocket { get; private set; } = null!;

    internal CwebsocketMenu()
    {
        if (Symbols.AllowMitComponents.Value)
        {
            Cwebsocket = this.Config<bool>("CWEBSOCKET")
                .Prompt("WebSocket Client Library")
                .Default(false)
                .Help("Enable WebSocket Client Library.\nWebSocket Client Library is provided from https://github.com/jeremyhahn/cwebsocket\nand licensed under MIT.");
            if (Symbols.Cwebsocket.Value)
            {
                Symbols.LibcScanset.Value = true;
            }
        }
    }
}
