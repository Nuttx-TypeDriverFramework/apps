using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Crypto.OpensslMbedtlsWrapper;

internal sealed class OpensslMbedtlsWrapperMenu : Menu
{
    public enum OpensslMbedtlsWrapperAssertDebug { Debug, Exit, DebugExit, DebugBlock }
    public Config<bool> OpensslMbedtlsWrapper { get; private set; } = null!;
    public Choice<OpensslMbedtlsWrapperAssertDebug> SelectedOpensslMbedtlsWrapperAssertDebug { get; private set; } = null!;

    internal OpensslMbedtlsWrapperMenu()
    {
        if (Symbols.CryptoMbedtls.Value)
        {
            OpensslMbedtlsWrapper = this.Config<bool>("OPENSSL_MBEDTLS_WRAPPER")
                .Prompt("openssl mbedtls wrapper")
                .Default(false);
        }

        if (OpensslMbedtlsWrapper.Value)
        {
            SelectedOpensslMbedtlsWrapperAssertDebug = this.Choice<OpensslMbedtlsWrapperAssertDebug>(choice =>
            {
                choice.Prompt("Openssl Mbedtls Wrapper Assert Debug");
                choice.Default(OpensslMbedtlsWrapperAssertDebug.Exit);

                choice.Option(OpensslMbedtlsWrapperAssertDebug.Debug, "OPENSSL_ASSERT_DEBUG", "SSL_ASSERT* will show error file name and line");

                choice.Option(OpensslMbedtlsWrapperAssertDebug.Exit, "OPENSSL_ASSERT_EXIT", "SSL_ASSERT* will just return error code");

                choice.Option(OpensslMbedtlsWrapperAssertDebug.DebugExit, "OPENSSL_ASSERT_DEBUG_EXIT", "SSL_ASSERT* will show error file name and line, then return error code");

                choice.Option(OpensslMbedtlsWrapperAssertDebug.DebugBlock, "OPENSSL_ASSERT_DEBUG_BLOCK", "SSL_ASSERT* will show error file name and line, then block here with 'while (1)'");
            });
        }
    }
}
