using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Crypto.Tinydtls;

internal sealed class TinydtlsMenu : Menu
{
    public Config<bool> CryptoTinydtls { get; private set; } = null!;
    public Config<string> TinydtlsVersion { get; private set; } = null!;

    internal TinydtlsMenu()
    {
        if (Symbols.AllowEclipseComponents.Value)
        {
            CryptoTinydtls = this.Config<bool>("CRYPTO_TINYDTLS")
                .Prompt("Eclipse Tinydtls")
                .Default(false)
                .Help("Enable Eclipse tinydtls - a minimal library for DTLS.");
        }

        if (CryptoTinydtls.Value)
        {
            TinydtlsVersion = this.Config<string>("TINYDTLS_VERSION")
                .Prompt("Tinydtls version")
                .Default("ba830a390642d057fcf21bbb6bd57546d12e584c");
        }
    }
}
