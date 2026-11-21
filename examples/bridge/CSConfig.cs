using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Bridge;

internal sealed class BridgeMenu : Menu
{
    public Config<Tristate> ExamplesBridge { get; private set; } = null!;
    public Config<string> ExamplesBridgeNet1Ifname { get; private set; } = null!;
    public Config<int> ExamplesBridgeNet1Recvport { get; private set; } = null!;
    public Config<int> ExamplesBridgeNet1Iobufize { get; private set; } = null!;
    public Config<bool> ExamplesBridgeNet1Dhcpc { get; private set; } = null!;
    public Config<bool> ExamplesBridgeNet1Nomac { get; private set; } = null!;
    public Config<Hex> ExamplesBridgeNet1Macaddr { get; private set; } = null!;
    public Config<Hex> ExamplesBridgeNet1Ipaddr { get; private set; } = null!;
    public Config<Hex> ExamplesBridgeNet1Dripaddr { get; private set; } = null!;
    public Config<Hex> ExamplesBridgeNet1Netmask { get; private set; } = null!;
    public Config<Hex> ExamplesBridgeNet1Iphost { get; private set; } = null!;
    public Config<int> ExamplesBridgeNet1Hostport { get; private set; } = null!;
    public Config<int> ExamplesBridgeNet1Stacksize { get; private set; } = null!;
    public Config<int> ExamplesBridgeNet1Priority { get; private set; } = null!;
    public Config<string> ExamplesBridgeNet2Ifname { get; private set; } = null!;
    public Config<int> ExamplesBridgeNet2Recvport { get; private set; } = null!;
    public Config<int> ExamplesBridgeNet2Iobufize { get; private set; } = null!;
    public Config<bool> ExamplesBridgeNet2Dhcpc { get; private set; } = null!;
    public Config<bool> ExamplesBridgeNet2Nomac { get; private set; } = null!;
    public Config<Hex> ExamplesBridgeNet2Macaddr { get; private set; } = null!;
    public Config<Hex> ExamplesBridgeNet2Ipaddr { get; private set; } = null!;
    public Config<Hex> ExamplesBridgeNet2Dripaddr { get; private set; } = null!;
    public Config<Hex> ExamplesBridgeNet2Netmask { get; private set; } = null!;
    public Config<Hex> ExamplesBridgeNet2Iphost { get; private set; } = null!;
    public Config<int> ExamplesBridgeNet2Hostport { get; private set; } = null!;
    public Config<int> ExamplesBridgeNet2Stacksize { get; private set; } = null!;
    public Config<int> ExamplesBridgeNet2Priority { get; private set; } = null!;

    internal BridgeMenu()
    {
        if (Symbols.NetUdp.Value && !Symbols.NetIpv6.Value)
        {
            ExamplesBridge = this.Config<Tristate>("EXAMPLES_BRIDGE")
                .Prompt("UDP bridge example")
                .Default(static () => false)
                .Help("Simple test of a system with multiple networks.  It simply echoes all\nUDP packets received on network 1 and network 2 to network 2 and\nnetwork 1, respectively.  Interface 1 and interface may or may not\nlie on the same network.\n\nIf used as a NSH add-on, then it is assumed that initialization of\nboth networks was performed externally prior to the time that this\ntest was started.");
        }

        if (Symbols.ExamplesBridge.Raw)
        {
            this.Comment("Network 1 configuration");

            ExamplesBridgeNet1Ifname = this.Config<string>("EXAMPLES_BRIDGE_NET1_IFNAME")
                .Prompt("Device name")
                .Default("eth0")
                .Help("The register name of the network 1 device.  Must match the previously\nregistered driver name and must not be the same as\nEXAMPLES_BRIDGE_NET2_IFNAME");

            ExamplesBridgeNet1Recvport = this.Config<int>("EXAMPLES_BRIDGE_NET1_RECVPORT")
                .Prompt("UDP receive port")
                .Default(5471)
                .Help("Network 1 listen port number");

            ExamplesBridgeNet1Iobufize = this.Config<int>("EXAMPLES_BRIDGE_NET1_IOBUFIZE")
                .Prompt("UDP I/O buffer size")
                .Default(1024)
                .Help("Size of the UDP send/receive I/O buffer");

            if (!Symbols.NshNetinit.Value)
            {
                ExamplesBridgeNet1Dhcpc = this.Config<bool>("EXAMPLES_BRIDGE_NET1_DHCPC")
                    .Prompt("DHCP Client")
                    .Default(false);
                if (Symbols.ExamplesBridgeNet1Dhcpc.Value)
                {
                    Symbols.NetutilsDhcpc.Value = true;
                    Symbols.NetdbDnsclient.Value = true;
                }

                ExamplesBridgeNet1Nomac = this.Config<bool>("EXAMPLES_BRIDGE_NET1_NOMAC")
                    .Prompt("Use Canned MAC Address")
                    .Default(false)
                    .Help("Select if the hardware has no built-in MAC address.");

                if (ExamplesBridgeNet1Nomac.Value)
                {
                    ExamplesBridgeNet1Macaddr = this.Config<Hex>("EXAMPLES_BRIDGE_NET1_MACADDR")
                        .Prompt("Canned MAC address")
                        .Default(static () => RuleValue.From("0x00e0deadbeef"))
                        .Help("If the hardware has no built-in MAC address then the fixed,\nsoftware-assigned MAC address MAC address must provided\nwith this selection.");
                }

                if (!ExamplesBridgeNet1Dhcpc.Value)
                {
                    ExamplesBridgeNet1Ipaddr = this.Config<Hex>("EXAMPLES_BRIDGE_NET1_IPADDR")
                        .Prompt("IP address")
                        .Default(static () => RuleValue.From("0x0a000002"))
                        .Help("IP address of network 1 for the target");
                }

                ExamplesBridgeNet1Dripaddr = this.Config<Hex>("EXAMPLES_BRIDGE_NET1_DRIPADDR")
                    .Prompt("Default Router IP address (Gateway)")
                    .Default(static () => RuleValue.From("0x0a000001"));

                ExamplesBridgeNet1Netmask = this.Config<Hex>("EXAMPLES_BRIDGE_NET1_NETMASK")
                    .Prompt("Network Mask")
                    .Default(static () => RuleValue.From("0xffffff00"));
            }

            ExamplesBridgeNet1Iphost = this.Config<Hex>("EXAMPLES_BRIDGE_NET1_IPHOST")
                .Prompt("Host IP address")
                .Default(static () => RuleValue.From("0x0a000001"))
                .Help("IP address of network 1 for the host");

            ExamplesBridgeNet1Hostport = this.Config<int>("EXAMPLES_BRIDGE_NET1_HOSTPORT")
                .Prompt("Host listen port")
                .Default(5472)
                .Help("Port number used by the host on network 1");

            ExamplesBridgeNet1Stacksize = this.Config<int>("EXAMPLES_BRIDGE_NET1_STACKSIZE")
                .Prompt("Network 1 daemon stacksize")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesBridgeNet1Priority = this.Config<int>("EXAMPLES_BRIDGE_NET1_PRIORITY")
                .Prompt("Network 1 daemon task priority")
                .Default(100);

            this.Comment("Network 2 configuration");

            ExamplesBridgeNet2Ifname = this.Config<string>("EXAMPLES_BRIDGE_NET2_IFNAME")
                .Prompt("Device name")
                .Default("eth1")
                .Help("The register name of the network 2 device.  Must match the previously\nregistered driver name and must not be the same as\nEXAMPLES_BRIDGE_NET2_IFNAME");

            ExamplesBridgeNet2Recvport = this.Config<int>("EXAMPLES_BRIDGE_NET2_RECVPORT")
                .Prompt("UDP receive port")
                .Default(5473)
                .Help("Network 1 listen port number");

            ExamplesBridgeNet2Iobufize = this.Config<int>("EXAMPLES_BRIDGE_NET2_IOBUFIZE")
                .Prompt("UDP I/O buffer size")
                .Default(1024)
                .Help("Size of the UDP send/receive I/O buffer");

            if (!Symbols.NshNetinit.Value)
            {
                ExamplesBridgeNet2Dhcpc = this.Config<bool>("EXAMPLES_BRIDGE_NET2_DHCPC")
                    .Prompt("DHCP Client")
                    .Default(false);
                if (Symbols.ExamplesBridgeNet2Dhcpc.Value)
                {
                    Symbols.NetutilsDhcpc.Value = true;
                    Symbols.NetdbDnsclient.Value = true;
                }

                ExamplesBridgeNet2Nomac = this.Config<bool>("EXAMPLES_BRIDGE_NET2_NOMAC")
                    .Prompt("Use Canned MAC Address")
                    .Default(false)
                    .Help("Select if the hardware has no built-in MAC address.");

                if (ExamplesBridgeNet2Nomac.Value)
                {
                    ExamplesBridgeNet2Macaddr = this.Config<Hex>("EXAMPLES_BRIDGE_NET2_MACADDR")
                        .Prompt("Canned MAC address")
                        .Default(static () => RuleValue.From("0x00e0f00dface"))
                        .Help("If the hardware has no built-in MAC address then the fixed,\nsoftware-assigned MAC address MAC address must provided\nwith this selection.");
                }

                if (!ExamplesBridgeNet2Dhcpc.Value)
                {
                    ExamplesBridgeNet2Ipaddr = this.Config<Hex>("EXAMPLES_BRIDGE_NET2_IPADDR")
                        .Prompt("IP address")
                        .Default(static () => RuleValue.From("0x0a000003"))
                        .Help("IP address of network 2 for the target");
                }

                ExamplesBridgeNet2Dripaddr = this.Config<Hex>("EXAMPLES_BRIDGE_NET2_DRIPADDR")
                    .Prompt("Default Router IP address (Gateway)")
                    .Default(static () => RuleValue.From("0x0a000001"));

                ExamplesBridgeNet2Netmask = this.Config<Hex>("EXAMPLES_BRIDGE_NET2_NETMASK")
                    .Prompt("Network Mask")
                    .Default(static () => RuleValue.From("0xffffff00"));
            }

            ExamplesBridgeNet2Iphost = this.Config<Hex>("EXAMPLES_BRIDGE_NET2_IPHOST")
                .Prompt("Host IP address")
                .Default(static () => RuleValue.From("0x0a000001"))
                .Help("IP address of network 2 for the host");

            ExamplesBridgeNet2Hostport = this.Config<int>("EXAMPLES_BRIDGE_NET2_HOSTPORT")
                .Prompt("Host listen port")
                .Default(5474)
                .Help("Port number used by the host on network 2");

            ExamplesBridgeNet2Stacksize = this.Config<int>("EXAMPLES_BRIDGE_NET2_STACKSIZE")
                .Prompt("Network 2 daemon stacksize")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesBridgeNet2Priority = this.Config<int>("EXAMPLES_BRIDGE_NET2_PRIORITY")
                .Prompt("Network 2 daemon task priority")
                .Default(100);
        }
    }
}
