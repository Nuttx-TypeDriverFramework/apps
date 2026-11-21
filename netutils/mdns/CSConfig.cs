using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Mdns;

internal sealed class MdnsMenu : Menu
{
    public Config<bool> LibMdns { get; private set; } = null!;
    public Config<Tristate> NetutilsMdns { get; private set; } = null!;
    public Config<string> NetutilsMdnsProgname { get; private set; } = null!;
    public Config<int> NetutilsMdnsPriority { get; private set; } = null!;
    public Config<int> NetutilsMdnsStacksize { get; private set; } = null!;
    public Config<bool> NetutilsMdnsVerbose { get; private set; } = null!;
    public Config<Tristate> NetutilsMdnsDaemon { get; private set; } = null!;
    public Config<int> NetutilsMdnsDaemonStopSignal { get; private set; } = null!;

    internal MdnsMenu()
    {
        LibMdns = this.Config<bool>("LIB_MDNS")
            .Prompt("MDNS library")
            .Default(false)
            .Help("Enable the mDNS library. This allows calls to the library to be made.\n\nThis external library is \"unlicensed\" using the methodology from\nhttp://unlicense.org\n\nYou should be sure that this license is acceptable for your usage.\n\nBy default, the \"built-in\" demo is added as an application that can\nbe run from nsh <mdns>.\n\nThis is also needed for the optional daemon that allows the demo\napp's mDNS functionality to be started and stopped from user\napplications. There is an associated example app\n(CONFIG_EXAMPLES_MDNSD) to allow the daemon to be tried from nsh.\n\nUltimately, this should be used simply as a library, and neither the\ndemo app nor the daemon utilised. If just built as a library,the\nrelevant header file <mdns.h> is copied to the usual netutils\ninclude location and can be utilised be including it:\n\n#include <netutils/mdns.h>");

        if (LibMdns.Value)
        {
            NetutilsMdns = this.Config<Tristate>("NETUTILS_MDNS")
                .Prompt("Enable mdns built-in demo app")
                .Default(static () => false)
                .Help("Enable the author's original built-in MDNS demo app. This allows the\nfunctionality of the library to be demonstrated. Information on using\nit is available from the original git repo for this external library:\n\nhttps://github.com/mjansson/mdns");

            if (Symbols.NetutilsMdns.Raw)
            {
                NetutilsMdnsProgname = this.Config<string>("NETUTILS_MDNS_PROGNAME")
                    .Prompt("mDNS program name")
                    .Default("mdns")
                    .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

                NetutilsMdnsPriority = this.Config<int>("NETUTILS_MDNS_PRIORITY")
                    .Prompt("mDNS task priority")
                    .Default(100);

                NetutilsMdnsStacksize = this.Config<int>("NETUTILS_MDNS_STACKSIZE")
                    .Prompt("mDNS stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                    .Help("The default (4KiB) is adequate for simple networks but this will\nmost likely need to be increased if there are many network devices\nattached that could send queries.");

                NetutilsMdnsVerbose = this.Config<bool>("NETUTILS_MDNS_VERBOSE")
                    .Prompt("Enable verbose printf output from built-in mdns demo")
                    .Default(true);
            }

            if (Symbols.NetutilsMdns.Raw)
            {
                NetutilsMdnsDaemon = this.Config<Tristate>("NETUTILS_MDNS_DAEMON")
                    .Prompt("Wrap mdns demo app as a daemon, which can be started/stopped")
                    .Default(static () => false)
                    .Help("This option wraps the mdns demo app as a daemon, so requires\nCONFIG_NETUTILS_MDNS to be selected.\n\nThere is also an example app (CONFIG_EXAMPLES_MDNSD) to allow the\nmdns daemon to be started/stopped via the NuttX shell.");
            }

            if (Symbols.NetutilsMdnsDaemon.Raw)
            {
                NetutilsMdnsDaemonStopSignal = this.Config<int>("NETUTILS_MDNS_DAEMON_STOP_SIGNAL")
                    .Prompt("Signal used to stop the MDNSD daemon")
                    .Default(22);
            }
        }
    }
}
