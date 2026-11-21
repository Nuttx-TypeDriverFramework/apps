using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Iperf;

internal sealed class IperfMenu : Menu
{
    public Config<bool> NetutilsIperf { get; private set; } = null!;
    public Config<string> NetutilsIperfProgname { get; private set; } = null!;
    public Config<int> NetutilsIperfPriority { get; private set; } = null!;
    public Config<int> NetutilsIperfStacksize { get; private set; } = null!;
    public Config<string> NetutilsIperftestDevname { get; private set; } = null!;

    internal IperfMenu()
    {
        if (Symbols.Net.Value)
        {
            NetutilsIperf = this.Config<bool>("NETUTILS_IPERF")
                .Prompt("iperf example")
                .Default(false)
                .Help("Enable the \\\"iperf example\\\"");
            if (Symbols.NetutilsIperf.Value)
            {
                Symbols.NetutilsNetlib.Value = true;
                Symbols.LibcFloatingpoint.Value = true;
                Symbols.SystemArgtable3.Value = true;
            }
        }

        if (NetutilsIperf.Value)
        {
            NetutilsIperfProgname = this.Config<string>("NETUTILS_IPERF_PROGNAME")
                .Prompt("Program name")
                .Default("iperf")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            NetutilsIperfPriority = this.Config<int>("NETUTILS_IPERF_PRIORITY")
                .Prompt("iperf task priority")
                .Default(100);

            NetutilsIperfStacksize = this.Config<int>("NETUTILS_IPERF_STACKSIZE")
                .Prompt("iperf stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            NetutilsIperftestDevname = this.Config<string>("NETUTILS_IPERFTEST_DEVNAME")
                .Prompt("iperf Network device")
                .Default("wlan0", when: static () => Symbols.DriversIeee80211.Value)
                .Default("wpan0", when: static () => Symbols.Net6Lowpan.Value)
                .Default("sl0", when: static () => Symbols.NetSlip.Value)
                .Default("tun0", when: static () => Symbols.NetTun.Value)
                .Default("can0", when: static () => Symbols.NetCan.Value)
                .Default("eth0", when: static () => Symbols.NetEthernet.Value)
                .Default("lo");
        }
    }
}
