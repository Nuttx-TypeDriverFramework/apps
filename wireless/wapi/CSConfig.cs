using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Wireless.Wapi;

internal sealed class WapiMenu : Menu
{
    public Config<bool> WirelessWapi { get; private set; } = null!;
    public Config<Tristate> WirelessWapiCmdtool { get; private set; } = null!;
    public Config<string> WirelessWapiProgname { get; private set; } = null!;
    public Config<int> WirelessWapiStacksize { get; private set; } = null!;
    public Config<int> WirelessWapiPriority { get; private set; } = null!;
    public Config<int> WirelessWapiScanMaxData { get; private set; } = null!;
    public Config<bool> WirelessWapiInitconf { get; private set; } = null!;
    public Config<string> WirelessWapiConfigPath { get; private set; } = null!;

    internal WapiMenu()
    {
        if (Symbols.Net.Value && Symbols.DriversWireless.Value)
        {
            WirelessWapi = this.Config<bool>("WIRELESS_WAPI", isMenu: true)
                .Prompt("IEEE 802.11 Configuration Library")
                .Default(false)
                .Help("Wapi is a tool by Volkan YAZICI <volkan.yazici@gmail.com> that can\nbe used to manage 802.11 network.");
        }

        if (WirelessWapi.Value)
        {
            WirelessWapiCmdtool = this.Config<Tristate>("WIRELESS_WAPI_CMDTOOL")
                .Prompt("IEEE 802.11 Command Line Tool")
                .Default(static () => false)
                .Help("By default, Wapi is build as only a library.  If this option is\nselected than a simple command line tool that can be ran from NSH\nwill also be generated.");

            WirelessWapiProgname = this.Config<string>("WIRELESS_WAPI_PROGNAME")
                .Prompt("Program Name")
                .Default("wapi")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            WirelessWapiStacksize = this.Config<int>("WIRELESS_WAPI_STACKSIZE")
                .Prompt("Stack Size (bytes)")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            WirelessWapiPriority = this.Config<int>("WIRELESS_WAPI_PRIORITY")
                .Prompt("Command Priority")
                .Default(100);

            WirelessWapiScanMaxData = this.Config<int>("WIRELESS_WAPI_SCAN_MAX_DATA")
                .Prompt("Scan Cache Buffer Size (bytes)")
                .Default(4096);

            if (Symbols.NetutilsCjson.Value)
            {
                WirelessWapiInitconf = this.Config<bool>("WIRELESS_WAPI_INITCONF")
                    .Prompt("Wireless Configure Initialization")
                    .Default(false);
            }

            if (WirelessWapiInitconf.Value)
            {
                WirelessWapiConfigPath = this.Config<string>("WIRELESS_WAPI_CONFIG_PATH")
                    .Prompt("Wireless Wapi Configure File Path")
                    .Default("/data/wapi.conf");
            }
        }
    }
}
