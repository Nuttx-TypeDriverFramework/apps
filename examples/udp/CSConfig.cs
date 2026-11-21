using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Udp;

internal sealed class UdpMenu : Menu
{
    public enum IpDomain { IPv4, IPv6 }
    public Config<Tristate> ExamplesUdp { get; private set; } = null!;
    public Config<bool> ExamplesUdpServer1 { get; private set; } = null!;
    public Config<string> ExamplesUdpProgname1 { get; private set; } = null!;
    public Config<int> ExamplesUdpPriority1 { get; private set; } = null!;
    public Config<int> ExamplesUdpStacksize1 { get; private set; } = null!;
    public Config<bool> ExamplesUdpTarget2 { get; private set; } = null!;
    public Config<string> ExamplesUdpProgname2 { get; private set; } = null!;
    public Config<int> ExamplesUdpPriority2 { get; private set; } = null!;
    public Config<int> ExamplesUdpStacksize2 { get; private set; } = null!;
    public Config<string> ExamplesUdpDevname { get; private set; } = null!;
    public Config<bool> ExamplesUdpNetinit { get; private set; } = null!;
    public Choice<IpDomain> SelectedIpDomain { get; private set; } = null!;
    public Config<bool> ExamplesUdpBroadcast { get; private set; } = null!;
    public Config<Hex> ExamplesUdpIpaddr { get; private set; } = null!;
    public Config<Hex> ExamplesUdpDripaddr { get; private set; } = null!;
    public Config<Hex> ExamplesUdpNetmask { get; private set; } = null!;
    public Config<Hex> ExamplesUdpServerip { get; private set; } = null!;
    public Config<Hex> ExamplesUdpIPv6ADDR1 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpIPv6ADDR2 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpIPv6ADDR3 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpIPv6ADDR4 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpIPv6ADDR5 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpIPv6ADDR6 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpIPv6ADDR7 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpIPv6ADDR8 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpDRIPv6ADDR1 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpDRIPv6ADDR2 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpDRIPv6ADDR3 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpDRIPv6ADDR4 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpDRIPv6ADDR5 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpDRIPv6ADDR6 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpDRIPv6ADDR7 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpDRIPv6ADDR8 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpIPv6NETMASK1 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpIPv6NETMASK2 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpIPv6NETMASK3 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpIPv6NETMASK4 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpIPv6NETMASK5 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpIPv6NETMASK6 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpIPv6NETMASK7 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpIPv6NETMASK8 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpSERVERIPv6ADDR1 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpSERVERIPv6ADDR2 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpSERVERIPv6ADDR3 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpSERVERIPv6ADDR4 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpSERVERIPv6ADDR5 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpSERVERIPv6ADDR6 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpSERVERIPv6ADDR7 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpSERVERIPv6ADDR8 { get; private set; } = null!;
    public Config<int> ExamplesUdpServerPortno { get; private set; } = null!;
    public Config<int> ExamplesUdpClientPortno { get; private set; } = null!;

    internal UdpMenu()
    {
        if (Symbols.NetUdp.Value)
        {
            ExamplesUdp = this.Config<Tristate>("EXAMPLES_UDP")
                .Prompt("UDP example")
                .Default(static () => false)
                .Help("Enable the UDP example");
        }

        if (Symbols.ExamplesUdp.Raw)
        {
            ExamplesUdpServer1 = this.Config<bool>("EXAMPLES_UDP_SERVER1")
                .Prompt("Target1 is the server")
                .Default(false)
                .Help("By default Target1 is the client and the host PC is the server");

            ExamplesUdpProgname1 = this.Config<string>("EXAMPLES_UDP_PROGNAME1")
                .Prompt("Target1 program name")
                .Default("udpserver", when: () => ExamplesUdpServer1.Value)
                .Default("udpclient", when: () => !ExamplesUdpServer1.Value)
                .Help("This is the name of the Target1 program that will be used when the\nNSH ELF program is installed.");

            ExamplesUdpPriority1 = this.Config<int>("EXAMPLES_UDP_PRIORITY1")
                .Prompt("Target1 task priority")
                .Default(100);

            ExamplesUdpStacksize1 = this.Config<int>("EXAMPLES_UDP_STACKSIZE1")
                .Prompt("Target1 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesUdpTarget2 = this.Config<bool>("EXAMPLES_UDP_TARGET2")
                .Prompt("Second endpoint is a target")
                .Default(false)
                .Help("By default, the host PC is configured as the second endpoint of the\nUDP test.  If this option is selected, then the second endpoint\nwill be built into the FLASH image as well.  This means that you\ncan use two target boards to run the test with no host PC\ninvolvement.");

            if (ExamplesUdpTarget2.Value)
            {
                ExamplesUdpProgname2 = this.Config<string>("EXAMPLES_UDP_PROGNAME2")
                    .Prompt("Target2 program name")
                    .Default("udpserver", when: () => !ExamplesUdpServer1.Value)
                    .Default("udpclient", when: () => ExamplesUdpServer1.Value)
                    .Help("This is the name of the Target2 program that will be used when the\nNSH ELF program is installed.");

                ExamplesUdpPriority2 = this.Config<int>("EXAMPLES_UDP_PRIORITY2")
                    .Prompt("Target2 task priority")
                    .Default(100);

                ExamplesUdpStacksize2 = this.Config<int>("EXAMPLES_UDP_STACKSIZE2")
                    .Prompt("Target2 stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);
            }

            ExamplesUdpDevname = this.Config<string>("EXAMPLES_UDP_DEVNAME")
                .Prompt("Network device")
                .Default("eth0");

            ExamplesUdpNetinit = this.Config<bool>("EXAMPLES_UDP_NETINIT")
                .Prompt("Initialize network")
                .Default(static () => !Symbols.NshNetinit.Value)
                .Help("Selecting this option will enable logic in the example to perform\nsome basic initialization of the network.  You would probably only\nwant to do this if the example is running stand-alone.  If the\nexample is running as an NSH command, then the network as already\nbeen initialized.\n\nThis basic initialization currently only supports basic\ninitialization of Ethernet network devices.  For other exotic\nnetwork devices this initialization should be suppressed.  Such\ndevices will require other, external initialization.");

            SelectedIpDomain = this.Choice<IpDomain>(choice =>
            {
                choice.Prompt("IP Domain");
                choice.Default(IpDomain.IPv4, when: static () => Symbols.NetIpv4.Value);
                choice.Default(IpDomain.IPv6, when: static () => Symbols.NetIpv6.Value && !Symbols.NetIpv4.Value);

                if (Symbols.NetIpv4.Value)
                {
                    choice.Option(IpDomain.IPv4, "EXAMPLES_UDP_IPv4", "IPv4");
                }

                if (Symbols.NetIpv6.Value)
                {
                    choice.Option(IpDomain.IPv6, "EXAMPLES_UDP_IPv6", "IPv6");
                }
            });

            if (Symbols.NetBroadcast.Value)
            {
                ExamplesUdpBroadcast = this.Config<bool>("EXAMPLES_UDP_BROADCAST")
                    .Prompt("Broadcast outgoing messages")
                    .Default(false)
                    .Help("Send and receive all UDP packets using the broadcast address.");
            }

            if (SelectedIpDomain.Is(IpDomain.IPv4))
            {
                this.Comment("IPv4 addresses");

                if (ExamplesUdpNetinit.Value)
                {
                    ExamplesUdpIpaddr = this.Config<Hex>("EXAMPLES_UDP_IPADDR")
                        .Prompt("Target IP address")
                        .Default(static () => RuleValue.From("0x0a000002"));

                    ExamplesUdpDripaddr = this.Config<Hex>("EXAMPLES_UDP_DRIPADDR")
                        .Prompt("Target default router address (Gateway)")
                        .Default(static () => RuleValue.From("0x0a000001"));

                    ExamplesUdpNetmask = this.Config<Hex>("EXAMPLES_UDP_NETMASK")
                        .Prompt("Network mask")
                        .Default(static () => RuleValue.From("0xffffff00"));
                }

                ExamplesUdpServerip = this.Config<Hex>("EXAMPLES_UDP_SERVERIP")
                    .Prompt("Server IP address")
                    .Default(static () => RuleValue.From("0x0a000001"), when: () => !ExamplesUdpServer1.Value)
                    .Default(static () => RuleValue.From("0x0a000002"), when: () => ExamplesUdpServer1.Value);
            }

            if (SelectedIpDomain.Is(IpDomain.IPv6))
            {
                if (!Symbols.NetIcmpv6Autoconf.Value && ExamplesUdpNetinit.Value)
                {
                    this.Comment("Target IPv6 address");

                    ExamplesUdpIPv6ADDR1 = this.Config<Hex>("EXAMPLES_UDP_IPv6ADDR_1")
                        .Prompt("[0]")
                        .Default(static () => RuleValue.From("0xfc00"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the first of the 8-values.  The\ndefault for all eight values is fc00::2.");

                    ExamplesUdpIPv6ADDR2 = this.Config<Hex>("EXAMPLES_UDP_IPv6ADDR_2")
                        .Prompt("[1]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the second of the 8-values.  The\ndefault for all eight values is fc00::2.");

                    ExamplesUdpIPv6ADDR3 = this.Config<Hex>("EXAMPLES_UDP_IPv6ADDR_3")
                        .Prompt("[2]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the third of the 8-values.  The\ndefault for all eight values is fc00::2.");

                    ExamplesUdpIPv6ADDR4 = this.Config<Hex>("EXAMPLES_UDP_IPv6ADDR_4")
                        .Prompt("[3]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the fourth of the 8-values.  The\ndefault for all eight values is fc00::2.");

                    ExamplesUdpIPv6ADDR5 = this.Config<Hex>("EXAMPLES_UDP_IPv6ADDR_5")
                        .Prompt("[4]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the fifth of the 8-values.  The\ndefault for all eight values is fc00::2.");

                    ExamplesUdpIPv6ADDR6 = this.Config<Hex>("EXAMPLES_UDP_IPv6ADDR_6")
                        .Prompt("[5]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the sixth of the 8-values.  The\ndefault for all eight values is fc00::2.");

                    ExamplesUdpIPv6ADDR7 = this.Config<Hex>("EXAMPLES_UDP_IPv6ADDR_7")
                        .Prompt("[6]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the seventh of the 8-values.  The\ndefault for all eight values is fc00::2.");

                    ExamplesUdpIPv6ADDR8 = this.Config<Hex>("EXAMPLES_UDP_IPv6ADDR_8")
                        .Prompt("[7]")
                        .Default(static () => RuleValue.From("0x0002"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the last of the 8-values.  The\ndefault for all eight values is fc00::2.");

                    this.Comment("Router IPv6 address");

                    ExamplesUdpDRIPv6ADDR1 = this.Config<Hex>("EXAMPLES_UDP_DRIPv6ADDR_1")
                        .Prompt("[0]")
                        .Default(static () => RuleValue.From("0xfc00"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the first of the\n8-values.  The default for all eight values is fc00::1.");

                    ExamplesUdpDRIPv6ADDR2 = this.Config<Hex>("EXAMPLES_UDP_DRIPv6ADDR_2")
                        .Prompt("[1]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the second of the\n8-values.  The default for all eight values is fc00::1.");

                    ExamplesUdpDRIPv6ADDR3 = this.Config<Hex>("EXAMPLES_UDP_DRIPv6ADDR_3")
                        .Prompt("[2]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the third of the\n8-values.  The default for all eight values is fc00::1.");

                    ExamplesUdpDRIPv6ADDR4 = this.Config<Hex>("EXAMPLES_UDP_DRIPv6ADDR_4")
                        .Prompt("[3]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the fourth of the\n8-values.  The default for all eight values is fc00::1.");

                    ExamplesUdpDRIPv6ADDR5 = this.Config<Hex>("EXAMPLES_UDP_DRIPv6ADDR_5")
                        .Prompt("[4]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the fifth of the\n8-values.  The default for all eight values is fc00::1.");

                    ExamplesUdpDRIPv6ADDR6 = this.Config<Hex>("EXAMPLES_UDP_DRIPv6ADDR_6")
                        .Prompt("[5]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the sixth of the\n8-values.  The default for all eight values is fc00::1.");

                    ExamplesUdpDRIPv6ADDR7 = this.Config<Hex>("EXAMPLES_UDP_DRIPv6ADDR_7")
                        .Prompt("[6]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the seventh of the\n8-values.  The default for all eight values is fc00::1.");

                    ExamplesUdpDRIPv6ADDR8 = this.Config<Hex>("EXAMPLES_UDP_DRIPv6ADDR_8")
                        .Prompt("[7]")
                        .Default(static () => RuleValue.From("0x0001"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the last of the\n8-values.  The default for all eight values is fc00::1.");

                    this.Comment("IPv6 Network mask");

                    ExamplesUdpIPv6NETMASK1 = this.Config<Hex>("EXAMPLES_UDP_IPv6NETMASK_1")
                        .Prompt("[0]")
                        .Default(static () => RuleValue.From("0xffff"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the first of the 8-values.  The default for\nall eight values is fe00::0.");

                    ExamplesUdpIPv6NETMASK2 = this.Config<Hex>("EXAMPLES_UDP_IPv6NETMASK_2")
                        .Prompt("[1]")
                        .Default(static () => RuleValue.From("0xffff"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the second of the 8-values.  The default for\nall eight values is fe00::0.");

                    ExamplesUdpIPv6NETMASK3 = this.Config<Hex>("EXAMPLES_UDP_IPv6NETMASK_3")
                        .Prompt("[2]")
                        .Default(static () => RuleValue.From("0xffff"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the third of the 8-values.  The default for\nall eight values is fe00::0.");

                    ExamplesUdpIPv6NETMASK4 = this.Config<Hex>("EXAMPLES_UDP_IPv6NETMASK_4")
                        .Prompt("[3]")
                        .Default(static () => RuleValue.From("0xffff"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the fourth of the 8-values.  The default for\nall eight values is fe00::0.");

                    ExamplesUdpIPv6NETMASK5 = this.Config<Hex>("EXAMPLES_UDP_IPv6NETMASK_5")
                        .Prompt("[4]")
                        .Default(static () => RuleValue.From("0xffff"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the fifth of the 8-values.  The default for\nall eight values is fe00::0.");

                    ExamplesUdpIPv6NETMASK6 = this.Config<Hex>("EXAMPLES_UDP_IPv6NETMASK_6")
                        .Prompt("[5]")
                        .Default(static () => RuleValue.From("0xffff"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the sixth of the 8-values.  The default for\nall eight values is fe00::0.");

                    ExamplesUdpIPv6NETMASK7 = this.Config<Hex>("EXAMPLES_UDP_IPv6NETMASK_7")
                        .Prompt("[6]")
                        .Default(static () => RuleValue.From("0xffff"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the seventh of the 8-values.  The default for\nall eight values is fe00::0.");

                    ExamplesUdpIPv6NETMASK8 = this.Config<Hex>("EXAMPLES_UDP_IPv6NETMASK_8")
                        .Prompt("[7]")
                        .Default(static () => RuleValue.From("0xff80"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the eighth of the 8-values.  The default for\nall eight values is fe00::0.");
                }

                this.Comment("Default Server IPv6 address");

                ExamplesUdpSERVERIPv6ADDR1 = this.Config<Hex>("EXAMPLES_UDP_SERVERIPv6ADDR_1")
                    .Prompt("[0]")
                    .Default(static () => RuleValue.From("0xfc00"))
                    .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                    .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_UDP_SERVERIP should be the same as\nEXAMPLES_UDP_IPADDR (default).  If the target is the server,\nthen the default value of EXAMPLES_UDP_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_UDP_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the first of the 8-values.");

                ExamplesUdpSERVERIPv6ADDR2 = this.Config<Hex>("EXAMPLES_UDP_SERVERIPv6ADDR_2")
                    .Prompt("[1]")
                    .Default(static () => RuleValue.From("0x0000"))
                    .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                    .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_UDP_SERVERIP should be the same as\nEXAMPLES_UDP_IPADDR (default).  If the target is the server,\nthen the default value of EXAMPLES_UDP_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_UDP_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the second of the 8-values.");

                ExamplesUdpSERVERIPv6ADDR3 = this.Config<Hex>("EXAMPLES_UDP_SERVERIPv6ADDR_3")
                    .Prompt("[2]")
                    .Default(static () => RuleValue.From("0x0000"))
                    .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                    .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_UDP_SERVERIP should be the same as\nEXAMPLES_UDP_IPADDR (default).  If the target is the server,\nthen the default value of EXAMPLES_UDP_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_UDP_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the Third of the 8-values.");

                ExamplesUdpSERVERIPv6ADDR4 = this.Config<Hex>("EXAMPLES_UDP_SERVERIPv6ADDR_4")
                    .Prompt("[3]")
                    .Default(static () => RuleValue.From("0x0000"))
                    .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                    .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_UDP_SERVERIP should be the same as\nEXAMPLES_UDP_IPADDR (default).  If the target is the server,\nthen the default value of EXAMPLES_UDP_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_UDP_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the fourth of the 8-values.");

                ExamplesUdpSERVERIPv6ADDR5 = this.Config<Hex>("EXAMPLES_UDP_SERVERIPv6ADDR_5")
                    .Prompt("[4]")
                    .Default(static () => RuleValue.From("0x0000"))
                    .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                    .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_UDP_SERVERIP should be the same as\nEXAMPLES_UDP_IPADDR (default).  If the target is the server,\nthen the default value of EXAMPLES_UDP_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_UDP_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the fifth of the 8-values.");

                ExamplesUdpSERVERIPv6ADDR6 = this.Config<Hex>("EXAMPLES_UDP_SERVERIPv6ADDR_6")
                    .Prompt("[5]")
                    .Default(static () => RuleValue.From("0x0000"))
                    .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                    .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_UDP_SERVERIP should be the same as\nEXAMPLES_UDP_IPADDR (default).  If the target is the server,\nthen the default value of EXAMPLES_UDP_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_UDP_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the sixth of the 8-values.");

                ExamplesUdpSERVERIPv6ADDR7 = this.Config<Hex>("EXAMPLES_UDP_SERVERIPv6ADDR_7")
                    .Prompt("[6]")
                    .Default(static () => RuleValue.From("0x0000"))
                    .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                    .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_UDP_SERVERIP should be the same as\nEXAMPLES_UDP_IPADDR (default).  If the target is the server,\nthen the default value of EXAMPLES_UDP_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_UDP_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the seventh of the 8-values.");

                ExamplesUdpSERVERIPv6ADDR8 = this.Config<Hex>("EXAMPLES_UDP_SERVERIPv6ADDR_8")
                    .Prompt("[7]")
                    .Default(static () => RuleValue.From("0x0001"), when: () => !ExamplesUdpServer1.Value)
                    .Default(static () => RuleValue.From("0x0002"), when: () => ExamplesUdpServer1.Value)
                    .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                    .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_UDP_SERVERIP should be the same as\nEXAMPLES_UDP_IPADDR (default).  If the target is the server,\nthen the default value of EXAMPLES_UDP_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_UDP_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the last of the 8-values.");
            }

            ExamplesUdpServerPortno = this.Config<int>("EXAMPLES_UDP_SERVER_PORTNO")
                .Prompt("Server port number")
                .Default(5471);

            ExamplesUdpClientPortno = this.Config<int>("EXAMPLES_UDP_CLIENT_PORTNO")
                .Prompt("Client port number")
                .Default(5472);
        }
    }
}
