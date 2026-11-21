using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Ntpclient;

internal sealed class NtpclientMenu : Menu
{
    public Config<bool> NetutilsNtpclient { get; private set; } = null!;
    public Config<string> NetutilsNtpclientServer { get; private set; } = null!;
    public Config<Hex> NetutilsNtpclientServerip { get; private set; } = null!;
    public Config<int> NetutilsNtpclientPortno { get; private set; } = null!;
    public Config<int> NetutilsNtpclientStacksize { get; private set; } = null!;
    public Config<int> NetutilsNtpclientServerprio { get; private set; } = null!;
    public Config<bool> NetutilsNtpclientStayOn { get; private set; } = null!;
    public Config<int> NetutilsNtpclientPolldelaysec { get; private set; } = null!;
    public Config<int> NetutilsNtpclientRetries { get; private set; } = null!;
    public Config<int> NetutilsNtpclientNumSamples { get; private set; } = null!;
    public Config<int> NetutilsNtpclientSigwakeup { get; private set; } = null!;
    public Config<int> NetutilsNtpclientTimeoutMs { get; private set; } = null!;
    public Config<bool> NetutilsNtpclientWithAuth { get; private set; } = null!;

    internal NtpclientMenu()
    {
        if (Symbols.NetUdp.Value && Symbols.NetSockopts.Value)
        {
            NetutilsNtpclient = this.Config<bool>("NETUTILS_NTPCLIENT")
                .Prompt("NTP client")
                .Default(false)
                .Help("Enable support for the minimal NTP client.");
        }

        if (NetutilsNtpclient.Value)
        {
            if (Symbols.LibcNetdb.Value)
            {
                NetutilsNtpclientServer = this.Config<string>("NETUTILS_NTPCLIENT_SERVER")
                    .Prompt("NTP server hostnames")
                    .Default("0.pool.ntp.org;1.pool.ntp.org;2.pool.ntp.org")
                    .Help("List of NTP server hostnames to use. Server names need to\nbe separated by ';'.");
            }

            if (!Symbols.LibcNetdb.Value)
            {
                NetutilsNtpclientServerip = this.Config<Hex>("NETUTILS_NTPCLIENT_SERVERIP")
                    .Prompt("NTP server IP address")
                    .Default(static () => RuleValue.From("0x0a000001"))
                    .Help("Warning: this is deprecated option. Suitable only for testing.\nNever use this in real NuttX products!\n\nUse of hardcoded IP address for NTP server is known bad\npractice:\n\n  https://en.wikipedia.org/wiki/NTP_server_misuse_and_abuse");
            }

            NetutilsNtpclientPortno = this.Config<int>("NETUTILS_NTPCLIENT_PORTNO")
                .Prompt("NTP server port number")
                .Default(123);

            NetutilsNtpclientStacksize = this.Config<int>("NETUTILS_NTPCLIENT_STACKSIZE")
                .Prompt("NTP client daemon stack stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            NetutilsNtpclientServerprio = this.Config<int>("NETUTILS_NTPCLIENT_SERVERPRIO")
                .Prompt("NTP client daemon priority")
                .Default(100);

            NetutilsNtpclientStayOn = this.Config<bool>("NETUTILS_NTPCLIENT_STAY_ON")
                .Prompt("Make NTP client keep polling")
                .Default(true);

            if (NetutilsNtpclientStayOn.Value)
            {
                NetutilsNtpclientPolldelaysec = this.Config<int>("NETUTILS_NTPCLIENT_POLLDELAYSEC")
                    .Prompt("NTP client poll interval (seconds)")
                    .Default(60);
            }

            NetutilsNtpclientRetries = this.Config<int>("NETUTILS_NTPCLIENT_RETRIES")
                .Prompt("NTP client retry seconds to wait for network up")
                .Default(60);

            NetutilsNtpclientNumSamples = this.Config<int>("NETUTILS_NTPCLIENT_NUM_SAMPLES")
                .Prompt("NTP client number of samples collected for filter")
                .Default(5);

            NetutilsNtpclientSigwakeup = this.Config<int>("NETUTILS_NTPCLIENT_SIGWAKEUP")
                .Prompt("NTP client wakeup signal number")
                .Default(18);

            NetutilsNtpclientTimeoutMs = this.Config<int>("NETUTILS_NTPCLIENT_TIMEOUT_MS")
                .Prompt("NTP client timeout of send and recv")
                .Default(5000);

            NetutilsNtpclientWithAuth = this.Config<bool>("NETUTILS_NTPCLIENT_WITH_AUTH")
                .Prompt("NTP client with authentication")
                .Default(false);
        }
    }
}
