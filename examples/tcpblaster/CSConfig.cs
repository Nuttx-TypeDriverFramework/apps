using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Tcpblaster;

internal sealed class TcpblasterMenu : Menu
{
    public enum IpDomain { IPv4, IPv6 }
    public Config<Tristate> ExamplesTcpblaster { get; private set; } = null!;
    public Config<int> ExamplesTcpblasterSendsize { get; private set; } = null!;
    public Config<int> ExamplesTcpblasterGroupsize { get; private set; } = null!;
    public Config<string> ExamplesTcpblasterProgname1 { get; private set; } = null!;
    public Config<int> ExamplesTcpblasterStacksize1 { get; private set; } = null!;
    public Config<int> ExamplesTcpblasterPriority1 { get; private set; } = null!;
    public Config<bool> ExamplesTcpblasterPollout { get; private set; } = null!;
    public Config<bool> ExamplesTcpblasterPollin { get; private set; } = null!;
    public Config<bool> ExamplesTcpblasterLoopback { get; private set; } = null!;
    public Config<bool> ExamplesTcpblasterServer { get; private set; } = null!;
    public Config<bool> ExamplesTcpblasterTarget2 { get; private set; } = null!;
    public Config<string> ExamplesTcpblasterProgname2 { get; private set; } = null!;
    public Config<int> ExamplesTcpblasterPriority2 { get; private set; } = null!;
    public Config<int> ExamplesTcpblasterStacksize2 { get; private set; } = null!;
    public Config<int> ExamplesTcpblasterDaemonStacksize { get; private set; } = null!;
    public Config<int> ExamplesTcpblasterDaemonPriority { get; private set; } = null!;
    public Config<string> ExamplesTcpblasterDevname { get; private set; } = null!;
    public Choice<IpDomain> SelectedIpDomain { get; private set; } = null!;
    public Config<bool> ExamplesTcpblasterInit { get; private set; } = null!;
    public Config<bool> ExamplesTcpblasterNomac { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterIpaddr { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterDripaddr { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterNetmask { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterServerip { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterIPv6ADDR1 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterIPv6ADDR2 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterIPv6ADDR3 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterIPv6ADDR4 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterIPv6ADDR5 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterIPv6ADDR6 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterIPv6ADDR7 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterIPv6ADDR8 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterDRIPv6ADDR1 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterDRIPv6ADDR2 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterDRIPv6ADDR3 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterDRIPv6ADDR4 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterDRIPv6ADDR5 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterDRIPv6ADDR6 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterDRIPv6ADDR7 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterDRIPv6ADDR8 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterIPv6NETMASK1 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterIPv6NETMASK2 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterIPv6NETMASK3 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterIPv6NETMASK4 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterIPv6NETMASK5 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterIPv6NETMASK6 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterIPv6NETMASK7 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterIPv6NETMASK8 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterSERVERIPv6ADDR1 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterSERVERIPv6ADDR2 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterSERVERIPv6ADDR3 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterSERVERIPv6ADDR4 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterSERVERIPv6ADDR5 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterSERVERIPv6ADDR6 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterSERVERIPv6ADDR7 { get; private set; } = null!;
    public Config<Hex> ExamplesTcpblasterSERVERIPv6ADDR8 { get; private set; } = null!;
    public Config<int> ExamplesTcpblasterServerPortno { get; private set; } = null!;

    internal TcpblasterMenu()
    {
        if (Symbols.NetTcp.Value)
        {
            ExamplesTcpblaster = this.Config<Tristate>("EXAMPLES_TCPBLASTER")
                .Prompt("TCP Performance Test")
                .Default(static () => false)
                .Help("Enable the network test example");
            if (Symbols.ExamplesTcpblaster.Raw)
            {
                Symbols.LibcFloatingpoint.Value = true;
            }
        }

        if (Symbols.ExamplesTcpblaster.Raw)
        {
            ExamplesTcpblasterSendsize = this.Config<int>("EXAMPLES_TCPBLASTER_SENDSIZE")
                .Prompt("Payload size")
                .Default(4096)
                .Help("This setting determines size of each TCP send that is sent to the server.");

            ExamplesTcpblasterGroupsize = this.Config<int>("EXAMPLES_TCPBLASTER_GROUPSIZE")
                .Prompt("Group size")
                .Default(50)
                .Help("This setting determines how many TCP sends are sent to the server before printing statistics\nand starting again.");

            ExamplesTcpblasterProgname1 = this.Config<string>("EXAMPLES_TCPBLASTER_PROGNAME1")
                .Prompt("Target1 program name")
                .Default("tcpserver", when: static () => Symbols.ExamplesTcpblasterServer.Value)
                .Default("tcpclient", when: static () => !Symbols.ExamplesTcpblasterServer.Value)
                .Help("This is the name of the program that will be used when the TcpBlaster\nprogram is installed for target1.");

            ExamplesTcpblasterStacksize1 = this.Config<int>("EXAMPLES_TCPBLASTER_STACKSIZE1")
                .Prompt("Target1 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesTcpblasterPriority1 = this.Config<int>("EXAMPLES_TCPBLASTER_PRIORITY1")
                .Prompt("Target1 priority")
                .Default(100);

            ExamplesTcpblasterPollout = this.Config<bool>("EXAMPLES_TCPBLASTER_POLLOUT")
                .Prompt("Use poll() to pace output")
                .Default(false)
                .Help("Client will use poll() to verify that send() will not block.  This\ndoes not improve performance (in fact, it will degrade perform\nslightly).  But it is useful for verifying that poll() can be used\nto pace output.");

            ExamplesTcpblasterPollin = this.Config<bool>("EXAMPLES_TCPBLASTER_POLLIN")
                .Prompt("Use poll() to pace input")
                .Default(false)
                .Help("Client will use poll() to verify that recv() will not block.  This\ndoes not improve performance (in fact, it will degrade perform\nslightly).  But it is useful for verifying that poll() can be used\nto pace input.");

            if (Symbols.NetLoopback.Value || Symbols.Ieee802154Loopback.Value || Symbols.PktradioLoopback.Value)
            {
                ExamplesTcpblasterLoopback = this.Config<bool>("EXAMPLES_TCPBLASTER_LOOPBACK")
                    .Prompt("Loopback test")
                    .Default(false)
                    .Help("Perform the test using the local loopback device.  In this case,\nboth the client and the server reside on the target.");
            }

            if (!ExamplesTcpblasterLoopback.Value)
            {
                if (!ExamplesTcpblasterLoopback.Value)
                {
                    ExamplesTcpblasterServer = this.Config<bool>("EXAMPLES_TCPBLASTER_SERVER")
                        .Prompt("Target1 is server")
                        .Default(false)
                        .Help("Select to use the host as the client side of the test.  Default:  The\ntarget is the client side of the test");
                }

                ExamplesTcpblasterTarget2 = this.Config<bool>("EXAMPLES_TCPBLASTER_TARGET2")
                    .Prompt("Second endpoint is a target")
                    .Default(false)
                    .Help("By default, the host PC is configured as the second endpoint of the\nTCPBLASTER.  If this option is selected, then the second endpoint\nwill be built into the FLASH image as well.  This means that you\ncan use two target boards to run the test with no host PC\ninvolvement.");

                if (ExamplesTcpblasterTarget2.Value)
                {
                    ExamplesTcpblasterProgname2 = this.Config<string>("EXAMPLES_TCPBLASTER_PROGNAME2")
                        .Prompt("Target2 program name")
                        .Default("tcpserver", when: () => !ExamplesTcpblasterServer.Value)
                        .Default("tcpclient", when: () => ExamplesTcpblasterServer.Value)
                        .Help("This is the name of the Target2 program that will be used when the\nNSH ELF program is installed.");

                    ExamplesTcpblasterPriority2 = this.Config<int>("EXAMPLES_TCPBLASTER_PRIORITY2")
                        .Prompt("Target2 task priority")
                        .Default(100);

                    ExamplesTcpblasterStacksize2 = this.Config<int>("EXAMPLES_TCPBLASTER_STACKSIZE2")
                        .Prompt("Target2 stack size")
                        .Default(static () => Symbols.DefaultTaskStacksize.Raw);
                }
            }

            if (ExamplesTcpblasterLoopback.Value)
            {
                ExamplesTcpblasterDaemonStacksize = this.Config<int>("EXAMPLES_TCPBLASTER_DAEMON_STACKSIZE")
                    .Prompt("Server daemon stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);

                ExamplesTcpblasterDaemonPriority = this.Config<int>("EXAMPLES_TCPBLASTER_DAEMON_PRIORITY")
                    .Prompt("Server daemon priority")
                    .Default(100);
            }

            ExamplesTcpblasterDevname = this.Config<string>("EXAMPLES_TCPBLASTER_DEVNAME")
                .Prompt("Network device")
                .Default("eth0");

            SelectedIpDomain = this.Choice<IpDomain>(choice =>
            {
                choice.Prompt("IP Domain");
                choice.Default(IpDomain.IPv4, when: static () => Symbols.NetIpv4.Value);
                choice.Default(IpDomain.IPv6, when: static () => Symbols.NetIpv6.Value && !Symbols.NetIpv4.Value);

                if (Symbols.NetIpv4.Value)
                {
                    choice.Option(IpDomain.IPv4, "EXAMPLES_TCPBLASTER_IPv4", "IPv4");
                }

                if (Symbols.NetIpv6.Value)
                {
                    choice.Option(IpDomain.IPv6, "EXAMPLES_TCPBLASTER_IPv6", "IPv6");
                }
            });

            if (!ExamplesTcpblasterLoopback.Value)
            {
                ExamplesTcpblasterInit = this.Config<bool>("EXAMPLES_TCPBLASTER_INIT")
                    .Prompt("Initialize network")
                    .Default(static () => !Symbols.NshNetinit.Value)
                    .Help("Include logic to initialize the network.  This should not be done if\nthe network is already initialized when tcpblaster runs.  This is\nusually the case, for example, when tcpblaster is run as an NSH built-\nin task.");
            }

            if (ExamplesTcpblasterInit.Value)
            {
                ExamplesTcpblasterNomac = this.Config<bool>("EXAMPLES_TCPBLASTER_NOMAC")
                    .Prompt("Use Canned MAC Address")
                    .Default(false);
            }

            if (SelectedIpDomain.Is(IpDomain.IPv4))
            {
                this.Comment("IPv4 addresses");

                if (ExamplesTcpblasterInit.Value)
                {
                    ExamplesTcpblasterIpaddr = this.Config<Hex>("EXAMPLES_TCPBLASTER_IPADDR")
                        .Prompt("Target IP address")
                        .Default(static () => RuleValue.From("0x0a000002"));

                    ExamplesTcpblasterDripaddr = this.Config<Hex>("EXAMPLES_TCPBLASTER_DRIPADDR")
                        .Prompt("Default Router IP address (Gateway)")
                        .Default(static () => RuleValue.From("0x0a000001"));

                    ExamplesTcpblasterNetmask = this.Config<Hex>("EXAMPLES_TCPBLASTER_NETMASK")
                        .Prompt("Network Mask")
                        .Default(static () => RuleValue.From("0xffffff00"));
                }

                if (!ExamplesTcpblasterLoopback.Value)
                {
                    ExamplesTcpblasterServerip = this.Config<Hex>("EXAMPLES_TCPBLASTER_SERVERIP")
                        .Prompt("Server IP Address")
                        .Default(static () => RuleValue.From("0x0a000001"), when: () => !ExamplesTcpblasterServer.Value)
                        .Default(static () => RuleValue.From("0x0a000002"), when: () => ExamplesTcpblasterServer.Value)
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_TCPBLASTER_SERVERIP should be the same as\nEXAMPLES_TCPBLASTER_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_TCPBLASTER_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_TCPBLASTER_DRIPADDR?).");
                }
            }

            if (SelectedIpDomain.Is(IpDomain.IPv6))
            {
                if (!Symbols.NetIcmpv6Autoconf.Value)
                {
                    this.Comment("Target IPv6 address");

                    if (ExamplesTcpblasterInit.Value)
                    {
                        ExamplesTcpblasterIPv6ADDR1 = this.Config<Hex>("EXAMPLES_TCPBLASTER_IPv6ADDR_1")
                            .Prompt("[0]")
                            .Default(static () => RuleValue.From("0xfc00"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the first of the 8-values.  The\ndefault for all eight values is fc00::2.");

                        ExamplesTcpblasterIPv6ADDR2 = this.Config<Hex>("EXAMPLES_TCPBLASTER_IPv6ADDR_2")
                            .Prompt("[1]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the second of the 8-values.  The\ndefault for all eight values is fc00::2.");

                        ExamplesTcpblasterIPv6ADDR3 = this.Config<Hex>("EXAMPLES_TCPBLASTER_IPv6ADDR_3")
                            .Prompt("[2]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the third of the 8-values.  The\ndefault for all eight values is fc00::2.");

                        ExamplesTcpblasterIPv6ADDR4 = this.Config<Hex>("EXAMPLES_TCPBLASTER_IPv6ADDR_4")
                            .Prompt("[3]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the fourth of the 8-values.  The\ndefault for all eight values is fc00::2.");

                        ExamplesTcpblasterIPv6ADDR5 = this.Config<Hex>("EXAMPLES_TCPBLASTER_IPv6ADDR_5")
                            .Prompt("[4]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the fifth of the 8-values.  The\ndefault for all eight values is fc00::2.");

                        ExamplesTcpblasterIPv6ADDR6 = this.Config<Hex>("EXAMPLES_TCPBLASTER_IPv6ADDR_6")
                            .Prompt("[5]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the sixth of the 8-values.  The\ndefault for all eight values is fc00::2.");

                        ExamplesTcpblasterIPv6ADDR7 = this.Config<Hex>("EXAMPLES_TCPBLASTER_IPv6ADDR_7")
                            .Prompt("[6]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the seventh of the 8-values.  The\ndefault for all eight values is fc00::2.");

                        ExamplesTcpblasterIPv6ADDR8 = this.Config<Hex>("EXAMPLES_TCPBLASTER_IPv6ADDR_8")
                            .Prompt("[7]")
                            .Default(static () => RuleValue.From("0x0002"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the last of the 8-values.  The\ndefault for all eight values is fc00::2.");

                        this.Comment("Router IPv6 address");

                        ExamplesTcpblasterDRIPv6ADDR1 = this.Config<Hex>("EXAMPLES_TCPBLASTER_DRIPv6ADDR_1")
                            .Prompt("[0]")
                            .Default(static () => RuleValue.From("0xfc00"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the first of the\n8-values.  The default for all eight values is fc00::1.");

                        ExamplesTcpblasterDRIPv6ADDR2 = this.Config<Hex>("EXAMPLES_TCPBLASTER_DRIPv6ADDR_2")
                            .Prompt("[1]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the second of the\n8-values.  The default for all eight values is fc00::1.");

                        ExamplesTcpblasterDRIPv6ADDR3 = this.Config<Hex>("EXAMPLES_TCPBLASTER_DRIPv6ADDR_3")
                            .Prompt("[2]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the third of the\n8-values.  The default for all eight values is fc00::1.");

                        ExamplesTcpblasterDRIPv6ADDR4 = this.Config<Hex>("EXAMPLES_TCPBLASTER_DRIPv6ADDR_4")
                            .Prompt("[3]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the fourth of the\n8-values.  The default for all eight values is fc00::1.");

                        ExamplesTcpblasterDRIPv6ADDR5 = this.Config<Hex>("EXAMPLES_TCPBLASTER_DRIPv6ADDR_5")
                            .Prompt("[4]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the fifth of the\n8-values.  The default for all eight values is fc00::1.");

                        ExamplesTcpblasterDRIPv6ADDR6 = this.Config<Hex>("EXAMPLES_TCPBLASTER_DRIPv6ADDR_6")
                            .Prompt("[5]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the sixth of the\n8-values.  The default for all eight values is fc00::1.");

                        ExamplesTcpblasterDRIPv6ADDR7 = this.Config<Hex>("EXAMPLES_TCPBLASTER_DRIPv6ADDR_7")
                            .Prompt("[6]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the seventh of the\n8-values.  The default for all eight values is fc00::1.");

                        ExamplesTcpblasterDRIPv6ADDR8 = this.Config<Hex>("EXAMPLES_TCPBLASTER_DRIPv6ADDR_8")
                            .Prompt("[7]")
                            .Default(static () => RuleValue.From("0x0001"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the last of the\n8-values.  The default for all eight values is fc00::1.");

                        this.Comment("IPv6 Network mask");

                        ExamplesTcpblasterIPv6NETMASK1 = this.Config<Hex>("EXAMPLES_TCPBLASTER_IPv6NETMASK_1")
                            .Prompt("[0]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the first of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesTcpblasterIPv6NETMASK2 = this.Config<Hex>("EXAMPLES_TCPBLASTER_IPv6NETMASK_2")
                            .Prompt("[1]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the second of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesTcpblasterIPv6NETMASK3 = this.Config<Hex>("EXAMPLES_TCPBLASTER_IPv6NETMASK_3")
                            .Prompt("[2]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the third of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesTcpblasterIPv6NETMASK4 = this.Config<Hex>("EXAMPLES_TCPBLASTER_IPv6NETMASK_4")
                            .Prompt("[3]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the fourth of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesTcpblasterIPv6NETMASK5 = this.Config<Hex>("EXAMPLES_TCPBLASTER_IPv6NETMASK_5")
                            .Prompt("[4]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the fifth of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesTcpblasterIPv6NETMASK6 = this.Config<Hex>("EXAMPLES_TCPBLASTER_IPv6NETMASK_6")
                            .Prompt("[5]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the sixth of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesTcpblasterIPv6NETMASK7 = this.Config<Hex>("EXAMPLES_TCPBLASTER_IPv6NETMASK_7")
                            .Prompt("[6]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the seventh of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesTcpblasterIPv6NETMASK8 = this.Config<Hex>("EXAMPLES_TCPBLASTER_IPv6NETMASK_8")
                            .Prompt("[7]")
                            .Default(static () => RuleValue.From("0xff80"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the eighth of the 8-values.  The default for\nall eight values is fe00::0.");
                    }
                }

                if (!ExamplesTcpblasterLoopback.Value || !Symbols.NetLoopback.Value)
                {
                    this.Comment("Server IPv6 address");

                    ExamplesTcpblasterSERVERIPv6ADDR1 = this.Config<Hex>("EXAMPLES_TCPBLASTER_SERVERIPv6ADDR_1")
                        .Prompt("[0]")
                        .Default(static () => RuleValue.From("0xfc00"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_TCPBLASTER_SERVERIP should be the same as\nEXAMPLES_TCPBLASTER_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_TCPBLASTER_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_TCPBLASTER_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the first of the 8-values.");

                    ExamplesTcpblasterSERVERIPv6ADDR2 = this.Config<Hex>("EXAMPLES_TCPBLASTER_SERVERIPv6ADDR_2")
                        .Prompt("[1]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_TCPBLASTER_SERVERIP should be the same as\nEXAMPLES_TCPBLASTER_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_TCPBLASTER_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_TCPBLASTER_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the second of the 8-values.");

                    ExamplesTcpblasterSERVERIPv6ADDR3 = this.Config<Hex>("EXAMPLES_TCPBLASTER_SERVERIPv6ADDR_3")
                        .Prompt("[2]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_TCPBLASTER_SERVERIP should be the same as\nEXAMPLES_TCPBLASTER_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_TCPBLASTER_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_TCPBLASTER_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the Third of the 8-values.");

                    ExamplesTcpblasterSERVERIPv6ADDR4 = this.Config<Hex>("EXAMPLES_TCPBLASTER_SERVERIPv6ADDR_4")
                        .Prompt("[3]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_TCPBLASTER_SERVERIP should be the same as\nEXAMPLES_TCPBLASTER_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_TCPBLASTER_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_TCPBLASTER_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the fourth of the 8-values.");

                    ExamplesTcpblasterSERVERIPv6ADDR5 = this.Config<Hex>("EXAMPLES_TCPBLASTER_SERVERIPv6ADDR_5")
                        .Prompt("[4]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_TCPBLASTER_SERVERIP should be the same as\nEXAMPLES_TCPBLASTER_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_TCPBLASTER_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_TCPBLASTER_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the fifth of the 8-values.");

                    ExamplesTcpblasterSERVERIPv6ADDR6 = this.Config<Hex>("EXAMPLES_TCPBLASTER_SERVERIPv6ADDR_6")
                        .Prompt("[5]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_TCPBLASTER_SERVERIP should be the same as\nEXAMPLES_TCPBLASTER_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_TCPBLASTER_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_TCPBLASTER_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the sixth of the 8-values.");

                    ExamplesTcpblasterSERVERIPv6ADDR7 = this.Config<Hex>("EXAMPLES_TCPBLASTER_SERVERIPv6ADDR_7")
                        .Prompt("[6]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_TCPBLASTER_SERVERIP should be the same as\nEXAMPLES_TCPBLASTER_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_TCPBLASTER_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_TCPBLASTER_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the seventh of the 8-values.");

                    ExamplesTcpblasterSERVERIPv6ADDR8 = this.Config<Hex>("EXAMPLES_TCPBLASTER_SERVERIPv6ADDR_8")
                        .Prompt("[7]")
                        .Default(static () => RuleValue.From("0x0001"), when: () => !ExamplesTcpblasterServer.Value)
                        .Default(static () => RuleValue.From("0x0002"), when: () => ExamplesTcpblasterServer.Value)
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_TCPBLASTER_SERVERIP should be the same as\nEXAMPLES_TCPBLASTER_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_TCPBLASTER_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_TCPBLASTER_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the last of the 8-values.");
                }
            }

            ExamplesTcpblasterServerPortno = this.Config<int>("EXAMPLES_TCPBLASTER_SERVER_PORTNO")
                .Prompt("Server port number")
                .Default(5471);
        }
    }
}
