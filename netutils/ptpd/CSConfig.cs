using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Ptpd;

internal sealed class PtpdMenu : Menu
{
    public Config<bool> NetutilsPtpd { get; private set; } = null!;
    public Config<int> NetutilsPtpdStacksize { get; private set; } = null!;
    public Config<int> NetutilsPtpdServerprio { get; private set; } = null!;
    public Config<int> NetutilsPtpdDomain { get; private set; } = null!;
    public Config<int> NetutilsPtpdPriority1 { get; private set; } = null!;
    public Config<int> NetutilsPtpdPriority2 { get; private set; } = null!;
    public Config<int> NetutilsPtpdClass { get; private set; } = null!;
    public Config<int> NetutilsPtpdAccuracy { get; private set; } = null!;
    public Config<int> NetutilsPtpdClocksource { get; private set; } = null!;
    public Config<int> NetutilsPtpdSyncIntervalMsec { get; private set; } = null!;
    public Config<int> NetutilsPtpdAnnounceIntervalMsec { get; private set; } = null!;
    public Config<bool> NetutilsPtpdTwostepSync { get; private set; } = null!;
    public Config<int> NetutilsPtpdDelayrespInterval { get; private set; } = null!;
    public Config<int> NetutilsPtpdTimeoutMs { get; private set; } = null!;
    public Config<int> NetutilsPtpdSettimeThresholdMs { get; private set; } = null!;
    public Config<int> NetutilsPtpdAdjtimeThresholdNs { get; private set; } = null!;
    public Config<int> NetutilsPtpdMulticastTimeoutMs { get; private set; } = null!;
    public Config<int> NetutilsPtpdDriftAverageS { get; private set; } = null!;
    public Config<int> NetutilsPtpdMaxPathDelayNs { get; private set; } = null!;
    public Config<int> NetutilsPtpdDelayreqAvgcount { get; private set; } = null!;

    internal PtpdMenu()
    {
        if (Symbols.NetIpv4.Value)
        {
            if (Symbols.NetIgmp.Value)
            {
                if (Symbols.NetUdp.Value || Symbols.NetPkt.Value)
                {
                    NetutilsPtpd = this.Config<bool>("NETUTILS_PTPD")
                        .Prompt("PTPD client/server")
                        .Default(false)
                        .Help("Build a minimal implementation of IEEE-1588 precision time protocol.\nUses system gettimeofday() and adjtime() calls to synchronize clock\nwith a master clock through network, or to provide a master clock to\nother systems.");
                }
            }
        }

        if (NetutilsPtpd.Value)
        {
            NetutilsPtpdStacksize = this.Config<int>("NETUTILS_PTPD_STACKSIZE")
                .Prompt("PTP daemon stack stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            NetutilsPtpdServerprio = this.Config<int>("NETUTILS_PTPD_SERVERPRIO")
                .Prompt("PTP daemon priority")
                .Default(100);

            NetutilsPtpdDomain = this.Config<int>("NETUTILS_PTPD_DOMAIN")
                .Prompt("PTP domain selection")
                .Default(0)
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("127"))
                .Help("Set PTP domain to participate in. Default domain is 0, other domains\ncan be used to isolate reference clocks from each other.");

            NetutilsPtpdPriority1 = this.Config<int>("NETUTILS_PTPD_PRIORITY1")
                .Prompt("PTP server priority1")
                .Default(128)
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("255"))
                .Help("Set clock priority to announce when acting as a PTP server.\nLower value is higher priority.\n\nA higher priority1 clock will be selected without regard to announced\nclock quality fields.\nRefer to Best Master Clock algorithm in IEEE-1588 for details.");

            NetutilsPtpdPriority2 = this.Config<int>("NETUTILS_PTPD_PRIORITY2")
                .Prompt("PTP server priority2")
                .Default(128)
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("255"))
                .Help("Set clock subpriority to announce when acting as a PTP server.\nThis will distinguish between two clocks that are equivalent in\npriority1, class and accuracy values.\nLower value is higher priority.");

            NetutilsPtpdClass = this.Config<int>("NETUTILS_PTPD_CLASS")
                .Prompt("PTP server class")
                .Default(248)
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("255"))
                .Help("Set master clock class to announce when acting as a PTP server.\nLower value means higher quality clock source.\n248 is the default for unknown class.");

            NetutilsPtpdAccuracy = this.Config<int>("NETUTILS_PTPD_ACCURACY")
                .Prompt("PTP server accuracy")
                .Default(254)
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("255"))
                .Help("Set master clock accuracy to announce when acting as a PTP server.\nLogarithmic scale is defined in IEEE-1588:\n32: +-  25 ns\n33: +- 100 ns\n34: +- 250 ns\n35: +-   1 us\n36: +-   2.5 us\n37: +-  10 us\n38: +-  25 us\n39: +- 100 us\n40: +- 250 us\n41: +-   1 ms\n42: +-   2.5 ms\n43: +-  10 ms\n44: +-  25 ms\n45: +- 100 ms\n46: +- 250 ms\n47: +-   1 s\n48: +-  10 s\n49: +-  more than 10 s\n254: Unknown");

            NetutilsPtpdClocksource = this.Config<int>("NETUTILS_PTPD_CLOCKSOURCE")
                .Prompt("PTP server clock source type")
                .Default(160)
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("255"))
                .Help("Set clock source type to announce when acting as a PTP server.\nCommon values:\n 32: GPS\n 64: PTP\n 80: NTP\n144: Other\n160: Internal oscillator");

            NetutilsPtpdSyncIntervalMsec = this.Config<int>("NETUTILS_PTPD_SYNC_INTERVAL_MSEC")
                .Prompt("PTP server sync transmit interval (ms)")
                .Default(1000)
                .Help("How often to transmit sync packets in server mode.");

            NetutilsPtpdAnnounceIntervalMsec = this.Config<int>("NETUTILS_PTPD_ANNOUNCE_INTERVAL_MSEC")
                .Prompt("PTP server announce transmit interval (ms)")
                .Default(10000)
                .Help("How often to transmit announce packets in server mode.");

            NetutilsPtpdTwostepSync = this.Config<bool>("NETUTILS_PTPD_TWOSTEP_SYNC")
                .Prompt("PTP server sends two-step synchronization packets")
                .Default(true)
                .Help("If enabled, sends a follow-up packet after every sync packet.\nThis helps compensate for the time taken to initiate the transmission.");

            NetutilsPtpdDelayrespInterval = this.Config<int>("NETUTILS_PTPD_DELAYRESP_INTERVAL")
                .Prompt("PTP server suggested interval of delay requests")
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("255"))
                .Default(4)
                .Help("When responding to a delay request, the server can inform the client\nhow often it should test path delay. This is done using header field\nlogMessageInterval. The delay will be 2^N seconds.\n\nDefault value 4 results in 16 second interval.");

            NetutilsPtpdTimeoutMs = this.Config<int>("NETUTILS_PTPD_TIMEOUT_MS")
                .Prompt("PTP client timeout for changing clock source (ms)")
                .Default(60000)
                .Help("If no packets are being received from currently chosen clock source,\nfall back to next best clock source after this many seconds.");

            NetutilsPtpdSettimeThresholdMs = this.Config<int>("NETUTILS_PTPD_SETTIME_THRESHOLD_MS")
                .Prompt("PTP client threshold for changing system time (ms)")
                .Default(1000)
                .Help("If difference between local and remote clock exceeds this threshold,\ntime is reset with settimeofday() instead of changing the rate with\nadjtime().");

            NetutilsPtpdAdjtimeThresholdNs = this.Config<int>("NETUTILS_PTPD_ADJTIME_THRESHOLD_NS")
                .Prompt("PTP client threshold for using accumulated ppb to adjust system time (ns)")
                .Default(500)
                .Help("If difference between local and remote clock exceeds this threshold,\nthe PTP client can utilize current ppb instead of accumulated ppb to\naccelerate system time adjustment.");

            NetutilsPtpdMulticastTimeoutMs = this.Config<int>("NETUTILS_PTPD_MULTICAST_TIMEOUT_MS")
                .Prompt("PTP client timeout to rejoin multicast group (ms)")
                .Default(30000)
                .Help("If no PTP multicast packets are being received, attempt to rejoin the\nmulticast group. This can be necessary if network topology changes, or\ndepending on hardware, after some error recovery events.\nSet to 0 to disable.");

            NetutilsPtpdDriftAverageS = this.Config<int>("NETUTILS_PTPD_DRIFT_AVERAGE_S")
                .Prompt("PTP client clock drift rate averaging time (s)")
                .Default(600)
                .Range(static () => RuleValue.From("10"), static () => RuleValue.From("86400"))
                .Help("Clock drift rate is averaged over this time pediod. Larger value\ngives more stable estimate but reacts slower to crystal oscillator speed\nchanges (such as caused by temperature changes).");

            NetutilsPtpdMaxPathDelayNs = this.Config<int>("NETUTILS_PTPD_MAX_PATH_DELAY_NS")
                .Prompt("PTP client maximum path delay (ns)")
                .Default(100000)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("1000000000"))
                .Help("Measured path delay longer than this is ignored. Delay requests are\nalso not transmitted until clock synchronization is better than this.");

            NetutilsPtpdDelayreqAvgcount = this.Config<int>("NETUTILS_PTPD_DELAYREQ_AVGCOUNT")
                .Prompt("PTP client path delay averaging count")
                .Default(100)
                .Help("Measured path delay is averaged over this many samples.");
        }
    }
}
