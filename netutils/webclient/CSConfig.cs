using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Webclient;

internal sealed class WebclientMenu : Menu
{
    public Config<bool> NetutilsWebclient { get; private set; } = null!;
    public Config<string> NshWgetUseragent { get; private set; } = null!;
    public Config<int> WebclientTimeout { get; private set; } = null!;
    public Config<int> WebclientMaxhttpline { get; private set; } = null!;
    public Config<int> WebclientMaxmimesize { get; private set; } = null!;
    public Config<int> WebclientMaxhostname { get; private set; } = null!;
    public Config<int> WebclientMaxfilename { get; private set; } = null!;

    internal WebclientMenu()
    {
        if (Symbols.NetTcp.Value)
        {
            NetutilsWebclient = this.Config<bool>("NETUTILS_WEBCLIENT")
                .Prompt("uIP web client")
                .Default(false)
                .Help("Enable support for the uIP web client.");
            if (Symbols.NetutilsWebclient.Value)
            {
                Symbols.LibcNetdb.Value = true;
                Symbols.NetSockopts.Value = true;
                Symbols.NetutilsNetlibGenericurlparser.Value = true;
            }
        }

        if (NetutilsWebclient.Value)
        {
            NshWgetUseragent = this.Config<string>("NSH_WGET_USERAGENT")
                .Prompt("wget User Agent")
                .Default("NuttX/6.xx.x (; http://www.nuttx.org/)");

            WebclientTimeout = this.Config<int>("WEBCLIENT_TIMEOUT")
                .Prompt("Request and receive timeouts")
                .Default(10);

            WebclientMaxhttpline = this.Config<int>("WEBCLIENT_MAXHTTPLINE")
                .Prompt("Max http line size")
                .Default(200);

            WebclientMaxmimesize = this.Config<int>("WEBCLIENT_MAXMIMESIZE")
                .Prompt("Max mime size")
                .Default(32);

            WebclientMaxhostname = this.Config<int>("WEBCLIENT_MAXHOSTNAME")
                .Prompt("Max host name size")
                .Default(40);

            WebclientMaxfilename = this.Config<int>("WEBCLIENT_MAXFILENAME")
                .Prompt("Max file name size")
                .Default(100);
        }
    }
}
