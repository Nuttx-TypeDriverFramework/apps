using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Wakaama;

internal sealed class WakaamaMenu : Menu
{
    public enum WakaamaClinetExample { ClientLight, Client, ClientDtls }
    public Config<bool> NetutilsWakaama { get; private set; } = null!;
    public Config<string> WakaamaVersion { get; private set; } = null!;
    public Config<int> WakaamaCoapDefaultBlockSize { get; private set; } = null!;
    public Config<bool> WakaamaClientMode { get; private set; } = null!;
    public Config<bool> WakaamaServerMode { get; private set; } = null!;
    public Config<bool> WakaamaBootstrap { get; private set; } = null!;
    public Config<bool> WakaamaOldContentFormatSupport { get; private set; } = null!;
    public Config<bool> WakaamaTlv { get; private set; } = null!;
    public Config<bool> WakaamaJson { get; private set; } = null!;
    public Config<bool> WakaamaSenmlJson { get; private set; } = null!;
    public Config<bool> WakaamaExamples { get; private set; } = null!;
    public Choice<WakaamaClinetExample> SelectedWakaamaClinetExample { get; private set; } = null!;
    public Config<int> WakaamaExampleClientStacksize { get; private set; } = null!;

    internal WakaamaMenu()
    {
        if (Symbols.AllowEclipseComponents.Value)
        {
            NetutilsWakaama = this.Config<bool>("NETUTILS_WAKAAMA")
                .Prompt("Eclipse Wakaama")
                .Default(false)
                .Help("Enable Eclipse Wakaama (formerly liblwm2m) - an implementation\nof LWM2M protocol.");
        }

        if (NetutilsWakaama.Value)
        {
            WakaamaVersion = this.Config<string>("WAKAAMA_VERSION")
                .Prompt("Wakaama version")
                .Default("bf81d0827b6e4f369c8022f9d23c1600b8d4c528");

            WakaamaCoapDefaultBlockSize = this.Config<int>("WAKAAMA_COAP_DEFAULT_BLOCK_SIZE")
                .Prompt("Wakaama LWM2M COAP default block size")
                .Default(1024);

            WakaamaClientMode = this.Config<bool>("WAKAAMA_CLIENT_MODE")
                .Prompt("Wakaama client mode")
                .Default(false);

            WakaamaServerMode = this.Config<bool>("WAKAAMA_SERVER_MODE")
                .Prompt("Wakaama server mode")
                .Default(false);

            WakaamaBootstrap = this.Config<bool>("WAKAAMA_BOOTSTRAP")
                .Prompt("Wakaama bootstrap")
                .Default(false);

            WakaamaOldContentFormatSupport = this.Config<bool>("WAKAAMA_OLD_CONTENT_FORMAT_SUPPORT")
                .Prompt("Wakaama old content format support")
                .Default(false);

            WakaamaTlv = this.Config<bool>("WAKAAMA_TLV")
                .Prompt("Wakaama TLV support")
                .Default(false);

            WakaamaJson = this.Config<bool>("WAKAAMA_JSON")
                .Prompt("Wakaama JSON support")
                .Default(false);

            WakaamaSenmlJson = this.Config<bool>("WAKAAMA_SENML_JSON")
                .Prompt("Wakaama SenML JSON support")
                .Default(false);

            WakaamaExamples = this.Config<bool>("WAKAAMA_EXAMPLES", isMenu: true)
                .Prompt("Wakaama examples");

            if (WakaamaExamples.Value)
            {
                if (WakaamaClientMode.Value)
                {
                    SelectedWakaamaClinetExample = this.Choice<WakaamaClinetExample>(choice =>
                    {
                        choice.Prompt("Wakaama clinet example");
                        choice.Default(WakaamaClinetExample.ClientLight);

                        choice.Option(WakaamaClinetExample.ClientLight, "WAKAAMA_EXAMPLE_CLIENT_LIGHT", "Wakaama light client example");

                        choice.Option(WakaamaClinetExample.Client, "WAKAAMA_EXAMPLE_CLIENT", "Wakaama client example");

                        if (Symbols.CryptoTinydtls.Value)
                        {
                            choice.Option(WakaamaClinetExample.ClientDtls, "WAKAAMA_EXAMPLE_CLIENT_DTLS", "Wakaama client DTLS example");
                        }
                    });

                    WakaamaExampleClientStacksize = this.Config<int>("WAKAAMA_EXAMPLE_CLIENT_STACKSIZE")
                        .Prompt("Wakaama client example stack size")
                        .Default(8192);
                }
            }
        }
    }
}
