using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Drivers.Crypto;

internal sealed class CryptoMenu : Menu
{
    public Config<Tristate> TestingCrypto { get; private set; } = null!;
    public Config<bool> TestingCrypto3desCbc { get; private set; } = null!;
    public Config<bool> TestingCryptoAesCbc { get; private set; } = null!;
    public Config<bool> TestingCryptoAesCtr { get; private set; } = null!;
    public Config<bool> TestingCryptoAesXts { get; private set; } = null!;
    public Config<bool> TestingCryptoHmac { get; private set; } = null!;
    public Config<bool> TestingCryptoHash { get; private set; } = null!;
    public Config<bool> TestingCryptoHashHugeBlock { get; private set; } = null!;
    public Config<bool> TestingCryptoHashUnalignedBufferSize { get; private set; } = null!;
    public Config<bool> TestingCryptoHashDisableMd5 { get; private set; } = null!;
    public Config<bool> TestingCryptoHashDisableSha1 { get; private set; } = null!;
    public Config<bool> TestingCryptoHashDisableSha224 { get; private set; } = null!;
    public Config<bool> TestingCryptoHashDisableSha256 { get; private set; } = null!;
    public Config<bool> TestingCryptoHashDisableSha512 { get; private set; } = null!;
    public Config<bool> TestingCryptoHashDisableUnalignedMd5 { get; private set; } = null!;
    public Config<bool> TestingCryptoHashDisableUnalignedSha1 { get; private set; } = null!;
    public Config<bool> TestingCryptoHashDisableUnalignedSha224 { get; private set; } = null!;
    public Config<bool> TestingCryptoHashDisableUnalignedSha256 { get; private set; } = null!;
    public Config<bool> TestingCryptoHashDisableUnalignedSha512 { get; private set; } = null!;
    public Config<bool> TestingCryptoCrc32 { get; private set; } = null!;
    public Config<bool> TestingCryptoAesCmac { get; private set; } = null!;
    public Config<bool> TestingCryptoEcdsa { get; private set; } = null!;
    public Config<bool> TestingCryptoEcdh { get; private set; } = null!;
    public Config<bool> TestingCryptoRsa { get; private set; } = null!;
    public Config<bool> TestingCryptoPbkdf2 { get; private set; } = null!;
    public Config<int> TestingCryptoPriority { get; private set; } = null!;
    public Config<int> TestingCryptoStacksize { get; private set; } = null!;

    internal CryptoMenu()
    {
        TestingCrypto = this.Config<Tristate>("TESTING_CRYPTO")
            .Prompt("crypto test")
            .Default(static () => false)
            .Help("Enable crypto test");

        if (Symbols.TestingCrypto.Raw)
        {
            TestingCrypto3desCbc = this.Config<bool>("TESTING_CRYPTO_3DES_CBC")
                .Prompt("3des-cbc crypto test")
                .Default(true);

            TestingCryptoAesCbc = this.Config<bool>("TESTING_CRYPTO_AES_CBC")
                .Prompt("aes-cbc crypto test")
                .Default(true);

            TestingCryptoAesCtr = this.Config<bool>("TESTING_CRYPTO_AES_CTR")
                .Prompt("aes-ctr crypto test")
                .Default(true);

            TestingCryptoAesXts = this.Config<bool>("TESTING_CRYPTO_AES_XTS")
                .Prompt("aes-xts crypto test")
                .Default(true);

            TestingCryptoHmac = this.Config<bool>("TESTING_CRYPTO_HMAC")
                .Prompt("hmac crypto test")
                .Default(true);

            TestingCryptoHash = this.Config<bool>("TESTING_CRYPTO_HASH")
                .Prompt("hash crypto test")
                .Default(false);

            if (TestingCryptoHash.Value)
            {
                TestingCryptoHashHugeBlock = this.Config<bool>("TESTING_CRYPTO_HASH_HUGE_BLOCK")
                    .Prompt("hash huge block crypto test")
                    .Default(true);

                TestingCryptoHashUnalignedBufferSize = this.Config<bool>("TESTING_CRYPTO_HASH_UNALIGNED_BUFFER_SIZE")
                    .Prompt("hash unaligned buffer size test")
                    .Default(true);

                TestingCryptoHashDisableMd5 = this.Config<bool>("TESTING_CRYPTO_HASH_DISABLE_MD5")
                    .Prompt("disable md5 tests")
                    .Default(false);

                TestingCryptoHashDisableSha1 = this.Config<bool>("TESTING_CRYPTO_HASH_DISABLE_SHA1")
                    .Prompt("disable sha1 tests")
                    .Default(false);

                TestingCryptoHashDisableSha224 = this.Config<bool>("TESTING_CRYPTO_HASH_DISABLE_SHA224")
                    .Prompt("disable sha224 tests")
                    .Default(false);

                TestingCryptoHashDisableSha256 = this.Config<bool>("TESTING_CRYPTO_HASH_DISABLE_SHA256")
                    .Prompt("disable sha256 tests")
                    .Default(false);

                TestingCryptoHashDisableSha512 = this.Config<bool>("TESTING_CRYPTO_HASH_DISABLE_SHA512")
                    .Prompt("disable sha512 tests")
                    .Default(false);

                if (!TestingCryptoHashDisableMd5.Value)
                {
                    TestingCryptoHashDisableUnalignedMd5 = this.Config<bool>("TESTING_CRYPTO_HASH_DISABLE_UNALIGNED_MD5")
                        .Prompt("disable unaligned md5 tests")
                        .Default(false);
                }

                if (!TestingCryptoHashDisableSha1.Value)
                {
                    TestingCryptoHashDisableUnalignedSha1 = this.Config<bool>("TESTING_CRYPTO_HASH_DISABLE_UNALIGNED_SHA1")
                        .Prompt("disable unaligned sha1 tests")
                        .Default(false);
                }

                if (!TestingCryptoHashDisableSha224.Value)
                {
                    TestingCryptoHashDisableUnalignedSha224 = this.Config<bool>("TESTING_CRYPTO_HASH_DISABLE_UNALIGNED_SHA224")
                        .Prompt("disable unaligned sha224 tests")
                        .Default(false);
                }

                if (!TestingCryptoHashDisableSha256.Value)
                {
                    TestingCryptoHashDisableUnalignedSha256 = this.Config<bool>("TESTING_CRYPTO_HASH_DISABLE_UNALIGNED_SHA256")
                        .Prompt("disable unaligned sha256 tests")
                        .Default(false);
                }

                if (!TestingCryptoHashDisableSha512.Value)
                {
                    TestingCryptoHashDisableUnalignedSha512 = this.Config<bool>("TESTING_CRYPTO_HASH_DISABLE_UNALIGNED_SHA512")
                        .Prompt("disable unaligned sha512 tests")
                        .Default(false);
                }
            }

            TestingCryptoCrc32 = this.Config<bool>("TESTING_CRYPTO_CRC32")
                .Prompt("crc32 crypto test")
                .Default(false);

            TestingCryptoAesCmac = this.Config<bool>("TESTING_CRYPTO_AES_CMAC")
                .Prompt("aes-cmac crypto test")
                .Default(false);

            TestingCryptoEcdsa = this.Config<bool>("TESTING_CRYPTO_ECDSA")
                .Prompt("ecdsa crypto test")
                .Default(false);

            TestingCryptoEcdh = this.Config<bool>("TESTING_CRYPTO_ECDH")
                .Prompt("ecdh crypto test")
                .Default(false);

            TestingCryptoRsa = this.Config<bool>("TESTING_CRYPTO_RSA")
                .Prompt("rsa crypto test")
                .Default(false);

            TestingCryptoPbkdf2 = this.Config<bool>("TESTING_CRYPTO_PBKDF2")
                .Prompt("pbkdf2 crypto test")
                .Default(false);

            TestingCryptoPriority = this.Config<int>("TESTING_CRYPTO_PRIORITY")
                .Prompt("crypto test task priority")
                .Default(100);

            TestingCryptoStacksize = this.Config<int>("TESTING_CRYPTO_STACKSIZE")
                .Prompt("crypto test stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
