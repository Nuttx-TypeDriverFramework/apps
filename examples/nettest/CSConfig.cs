using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Nettest;

internal sealed class NettestMenu : Menu
{
    public enum IpDomain { IPv4, IPv6 }
    public Config<Tristate> ExamplesNettest { get; private set; } = null!;
    public Config<int> ExamplesNettestSendsize { get; private set; } = null!;
    public Config<string> ExamplesNettestProgname1 { get; private set; } = null!;
    public Config<int> ExamplesNettestStacksize1 { get; private set; } = null!;
    public Config<int> ExamplesNettestPriority1 { get; private set; } = null!;
    public Config<bool> ExamplesNettestLoopback { get; private set; } = null!;
    public Config<bool> ExamplesNettestServer { get; private set; } = null!;
    public Config<bool> ExamplesNettestTarget2 { get; private set; } = null!;
    public Config<string> ExamplesNettestProgname2 { get; private set; } = null!;
    public Config<int> ExamplesNettestPriority2 { get; private set; } = null!;
    public Config<int> ExamplesNettestStacksize2 { get; private set; } = null!;
    public Config<int> ExamplesNettestDaemonStacksize { get; private set; } = null!;
    public Config<int> ExamplesNettestDaemonPriority { get; private set; } = null!;
    public Config<string> ExamplesNettestDevname { get; private set; } = null!;
    public Config<bool> ExamplesNettestPerformance { get; private set; } = null!;
    public Choice<IpDomain> SelectedIpDomain { get; private set; } = null!;
    public Config<bool> ExamplesNettestInit { get; private set; } = null!;
    public Config<bool> ExamplesNettestNomac { get; private set; } = null!;
    public Config<Hex> ExamplesNettestIpaddr { get; private set; } = null!;
    public Config<Hex> ExamplesNettestDripaddr { get; private set; } = null!;
    public Config<Hex> ExamplesNettestNetmask { get; private set; } = null!;
    public Config<Hex> ExamplesNettestServerip { get; private set; } = null!;
    public Config<Hex> ExamplesNettestIPv6ADDR1 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestIPv6ADDR2 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestIPv6ADDR3 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestIPv6ADDR4 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestIPv6ADDR5 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestIPv6ADDR6 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestIPv6ADDR7 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestIPv6ADDR8 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestDRIPv6ADDR1 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestDRIPv6ADDR2 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestDRIPv6ADDR3 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestDRIPv6ADDR4 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestDRIPv6ADDR5 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestDRIPv6ADDR6 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestDRIPv6ADDR7 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestDRIPv6ADDR8 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestIPv6NETMASK1 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestIPv6NETMASK2 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestIPv6NETMASK3 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestIPv6NETMASK4 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestIPv6NETMASK5 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestIPv6NETMASK6 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestIPv6NETMASK7 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestIPv6NETMASK8 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestSERVERIPv6ADDR1 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestSERVERIPv6ADDR2 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestSERVERIPv6ADDR3 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestSERVERIPv6ADDR4 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestSERVERIPv6ADDR5 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestSERVERIPv6ADDR6 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestSERVERIPv6ADDR7 { get; private set; } = null!;
    public Config<Hex> ExamplesNettestSERVERIPv6ADDR8 { get; private set; } = null!;
    public Config<int> ExamplesNettestServerPortno { get; private set; } = null!;

    internal NettestMenu()
    {
        if (Symbols.NetTcp.Value)
        {
            if (Symbols.NetSockopts.Value)
            {
                ExamplesNettest = this.Config<Tristate>("EXAMPLES_NETTEST")
                    .Prompt("Network test example")
                    .Default(static () => false)
                    .Help("Enable the network test example");
            }
        }

        if (Symbols.ExamplesNettest.Raw)
        {
            ExamplesNettestSendsize = this.Config<int>("EXAMPLES_NETTEST_SENDSIZE")
                .Prompt("Payload size")
                .Default(4096)
                .Help("The test client sends well-known packets to the server.  The server\nwill receive and verfity those packets.  This setting determines\nsize of each packet.");

            ExamplesNettestProgname1 = this.Config<string>("EXAMPLES_NETTEST_PROGNAME1")
                .Prompt("Target1 program name")
                .Default("nettest", when: static () => !Symbols.ExamplesNettestTarget2.Value)
                .Default("nettest1", when: static () => Symbols.ExamplesNettestTarget2.Value)
                .Help("This is the name of the program that will be used when the Nettest\nprogram is installed.");

            ExamplesNettestStacksize1 = this.Config<int>("EXAMPLES_NETTEST_STACKSIZE1")
                .Prompt("Target1 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesNettestPriority1 = this.Config<int>("EXAMPLES_NETTEST_PRIORITY1")
                .Prompt("Target1 priority")
                .Default(100);

            if (Symbols.NetLoopback.Value || Symbols.Ieee802154Loopback.Value || Symbols.PktradioLoopback.Value)
            {
                ExamplesNettestLoopback = this.Config<bool>("EXAMPLES_NETTEST_LOOPBACK")
                    .Prompt("Loopback test")
                    .Default(false)
                    .Help("Perform the test using the local loopback device.  In this case,\nboth the client and the server reside on the target.");
            }

            if (!ExamplesNettestLoopback.Value)
            {
                if (!ExamplesNettestLoopback.Value)
                {
                    ExamplesNettestServer = this.Config<bool>("EXAMPLES_NETTEST_SERVER")
                        .Prompt("Target1 is server")
                        .Default(false)
                        .Help("Select to use the host as the client side of the test.  Default:  The\ntarget is the client side of the test");
                }

                ExamplesNettestTarget2 = this.Config<bool>("EXAMPLES_NETTEST_TARGET2")
                    .Prompt("Second endpoint is a target")
                    .Default(false)
                    .Help("By default, the host PC is configured as the second endpoint of the\nNETTEST.  If this option is selected, then the second endpoint\nwill be built into the FLASH image as well.  This means that you\ncan use two target boards to run the test with no host PC\ninvolvement.");

                if (ExamplesNettestTarget2.Value)
                {
                    ExamplesNettestProgname2 = this.Config<string>("EXAMPLES_NETTEST_PROGNAME2")
                        .Prompt("Target2 program name")
                        .Default("nettest2")
                        .Help("This is the name of the Target2 program that will be used when the\nNSH ELF program is installed.");

                    ExamplesNettestPriority2 = this.Config<int>("EXAMPLES_NETTEST_PRIORITY2")
                        .Prompt("Target2 task priority")
                        .Default(100);

                    ExamplesNettestStacksize2 = this.Config<int>("EXAMPLES_NETTEST_STACKSIZE2")
                        .Prompt("Target2 stack size")
                        .Default(static () => Symbols.DefaultTaskStacksize.Raw);
                }
            }

            if (ExamplesNettestLoopback.Value)
            {
                ExamplesNettestDaemonStacksize = this.Config<int>("EXAMPLES_NETTEST_DAEMON_STACKSIZE")
                    .Prompt("Server daemon stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);

                ExamplesNettestDaemonPriority = this.Config<int>("EXAMPLES_NETTEST_DAEMON_PRIORITY")
                    .Prompt("Server daemon priority")
                    .Default(100);
            }

            ExamplesNettestDevname = this.Config<string>("EXAMPLES_NETTEST_DEVNAME")
                .Prompt("Network device")
                .Default("eth0");

            ExamplesNettestPerformance = this.Config<bool>("EXAMPLES_NETTEST_PERFORMANCE")
                .Prompt("Test for Performance")
                .Default(false)
                .Help("Configure the example to test for network performance.  Default:  Test\nis for network functionality.");

            SelectedIpDomain = this.Choice<IpDomain>(choice =>
            {
                choice.Prompt("IP Domain");
                choice.Default(IpDomain.IPv4, when: static () => Symbols.NetIpv4.Value);
                choice.Default(IpDomain.IPv6, when: static () => Symbols.NetIpv6.Value && !Symbols.NetIpv4.Value);

                if (Symbols.NetIpv4.Value)
                {
                    choice.Option(IpDomain.IPv4, "EXAMPLES_NETTEST_IPv4", "IPv4");
                }

                if (Symbols.NetIpv6.Value)
                {
                    choice.Option(IpDomain.IPv6, "EXAMPLES_NETTEST_IPv6", "IPv6");
                }
            });

            if (!ExamplesNettestLoopback.Value)
            {
                ExamplesNettestInit = this.Config<bool>("EXAMPLES_NETTEST_INIT")
                    .Prompt("Initialize network")
                    .Default(static () => !Symbols.NshNetinit.Value)
                    .Help("Include logic to initialize the network.  This should not be done if\nthe network is already initialized when nettest runs.  This is\nusually the case, for example, when nettest is run as an NSH built-\nin task.");
            }

            if (ExamplesNettestInit.Value)
            {
                ExamplesNettestNomac = this.Config<bool>("EXAMPLES_NETTEST_NOMAC")
                    .Prompt("Use Canned MAC Address")
                    .Default(false);
            }

            if (SelectedIpDomain.Is(IpDomain.IPv4))
            {
                this.Comment("IPv4 addresses");

                if (ExamplesNettestInit.Value)
                {
                    ExamplesNettestIpaddr = this.Config<Hex>("EXAMPLES_NETTEST_IPADDR")
                        .Prompt("Target IP address")
                        .Default(static () => RuleValue.From("0x0a000002"));

                    ExamplesNettestDripaddr = this.Config<Hex>("EXAMPLES_NETTEST_DRIPADDR")
                        .Prompt("Default Router IP address (Gateway)")
                        .Default(static () => RuleValue.From("0x0a000001"));

                    ExamplesNettestNetmask = this.Config<Hex>("EXAMPLES_NETTEST_NETMASK")
                        .Prompt("Network Mask")
                        .Default(static () => RuleValue.From("0xffffff00"));
                }

                if (!ExamplesNettestLoopback.Value)
                {
                    ExamplesNettestServerip = this.Config<Hex>("EXAMPLES_NETTEST_SERVERIP")
                        .Prompt("Server IP Address")
                        .Default(static () => RuleValue.From("0x0a000001"), when: () => !ExamplesNettestServer.Value)
                        .Default(static () => RuleValue.From("0x0a000002"), when: () => ExamplesNettestServer.Value)
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_NETTEST_SERVERIP should be the same as\nEXAMPLES_NETTEST_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_NETTEST_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_NETTEST_DRIPADDR?).");
                }
            }

            if (SelectedIpDomain.Is(IpDomain.IPv6))
            {
                if (!Symbols.NetIcmpv6Autoconf.Value)
                {
                    this.Comment("Target IPv6 address");

                    if (ExamplesNettestInit.Value)
                    {
                        ExamplesNettestIPv6ADDR1 = this.Config<Hex>("EXAMPLES_NETTEST_IPv6ADDR_1")
                            .Prompt("[0]")
                            .Default(static () => RuleValue.From("0xfc00"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the first of the 8-values.  The\ndefault for all eight values is fc00::2.");

                        ExamplesNettestIPv6ADDR2 = this.Config<Hex>("EXAMPLES_NETTEST_IPv6ADDR_2")
                            .Prompt("[1]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the second of the 8-values.  The\ndefault for all eight values is fc00::2.");

                        ExamplesNettestIPv6ADDR3 = this.Config<Hex>("EXAMPLES_NETTEST_IPv6ADDR_3")
                            .Prompt("[2]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the third of the 8-values.  The\ndefault for all eight values is fc00::2.");

                        ExamplesNettestIPv6ADDR4 = this.Config<Hex>("EXAMPLES_NETTEST_IPv6ADDR_4")
                            .Prompt("[3]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the fourth of the 8-values.  The\ndefault for all eight values is fc00::2.");

                        ExamplesNettestIPv6ADDR5 = this.Config<Hex>("EXAMPLES_NETTEST_IPv6ADDR_5")
                            .Prompt("[4]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the fifth of the 8-values.  The\ndefault for all eight values is fc00::2.");

                        ExamplesNettestIPv6ADDR6 = this.Config<Hex>("EXAMPLES_NETTEST_IPv6ADDR_6")
                            .Prompt("[5]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the sixth of the 8-values.  The\ndefault for all eight values is fc00::2.");

                        ExamplesNettestIPv6ADDR7 = this.Config<Hex>("EXAMPLES_NETTEST_IPv6ADDR_7")
                            .Prompt("[6]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the seventh of the 8-values.  The\ndefault for all eight values is fc00::2.");

                        ExamplesNettestIPv6ADDR8 = this.Config<Hex>("EXAMPLES_NETTEST_IPv6ADDR_8")
                            .Prompt("[7]")
                            .Default(static () => RuleValue.From("0x0002"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the last of the 8-values.  The\ndefault for all eight values is fc00::2.");

                        this.Comment("Router IPv6 address");

                        ExamplesNettestDRIPv6ADDR1 = this.Config<Hex>("EXAMPLES_NETTEST_DRIPv6ADDR_1")
                            .Prompt("[0]")
                            .Default(static () => RuleValue.From("0xfc00"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the first of the\n8-values.  The default for all eight values is fc00::1.");

                        ExamplesNettestDRIPv6ADDR2 = this.Config<Hex>("EXAMPLES_NETTEST_DRIPv6ADDR_2")
                            .Prompt("[1]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the second of the\n8-values.  The default for all eight values is fc00::1.");

                        ExamplesNettestDRIPv6ADDR3 = this.Config<Hex>("EXAMPLES_NETTEST_DRIPv6ADDR_3")
                            .Prompt("[2]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the third of the\n8-values.  The default for all eight values is fc00::1.");

                        ExamplesNettestDRIPv6ADDR4 = this.Config<Hex>("EXAMPLES_NETTEST_DRIPv6ADDR_4")
                            .Prompt("[3]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the fourth of the\n8-values.  The default for all eight values is fc00::1.");

                        ExamplesNettestDRIPv6ADDR5 = this.Config<Hex>("EXAMPLES_NETTEST_DRIPv6ADDR_5")
                            .Prompt("[4]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the fifth of the\n8-values.  The default for all eight values is fc00::1.");

                        ExamplesNettestDRIPv6ADDR6 = this.Config<Hex>("EXAMPLES_NETTEST_DRIPv6ADDR_6")
                            .Prompt("[5]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the sixth of the\n8-values.  The default for all eight values is fc00::1.");

                        ExamplesNettestDRIPv6ADDR7 = this.Config<Hex>("EXAMPLES_NETTEST_DRIPv6ADDR_7")
                            .Prompt("[6]")
                            .Default(static () => RuleValue.From("0x0000"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the seventh of the\n8-values.  The default for all eight values is fc00::1.");

                        ExamplesNettestDRIPv6ADDR8 = this.Config<Hex>("EXAMPLES_NETTEST_DRIPv6ADDR_8")
                            .Prompt("[7]")
                            .Default(static () => RuleValue.From("0x0001"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the last of the\n8-values.  The default for all eight values is fc00::1.");

                        this.Comment("IPv6 Network mask");

                        ExamplesNettestIPv6NETMASK1 = this.Config<Hex>("EXAMPLES_NETTEST_IPv6NETMASK_1")
                            .Prompt("[0]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the first of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesNettestIPv6NETMASK2 = this.Config<Hex>("EXAMPLES_NETTEST_IPv6NETMASK_2")
                            .Prompt("[1]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the second of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesNettestIPv6NETMASK3 = this.Config<Hex>("EXAMPLES_NETTEST_IPv6NETMASK_3")
                            .Prompt("[2]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the third of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesNettestIPv6NETMASK4 = this.Config<Hex>("EXAMPLES_NETTEST_IPv6NETMASK_4")
                            .Prompt("[3]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the fourth of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesNettestIPv6NETMASK5 = this.Config<Hex>("EXAMPLES_NETTEST_IPv6NETMASK_5")
                            .Prompt("[4]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the fifth of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesNettestIPv6NETMASK6 = this.Config<Hex>("EXAMPLES_NETTEST_IPv6NETMASK_6")
                            .Prompt("[5]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the sixth of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesNettestIPv6NETMASK7 = this.Config<Hex>("EXAMPLES_NETTEST_IPv6NETMASK_7")
                            .Prompt("[6]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the seventh of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesNettestIPv6NETMASK8 = this.Config<Hex>("EXAMPLES_NETTEST_IPv6NETMASK_8")
                            .Prompt("[7]")
                            .Default(static () => RuleValue.From("0xff80"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the eighth of the 8-values.  The default for\nall eight values is fe00::0.");
                    }
                }

                if (!ExamplesNettestLoopback.Value || !Symbols.NetLoopback.Value)
                {
                    this.Comment("Server IPv6 address");

                    ExamplesNettestSERVERIPv6ADDR1 = this.Config<Hex>("EXAMPLES_NETTEST_SERVERIPv6ADDR_1")
                        .Prompt("[0]")
                        .Default(static () => RuleValue.From("0xfc00"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_NETTEST_SERVERIP should be the same as\nEXAMPLES_NETTEST_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_NETTEST_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_NETTEST_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the first of the 8-values.");

                    ExamplesNettestSERVERIPv6ADDR2 = this.Config<Hex>("EXAMPLES_NETTEST_SERVERIPv6ADDR_2")
                        .Prompt("[1]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_NETTEST_SERVERIP should be the same as\nEXAMPLES_NETTEST_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_NETTEST_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_NETTEST_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the second of the 8-values.");

                    ExamplesNettestSERVERIPv6ADDR3 = this.Config<Hex>("EXAMPLES_NETTEST_SERVERIPv6ADDR_3")
                        .Prompt("[2]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_NETTEST_SERVERIP should be the same as\nEXAMPLES_NETTEST_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_NETTEST_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_NETTEST_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the Third of the 8-values.");

                    ExamplesNettestSERVERIPv6ADDR4 = this.Config<Hex>("EXAMPLES_NETTEST_SERVERIPv6ADDR_4")
                        .Prompt("[3]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_NETTEST_SERVERIP should be the same as\nEXAMPLES_NETTEST_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_NETTEST_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_NETTEST_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the fourth of the 8-values.");

                    ExamplesNettestSERVERIPv6ADDR5 = this.Config<Hex>("EXAMPLES_NETTEST_SERVERIPv6ADDR_5")
                        .Prompt("[4]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_NETTEST_SERVERIP should be the same as\nEXAMPLES_NETTEST_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_NETTEST_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_NETTEST_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the fifth of the 8-values.");

                    ExamplesNettestSERVERIPv6ADDR6 = this.Config<Hex>("EXAMPLES_NETTEST_SERVERIPv6ADDR_6")
                        .Prompt("[5]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_NETTEST_SERVERIP should be the same as\nEXAMPLES_NETTEST_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_NETTEST_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_NETTEST_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the sixth of the 8-values.");

                    ExamplesNettestSERVERIPv6ADDR7 = this.Config<Hex>("EXAMPLES_NETTEST_SERVERIPv6ADDR_7")
                        .Prompt("[6]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_NETTEST_SERVERIP should be the same as\nEXAMPLES_NETTEST_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_NETTEST_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_NETTEST_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the seventh of the 8-values.");

                    ExamplesNettestSERVERIPv6ADDR8 = this.Config<Hex>("EXAMPLES_NETTEST_SERVERIPv6ADDR_8")
                        .Prompt("[7]")
                        .Default(static () => RuleValue.From("0x0001"), when: () => !ExamplesNettestServer.Value)
                        .Default(static () => RuleValue.From("0x0002"), when: () => ExamplesNettestServer.Value)
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("IP address of the server.  If the target is the server, then\nEXAMPLES_NETTEST_SERVERIP should be the same as\nEXAMPLES_NETTEST_IPADDR (default).  If the target is the client,\nthen the default value of EXAMPLES_NETTEST_SERVERIP is set to the\nhost PC IP address (possibly the gateway address,\nEXAMPLES_NETTEST_DRIPADDR?).\n\nThis is a 16-bit integer value in host order. Each of the eight\nvalues forming the full IP address must be specified individually.\nThis is the last of the 8-values.");
                }
            }

            ExamplesNettestServerPortno = this.Config<int>("EXAMPLES_NETTEST_SERVER_PORTNO")
                .Prompt("Server port number")
                .Default(5471);
        }
    }
}
