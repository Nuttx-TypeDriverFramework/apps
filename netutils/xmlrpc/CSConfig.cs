using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Xmlrpc;

internal sealed class XmlrpcMenu : Menu
{
    public Config<bool> NetutilsXmlrpc { get; private set; } = null!;
    public Config<int> XmlrpcStringsize { get; private set; } = null!;

    internal XmlrpcMenu()
    {
        if (Symbols.NetTcp.Value)
        {
            NetutilsXmlrpc = this.Config<bool>("NETUTILS_XMLRPC")
                .Prompt("XML RPC library")
                .Default(false)
                .Help("Enables the Embeddable Lightweight XML-RPC Server discussed at\nhttp://www.drdobbs.com/web-development/an-embeddable-lightweight-xml-rpc-server/184405364");
            if (Symbols.NetutilsXmlrpc.Value)
            {
                Symbols.NetutilsNetlib.Value = true;
            }
        }

        if (NetutilsXmlrpc.Value)
        {
            XmlrpcStringsize = this.Config<int>("XMLRPC_STRINGSIZE")
                .Prompt("Maximum string length")
                .Default(64)
                .Help("Maximum string length for method names and XML RPC string values.");
        }
    }
}
