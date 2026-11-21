using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Xmlrpc;

internal sealed class XmlrpcMenu : Menu
{
    public Config<Tristate> ExamplesXmlrpc { get; private set; } = null!;
    public Config<int> ExamplesXmlrpcBuffersize { get; private set; } = null!;
    public Config<bool> ExamplesXmlrpcDhcpc { get; private set; } = null!;
    public Config<bool> ExamplesXmlrpcNomac { get; private set; } = null!;
    public Config<Hex> ExamplesXmlrpcIpaddr { get; private set; } = null!;
    public Config<Hex> ExamplesXmlrpcDripaddr { get; private set; } = null!;
    public Config<Hex> ExamplesXmlrpcNetmask { get; private set; } = null!;

    internal XmlrpcMenu()
    {
        if (Symbols.NetTcp.Value)
        {
            ExamplesXmlrpc = this.Config<Tristate>("EXAMPLES_XMLRPC")
                .Prompt("XML RPC example")
                .Default(static () => false)
                .Help("An example for the netutils/xmlrpc library.\nThis example implements a lightweight HTTP server and uses the xmlrpc lib\nfor parsing xml remote procedure calls.");
            if (Symbols.ExamplesXmlrpc.Raw)
            {
                Symbols.NetutilsXmlrpc.Value = true;
            }
        }

        if (Symbols.ExamplesXmlrpc.Raw)
        {
            ExamplesXmlrpcBuffersize = this.Config<int>("EXAMPLES_XMLRPC_BUFFERSIZE")
                .Prompt("HTTP buffer size")
                .Default(1024);
        }

        if (Symbols.ExamplesXmlrpc.Raw & (RuleValue)(!Symbols.NshNetinit.Value))
        {
            ExamplesXmlrpcDhcpc = this.Config<bool>("EXAMPLES_XMLRPC_DHCPC")
                .Prompt("DHCP Client")
                .Default(false);
            if (Symbols.ExamplesXmlrpcDhcpc.Value)
            {
                Symbols.NetutilsDhcpc.Value = true;
                Symbols.NetdbDnsclient.Value = true;
            }
        }

        if (Symbols.ExamplesXmlrpc.Raw & (RuleValue)(!Symbols.NshNetinit.Value))
        {
            ExamplesXmlrpcNomac = this.Config<bool>("EXAMPLES_XMLRPC_NOMAC")
                .Prompt("Use Canned MAC Address")
                .Default(false);
        }

        if (Symbols.ExamplesXmlrpc.Raw & (RuleValue)(!Symbols.NshNetinit.Value) & (RuleValue)(!ExamplesXmlrpcDhcpc.Value))
        {
            ExamplesXmlrpcIpaddr = this.Config<Hex>("EXAMPLES_XMLRPC_IPADDR")
                .Prompt("Target IP address")
                .Default(static () => RuleValue.From("0x0a000002"));
        }

        if (Symbols.ExamplesXmlrpc.Raw & (RuleValue)(!Symbols.NshNetinit.Value))
        {
            ExamplesXmlrpcDripaddr = this.Config<Hex>("EXAMPLES_XMLRPC_DRIPADDR")
                .Prompt("Default Router IP address (Gateway)")
                .Default(static () => RuleValue.From("0x0a000001"));
        }

        if (Symbols.ExamplesXmlrpc.Raw & (RuleValue)(!Symbols.NshNetinit.Value))
        {
            ExamplesXmlrpcNetmask = this.Config<Hex>("EXAMPLES_XMLRPC_NETMASK")
                .Prompt("Network Mask")
                .Default(static () => RuleValue.From("0xffffff00"));
        }
    }
}
