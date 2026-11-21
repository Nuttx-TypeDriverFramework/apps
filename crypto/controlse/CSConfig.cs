using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Crypto.Controlse;

internal sealed class ControlseMenu : Menu
{
    public Config<bool> CryptoControlse { get; private set; } = null!;
    public Config<string> CryptoControlseProgname { get; private set; } = null!;
    public Config<int> CryptoControlsePriority { get; private set; } = null!;
    public Config<int> CryptoControlseStacksize { get; private set; } = null!;

    internal ControlseMenu()
    {
        if (Symbols.DevSe05x.Value)
        {
            if (Symbols.CryptoMbedtls.Value)
            {
                if (Symbols.MbedtlsVersion.Raw == RuleValue.From("3.6.2"))
                {
                    CryptoControlse = this.Config<bool>("CRYPTO_CONTROLSE")
                        .Prompt("Control Secure Element device")
                        .Default(false)
                        .Help("Enable the controlse library and utility. It provides an\naccess library to the secure element device. The utility can\ncontrol the secure element device from the nuttx shell");
                    if (Symbols.CryptoControlse.Value)
                    {
                        Symbols.MbedtlsEcdsaC.Value = true;
                        Symbols.MbedtlsEcpC.Value = true;
                        Symbols.MbedtlsEcpDpSecp256r1Enabled.Value = true;
                        Symbols.MbedtlsPemWriteC.Value = true;
                        Symbols.MbedtlsPkWriteC.Value = true;
                        Symbols.MbedtlsX509CsrParseC.Value = true;
                        Symbols.MbedtlsX509CsrWriteC.Value = true;
                        Symbols.MbedtlsX509CrtWriteC.Value = true;
                    }
                }
            }
        }

        if (CryptoControlse.Value)
        {
            CryptoControlseProgname = this.Config<string>("CRYPTO_CONTROLSE_PROGNAME")
                .Prompt("Program name")
                .Default("controlse")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            CryptoControlsePriority = this.Config<int>("CRYPTO_CONTROLSE_PRIORITY")
                .Prompt("Controlse utility task priority")
                .Default(100);

            CryptoControlseStacksize = this.Config<int>("CRYPTO_CONTROLSE_STACKSIZE")
                .Prompt("Controlse utility stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
