using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Tcpecho;

internal sealed class TcpechoMenu : Menu
{
    public Config<Tristate> ExamplesTcpecho { get; private set; } = null!;
    public Config<int> ExamplesTcpechoPort { get; private set; } = null!;
    public Config<int> ExamplesTcpechoBacklog { get; private set; } = null!;
    public Config<int> ExamplesTcpechoNconn { get; private set; } = null!;
    public Config<bool> ExamplesTcpechoDhcpc { get; private set; } = null!;
    public Config<bool> ExamplesTcpechoNomac { get; private set; } = null!;
    public Config<Hex> ExamplesTcpechoIpaddr { get; private set; } = null!;
    public Config<Hex> ExamplesTcpechoDripaddr { get; private set; } = null!;
    public Config<Hex> ExamplesTcpechoNetmask { get; private set; } = null!;

    internal TcpechoMenu()
    {
        ExamplesTcpecho = this.Config<Tristate>("EXAMPLES_TCPECHO")
            .Prompt("Simple TCP echo server")
            .Default(static () => false)
            .Help("Simple single threaded, poll based TCP echo server. This example\nimplements the TCP Echo Server from W. Richard Stevens\nUNIX Network Programming Book.");

        if (Symbols.ExamplesTcpecho.Raw)
        {
            ExamplesTcpechoPort = this.Config<int>("EXAMPLES_TCPECHO_PORT")
                .Prompt("Server Port")
                .Default(80);
        }

        if (Symbols.ExamplesTcpecho.Raw)
        {
            ExamplesTcpechoBacklog = this.Config<int>("EXAMPLES_TCPECHO_BACKLOG")
                .Prompt("Listen Backlog")
                .Default(8);
        }

        if (Symbols.ExamplesTcpecho.Raw)
        {
            ExamplesTcpechoNconn = this.Config<int>("EXAMPLES_TCPECHO_NCONN")
                .Prompt("Number of Connections")
                .Default(8);
        }

        if (Symbols.ExamplesTcpecho.Raw & (RuleValue)(!Symbols.NshNetinit.Value))
        {
            ExamplesTcpechoDhcpc = this.Config<bool>("EXAMPLES_TCPECHO_DHCPC")
                .Prompt("DHCP Client")
                .Default(false);
            if (Symbols.ExamplesTcpechoDhcpc.Value)
            {
                Symbols.NetutilsDhcpc.Value = true;
                Symbols.NetdbDnsclient.Value = true;
            }
        }

        if (Symbols.ExamplesTcpecho.Raw & (RuleValue)(!Symbols.NshNetinit.Value))
        {
            ExamplesTcpechoNomac = this.Config<bool>("EXAMPLES_TCPECHO_NOMAC")
                .Prompt("Use Canned MAC Address")
                .Default(false);
        }

        if (Symbols.ExamplesTcpecho.Raw & (RuleValue)(!Symbols.NshNetinit.Value) & (RuleValue)(!ExamplesTcpechoDhcpc.Value))
        {
            ExamplesTcpechoIpaddr = this.Config<Hex>("EXAMPLES_TCPECHO_IPADDR")
                .Prompt("Target IP address")
                .Default(static () => RuleValue.From("0x0a000002"));
        }

        if (Symbols.ExamplesTcpecho.Raw & (RuleValue)(!Symbols.NshNetinit.Value))
        {
            ExamplesTcpechoDripaddr = this.Config<Hex>("EXAMPLES_TCPECHO_DRIPADDR")
                .Prompt("Default Router IP address (Gateway)")
                .Default(static () => RuleValue.From("0x0a000001"));
        }

        if (Symbols.ExamplesTcpecho.Raw & (RuleValue)(!Symbols.NshNetinit.Value))
        {
            ExamplesTcpechoNetmask = this.Config<Hex>("EXAMPLES_TCPECHO_NETMASK")
                .Prompt("Network Mask")
                .Default(static () => RuleValue.From("0xffffff00"));
        }
    }
}
