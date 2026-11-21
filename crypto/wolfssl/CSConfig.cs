using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Crypto.Wolfssl;

internal sealed class WolfsslMenu : Menu
{
    public Config<bool> CryptoWolfssl { get; private set; } = null!;
    public Config<string> WolfsslVersion { get; private set; } = null!;
    public Config<Tristate> WolfcryptApps { get; private set; } = null!;
    public Config<int> WolfsslDefaultTaskStacksize { get; private set; } = null!;
    public Config<bool> WolfcryptAppBenchmark { get; private set; } = null!;
    public Config<string> WolfcryptAppBenchmarkProgname { get; private set; } = null!;
    public Config<int> WolfcryptAppBenchmarkPriority { get; private set; } = null!;
    public Config<int> WolfcryptAppBenchmarkStacksize { get; private set; } = null!;
    public Config<bool> WolfcryptAppSelftest { get; private set; } = null!;
    public Config<string> WolfcryptAppSelftestProgname { get; private set; } = null!;
    public Config<int> WolfcryptAppSelftestPriority { get; private set; } = null!;
    public Config<int> WolfcryptAppSelftestStacksize { get; private set; } = null!;
    public Config<bool> WolfsslAppClientServer { get; private set; } = null!;
    public Config<string> WolfsslAppClientServerProgname { get; private set; } = null!;
    public Config<int> WolfsslAppClientServerPriority { get; private set; } = null!;
    public Config<int> WolfsslAppClientServerStacksize { get; private set; } = null!;

    internal WolfsslMenu()
    {
        if (Symbols.AllowGplComponents.Value)
        {
            if (Symbols.AllowGplComponents.Value)
            {
                CryptoWolfssl = this.Config<bool>("CRYPTO_WOLFSSL", isMenu: true)
                    .Prompt("wolfSSL SSL/TLS Cryptography Library")
                    .Default(false)
                    .Help("Enable support for wolfSSL");
            }

            if (CryptoWolfssl.Value)
            {
                WolfsslVersion = this.Config<string>("WOLFSSL_VERSION")
                    .Prompt("wolfSSL Version")
                    .Default("5.5.4");

                WolfcryptApps = this.Config<Tristate>("WOLFCRYPT_APPS", isMenu: true)
                    .Prompt("wolfCrypt applications")
                    .Default(static () => false)
                    .Help("Enable wolfCrypt applications");

                if (Symbols.WolfcryptApps.Raw)
                {
                    WolfsslDefaultTaskStacksize = this.Config<int>("WOLFSSL_DEFAULT_TASK_STACKSIZE")
                        .Prompt("wolfSSL app default stack size")
                        .Default(16384);

                    WolfcryptAppBenchmark = this.Config<bool>("WOLFCRYPT_APP_BENCHMARK")
                        .Prompt("wolfCrypt Benchmark application")
                        .Default(false)
                        .Help("Enable the wolfCrypt benchmark application");

                    if (WolfcryptAppBenchmark.Value)
                    {
                        WolfcryptAppBenchmarkProgname = this.Config<string>("WOLFCRYPT_APP_BENCHMARK_PROGNAME")
                            .Prompt("Program name")
                            .Default("wolfcrypt_benchmark")
                            .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

                        WolfcryptAppBenchmarkPriority = this.Config<int>("WOLFCRYPT_APP_BENCHMARK_PRIORITY")
                            .Prompt("wolfcrypt benchmark task priority")
                            .Default(100);

                        WolfcryptAppBenchmarkStacksize = this.Config<int>("WOLFCRYPT_APP_BENCHMARK_STACKSIZE")
                            .Prompt("wolfcrypt benchmark stack size")
                            .Default(static () => Symbols.WolfsslDefaultTaskStacksize.Raw);
                    }

                    WolfcryptAppSelftest = this.Config<bool>("WOLFCRYPT_APP_SELFTEST")
                        .Prompt("wolfCrypt Self Test application")
                        .Default(false)
                        .Help("Enable the wolfCrypt self-test app");

                    if (WolfcryptAppSelftest.Value)
                    {
                        WolfcryptAppSelftestProgname = this.Config<string>("WOLFCRYPT_APP_SELFTEST_PROGNAME")
                            .Prompt("Program name")
                            .Default("wolfcrypt_test")
                            .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

                        WolfcryptAppSelftestPriority = this.Config<int>("WOLFCRYPT_APP_SELFTEST_PRIORITY")
                            .Prompt("wolfcrypt self-test task priority")
                            .Default(100);

                        WolfcryptAppSelftestStacksize = this.Config<int>("WOLFCRYPT_APP_SELFTEST_STACKSIZE")
                            .Prompt("wolfcrypt self-test stack size")
                            .Default(static () => Symbols.WolfsslDefaultTaskStacksize.Raw);
                    }

                    WolfsslAppClientServer = this.Config<bool>("WOLFSSL_APP_CLIENT_SERVER")
                        .Prompt("wolfSSL client and server example")
                        .Default(false)
                        .Help("runs both a tls client and server in the same task that connect to one\nanother, requires local loopback");

                    if (WolfsslAppClientServer.Value)
                    {
                        WolfsslAppClientServerProgname = this.Config<string>("WOLFSSL_APP_CLIENT_SERVER_PROGNAME")
                            .Prompt("Program name")
                            .Default("wolfssl_client_server")
                            .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

                        WolfsslAppClientServerPriority = this.Config<int>("WOLFSSL_APP_CLIENT_SERVER_PRIORITY")
                            .Prompt("wolfssl client server task priority")
                            .Default(100);

                        WolfsslAppClientServerStacksize = this.Config<int>("WOLFSSL_APP_CLIENT_SERVER_STACKSIZE")
                            .Prompt("wolfssl client server stack size")
                            .Default(static () => Symbols.WolfsslDefaultTaskStacksize.Raw);
                    }
                }
            }
        }
    }
}
