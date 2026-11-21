using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Crypto.Tinycrypt;

internal sealed class TinycryptMenu : Menu
{
    public TinycryptCryptoTinyCryptCryptographyLibraryMenu CryptoTinyCryptCryptographyLibrary { get; private set; } = null!;

    internal TinycryptMenu()
    {
        CryptoTinyCryptCryptographyLibrary = this.Add(new TinycryptCryptoTinyCryptCryptographyLibraryMenu());
    }
}

internal sealed class TinycryptCryptoTinyCryptCryptographyLibraryMenu : Menu
{
    public Config<bool> Tinycrypt { get; private set; } = null!;
    public Config<string> TinycryptVersion { get; private set; } = null!;
    public Config<bool> TinycryptCtrPrng { get; private set; } = null!;
    public Config<bool> TinycryptSha256 { get; private set; } = null!;
    public Config<bool> TinycryptSha256Hmac { get; private set; } = null!;
    public Config<bool> TinycryptSha256HmacPrng { get; private set; } = null!;
    public Config<bool> TinycryptEcc { get; private set; } = null!;
    public Config<bool> TinycryptEccDh { get; private set; } = null!;
    public Config<bool> TinycryptEccDsa { get; private set; } = null!;
    public Config<bool> TinycryptAes { get; private set; } = null!;
    public Config<bool> TinycryptAesCbc { get; private set; } = null!;
    public Config<bool> TinycryptAesCtr { get; private set; } = null!;
    public Config<bool> TinycryptAesCcm { get; private set; } = null!;
    public Config<bool> TinycryptAesCmac { get; private set; } = null!;
    public Config<Tristate> TinycryptTest { get; private set; } = null!;
    public Config<int> TinycryptTestPriority { get; private set; } = null!;
    public Config<int> TinycryptTestStacksize { get; private set; } = null!;

    internal TinycryptCryptoTinyCryptCryptographyLibraryMenu() : base("Crypto: TinyCrypt cryptography library")
    {
        Tinycrypt = this.Config<bool>("TINYCRYPT")
            .Prompt("TinyCrypt Support")
            .Help("This option enables the TinyCrypt cryptography library.");

        if (Tinycrypt.Value)
        {
            TinycryptVersion = this.Config<string>("TINYCRYPT_VERSION")
                .Prompt("Tinycrypt Version")
                .Default("0.2.8");

            TinycryptCtrPrng = this.Config<bool>("TINYCRYPT_CTR_PRNG")
                .Prompt("PRNG in counter mode")
                .Default(false)
                .Help("This option enables support for the pseudo-random number\ngenerator in counter mode.");

            TinycryptSha256 = this.Config<bool>("TINYCRYPT_SHA256")
                .Prompt("SHA-256 Hash function support")
                .Default(false)
                .Help("This option enables support for SHA-256\nhash function primitive.");

            TinycryptSha256Hmac = this.Config<bool>("TINYCRYPT_SHA256_HMAC")
                .Prompt("HMAC (via SHA256) message auth support")
                .Default(false)
                .Help("This option enables support for HMAC using SHA-256\nmessage authentication code.");

            TinycryptSha256HmacPrng = this.Config<bool>("TINYCRYPT_SHA256_HMAC_PRNG")
                .Prompt("PRNG (via HMAC-SHA256) support")
                .Default(false)
                .Help("This option enables support for pseudo-random number\ngenerator.");

            TinycryptEcc = this.Config<bool>("TINYCRYPT_ECC")
                .Default(false);

            TinycryptEccDh = this.Config<bool>("TINYCRYPT_ECC_DH")
                .Prompt("ECC_DH anonymous key agreement protocol")
                .Default(false)
                .Help("This option enables support for the Elliptic curve\nDiffie-Hellman anonymous key agreement protocol.\n\nEnabling ECC requires a cryptographically secure random number\ngenerator.");
            if (Symbols.TinycryptEccDh.Value)
            {
                Symbols.TinycryptEcc.Value = true;
            }

            TinycryptEccDsa = this.Config<bool>("TINYCRYPT_ECC_DSA")
                .Prompt("ECC_DSA digital signature algorithm")
                .Default(false)
                .Help("This option enables support for the Elliptic Curve Digital\nSignature Algorithm (ECDSA).\n\nEnabling ECC requires a cryptographically secure random number\ngenerator.");
            if (Symbols.TinycryptEccDsa.Value)
            {
                Symbols.TinycryptEcc.Value = true;
            }

            TinycryptAes = this.Config<bool>("TINYCRYPT_AES")
                .Prompt("AES-128 decrypt/encrypt")
                .Default(false)
                .Help("This option enables support for AES-128 decrypt and encrypt.");

            TinycryptAesCbc = this.Config<bool>("TINYCRYPT_AES_CBC")
                .Prompt("AES-128 block cipher")
                .Default(false)
                .Help("This option enables support for AES-128 block cipher mode.");

            TinycryptAesCtr = this.Config<bool>("TINYCRYPT_AES_CTR")
                .Prompt("AES-128 counter mode")
                .Default(false)
                .Help("This option enables support for AES-128 counter mode.");

            TinycryptAesCcm = this.Config<bool>("TINYCRYPT_AES_CCM")
                .Prompt("AES-128 CCM mode")
                .Default(false)
                .Help("This option enables support for AES-128 CCM mode.");

            TinycryptAesCmac = this.Config<bool>("TINYCRYPT_AES_CMAC")
                .Prompt("AES-128 CMAC mode")
                .Default(false)
                .Help("This option enables support for AES-128 CMAC mode.");

            TinycryptTest = this.Config<Tristate>("TINYCRYPT_TEST")
                .Prompt("Enable TinyCrypt test")
                .Default(static () => false)
                .Help("Enable the TinyCrypt test.");

            if (Symbols.TinycryptTest.Raw)
            {
                TinycryptTestPriority = this.Config<int>("TINYCRYPT_TEST_PRIORITY")
                    .Prompt("TinyCrypt test priority")
                    .Default(100);

                TinycryptTestStacksize = this.Config<int>("TINYCRYPT_TEST_STACKSIZE")
                    .Prompt("TinyCrypt test stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);
            }
        }
    }
}
