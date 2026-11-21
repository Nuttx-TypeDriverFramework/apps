using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Crypto.Mbedtls;

internal sealed class MbedtlsMenu : Menu
{
    public Config<bool> CryptoMbedtls { get; private set; } = null!;
    public Config<string> MbedtlsVersion { get; private set; } = null!;
    public Config<bool> MbedtlsDebugC { get; private set; } = null!;
    public Config<int> MbedtlsSslInContentLen { get; private set; } = null!;
    public Config<int> MbedtlsSslOutContentLen { get; private set; } = null!;
    public Config<bool> MbedtlsSslSrvC { get; private set; } = null!;
    public Config<bool> MbedtlsPlatformMemory { get; private set; } = null!;
    public Config<bool> MbedtlsEntropyHardwareAlt { get; private set; } = null!;
    public Config<bool> MbedtlsAesRomTables { get; private set; } = null!;
    public Config<bool> MbedtlsNoPlatformEntropy { get; private set; } = null!;
    public Config<bool> MbedtlsEcpRestartable { get; private set; } = null!;
    public Config<bool> MbedtlsSelfTest { get; private set; } = null!;
    public Config<bool> MbedtlsSslDtlsClientPortReuse { get; private set; } = null!;
    public Config<bool> MbedtlsBlowfishC { get; private set; } = null!;
    public Config<bool> MbedtlsCamelliaC { get; private set; } = null!;
    public Config<bool> MbedtlsPadlockC { get; private set; } = null!;
    public Config<bool> MbedtlsTimingC { get; private set; } = null!;
    public Config<bool> MbedtlsSslKeepPeerCertificate { get; private set; } = null!;
    public Config<bool> MbedtlsSslProtoDtls { get; private set; } = null!;
    public Config<bool> MbedtlsSslDtlsAntiReplay { get; private set; } = null!;
    public Config<bool> MbedtlsSslDtlsHelloVerify { get; private set; } = null!;
    public Config<bool> MbedtlsSslDtlsConnectionId { get; private set; } = null!;
    public Config<int> MbedtlsSslDtlsConnectionIdCompat { get; private set; } = null!;
    public Config<bool> MbedtlsSslAlpn { get; private set; } = null!;
    public Config<bool> MbedtlsAesniC { get; private set; } = null!;
    public Config<int> MbedtlsEcpWindowSize { get; private set; } = null!;
    public Config<bool> MbedtlsEcpFixedPointOptim { get; private set; } = null!;
    public Config<bool> MbedtlsCmacC { get; private set; } = null!;
    public Config<bool> MbedtlsNetC { get; private set; } = null!;
    public Config<bool> MbedtlsOidC { get; private set; } = null!;
    public Config<bool> MbedtlsEcdsaC { get; private set; } = null!;
    public Config<bool> MbedtlsEcpC { get; private set; } = null!;
    public Config<bool> MbedtlsEcpDpSecp256r1Enabled { get; private set; } = null!;
    public Config<bool> MbedtlsPemWriteC { get; private set; } = null!;
    public Config<bool> MbedtlsPkC { get; private set; } = null!;
    public Config<bool> MbedtlsPkParseC { get; private set; } = null!;
    public Config<bool> MbedtlsPkWriteC { get; private set; } = null!;
    public Config<bool> MbedtlsX509CreateC { get; private set; } = null!;
    public Config<bool> MbedtlsX509CrtWriteC { get; private set; } = null!;
    public Config<bool> MbedtlsX509CsrWriteC { get; private set; } = null!;
    public Config<bool> MbedtlsX509CsrParseC { get; private set; } = null!;
    public Config<bool> MbedtlsX509CrtPool { get; private set; } = null!;
    public Config<bool> MbedtlsHaveAsm { get; private set; } = null!;
    public Config<bool> MbedtlsHaveTimeDate { get; private set; } = null!;
    public Config<bool> MbedtlsCipherModeCfb { get; private set; } = null!;
    public Config<bool> MbedtlsCipherModeCtr { get; private set; } = null!;
    public Config<bool> MbedtlsCipherModeOfb { get; private set; } = null!;
    public Config<bool> MbedtlsCipherModeXts { get; private set; } = null!;
    public Config<bool> MbedtlsCipherPaddingPkcs7 { get; private set; } = null!;
    public Config<bool> MbedtlsCipherPaddingOneAndZeros { get; private set; } = null!;
    public Config<bool> MbedtlsCipherPaddingZerosAndLen { get; private set; } = null!;
    public Config<bool> MbedtlsCipherPaddingZeros { get; private set; } = null!;
    public Config<bool> MbedtlsEcpDpSecp192r1Enabled { get; private set; } = null!;
    public Config<bool> MbedtlsEcpDpSecp224r1Enabled { get; private set; } = null!;
    public Config<bool> MbedtlsEcpDpSecp384r1Enabled { get; private set; } = null!;
    public Config<bool> MbedtlsEcpDpSecp521r1Enabled { get; private set; } = null!;
    public Config<bool> MbedtlsEcpDpSecp192k1Enabled { get; private set; } = null!;
    public Config<bool> MbedtlsEcpDpSecp224k1Enabled { get; private set; } = null!;
    public Config<bool> MbedtlsEcpDpSecp256k1Enabled { get; private set; } = null!;
    public Config<bool> MbedtlsEcpDpBp256r1Enabled { get; private set; } = null!;
    public Config<bool> MbedtlsEcpDpBp384r1Enabled { get; private set; } = null!;
    public Config<bool> MbedtlsEcpDpBp512r1Enabled { get; private set; } = null!;
    public Config<bool> MbedtlsEcpDpCurve25519Enabled { get; private set; } = null!;
    public Config<bool> MbedtlsEcpDpCurve448Enabled { get; private set; } = null!;
    public Config<bool> MbedtlsEcpNistOptim { get; private set; } = null!;
    public Config<bool> MbedtlsEcdsaDeterministic { get; private set; } = null!;
    public Config<bool> MbedtlsKeyExchangePskEnabled { get; private set; } = null!;
    public Config<bool> MbedtlsKeyExchangeDhePskEnabled { get; private set; } = null!;
    public Config<bool> MbedtlsKeyExchangeEcdhePskEnabled { get; private set; } = null!;
    public Config<bool> MbedtlsKeyExchangeRsaPskEnabled { get; private set; } = null!;
    public Config<bool> MbedtlsKeyExchangeDheRsaEnabled { get; private set; } = null!;
    public Config<bool> MbedtlsKeyExchangeEcdheRsaEnabled { get; private set; } = null!;
    public Config<bool> MbedtlsKeyExchangeEcdheEcdsaEnabled { get; private set; } = null!;
    public Config<bool> MbedtlsKeyExchangeEcdhRsaEnabled { get; private set; } = null!;
    public Config<bool> MbedtlsPkParseEcExtended { get; private set; } = null!;
    public Config<bool> MbedtlsPkParseEcCompressed { get; private set; } = null!;
    public Config<bool> MbedtlsErrorStrerrorDummy { get; private set; } = null!;
    public Config<bool> MbedtlsGenprime { get; private set; } = null!;
    public Config<bool> MbedtlsPkRsaAltSupport { get; private set; } = null!;
    public Config<bool> MbedtlsPkcs1V21 { get; private set; } = null!;
    public Config<bool> MbedtlsPsaCryptoExternalRng { get; private set; } = null!;
    public Config<bool> MbedtlsPsaKeyStoreDynamic { get; private set; } = null!;
    public Config<bool> MbedtlsPsaAssumeExclusiveBuffers { get; private set; } = null!;
    public Config<bool> MbedtlsSslContextSerialization { get; private set; } = null!;
    public Config<bool> MbedtlsSslEncryptThenMac { get; private set; } = null!;
    public Config<bool> MbedtlsSslExtendedMasterSecret { get; private set; } = null!;
    public Config<bool> MbedtlsSslRenegotiation { get; private set; } = null!;
    public Config<bool> MbedtlsSslMaxFragmentLength { get; private set; } = null!;
    public Config<bool> MbedtlsSslProtoTls12 { get; private set; } = null!;
    public Config<bool> MbedtlsSslProtoTls13 { get; private set; } = null!;
    public Config<bool> MbedtlsSslTls13CompatibilityMode { get; private set; } = null!;
    public Config<bool> MbedtlsSslTls13KeyExchangeModePskEnabled { get; private set; } = null!;
    public Config<bool> MbedtlsSslTls13KeyExchangeModeEphemeralEnabled { get; private set; } = null!;
    public Config<bool> MbedtlsSslTls13KeyExchangeModePskEphemeralEnabled { get; private set; } = null!;
    public Config<bool> MbedtlsSslSessionTickets { get; private set; } = null!;
    public Config<bool> MbedtlsSslServerNameIndication { get; private set; } = null!;
    public Config<bool> MbedtlsThreadingPthread { get; private set; } = null!;
    public Config<bool> MbedtlsUsePsaCrypto { get; private set; } = null!;
    public Config<bool> MbedtlsVersionFeatures { get; private set; } = null!;
    public Config<bool> MbedtlsX509RsassaPssSupport { get; private set; } = null!;
    public Config<bool> MbedtlsAesceC { get; private set; } = null!;
    public Config<bool> MbedtlsAesC { get; private set; } = null!;
    public Config<bool> MbedtlsAsn1ParseC { get; private set; } = null!;
    public Config<bool> MbedtlsAsn1WriteC { get; private set; } = null!;
    public Config<bool> MbedtlsArc4C { get; private set; } = null!;
    public Config<bool> MbedtlsAriaC { get; private set; } = null!;
    public Config<bool> MbedtlsCcmC { get; private set; } = null!;
    public Config<bool> MbedtlsChacha20C { get; private set; } = null!;
    public Config<bool> MbedtlsChachapolyC { get; private set; } = null!;
    public Config<bool> MbedtlsDhmC { get; private set; } = null!;
    public Config<bool> MbedtlsEcdhC { get; private set; } = null!;
    public Config<bool> MbedtlsEcdsaC2 { get; private set; } = null!;
    public Config<bool> MbedtlsEcjpakeC { get; private set; } = null!;
    public Config<bool> MbedtlsEcpC2 { get; private set; } = null!;
    public Config<bool> MbedtlsErrorC { get; private set; } = null!;
    public Config<bool> MbedtlsGcmC { get; private set; } = null!;
    public Config<bool> MbedtlsHkdfC { get; private set; } = null!;
    public Config<bool> MbedtlsHmacDrbgC { get; private set; } = null!;
    public Config<bool> MbedtlsLmsC { get; private set; } = null!;
    public Config<bool> MbedtlsNistKwC { get; private set; } = null!;
    public Config<bool> MbedtlsMdC { get; private set; } = null!;
    public Config<bool> MbedtlsMd5C { get; private set; } = null!;
    public Config<bool> MbedtlsPkcs5C { get; private set; } = null!;
    public Config<bool> MbedtlsPkcs7C { get; private set; } = null!;
    public Config<bool> MbedtlsPkcs12C { get; private set; } = null!;
    public Config<bool> MbedtlsPlatformC { get; private set; } = null!;
    public Config<bool> MbedtlsPoly1305C { get; private set; } = null!;
    public Config<bool> MbedtlsPsaCryptoC { get; private set; } = null!;
    public Config<bool> MbedtlsPsaCryptoStorageC { get; private set; } = null!;
    public Config<bool> MbedtlsPsaItsFileC { get; private set; } = null!;
    public Config<bool> MbedtlsRipemd160C { get; private set; } = null!;
    public Config<bool> MbedtlsRsaC { get; private set; } = null!;
    public Config<bool> MbedtlsSha1C { get; private set; } = null!;
    public Config<bool> MbedtlsSha224C { get; private set; } = null!;
    public Config<bool> MbedtlsSha256C { get; private set; } = null!;
    public Config<bool> MbedtlsSha384C { get; private set; } = null!;
    public Config<bool> MbedtlsSha512C { get; private set; } = null!;
    public Config<bool> MbedtlsSha3C { get; private set; } = null!;
    public Config<bool> MbedtlsSslCacheC { get; private set; } = null!;
    public Config<bool> MbedtlsSslCookieC { get; private set; } = null!;
    public Config<bool> MbedtlsSslTicketC { get; private set; } = null!;
    public Config<bool> MbedtlsThreadingC { get; private set; } = null!;
    public Config<bool> MbedtlsVersionC { get; private set; } = null!;
    public Config<bool> MbedtlsX509UseC { get; private set; } = null!;
    public Config<bool> MbedtlsX509CrtParseC { get; private set; } = null!;
    public Config<bool> MbedtlsX509CrlParseC { get; private set; } = null!;
    public Config<bool> MbedtlsAlt { get; private set; } = null!;
    public Config<bool> MbedtlsAesAlt { get; private set; } = null!;
    public Config<bool> MbedtlsCmacAlt { get; private set; } = null!;
    public Config<bool> MbedtlsMd5Alt { get; private set; } = null!;
    public Config<bool> MbedtlsPoly1305Alt { get; private set; } = null!;
    public Config<bool> MbedtlsRipemd160Alt { get; private set; } = null!;
    public Config<bool> MbedtlsSha1Alt { get; private set; } = null!;
    public Config<bool> MbedtlsSha256Alt { get; private set; } = null!;
    public Config<bool> MbedtlsSha512Alt { get; private set; } = null!;
    public Config<bool> MbedtlsBignumAlt { get; private set; } = null!;
    public Config<Tristate> MbedtlsApps { get; private set; } = null!;
    public Config<int> MbedtlsDefaultTaskStacksize { get; private set; } = null!;
    public Config<bool> MbedtlsAppBenchmark { get; private set; } = null!;
    public Config<string> MbedtlsAppBenchmarkProgname { get; private set; } = null!;
    public Config<int> MbedtlsAppBenchmarkPriority { get; private set; } = null!;
    public Config<int> MbedtlsAppBenchmarkStacksize { get; private set; } = null!;
    public Config<bool> MbedtlsAppSelftest { get; private set; } = null!;
    public Config<string> MbedtlsAppSelftestProgname { get; private set; } = null!;
    public Config<int> MbedtlsAppSelftestPriority { get; private set; } = null!;
    public Config<int> MbedtlsAppSelftestStacksize { get; private set; } = null!;
    public Config<bool> MbedtlsAppSslClient2 { get; private set; } = null!;
    public Config<string> MbedtlsAppSslClient2Progname { get; private set; } = null!;
    public Config<int> MbedtlsAppSslClient2Priority { get; private set; } = null!;
    public Config<int> MbedtlsAppSslClient2Stacksize { get; private set; } = null!;

    internal MbedtlsMenu()
    {
        CryptoMbedtls = this.Config<bool>("CRYPTO_MBEDTLS", isMenu: true)
            .Prompt("Mbed TLS Cryptography Library")
            .Default(false)
            .Help("Enable support for Mbed TLS.");

        if (CryptoMbedtls.Value)
        {
            MbedtlsVersion = this.Config<string>("MBEDTLS_VERSION")
                .Prompt("Mbed TLS Version")
                .Default("3.6.2");

            MbedtlsDebugC = this.Config<bool>("MBEDTLS_DEBUG_C")
                .Prompt("This module provides debugging functions.")
                .Default(static () => Symbols.DebugCryptoInfo.Value)
                .Help("This module provides debugging functions.");

            MbedtlsSslInContentLen = this.Config<int>("MBEDTLS_SSL_IN_CONTENT_LEN")
                .Prompt("Maximum length (in bytes) of incoming plaintext fragments.")
                .Default(16384)
                .Help("Maximum length (in bytes) of incoming plaintext fragments.");

            MbedtlsSslOutContentLen = this.Config<int>("MBEDTLS_SSL_OUT_CONTENT_LEN")
                .Prompt("Maximum length (in bytes) of outgoing plaintext fragments.")
                .Default(16384)
                .Help("Maximum length (in bytes) of outgoing plaintext fragments.");

            MbedtlsSslSrvC = this.Config<bool>("MBEDTLS_SSL_SRV_C")
                .Prompt("This module is required for SSL/TLS server support.")
                .Default(true)
                .Help("This module is required for SSL/TLS server support.");

            if (Symbols.MbedtlsPlatformC.Value)
            {
                MbedtlsPlatformMemory = this.Config<bool>("MBEDTLS_PLATFORM_MEMORY")
                    .Prompt("Enable the memory allocation layer.")
                    .Default(false);
            }

            if (Symbols.DevRandom.Value)
            {
                MbedtlsEntropyHardwareAlt = this.Config<bool>("MBEDTLS_ENTROPY_HARDWARE_ALT")
                    .Prompt("Uncomment this macro to let mbed TLS use your own implementation of a hardware entropy collector.")
                    .Default(false);
                if (Symbols.MbedtlsEntropyHardwareAlt.Value)
                {
                    Symbols.MbedtlsNoPlatformEntropy.Value = true;
                }
            }

            MbedtlsAesRomTables = this.Config<bool>("MBEDTLS_AES_ROM_TABLES")
                .Prompt("Store the AES tables in ROM.")
                .Default(false);

            MbedtlsNoPlatformEntropy = this.Config<bool>("MBEDTLS_NO_PLATFORM_ENTROPY")
                .Prompt("Do not use built-in platform entropy functions.")
                .Default(false);

            if (Symbols.MbedtlsEcpC.Value)
            {
                MbedtlsEcpRestartable = this.Config<bool>("MBEDTLS_ECP_RESTARTABLE")
                    .Prompt("Enable the restartable ECC.")
                    .Default(false);
            }

            MbedtlsSelfTest = this.Config<bool>("MBEDTLS_SELF_TEST")
                .Prompt("Enable the checkup functions (*_self_test).")
                .Default(false);

            if (Symbols.MbedtlsSslDtlsHelloVerify.Value)
            {
                MbedtlsSslDtlsClientPortReuse = this.Config<bool>("MBEDTLS_SSL_DTLS_CLIENT_PORT_REUSE")
                    .Prompt("Enable server-side support for clients that reconnect from the same port.")
                    .Default(true);
            }

            MbedtlsBlowfishC = this.Config<bool>("MBEDTLS_BLOWFISH_C")
                .Prompt("Enable the Blowfish block cipher.")
                .Default(false);

            MbedtlsCamelliaC = this.Config<bool>("MBEDTLS_CAMELLIA_C")
                .Prompt("Enable the Camellia block cipher.")
                .Default(true);

            MbedtlsPadlockC = this.Config<bool>("MBEDTLS_PADLOCK_C")
                .Prompt("Enable VIA Padlock support on x86.")
                .Default(static () => !Symbols.MbedtlsAesAlt.Value);

            MbedtlsTimingC = this.Config<bool>("MBEDTLS_TIMING_C")
                .Prompt("Enable the semi-portable timing interface.")
                .Default(true);

            MbedtlsSslKeepPeerCertificate = this.Config<bool>("MBEDTLS_SSL_KEEP_PEER_CERTIFICATE")
                .Prompt("Enable the availability of the API mbedtls_ssl_get_peer_cert() giving access to the peer's certificate after completion of the handshake.")
                .Default(true);

            MbedtlsSslProtoDtls = this.Config<bool>("MBEDTLS_SSL_PROTO_DTLS")
                .Prompt("Enable support for DTLS (all available versions).")
                .Default(true);

            if (MbedtlsSslProtoDtls.Value)
            {
                MbedtlsSslDtlsAntiReplay = this.Config<bool>("MBEDTLS_SSL_DTLS_ANTI_REPLAY")
                    .Prompt("Enable support for the anti-replay mechanism in DTLS.")
                    .Default(true);

                MbedtlsSslDtlsHelloVerify = this.Config<bool>("MBEDTLS_SSL_DTLS_HELLO_VERIFY")
                    .Prompt("Enable support for HelloVerifyRequest on DTLS servers.")
                    .Default(true);

                MbedtlsSslDtlsConnectionId = this.Config<bool>("MBEDTLS_SSL_DTLS_CONNECTION_ID")
                    .Prompt("Enable support for the DTLS Connection ID (CID) extension.")
                    .Default(true);

                if (MbedtlsSslDtlsConnectionId.Value)
                {
                    MbedtlsSslDtlsConnectionIdCompat = this.Config<int>("MBEDTLS_SSL_DTLS_CONNECTION_ID_COMPAT")
                        .Prompt("Enable the standard version of DTLS Connection ID feature.")
                        .Default(0);
                }
            }

            MbedtlsSslAlpn = this.Config<bool>("MBEDTLS_SSL_ALPN")
                .Prompt("Enable support for RFC 7301 Application Layer Protocol Negotiation.")
                .Default(true);

            if (Symbols.ArchX8664.Value)
            {
                MbedtlsAesniC = this.Config<bool>("MBEDTLS_AESNI_C")
                    .Prompt("Enable AES-NI support on x86-64.")
                    .Default(static () => !Symbols.MbedtlsAesAlt.Value);
            }

            MbedtlsEcpWindowSize = this.Config<int>("MBEDTLS_ECP_WINDOW_SIZE")
                .Prompt("Maximum window size used")
                .Default(6);

            MbedtlsEcpFixedPointOptim = this.Config<bool>("MBEDTLS_ECP_FIXED_POINT_OPTIM")
                .Prompt("Enable fixed-point speed-up")
                .Default(false);

            MbedtlsCmacC = this.Config<bool>("MBEDTLS_CMAC_C")
                .Prompt("Enable the CMAC (Cipher-based Message Authentication Code) mode for block")
                .Default(true);

            MbedtlsNetC = this.Config<bool>("MBEDTLS_NET_C")
                .Prompt("Enable the TCP and UDP over IPv6/IPv4 networking routines")
                .Default(static () => Symbols.LibcNetdb.Value);

            MbedtlsOidC = this.Config<bool>("MBEDTLS_OID_C")
                .Prompt("Enable the OID database.")
                .Default(true);

            MbedtlsEcdsaC = this.Config<bool>("MBEDTLS_ECDSA_C")
                .Prompt("Enable the elliptic curve DSA library.")
                .Default(true);

            MbedtlsEcpC = this.Config<bool>("MBEDTLS_ECP_C")
                .Prompt("Enable the elliptic curve over GF(p) library.")
                .Default(true);

            MbedtlsEcpDpSecp256r1Enabled = this.Config<bool>("MBEDTLS_ECP_DP_SECP256R1_ENABLED")
                .Prompt("Enables specific curves within the Elliptic Curve module.")
                .Default(true);

            MbedtlsPemWriteC = this.Config<bool>("MBEDTLS_PEM_WRITE_C")
                .Prompt("Enable PEM encoding / writing.")
                .Default(true);

            if (Symbols.MbedtlsMdC.Value && Symbols.MbedtlsRsaC.Value && Symbols.MbedtlsEcpC.Value)
            {
                MbedtlsPkC = this.Config<bool>("MBEDTLS_PK_C")
                    .Prompt("Enable the generic public (asymmetric) key layer.")
                    .Default(true);
            }

            if (Symbols.MbedtlsAsn1ParseC.Value && MbedtlsOidC.Value && MbedtlsPkC.Value)
            {
                MbedtlsPkParseC = this.Config<bool>("MBEDTLS_PK_PARSE_C")
                    .Prompt("Enable the generic public (asymmetric) key parser")
                    .Default(true);
            }

            if (Symbols.MbedtlsAsn1WriteC.Value && MbedtlsOidC.Value && MbedtlsPkC.Value)
            {
                MbedtlsPkWriteC = this.Config<bool>("MBEDTLS_PK_WRITE_C")
                    .Prompt("Enable the generic public (asymmetric) key writer.")
                    .Default(true);
            }

            MbedtlsX509CreateC = this.Config<bool>("MBEDTLS_X509_CREATE_C")
                .Prompt("Enable X.509 core for creating certificates.")
                .Default(true);

            if (MbedtlsX509CreateC.Value)
            {
                MbedtlsX509CrtWriteC = this.Config<bool>("MBEDTLS_X509_CRT_WRITE_C")
                    .Prompt("Enable creating X.509 certificates.")
                    .Default(true);
            }

            if (MbedtlsX509CreateC.Value)
            {
                MbedtlsX509CsrWriteC = this.Config<bool>("MBEDTLS_X509_CSR_WRITE_C")
                    .Prompt("Enable creating X.509 Certificate Signing Requests (CSR).")
                    .Default(true);
            }

            MbedtlsX509CsrParseC = this.Config<bool>("MBEDTLS_X509_CSR_PARSE_C")
                .Prompt("Enable X.509 Certificate Signing Request (CSR) parsing.")
                .Default(true);

            if (Symbols.MbedtlsThreadingC.Value)
            {
                MbedtlsX509CrtPool = this.Config<bool>("MBEDTLS_X509_CRT_POOL")
                    .Prompt("Enable the X509 Certificate Pool")
                    .Default(false);
            }

            MbedtlsHaveAsm = this.Config<bool>("MBEDTLS_HAVE_ASM")
                .Prompt("Enable compiler support for asm.")
                .Default(true);

            MbedtlsHaveTimeDate = this.Config<bool>("MBEDTLS_HAVE_TIME_DATE")
                .Prompt("Enable to verify the validity period of X.509 certificates when system have correct clock.")
                .Default(true);

            MbedtlsCipherModeCfb = this.Config<bool>("MBEDTLS_CIPHER_MODE_CFB")
                .Prompt("Enable Cipher Feedback mode (CFB) for symmetric ciphers.")
                .Default(true);

            MbedtlsCipherModeCtr = this.Config<bool>("MBEDTLS_CIPHER_MODE_CTR")
                .Prompt("Enable Counter Block Cipher mode (CTR) for symmetric ciphers.")
                .Default(true);

            MbedtlsCipherModeOfb = this.Config<bool>("MBEDTLS_CIPHER_MODE_OFB")
                .Prompt("Enable Output Feedback mode (OFB) for symmetric ciphers.")
                .Default(true);

            MbedtlsCipherModeXts = this.Config<bool>("MBEDTLS_CIPHER_MODE_XTS")
                .Prompt("Enable Xor-encrypt-xor with ciphertext stealing mode (XTS) for AES.")
                .Default(true);

            MbedtlsCipherPaddingPkcs7 = this.Config<bool>("MBEDTLS_CIPHER_PADDING_PKCS7")
                .Prompt("Enable PKCS7 padding mode in the cipher layer.")
                .Default(true);

            MbedtlsCipherPaddingOneAndZeros = this.Config<bool>("MBEDTLS_CIPHER_PADDING_ONE_AND_ZEROS")
                .Prompt("Enable bit padding mode in the cipher layer.")
                .Default(true);

            MbedtlsCipherPaddingZerosAndLen = this.Config<bool>("MBEDTLS_CIPHER_PADDING_ZEROS_AND_LEN")
                .Prompt("Enable zero and length padding mode in the cipher layer.")
                .Default(true);

            MbedtlsCipherPaddingZeros = this.Config<bool>("MBEDTLS_CIPHER_PADDING_ZEROS")
                .Prompt("Enable zeros padding mode in the cipher layer.")
                .Default(true);

            MbedtlsEcpDpSecp192r1Enabled = this.Config<bool>("MBEDTLS_ECP_DP_SECP192R1_ENABLED")
                .Prompt("Enables SECP192R1 curve within the Elliptic Curve module.")
                .Default(true);

            MbedtlsEcpDpSecp224r1Enabled = this.Config<bool>("MBEDTLS_ECP_DP_SECP224R1_ENABLED")
                .Prompt("Enables SECP224R1 curve within the Elliptic Curve module.")
                .Default(true);

            MbedtlsEcpDpSecp384r1Enabled = this.Config<bool>("MBEDTLS_ECP_DP_SECP384R1_ENABLED")
                .Prompt("Enables SECP384R1 curve within the Elliptic Curve module.")
                .Default(true);

            MbedtlsEcpDpSecp521r1Enabled = this.Config<bool>("MBEDTLS_ECP_DP_SECP521R1_ENABLED")
                .Prompt("Enables SECP521R1 curve within the Elliptic Curve module.")
                .Default(true);

            MbedtlsEcpDpSecp192k1Enabled = this.Config<bool>("MBEDTLS_ECP_DP_SECP192K1_ENABLED")
                .Prompt("Enables SECP192K1 curve within the Elliptic Curve module.")
                .Default(true);

            MbedtlsEcpDpSecp224k1Enabled = this.Config<bool>("MBEDTLS_ECP_DP_SECP224K1_ENABLED")
                .Prompt("Enables SECP224K1 curve within the Elliptic Curve module.")
                .Default(true);

            MbedtlsEcpDpSecp256k1Enabled = this.Config<bool>("MBEDTLS_ECP_DP_SECP256K1_ENABLED")
                .Prompt("Enables SECP256K1 curve within the Elliptic Curve module.")
                .Default(true);

            MbedtlsEcpDpBp256r1Enabled = this.Config<bool>("MBEDTLS_ECP_DP_BP256R1_ENABLED")
                .Prompt("Enables BP256R1 curve within the Elliptic Curve module.")
                .Default(true);

            MbedtlsEcpDpBp384r1Enabled = this.Config<bool>("MBEDTLS_ECP_DP_BP384R1_ENABLED")
                .Prompt("Enables BP384R1 curve within the Elliptic Curve module.")
                .Default(true);

            MbedtlsEcpDpBp512r1Enabled = this.Config<bool>("MBEDTLS_ECP_DP_BP512R1_ENABLED")
                .Prompt("Enables BP512R1 curve within the Elliptic Curve module.")
                .Default(true);

            MbedtlsEcpDpCurve25519Enabled = this.Config<bool>("MBEDTLS_ECP_DP_CURVE25519_ENABLED")
                .Prompt("Enables CURVE25519 curve within the Elliptic Curve module.")
                .Default(true);

            MbedtlsEcpDpCurve448Enabled = this.Config<bool>("MBEDTLS_ECP_DP_CURVE448_ENABLED")
                .Prompt("Enables CURVE448 curve within the Elliptic Curve module.")
                .Default(true);

            MbedtlsEcpNistOptim = this.Config<bool>("MBEDTLS_ECP_NIST_OPTIM")
                .Prompt("Enable specific 'modulo p' routines for each NIST prime.")
                .Default(true);

            if (Symbols.MbedtlsHmacDrbgC.Value && Symbols.MbedtlsEcdsaC.Value)
            {
                MbedtlsEcdsaDeterministic = this.Config<bool>("MBEDTLS_ECDSA_DETERMINISTIC")
                    .Prompt("Enable deterministic ECDSA (RFC 6979).")
                    .Default(true);
            }

            MbedtlsKeyExchangePskEnabled = this.Config<bool>("MBEDTLS_KEY_EXCHANGE_PSK_ENABLED")
                .Prompt("Enable the PSK based ciphersuite modes in SSL / TLS.")
                .Default(true);

            if (Symbols.MbedtlsDhmC.Value)
            {
                MbedtlsKeyExchangeDhePskEnabled = this.Config<bool>("MBEDTLS_KEY_EXCHANGE_DHE_PSK_ENABLED")
                    .Prompt("Enable the DHE-PSK based ciphersuite modes in SSL / TLS.")
                    .Default(true);
            }

            if (Symbols.MbedtlsEcdhC.Value)
            {
                MbedtlsKeyExchangeEcdhePskEnabled = this.Config<bool>("MBEDTLS_KEY_EXCHANGE_ECDHE_PSK_ENABLED")
                    .Prompt("Enable the ECDHE-PSK based ciphersuite modes in SSL / TLS.")
                    .Default(true);
            }

            MbedtlsKeyExchangeRsaPskEnabled = this.Config<bool>("MBEDTLS_KEY_EXCHANGE_RSA_PSK_ENABLED")
                .Prompt("Enable the RSA-PSK based ciphersuite modes in SSL / TLS.")
                .Default(true);

            if (Symbols.MbedtlsDhmC.Value)
            {
                MbedtlsKeyExchangeDheRsaEnabled = this.Config<bool>("MBEDTLS_KEY_EXCHANGE_DHE_RSA_ENABLED")
                    .Prompt("Enable the DHE-RSA based ciphersuite modes in SSL / TLS.")
                    .Default(true);
            }

            if (Symbols.MbedtlsEcdhC.Value)
            {
                MbedtlsKeyExchangeEcdheRsaEnabled = this.Config<bool>("MBEDTLS_KEY_EXCHANGE_ECDHE_RSA_ENABLED")
                    .Prompt("Enable the ECDHE-RSA based ciphersuite modes in SSL / TLS.")
                    .Default(true);
            }

            if (Symbols.MbedtlsEcdhC.Value && Symbols.MbedtlsEcdsaC.Value)
            {
                MbedtlsKeyExchangeEcdheEcdsaEnabled = this.Config<bool>("MBEDTLS_KEY_EXCHANGE_ECDHE_ECDSA_ENABLED")
                    .Prompt("Enable the ECDHE-ECDSA based ciphersuite modes in SSL / TLS.")
                    .Default(true);
            }

            if (Symbols.MbedtlsEcdhC.Value)
            {
                MbedtlsKeyExchangeEcdhRsaEnabled = this.Config<bool>("MBEDTLS_KEY_EXCHANGE_ECDH_RSA_ENABLED")
                    .Prompt("Enable the ECDH-RSA based ciphersuite modes in SSL / TLS.")
                    .Default(true);
            }

            MbedtlsPkParseEcExtended = this.Config<bool>("MBEDTLS_PK_PARSE_EC_EXTENDED")
                .Prompt("Enhance support for reading EC keys using variants of SEC1 not allowed by RFC 5915 and RFC 5480.")
                .Default(true);

            MbedtlsPkParseEcCompressed = this.Config<bool>("MBEDTLS_PK_PARSE_EC_COMPRESSED")
                .Prompt("Enable the support for parsing public keys of type Short Weierstrass (MBEDTLS_ECP_DP_SECP_XXX and MBEDTLS_ECP_DP_BP_XXX) which are using the compressed point format.")
                .Default(true);

            MbedtlsErrorStrerrorDummy = this.Config<bool>("MBEDTLS_ERROR_STRERROR_DUMMY")
                .Prompt("Enable a dummy error function to make use of mbedtls_strerror().")
                .Default(true);

            MbedtlsGenprime = this.Config<bool>("MBEDTLS_GENPRIME")
                .Prompt("Enable the prime-number generation code.")
                .Default(true);

            MbedtlsPkRsaAltSupport = this.Config<bool>("MBEDTLS_PK_RSA_ALT_SUPPORT")
                .Prompt("Support external private RSA keys (eg from a HSM) in the PK layer.")
                .Default(true);

            MbedtlsPkcs1V21 = this.Config<bool>("MBEDTLS_PKCS1_V21")
                .Prompt("Enable support for PKCS#1 v2.1 encoding.")
                .Default(true);

            if (Symbols.DevRandom.Value)
            {
                MbedtlsPsaCryptoExternalRng = this.Config<bool>("MBEDTLS_PSA_CRYPTO_EXTERNAL_RNG")
                    .Prompt("Make the PSA Crypto module use an external random generator provided by a driver, instead of Mbed TLS's entropy and DRBG modules.")
                    .Default(false);
            }

            if (Symbols.MbedtlsPsaCryptoC.Value)
            {
                MbedtlsPsaKeyStoreDynamic = this.Config<bool>("MBEDTLS_PSA_KEY_STORE_DYNAMIC")
                    .Prompt("Dynamically resize the PSA key store to accommodate any number of volatile keys (until the heap memory is exhausted).")
                    .Default(true);
            }

            MbedtlsPsaAssumeExclusiveBuffers = this.Config<bool>("MBEDTLS_PSA_ASSUME_EXCLUSIVE_BUFFERS")
                .Prompt("Assume all buffers passed to PSA functions are owned exclusively by the PSA function and are not stored in shared memory.")
                .Default(false);

            if (Symbols.MbedtlsGcmC.Value || Symbols.MbedtlsCcmC.Value || Symbols.MbedtlsChachapolyC.Value)
            {
                MbedtlsSslContextSerialization = this.Config<bool>("MBEDTLS_SSL_CONTEXT_SERIALIZATION")
                    .Prompt("Enable serialization of the TLS context structures.")
                    .Default(true);
            }

            MbedtlsSslEncryptThenMac = this.Config<bool>("MBEDTLS_SSL_ENCRYPT_THEN_MAC")
                .Prompt("Enable support for Encrypt-then-MAC, RFC 7366.")
                .Default(true);

            MbedtlsSslExtendedMasterSecret = this.Config<bool>("MBEDTLS_SSL_EXTENDED_MASTER_SECRET")
                .Prompt("Enable Session Hash and Extended Master Secret Extension.")
                .Default(true);

            MbedtlsSslRenegotiation = this.Config<bool>("MBEDTLS_SSL_RENEGOTIATION")
                .Prompt("Enable support for TLS renegotiation.")
                .Default(true);

            MbedtlsSslMaxFragmentLength = this.Config<bool>("MBEDTLS_SSL_MAX_FRAGMENT_LENGTH")
                .Prompt("Enable support for RFC 6066 max_fragment_length extension in SSL.")
                .Default(true);

            if (Symbols.MbedtlsUsePsaCrypto.Value || Symbols.MbedtlsMdC.Value && (Symbols.MbedtlsSha256C.Value || Symbols.MbedtlsSha384C.Value))
            {
                MbedtlsSslProtoTls12 = this.Config<bool>("MBEDTLS_SSL_PROTO_TLS1_2")
                    .Prompt("Enable support for TLS 1.2 (and DTLS 1.2 if DTLS is enabled).")
                    .Default(true)
                    .Help("If MBEDTLS_USE_PSA_CRYPTO is set, then PSA_WANT_ALG_SHA_256 or PSA_WANT_ALG_SHA_384\nmust be defined.");
            }

            if (MbedtlsSslKeepPeerCertificate.Value && Symbols.MbedtlsPsaCryptoC.Value)
            {
                MbedtlsSslProtoTls13 = this.Config<bool>("MBEDTLS_SSL_PROTO_TLS1_3")
                    .Prompt("Enable support for TLS 1.3.")
                    .Default(true);
            }

            MbedtlsSslTls13CompatibilityMode = this.Config<bool>("MBEDTLS_SSL_TLS1_3_COMPATIBILITY_MODE")
                .Prompt("Enable TLS 1.3 middlebox compatibility mode.")
                .Default(true);

            MbedtlsSslTls13KeyExchangeModePskEnabled = this.Config<bool>("MBEDTLS_SSL_TLS1_3_KEY_EXCHANGE_MODE_PSK_ENABLED")
                .Prompt("Enable TLS 1.3 PSK key exchange mode.")
                .Default(true);

            if (Symbols.MbedtlsX509CrtParseC.Value && (Symbols.MbedtlsEcdsaC.Value || Symbols.MbedtlsUsePsaCrypto.Value || MbedtlsPkcs1V21.Value))
            {
                MbedtlsSslTls13KeyExchangeModeEphemeralEnabled = this.Config<bool>("MBEDTLS_SSL_TLS1_3_KEY_EXCHANGE_MODE_EPHEMERAL_ENABLED")
                    .Prompt("Enable TLS 1.3 ephemeral key exchange mode.")
                    .Default(true)
                    .Help("Requires PSA_WANT_ALG_ECDH or PSA_WANT_ALG_FFDH to be defined. Also, if\nMBEDTLS_USE_PSA_CRYPTO is used to satisfy its dependencies, then PSA_WANT_ALG_ECDSA\nmust also be defined.");
            }

            MbedtlsSslTls13KeyExchangeModePskEphemeralEnabled = this.Config<bool>("MBEDTLS_SSL_TLS1_3_KEY_EXCHANGE_MODE_PSK_EPHEMERAL_ENABLED")
                .Prompt("Enable TLS 1.3 PSK ephemeral key exchange mode.")
                .Default(true)
                .Help("Requires PSA_WANT_ALG_ECDH or PSA_WANT_ALG_FFDH.");

            MbedtlsSslSessionTickets = this.Config<bool>("MBEDTLS_SSL_SESSION_TICKETS")
                .Prompt("Enable support for RFC 5077 session tickets in SSL.")
                .Default(true);

            MbedtlsSslServerNameIndication = this.Config<bool>("MBEDTLS_SSL_SERVER_NAME_INDICATION")
                .Prompt("Enable support for RFC 6066 server name indication (SNI) in SSL.")
                .Default(true);

            if (Symbols.MbedtlsThreadingC.Value)
            {
                MbedtlsThreadingPthread = this.Config<bool>("MBEDTLS_THREADING_PTHREAD")
                    .Prompt("Enable the pthread wrapper layer for the threading layer.")
                    .Default(false);
            }

            if (Symbols.MbedtlsPsaCryptoC.Value)
            {
                MbedtlsUsePsaCrypto = this.Config<bool>("MBEDTLS_USE_PSA_CRYPTO")
                    .Prompt("Make the X.509 and TLS library use PSA for cryptographic operations, and enable new APIs for using keys handled by PSA Crypto.")
                    .Default(false);
            }

            if (Symbols.MbedtlsVersionC.Value)
            {
                MbedtlsVersionFeatures = this.Config<bool>("MBEDTLS_VERSION_FEATURES")
                    .Prompt("Allow run-time checking of compile-time enabled features.")
                    .Default(true);
            }

            if (MbedtlsPkcs1V21.Value)
            {
                MbedtlsX509RsassaPssSupport = this.Config<bool>("MBEDTLS_X509_RSASSA_PSS_SUPPORT")
                    .Prompt("Enable parsing and verification of X.509 certificates, CRLs and CSRS signed with RSASSA-PSS.")
                    .Default(true);
            }

            if (Symbols.MbedtlsAesC.Value)
            {
                MbedtlsAesceC = this.Config<bool>("MBEDTLS_AESCE_C")
                    .Prompt("Enable AES cryptographic extension support on 64-bit Arm.")
                    .Default(true);
            }

            MbedtlsAesC = this.Config<bool>("MBEDTLS_AES_C")
                .Prompt("Enable the AES block cipher.")
                .Default(true);

            MbedtlsAsn1ParseC = this.Config<bool>("MBEDTLS_ASN1_PARSE_C")
                .Prompt("Enable the generic ASN1 parser.")
                .Default(true);

            MbedtlsAsn1WriteC = this.Config<bool>("MBEDTLS_ASN1_WRITE_C")
                .Prompt("Enable the generic ASN1 writer.")
                .Default(true);

            MbedtlsArc4C = this.Config<bool>("MBEDTLS_ARC4_C")
                .Prompt("Enable the ARCFOUR stream cipher.")
                .Default(false);

            MbedtlsAriaC = this.Config<bool>("MBEDTLS_ARIA_C")
                .Prompt("Enable the ARIA block cipher.")
                .Default(true);

            MbedtlsCcmC = this.Config<bool>("MBEDTLS_CCM_C")
                .Prompt("Enable the Counter with CBC-MAC (CCM) mode for 128-bit block cipher.")
                .Default(true);

            MbedtlsChacha20C = this.Config<bool>("MBEDTLS_CHACHA20_C")
                .Prompt("Enable the ChaCha20 stream cipher.")
                .Default(true);

            if (MbedtlsChacha20C.Value && Symbols.MbedtlsPoly1305C.Value)
            {
                MbedtlsChachapolyC = this.Config<bool>("MBEDTLS_CHACHAPOLY_C")
                    .Prompt("Enable the ChaCha20-Poly1305 AEAD algorithm.")
                    .Default(true);
            }

            MbedtlsDhmC = this.Config<bool>("MBEDTLS_DHM_C")
                .Prompt("Enable the Diffie-Hellman-Merkle module.")
                .Default(true);

            if (Symbols.MbedtlsEcpC.Value)
            {
                MbedtlsEcdhC = this.Config<bool>("MBEDTLS_ECDH_C")
                    .Prompt("Enable the elliptic curve Diffie-Hellman library.")
                    .Default(true);
            }

            if (Symbols.MbedtlsEcpC.Value)
            {
                MbedtlsEcdsaC2 = this.Config<bool>("MBEDTLS_ECDSA_C")
                    .Prompt("Enable the elliptic curve DSA library.")
                    .Default(true);
            }

            if (Symbols.MbedtlsEcpC.Value)
            {
                MbedtlsEcjpakeC = this.Config<bool>("MBEDTLS_ECJPAKE_C")
                    .Prompt("Enable the elliptic curve J-PAKE library.")
                    .Default(true);
            }

            if (MbedtlsEcpDpSecp256r1Enabled.Value || MbedtlsEcpDpSecp192r1Enabled.Value || MbedtlsEcpDpSecp224r1Enabled.Value || MbedtlsEcpDpSecp384r1Enabled.Value || MbedtlsEcpDpSecp521r1Enabled.Value || MbedtlsEcpDpSecp192k1Enabled.Value || MbedtlsEcpDpSecp224k1Enabled.Value || MbedtlsEcpDpSecp256k1Enabled.Value || MbedtlsEcpDpBp256r1Enabled.Value || MbedtlsEcpDpBp384r1Enabled.Value || MbedtlsEcpDpBp512r1Enabled.Value || MbedtlsEcpDpCurve25519Enabled.Value || MbedtlsEcpDpCurve448Enabled.Value)
            {
                MbedtlsEcpC2 = this.Config<bool>("MBEDTLS_ECP_C")
                    .Prompt("Enable the elliptic curve over GF(p) library.")
                    .Default(true);
            }

            MbedtlsErrorC = this.Config<bool>("MBEDTLS_ERROR_C")
                .Prompt("Enable error code to error string conversion.")
                .Default(true);

            MbedtlsGcmC = this.Config<bool>("MBEDTLS_GCM_C")
                .Prompt("Enable the Galois/Counter Mode (GCM).")
                .Default(true);

            MbedtlsHkdfC = this.Config<bool>("MBEDTLS_HKDF_C")
                .Prompt("Enable the HKDF algorithm (RFC 5869).")
                .Default(true);

            MbedtlsHmacDrbgC = this.Config<bool>("MBEDTLS_HMAC_DRBG_C")
                .Prompt("Enable the HMAC_DRBG random generator.")
                .Default(true);

            if (Symbols.MbedtlsPsaCryptoC.Value)
            {
                MbedtlsLmsC = this.Config<bool>("MBEDTLS_LMS_C")
                    .Prompt("Enable the LMS stateful-hash asymmetric signature algorithm.")
                    .Default(true);
            }

            MbedtlsNistKwC = this.Config<bool>("MBEDTLS_NIST_KW_C")
                .Prompt("Enable the Key Wrapping mode for 128-bit block ciphers.")
                .Default(true);

            if (Symbols.MbedtlsMd5C.Value || Symbols.MbedtlsRipemd160C.Value || Symbols.MbedtlsSha1C.Value || Symbols.MbedtlsSha224C.Value || Symbols.MbedtlsSha256C.Value || Symbols.MbedtlsSha384C.Value || Symbols.MbedtlsSha512C.Value || Symbols.MbedtlsPsaCryptoC.Value)
            {
                MbedtlsMdC = this.Config<bool>("MBEDTLS_MD_C")
                    .Prompt("Enable the generic layer for message digest (hashing) and HMAC.")
                    .Default(true);
            }

            MbedtlsMd5C = this.Config<bool>("MBEDTLS_MD5_C")
                .Prompt("Enable the MD5 hash algorithm.")
                .Default(true);

            MbedtlsPkcs5C = this.Config<bool>("MBEDTLS_PKCS5_C")
                .Prompt("Enable PKCS#5 functions.")
                .Default(true);
            if (Symbols.MbedtlsPkcs5C.Value)
            {
                Symbols.MbedtlsMdC.Value = true;
            }

            if (MbedtlsAsn1ParseC.Value && MbedtlsOidC.Value && MbedtlsPkParseC.Value && Symbols.MbedtlsX509CrtParseC.Value && Symbols.MbedtlsX509CrlParseC.Value && MbedtlsMdC.Value)
            {
                MbedtlsPkcs7C = this.Config<bool>("MBEDTLS_PKCS7_C")
                    .Prompt("Enable PKCS #7 core for using PKCS #7-formatted signatures.")
                    .Default(true);
            }

            if (MbedtlsAsn1ParseC.Value && (MbedtlsMdC.Value || Symbols.MbedtlsPsaCryptoC.Value))
            {
                MbedtlsPkcs12C = this.Config<bool>("MBEDTLS_PKCS12_C")
                    .Prompt("Enable PKCS#12 PBE functions.")
                    .Default(true);
            }

            MbedtlsPlatformC = this.Config<bool>("MBEDTLS_PLATFORM_C")
                .Prompt("Enable the platform abstraction layer.")
                .Default(true);

            MbedtlsPoly1305C = this.Config<bool>("MBEDTLS_POLY1305_C")
                .Prompt("Enable the Poly1305 MAC algorithm.")
                .Default(true);

            MbedtlsPsaCryptoC = this.Config<bool>("MBEDTLS_PSA_CRYPTO_C")
                .Prompt("Enable the Platform Security Architecture cryptography API.")
                .Default(true);

            if (MbedtlsPsaCryptoC.Value)
            {
                MbedtlsPsaCryptoStorageC = this.Config<bool>("MBEDTLS_PSA_CRYPTO_STORAGE_C")
                    .Prompt("Enable the Platform Security Architecture persistent key storage.")
                    .Default(true);
            }

            MbedtlsPsaItsFileC = this.Config<bool>("MBEDTLS_PSA_ITS_FILE_C")
                .Prompt("Enable the emulation of the Platform Security Architecture Internal Trusted Storage (PSA ITS) over files.")
                .Default(true);

            MbedtlsRipemd160C = this.Config<bool>("MBEDTLS_RIPEMD160_C")
                .Prompt("Enable the RIPEMD-160 hash algorithm.")
                .Default(true);

            if (MbedtlsOidC.Value)
            {
                MbedtlsRsaC = this.Config<bool>("MBEDTLS_RSA_C")
                    .Prompt("Enable the RSA public-key cryptosystem.")
                    .Default(true);
            }

            MbedtlsSha1C = this.Config<bool>("MBEDTLS_SHA1_C")
                .Prompt("Enable the SHA1 cryptographic hash algorithm.")
                .Default(true);

            MbedtlsSha224C = this.Config<bool>("MBEDTLS_SHA224_C")
                .Prompt("Enable the SHA-224 cryptographic hash algorithm.")
                .Default(true);

            MbedtlsSha256C = this.Config<bool>("MBEDTLS_SHA256_C")
                .Prompt("Enable the SHA-256 cryptographic hash algorithm.")
                .Default(true);

            MbedtlsSha384C = this.Config<bool>("MBEDTLS_SHA384_C")
                .Prompt("Enable the SHA-384 cryptographic hash algorithm.")
                .Default(true);

            MbedtlsSha512C = this.Config<bool>("MBEDTLS_SHA512_C")
                .Prompt("Enable SHA-512 cryptographic hash algorithms.")
                .Default(true);

            MbedtlsSha3C = this.Config<bool>("MBEDTLS_SHA3_C")
                .Prompt("Enable the SHA3 cryptographic hash algorithm.")
                .Default(true);

            MbedtlsSslCacheC = this.Config<bool>("MBEDTLS_SSL_CACHE_C")
                .Prompt("Enable simple SSL cache implementation.")
                .Default(true);

            MbedtlsSslCookieC = this.Config<bool>("MBEDTLS_SSL_COOKIE_C")
                .Prompt("Enable SSL cookie implementation.")
                .Default(true);

            if ((Symbols.MbedtlsCipherC.Raw | (RuleValue)(MbedtlsUsePsaCrypto.Value)) & (RuleValue)(MbedtlsGcmC.Value || MbedtlsCcmC.Value || MbedtlsChachapolyC.Value))
            {
                MbedtlsSslTicketC = this.Config<bool>("MBEDTLS_SSL_TICKET_C")
                    .Prompt("Enable an implementation of TLS server-side callbacks for session tickets.")
                    .Default(true);
            }

            MbedtlsThreadingC = this.Config<bool>("MBEDTLS_THREADING_C")
                .Prompt("Enable the threading abstraction layer.")
                .Default(false);

            MbedtlsVersionC = this.Config<bool>("MBEDTLS_VERSION_C")
                .Prompt("Enable run-time version information.")
                .Default(true);

            if (MbedtlsAsn1ParseC.Value && MbedtlsOidC.Value && MbedtlsPkParseC.Value && (MbedtlsMdC.Value || MbedtlsUsePsaCrypto.Value))
            {
                MbedtlsX509UseC = this.Config<bool>("MBEDTLS_X509_USE_C")
                    .Prompt("Enable X.509 core for using certificates.")
                    .Default(true);
            }

            MbedtlsX509CrtParseC = this.Config<bool>("MBEDTLS_X509_CRT_PARSE_C")
                .Prompt("Enable X.509 certificate parsing.")
                .Default(true);

            MbedtlsX509CrlParseC = this.Config<bool>("MBEDTLS_X509_CRL_PARSE_C")
                .Prompt("Enable X.509 CRL parsing.")
                .Default(true);

            if (Symbols.CryptoCryptodev.Value)
            {
                MbedtlsAlt = this.Config<bool>("MBEDTLS_ALT")
                    .Default(false)
                    .Help("Enable Mbed TLS alted by nuttx crypto via /dev/crypto");

                MbedtlsAesAlt = this.Config<bool>("MBEDTLS_AES_ALT")
                    .Prompt("Enable Mbedt TLS AES module alted by nuttx crypto")
                    .Default(false);
                if (Symbols.MbedtlsAesAlt.Value)
                {
                    Symbols.MbedtlsAlt.Value = true;
                }

                MbedtlsCmacAlt = this.Config<bool>("MBEDTLS_CMAC_ALT")
                    .Prompt("Enable Mbedt TLS CMAC module alted by nuttx crypto")
                    .Default(false);
                if (Symbols.MbedtlsCmacAlt.Value)
                {
                    Symbols.MbedtlsAlt.Value = true;
                }

                MbedtlsMd5Alt = this.Config<bool>("MBEDTLS_MD5_ALT")
                    .Prompt("Enable Mbedt TLS MD5 module alted by nuttx crypto")
                    .Default(false);
                if (Symbols.MbedtlsMd5Alt.Value)
                {
                    Symbols.MbedtlsAlt.Value = true;
                }

                MbedtlsPoly1305Alt = this.Config<bool>("MBEDTLS_POLY1305_ALT")
                    .Prompt("Enable Mbedt TLS POLY1305 module alted by nuttx crypto")
                    .Default(false);
                if (Symbols.MbedtlsPoly1305Alt.Value)
                {
                    Symbols.MbedtlsAlt.Value = true;
                }

                MbedtlsRipemd160Alt = this.Config<bool>("MBEDTLS_RIPEMD160_ALT")
                    .Prompt("Enable Mbedt TLS RIPEMD160 module alted by nuttx crypto")
                    .Default(false);
                if (Symbols.MbedtlsRipemd160Alt.Value)
                {
                    Symbols.MbedtlsAlt.Value = true;
                }

                MbedtlsSha1Alt = this.Config<bool>("MBEDTLS_SHA1_ALT")
                    .Prompt("Enable Mbedt TLS SHA1 module alted by nuttx crypto")
                    .Default(false);
                if (Symbols.MbedtlsSha1Alt.Value)
                {
                    Symbols.MbedtlsAlt.Value = true;
                }

                MbedtlsSha256Alt = this.Config<bool>("MBEDTLS_SHA256_ALT")
                    .Prompt("Enable Mbedt TLS SHA224/SHA256 module alted by nuttx crypto")
                    .Default(false);
                if (Symbols.MbedtlsSha256Alt.Value)
                {
                    Symbols.MbedtlsAlt.Value = true;
                }

                MbedtlsSha512Alt = this.Config<bool>("MBEDTLS_SHA512_ALT")
                    .Prompt("Enable Mbedt TLS SHA384/SHA512 module alted by nuttx crypto")
                    .Default(false);
                if (Symbols.MbedtlsSha512Alt.Value)
                {
                    Symbols.MbedtlsAlt.Value = true;
                }

                MbedtlsBignumAlt = this.Config<bool>("MBEDTLS_BIGNUM_ALT")
                    .Prompt("Enable Mbedt TLS Bignum module alted by nuttx mpi")
                    .Default(false);
                if (Symbols.MbedtlsBignumAlt.Value)
                {
                    Symbols.MbedtlsAlt.Value = true;
                }
            }

            MbedtlsApps = this.Config<Tristate>("MBEDTLS_APPS", isMenu: true)
                .Prompt("Mbed TLS Applications")
                .Default(static () => false)
                .Help("Enable Mbed TLS Applications");

            if (Symbols.MbedtlsApps.Raw)
            {
                MbedtlsDefaultTaskStacksize = this.Config<int>("MBEDTLS_DEFAULT_TASK_STACKSIZE")
                    .Prompt("Mbed TLS app default stack size")
                    .Default(8192);

                MbedtlsAppBenchmark = this.Config<bool>("MBEDTLS_APP_BENCHMARK")
                    .Prompt("Mbed TLS benchmark")
                    .Default(false)
                    .Help("Enable the Mbed TLS self test");

                if (MbedtlsAppBenchmark.Value)
                {
                    MbedtlsAppBenchmarkProgname = this.Config<string>("MBEDTLS_APP_BENCHMARK_PROGNAME")
                        .Prompt("Program name")
                        .Default("mbedbenchmark")
                        .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

                    MbedtlsAppBenchmarkPriority = this.Config<int>("MBEDTLS_APP_BENCHMARK_PRIORITY")
                        .Prompt("Benchmark task priority")
                        .Default(100);

                    MbedtlsAppBenchmarkStacksize = this.Config<int>("MBEDTLS_APP_BENCHMARK_STACKSIZE")
                        .Prompt("Benchmark stack size")
                        .Default(static () => Symbols.MbedtlsDefaultTaskStacksize.Raw);
                }

                MbedtlsAppSelftest = this.Config<bool>("MBEDTLS_APP_SELFTEST")
                    .Prompt("Mbed TLS Self Test")
                    .Default(false)
                    .Help("Enable the Mbed TLS self test");

                if (MbedtlsAppSelftest.Value)
                {
                    MbedtlsAppSelftestProgname = this.Config<string>("MBEDTLS_APP_SELFTEST_PROGNAME")
                        .Prompt("Program name")
                        .Default("mbedselftest")
                        .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

                    MbedtlsAppSelftestPriority = this.Config<int>("MBEDTLS_APP_SELFTEST_PRIORITY")
                        .Prompt("Self test task priority")
                        .Default(100);

                    MbedtlsAppSelftestStacksize = this.Config<int>("MBEDTLS_APP_SELFTEST_STACKSIZE")
                        .Prompt("Self test stack size")
                        .Default(static () => Symbols.MbedtlsDefaultTaskStacksize.Raw);
                }

                MbedtlsAppSslClient2 = this.Config<bool>("MBEDTLS_APP_SSL_CLIENT2")
                    .Prompt("Mbed TLS ssl_client2 sample program")
                    .Default(false)
                    .Help("Enable the Mbed TLS ssl_client2");

                if (MbedtlsAppSslClient2.Value)
                {
                    MbedtlsAppSslClient2Progname = this.Config<string>("MBEDTLS_APP_SSL_CLIENT2_PROGNAME")
                        .Prompt("Program name")
                        .Default("ssl_client2")
                        .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

                    MbedtlsAppSslClient2Priority = this.Config<int>("MBEDTLS_APP_SSL_CLIENT2_PRIORITY")
                        .Prompt("ssl_client2 task priority")
                        .Default(100);

                    MbedtlsAppSslClient2Stacksize = this.Config<int>("MBEDTLS_APP_SSL_CLIENT2_STACKSIZE")
                        .Prompt("ssl_client2 stack size")
                        .Default(static () => Symbols.MbedtlsDefaultTaskStacksize.Raw);
                }
            }
        }
    }
}
