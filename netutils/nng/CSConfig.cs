using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Nng;

internal sealed class NngMenu : Menu
{
    public enum TlsEngine { None, Mbedtls }
    public Config<bool> NetutilsNng { get; private set; } = null!;
    public Config<string> NetutilsNngVersion { get; private set; } = null!;
    public Config<bool> NetutilsNngHaveEpoll { get; private set; } = null!;
    public Choice<TlsEngine> SelectedTlsEngine { get; private set; } = null!;

    internal NngMenu()
    {
        NetutilsNng = this.Config<bool>("NETUTILS_NNG")
            .Prompt("Enable Nanomsg NG")
            .Default(false)
            .Help("Enable Nanomsg-NG library. NNG is a lightweight, broker-less library,\noffering a simple API to solve common recurring messaging problems,\nsuch as publish/subscribe, RPC-style request/reply, or service discovery.\n\nConsider the following configuration when enabling NNG:\n- CONFIG_LIBC_NETDB=y\n- CONFIG_DEV_URANDOM=y\n- CONFIG_NET_LOCAL=y\n- CONFIG_NET_LOCAL_STREAM=y");

        if (NetutilsNng.Value)
        {
            NetutilsNngVersion = this.Config<string>("NETUTILS_NNG_VERSION")
                .Prompt("NNG Version")
                .Default("1.5.2");

            NetutilsNngHaveEpoll = this.Config<bool>("NETUTILS_NNG_HAVE_EPOLL")
                .Prompt("Build with epoll")
                .Default(false)
                .Help("If this option is selected, an epoll based poll gueue\nis included in the build. Otherwise poll based queue\nis included in the build.");

            SelectedTlsEngine = this.Choice<TlsEngine>(choice =>
            {
                choice.Prompt("TLS engine");
                choice.Default(TlsEngine.None);

                choice.Option(TlsEngine.None, "NETUTILS_NNG_USE_NONE", "None");

                choice.Option(TlsEngine.Mbedtls, "NETUTILS_NNG_USE_MBEDTLS", "MbedTLS");
                if (choice.Is(TlsEngine.Mbedtls))
                {
                    Symbols.CryptoMbedtls.Value = true;
                }
            });
        }
    }
}
