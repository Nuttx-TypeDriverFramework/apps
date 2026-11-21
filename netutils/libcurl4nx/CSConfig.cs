using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Libcurl4nx;

internal sealed class Libcurl4nxMenu : Menu
{
    public Config<bool> NetutilsLibcurl4nx { get; private set; } = null!;
    public Config<int> Libcurl4nxMaxhost { get; private set; } = null!;
    public Config<int> Libcurl4nxMaxpath { get; private set; } = null!;
    public Config<int> Libcurl4nxMaxmethod { get; private set; } = null!;
    public Config<int> Libcurl4nxMaxuseragent { get; private set; } = null!;
    public Config<int> Libcurl4nxMaxheaderline { get; private set; } = null!;
    public Config<int> Libcurl4nxRxbuflen { get; private set; } = null!;
    public Config<int> Libcurl4nxMinrxbuflen { get; private set; } = null!;
    public Config<int> Libcurl4nxMaxrxbuflen { get; private set; } = null!;

    internal Libcurl4nxMenu()
    {
        if (Symbols.NetTcp.Value)
        {
            NetutilsLibcurl4nx = this.Config<bool>("NETUTILS_LIBCURL4NX")
                .Prompt("cURL4nx HTTP client library")
                .Default(false)
                .Help("Enable the NuttX cURL like library.");
            if (Symbols.NetutilsLibcurl4nx.Value)
            {
                Symbols.LibcNetdb.Value = true;
                Symbols.NetutilsNetlibGenericurlparser.Value = true;
            }
        }

        if (NetutilsLibcurl4nx.Value)
        {
            Libcurl4nxMaxhost = this.Config<int>("LIBCURL4NX_MAXHOST")
                .Prompt("Maximum URL host length")
                .Default(128);

            Libcurl4nxMaxpath = this.Config<int>("LIBCURL4NX_MAXPATH")
                .Prompt("Maximum URL path length")
                .Default(128);

            Libcurl4nxMaxmethod = this.Config<int>("LIBCURL4NX_MAXMETHOD")
                .Prompt("Maximum HTTP method length")
                .Default(16);

            Libcurl4nxMaxuseragent = this.Config<int>("LIBCURL4NX_MAXUSERAGENT")
                .Prompt("Maximum HTTP user agent length")
                .Default(64);

            Libcurl4nxMaxheaderline = this.Config<int>("LIBCURL4NX_MAXHEADERLINE")
                .Prompt("Maximum receivable header line")
                .Default(128);

            Libcurl4nxRxbuflen = this.Config<int>("LIBCURL4NX_RXBUFLEN")
                .Prompt("Initial RX buffer size")
                .Default(512);

            Libcurl4nxMinrxbuflen = this.Config<int>("LIBCURL4NX_MINRXBUFLEN")
                .Prompt("Minimum RX buffer size for CURL4NXOPT_BUFFERSIZE")
                .Default(16);

            Libcurl4nxMaxrxbuflen = this.Config<int>("LIBCURL4NX_MAXRXBUFLEN")
                .Prompt("Maximum RX buffer size for CURL4NXOPT_BUFFERSIZE")
                .Default(2048);
        }
    }
}
