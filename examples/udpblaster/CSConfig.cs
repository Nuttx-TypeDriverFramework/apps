using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Udpblaster;

internal sealed class UdpblasterMenu : Menu
{
    public enum IpDomain { IPv4, IPv6 }
    public Config<Tristate> ExamplesUdpblaster { get; private set; } = null!;
    public Config<string> ExamplesUdpblasterProgname { get; private set; } = null!;
    public Config<int> ExamplesUdpblasterStacksize { get; private set; } = null!;
    public Config<int> ExamplesUdpblasterPriority { get; private set; } = null!;
    public Config<bool> ExamplesUdpblasterPollout { get; private set; } = null!;
    public Config<int> ExamplesUdpblasterHostrate { get; private set; } = null!;
    public Choice<IpDomain> SelectedIpDomain { get; private set; } = null!;
    public Config<bool> ExamplesUdpblasterInit { get; private set; } = null!;
    public Config<bool> ExamplesUdpblasterNomac { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterTargetip { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterHostip { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterNetmask { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterTARGETIPv61 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterTARGETIPv62 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterTARGETIPv63 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterTARGETIPv64 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterTARGETIPv65 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterTARGETIPv66 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterTARGETIPv67 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterTARGETIPv68 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterHOSTIPv61 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterHOSTIPv62 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterHOSTIPv63 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterHOSTIPv64 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterHOSTIPv65 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterHOSTIPv66 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterHOSTIPv67 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterHOSTIPv68 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterIPv6NETMASK1 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterIPv6NETMASK2 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterIPv6NETMASK3 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterIPv6NETMASK4 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterIPv6NETMASK5 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterIPv6NETMASK6 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterIPv6NETMASK7 { get; private set; } = null!;
    public Config<Hex> ExamplesUdpblasterIPv6NETMASK8 { get; private set; } = null!;

    internal UdpblasterMenu()
    {
        if (Symbols.NetUdp.Value)
        {
            ExamplesUdpblaster = this.Config<Tristate>("EXAMPLES_UDPBLASTER")
                .Prompt("UDP blaster example")
                .Default(static () => false)
                .Help("Enable the network test example");
        }

        if (Symbols.ExamplesUdpblaster.Raw)
        {
            ExamplesUdpblasterProgname = this.Config<string>("EXAMPLES_UDPBLASTER_PROGNAME")
                .Prompt("Program name")
                .Default("udpblaster")
                .Help("This is the name of the program that will be used when the Nettest\nprogram is installed.");

            ExamplesUdpblasterStacksize = this.Config<int>("EXAMPLES_UDPBLASTER_STACKSIZE")
                .Prompt("Nettest stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesUdpblasterPriority = this.Config<int>("EXAMPLES_UDPBLASTER_PRIORITY")
                .Prompt("Nettest priority")
                .Default(100);

            ExamplesUdpblasterPollout = this.Config<bool>("EXAMPLES_UDPBLASTER_POLLOUT")
                .Prompt("Use poll() to pace output")
                .Default(false)
                .Help("Client will use poll() to verify that sendto() will not block.  This\ndoes not improve performance (in fact, it will degrade perform\nslightly).  But it is useful for verifying that poll() can be used\nto pace output.");

            ExamplesUdpblasterHostrate = this.Config<int>("EXAMPLES_UDPBLASTER_HOSTRATE")
                .Prompt("Host send rate (bits/second)")
                .Default(800000);

            SelectedIpDomain = this.Choice<IpDomain>(choice =>
            {
                choice.Prompt("IP Domain");
                choice.Default(IpDomain.IPv4, when: static () => Symbols.NetIpv4.Value);
                choice.Default(IpDomain.IPv6, when: static () => Symbols.NetIpv6.Value && !Symbols.NetIpv4.Value);

                if (Symbols.NetIpv4.Value)
                {
                    choice.Option(IpDomain.IPv4, "EXAMPLES_UDPBLASTER_IPv4", "IPv4");
                }

                if (Symbols.NetIpv6.Value)
                {
                    choice.Option(IpDomain.IPv6, "EXAMPLES_UDPBLASTER_IPv6", "IPv6");
                }
            });

            if (!Symbols.ExamplesUdpblasterLoopback.Raw)
            {
                ExamplesUdpblasterInit = this.Config<bool>("EXAMPLES_UDPBLASTER_INIT")
                    .Prompt("Initialize network")
                    .Default(static () => !Symbols.NshNetinit.Value)
                    .Help("Include logic to initialize the network.  This should not be done if\nthe network is already initialized when udpblaster runs.  This is\nusually the case, for example, when udpblaster is run as an NSH built-\nin task.");
            }

            if (ExamplesUdpblasterInit.Value)
            {
                ExamplesUdpblasterNomac = this.Config<bool>("EXAMPLES_UDPBLASTER_NOMAC")
                    .Prompt("Use Canned MAC Address")
                    .Default(false);
            }

            if (SelectedIpDomain.Is(IpDomain.IPv4))
            {
                this.Comment("IPv4 addresses");

                ExamplesUdpblasterTargetip = this.Config<Hex>("EXAMPLES_UDPBLASTER_TARGETIP")
                    .Prompt("Target IP address")
                    .Default(static () => RuleValue.From("0x0a000002"));

                ExamplesUdpblasterHostip = this.Config<Hex>("EXAMPLES_UDPBLASTER_HOSTIP")
                    .Prompt("Host IP address)")
                    .Default(static () => RuleValue.From("0x0a000001"));

                if (ExamplesUdpblasterInit.Value)
                {
                    ExamplesUdpblasterNetmask = this.Config<Hex>("EXAMPLES_UDPBLASTER_NETMASK")
                        .Prompt("Network Mask")
                        .Default(static () => RuleValue.From("0xffffff00"));
                }
            }

            if (SelectedIpDomain.Is(IpDomain.IPv6))
            {
                if (!Symbols.NetIcmpv6Autoconf.Value)
                {
                    this.Comment("Target IPv6 address");

                    ExamplesUdpblasterTARGETIPv61 = this.Config<Hex>("EXAMPLES_UDPBLASTER_TARGETIPv6_1")
                        .Prompt("[0]")
                        .Default(static () => RuleValue.From("0xfc00"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the first of the 8-values.  The\ndefault for all eight values is fc00::2.");

                    ExamplesUdpblasterTARGETIPv62 = this.Config<Hex>("EXAMPLES_UDPBLASTER_TARGETIPv6_2")
                        .Prompt("[1]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the second of the 8-values.  The\ndefault for all eight values is fc00::2.");

                    ExamplesUdpblasterTARGETIPv63 = this.Config<Hex>("EXAMPLES_UDPBLASTER_TARGETIPv6_3")
                        .Prompt("[2]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the third of the 8-values.  The\ndefault for all eight values is fc00::2.");

                    ExamplesUdpblasterTARGETIPv64 = this.Config<Hex>("EXAMPLES_UDPBLASTER_TARGETIPv6_4")
                        .Prompt("[3]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the fourth of the 8-values.  The\ndefault for all eight values is fc00::2.");

                    ExamplesUdpblasterTARGETIPv65 = this.Config<Hex>("EXAMPLES_UDPBLASTER_TARGETIPv6_5")
                        .Prompt("[4]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the fifth of the 8-values.  The\ndefault for all eight values is fc00::2.");

                    ExamplesUdpblasterTARGETIPv66 = this.Config<Hex>("EXAMPLES_UDPBLASTER_TARGETIPv6_6")
                        .Prompt("[5]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the sixth of the 8-values.  The\ndefault for all eight values is fc00::2.");

                    ExamplesUdpblasterTARGETIPv67 = this.Config<Hex>("EXAMPLES_UDPBLASTER_TARGETIPv6_7")
                        .Prompt("[6]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the seventh of the 8-values.  The\ndefault for all eight values is fc00::2.");

                    ExamplesUdpblasterTARGETIPv68 = this.Config<Hex>("EXAMPLES_UDPBLASTER_TARGETIPv6_8")
                        .Prompt("[7]")
                        .Default(static () => RuleValue.From("0x0002"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Target IPv6 address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the last of the 8-values.  The\ndefault for all eight values is fc00::2.");

                    this.Comment("Host IPv6 address");

                    ExamplesUdpblasterHOSTIPv61 = this.Config<Hex>("EXAMPLES_UDPBLASTER_HOSTIPv6_1")
                        .Prompt("[0]")
                        .Default(static () => RuleValue.From("0xfc00"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Host IP address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the first of the 8-values.\nThe default for all eight values is fc00::1.");

                    ExamplesUdpblasterHOSTIPv62 = this.Config<Hex>("EXAMPLES_UDPBLASTER_HOSTIPv6_2")
                        .Prompt("[1]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Host IP address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the second of the 8-values.\nThe default for all eight values is fc00::1.");

                    ExamplesUdpblasterHOSTIPv63 = this.Config<Hex>("EXAMPLES_UDPBLASTER_HOSTIPv6_3")
                        .Prompt("[2]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Host IP address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the third of the 8-values.\nThe default for all eight values is fc00::1.");

                    ExamplesUdpblasterHOSTIPv64 = this.Config<Hex>("EXAMPLES_UDPBLASTER_HOSTIPv6_4")
                        .Prompt("[3]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Host IP address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the fourth of the 8-values.\nThe default for all eight values is fc00::1.");

                    ExamplesUdpblasterHOSTIPv65 = this.Config<Hex>("EXAMPLES_UDPBLASTER_HOSTIPv6_5")
                        .Prompt("[4]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Host IP address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the fifth of the 8-values.\nThe default for all eight values is fc00::1.");

                    ExamplesUdpblasterHOSTIPv66 = this.Config<Hex>("EXAMPLES_UDPBLASTER_HOSTIPv6_6")
                        .Prompt("[5]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Host IP address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the sixth of the 8-values.\nThe default for all eight values is fc00::1.");

                    ExamplesUdpblasterHOSTIPv67 = this.Config<Hex>("EXAMPLES_UDPBLASTER_HOSTIPv6_7")
                        .Prompt("[6]")
                        .Default(static () => RuleValue.From("0x0000"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Host IP address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the seventh of the 8-values.\nThe default for all eight values is fc00::1.");

                    ExamplesUdpblasterHOSTIPv68 = this.Config<Hex>("EXAMPLES_UDPBLASTER_HOSTIPv6_8")
                        .Prompt("[7]")
                        .Default(static () => RuleValue.From("0x0001"))
                        .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                        .Help("Host IP address.  This is a 16-bit integer value in host order.\nEach of the eight values forming the full IP address must be\nspecified individually.  This is the last of the 8-values.\nThe default for all eight values is fc00::1.");

                    if (ExamplesUdpblasterInit.Value)
                    {
                        this.Comment("IPv6 Network mask");

                        ExamplesUdpblasterIPv6NETMASK1 = this.Config<Hex>("EXAMPLES_UDPBLASTER_IPv6NETMASK_1")
                            .Prompt("[0]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the first of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesUdpblasterIPv6NETMASK2 = this.Config<Hex>("EXAMPLES_UDPBLASTER_IPv6NETMASK_2")
                            .Prompt("[1]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the second of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesUdpblasterIPv6NETMASK3 = this.Config<Hex>("EXAMPLES_UDPBLASTER_IPv6NETMASK_3")
                            .Prompt("[2]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the third of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesUdpblasterIPv6NETMASK4 = this.Config<Hex>("EXAMPLES_UDPBLASTER_IPv6NETMASK_4")
                            .Prompt("[3]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the fourth of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesUdpblasterIPv6NETMASK5 = this.Config<Hex>("EXAMPLES_UDPBLASTER_IPv6NETMASK_5")
                            .Prompt("[4]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the fifth of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesUdpblasterIPv6NETMASK6 = this.Config<Hex>("EXAMPLES_UDPBLASTER_IPv6NETMASK_6")
                            .Prompt("[5]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the sixth of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesUdpblasterIPv6NETMASK7 = this.Config<Hex>("EXAMPLES_UDPBLASTER_IPv6NETMASK_7")
                            .Prompt("[6]")
                            .Default(static () => RuleValue.From("0xffff"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the seventh of the 8-values.  The default for\nall eight values is fe00::0.");

                        ExamplesUdpblasterIPv6NETMASK8 = this.Config<Hex>("EXAMPLES_UDPBLASTER_IPv6NETMASK_8")
                            .Prompt("[7]")
                            .Default(static () => RuleValue.From("0xff80"))
                            .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                            .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the eighth of the 8-values.  The default for\nall eight values is fe00::0.");
                    }
                }
            }
        }
    }
}
