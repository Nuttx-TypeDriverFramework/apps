using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Crypto.Libtomcrypt;

internal sealed class LibtomcryptMenu : Menu
{
    public Config<bool> CryptoLibtomcrypt { get; private set; } = null!;
    public Config<string> LibtomcryptVersion { get; private set; } = null!;
    public Config<bool> LibtomcryptDemos { get; private set; } = null!;
    public Config<Tristate> LibtomcryptLtcrypt { get; private set; } = null!;
    public Config<string> LibtomcryptLtcryptProgname { get; private set; } = null!;
    public Config<int> LibtomcryptLtcryptPriority { get; private set; } = null!;
    public Config<int> LibtomcryptLtcryptStacksize { get; private set; } = null!;
    public Config<Tristate> LibtomcryptHashsum { get; private set; } = null!;
    public Config<string> LibtomcryptHashsumProgname { get; private set; } = null!;
    public Config<int> LibtomcryptHashsumPriority { get; private set; } = null!;
    public Config<int> LibtomcryptHashsumStacksize { get; private set; } = null!;
    public Config<Tristate> LibtomcryptTest { get; private set; } = null!;
    public Config<string> LibtomcryptTestProgname { get; private set; } = null!;
    public Config<int> LibtomcryptTestPriority { get; private set; } = null!;
    public Config<int> LibtomcryptTestStacksize { get; private set; } = null!;

    internal LibtomcryptMenu()
    {
        CryptoLibtomcrypt = this.Config<bool>("CRYPTO_LIBTOMCRYPT", isMenu: true)
            .Prompt("LibTomCrypt CrypographyLibrary")
            .Default(false)
            .Help("LibTomCrypt is a fairly comprehensive, modular and portable\ncryptographic toolkit that provides developers with a vast array\nof well known published block ciphers, one-way hash functions,\nchaining modes, pseudo-random number generators, public key\ncryptography and a plethora of other routines.");
        if (Symbols.CryptoLibtomcrypt.Value)
        {
            Symbols.MathLibtommath.Value = true;
        }

        if (CryptoLibtomcrypt.Value)
        {
            LibtomcryptVersion = this.Config<string>("LIBTOMCRYPT_VERSION")
                .Prompt("LibTomCrypt Version")
                .Default("1.18.2");

            LibtomcryptDemos = this.Config<bool>("LIBTOMCRYPT_DEMOS", isMenu: true)
                .Prompt("LibTomCrypt Library Demos")
                .Default(false)
                .Help("LibTomCrypt demo and test applications.");

            if (LibtomcryptDemos.Value)
            {
                LibtomcryptLtcrypt = this.Config<Tristate>("LIBTOMCRYPT_LTCRYPT")
                    .Prompt("LibTomCrypt ltcrypt")
                    .Default(static () => false)
                    .Help("Demo encrypt/decrypt application");

                if (Symbols.LibtomcryptLtcrypt.Raw)
                {
                    LibtomcryptLtcryptProgname = this.Config<string>("LIBTOMCRYPT_LTCRYPT_PROGNAME")
                        .Prompt("ltcrypt program name")
                        .Default("ltcrypt")
                        .Help("LibTomMath ltcrypt application name");

                    LibtomcryptLtcryptPriority = this.Config<int>("LIBTOMCRYPT_LTCRYPT_PRIORITY")
                        .Prompt("ltcrypt application priority")
                        .Default(100);

                    LibtomcryptLtcryptStacksize = this.Config<int>("LIBTOMCRYPT_LTCRYPT_STACKSIZE")
                        .Prompt("ltcrypt application stack size")
                        .Default(static () => Symbols.DefaultTaskStacksize.Raw);
                }

                LibtomcryptHashsum = this.Config<Tristate>("LIBTOMCRYPT_HASHSUM")
                    .Prompt("LibTomCrypt hashsum")
                    .Default(static () => false)
                    .Help("Demo hashsum application");

                if (Symbols.LibtomcryptHashsum.Raw)
                {
                    LibtomcryptHashsumProgname = this.Config<string>("LIBTOMCRYPT_HASHSUM_PROGNAME")
                        .Prompt("hashsum program name")
                        .Default("hashsum")
                        .Help("LibTomMath hashsum application name");

                    LibtomcryptHashsumPriority = this.Config<int>("LIBTOMCRYPT_HASHSUM_PRIORITY")
                        .Prompt("hashsum application priority")
                        .Default(100);

                    LibtomcryptHashsumStacksize = this.Config<int>("LIBTOMCRYPT_HASHSUM_STACKSIZE")
                        .Prompt("hashsum application stack size")
                        .Default(static () => Symbols.DefaultTaskStacksize.Raw);
                }
            }

            LibtomcryptTest = this.Config<Tristate>("LIBTOMCRYPT_TEST", isMenu: true)
                .Prompt("Enable LibTomCrypt tests")
                .Default(static () => false)
                .Help("Enable LibTomCrypt tests.");

            if (Symbols.LibtomcryptTest.Raw)
            {
                LibtomcryptTestProgname = this.Config<string>("LIBTOMCRYPT_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("libtomcrypt_test")
                    .Help("LibTomCrypt test priority program name");

                LibtomcryptTestPriority = this.Config<int>("LIBTOMCRYPT_TEST_PRIORITY")
                    .Prompt("LibTomCrypt test priority")
                    .Default(100);

                LibtomcryptTestStacksize = this.Config<int>("LIBTOMCRYPT_TEST_STACKSIZE")
                    .Prompt("LibTomCrypt test stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);
            }
        }
    }
}
