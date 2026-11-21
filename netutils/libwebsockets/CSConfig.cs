using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Libwebsockets;

internal sealed class LibwebsocketsMenu : Menu
{
    public Config<bool> NetutilsLibwebsockets { get; private set; } = null!;
    public Config<string> NetutilsLibwebsocketsVersion { get; private set; } = null!;

    internal LibwebsocketsMenu()
    {
        if (Symbols.Net.Value && Symbols.OpensslMbedtlsWrapper.Value)
        {
            NetutilsLibwebsockets = this.Config<bool>("NETUTILS_LIBWEBSOCKETS")
                .Prompt("libwebsockets library (current version)")
                .Default(false)
                .Help("Enables the libwebsockets library.");
        }

        if (NetutilsLibwebsockets.Value)
        {
            NetutilsLibwebsocketsVersion = this.Config<string>("NETUTILS_LIBWEBSOCKETS_VERSION")
                .Prompt("Version number")
                .Default("4.3.1");
        }
    }
}
