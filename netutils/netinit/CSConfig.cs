using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Netinit;

internal sealed class NetinitMenu : Menu
{
    public enum MacAddressSelection { Uidmac, Swmac, Macaddr }
    public Config<bool> NetutilsNetinit { get; private set; } = null!;
    public Config<bool> NetinitNetlocal { get; private set; } = null!;
    public Config<bool> NetinitThread { get; private set; } = null!;
    public Config<bool> NetinitMonitor { get; private set; } = null!;
    public Config<int> NetinitSigno { get; private set; } = null!;
    public Config<int> NetinitRetrymsec { get; private set; } = null!;
    public Config<int> NetinitThreadStacksize { get; private set; } = null!;
    public Config<int> NetinitThreadPriority { get; private set; } = null!;
    public Config<int> NetinitRetryMountpath { get; private set; } = null!;
    public Config<bool> NetinitDebug { get; private set; } = null!;
    public NetinitIpAddressConfigurationMenu IpAddressConfiguration { get; private set; } = null!;
    public Config<bool> NetinitDns { get; private set; } = null!;
    public Config<Hex> NetinitDnsipaddr { get; private set; } = null!;
    public Config<bool> NetinitNomac { get; private set; } = null!;
    public Choice<MacAddressSelection> SelectedMacAddressSelection { get; private set; } = null!;
    public Config<Hex> NetinitMacaddr1 { get; private set; } = null!;
    public Config<Hex> NetinitMacaddr2 { get; private set; } = null!;
    public NetinitWapiConfigurationMenu WapiConfiguration { get; private set; } = null!;

    internal NetinitMenu()
    {
        if (Symbols.Net.Value)
        {
            NetutilsNetinit = this.Config<bool>("NETUTILS_NETINIT", isMenu: true)
                .Prompt("Network initialization")
                .Default(false)
                .Help("This option enables/disables all support for common network initialization.");
            if (Symbols.NetutilsNetinit.Value)
            {
                Symbols.NetutilsNetlib.Value = true;
            }
        }

        if (NetutilsNetinit.Value)
        {
            NetinitNetlocal = this.Config<bool>("NETINIT_NETLOCAL")
                .Prompt("Local network initialization")
                .Default(false)
                .Help("If this option is selected, then this logic will only initialize the local\nattributes of the network:  The MAC address if needed and any IP\naddresses as needed.  More importantly, it will not do the following:\n\n- It will not bring the network up.  That can be done later with the\n  an ifup() call.\n- It will not associate any wireless devices to an access point.\n- It will not attempt to obtain an IP address if DHCPC is selected.\n  This may be done later from the apps/system/dhcpc 'renew' command.\n- It will not start the NTPC daemon.  This may be done later from\n  the with the apps/system/ntpc 'ntpcstart' command.\n\nThis option permits you to divide the network configuration into two\nparts:  The local configuration of the network device and the dynamic\nconfiguration of the device in the network.  This may be important in\nan environment when, for example, you need to manually scan for\navailable access points and associate the wireless driver with an\naccess point.");

            if (!Symbols.DisablePthread.Value && !NetinitNetlocal.Value)
            {
                NetinitThread = this.Config<bool>("NETINIT_THREAD")
                    .Prompt("Network initialization thread")
                    .Default(false)
                    .Help("NuttX is brought up through a series of sequential initialization\nsteps.  This includes networking. If the network is available on\nreset, then there is really no issue.  Negotiating the link will\ntake only a second or so and the delay to application startup is\nnormally acceptable.\n\nBut if there is no network connected, then the start-up delay can\nbe very long depending upon things like the particular PHY, driver\ntimeout delay times and number of retries.  A failed negotiation\ncan potentially take a very long time, perhaps as much as a\nminute... Long enough that you might think that the board would\nnever come up!\n\nOne solution is enabled by this option.  If NETINIT_THREAD\nis selected, the network bring-up will occur in parallel with\nthe application on a separate thread.  In this case, the application\nwill start immediately with the network becoming available some time\nlater (if at all).  This thread will terminate once it successfully\ninitializes the network.\n\nNOTES:  If no network is connected, the network bring-up will fail\nand the network initialization thread will simply exit.  There are\nno retries and no mechanism to know if the network initialization\nwas successful.  Furthermore, there is currently no support for\ndetecting loss of network connection.  Lots of things to do!");
            }

            if (NetinitThread.Value)
            {
                if (Symbols.ArchPhyInterrupt.Value && Symbols.NetdevPhyIoctl.Value && Symbols.NetUdp.Value)
                {
                    NetinitMonitor = this.Config<bool>("NETINIT_MONITOR")
                        .Prompt("Monitor link state")
                        .Default(false)
                        .Help("By default the net initialization thread will bring-up the network\nthen exit, freeing all of the resources that it required.  This is a\ngood behavior for systems with limited memory.\n\nIf this option is selected, however, then the network initialization\nthread will persist forever; it will monitor the network status.  In\nthe event that the network goes down (for example, if a cable is\nremoved), then the thread will monitor the link status and\nattempt to bring the network back up.  In this case the resources\nrequired for network initialization are never released.");
                }

                if (NetinitMonitor.Value)
                {
                    NetinitSigno = this.Config<int>("NETINIT_SIGNO")
                        .Prompt("Notification signal number")
                        .Default(32)
                        .Help("The network monitor logic will receive signals when there is any\nchange in the link status.  This setting may be used to customize\nthat signal number in order to avoid conflicts.");

                    NetinitRetrymsec = this.Config<int>("NETINIT_RETRYMSEC")
                        .Prompt("Network bring-up retry period (msec)")
                        .Default(2000)
                        .Help("When the network is down, the initialization thread will periodically\ntry to bring the network up.  This can be a time consuming operation\nso is done only periodically with that period specified by this\nselection in milliseconds.");
                }

                NetinitThreadStacksize = this.Config<int>("NETINIT_THREAD_STACKSIZE")
                    .Prompt("Network initialization thread stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);

                NetinitThreadPriority = this.Config<int>("NETINIT_THREAD_PRIORITY")
                    .Prompt("Network initialization thread priority")
                    .Default(80)
                    .Help("This should be set to a priority lower than most tasks.  The network\nPHY polling is CPU intensive and can interfere with the usability of\nof threads competing for CPU bandwidth.");

                NetinitRetryMountpath = this.Config<int>("NETINIT_RETRY_MOUNTPATH")
                    .Prompt("Network initialization retry mount path count")
                    .Default(0)
                    .Help("This should be set if the filesystem get mounted after netinit got started.\nThe netinit thread will check for the mount path before continuing.");
            }

            if (Symbols.DebugFeatures.Value)
            {
                NetinitDebug = this.Config<bool>("NETINIT_DEBUG")
                    .Prompt("Network init debug")
                    .Default(false)
                    .Help("Normally debug output is controlled by DEBUG_NET.  However, that\nwill generate a LOT of debug output, especially if CONFIG_DEBUG_INFO is\nalso selected.  This option is intended to force verbose debug\noutput from the network initialization logic even if CONFIG_DEBUG_NET\nor CONFIG_DEBUG_INFO are not selected.  This allows for focused, unit-\nlevel debug of the network initialization logic.");
            }

            if (Symbols.NetEthernet.Raw | !Symbols.Net6Lowpan.Raw)
            {
                IpAddressConfiguration = this.Add(new NetinitIpAddressConfigurationMenu());
            }

            if (Symbols.NetdbDnsclient.Value)
            {
                NetinitDns = this.Config<bool>("NETINIT_DNS")
                    .Prompt("Use DNS")
                    .Default(false)
                    .Help("Configure to use a DNS.");
            }

            if (NetinitDns.Value)
            {
                NetinitDnsipaddr = this.Config<Hex>("NETINIT_DNSIPADDR")
                    .Prompt("DNS IP address")
                    .Default(static () => RuleValue.From("0xa0000001"))
                    .Help("Configure the DNS address.  This is a 32-bit integer value in host\norder.  So, as an example, 0xa0000001 would be 10.0.0.1.");
            }

            NetinitNomac = this.Config<bool>("NETINIT_NOMAC")
                .Prompt("Hardware has no MAC address")
                .Default(false)
                .Help("Set if your Ethernet hardware has no built-in MAC address.\nIf set, a bogus MAC will be assigned.");

            if (NetinitNomac.Value)
            {
                SelectedMacAddressSelection = this.Choice<MacAddressSelection>(choice =>
                {
                    choice.Prompt("MAC address selection");
                    choice.Default(MacAddressSelection.Swmac);
                    choice.Help("If the hardware as no MAC address, then this logic must assign an\naddress to the hardware before it brings the network up.  This\nchoice allows you select the source of that MAC address.");

                    if (Symbols.BoardctlUniqueid.Value)
                    {
                        choice.Option(MacAddressSelection.Uidmac, "NETINIT_UIDMAC", "Board Unique ID")
                            .Help("Assign a MAC address based on the board unique ID.\nCONFIG_BOARDCTL_UNIQUEID_SIZE must be at least 6 bytes for\nEthernet, 8 bytes for 6LOWPAN.");
                    }

                    choice.Option(MacAddressSelection.Swmac, "NETINIT_SWMAC", "Fixed address")
                        .Help("With this choice, you can assign a fixed MAC address determined by\na NuttX configuration option.");

                    if (Symbols.BoardctlMacaddr.Value)
                    {
                        choice.Option(MacAddressSelection.Macaddr, "NETINIT_MACADDR", "Device MAC address")
                            .Help("With this choice, you can assign a fixed MAC address in the file\ndevice.info (DEVICE_INFO_PATH) defined by user.");
                    }
                });

                if ((RuleValue)(SelectedMacAddressSelection.Is(MacAddressSelection.Swmac)) & (Symbols.NetEthernet.Raw | Symbols.Net6Lowpan.Raw))
                {
                    NetinitMacaddr1 = this.Config<Hex>("NETINIT_MACADDR_1")
                        .Prompt("Fixed MAC address (bytes 0-3)")
                        .Default(static () => RuleValue.From("0xdeadbeef"))
                        .Help("If the hardware has no built-in MAC address and if the NETINIT_SWMAC\noption is selected, then the fixed, software-assigned MAC address\nMAC address must provided with this selection.  This setting provides\nthe least significant 4 bytes of the 6-8 byte MAC address.");
                }

                if ((RuleValue)(SelectedMacAddressSelection.Is(MacAddressSelection.Swmac)) & (Symbols.NetEthernet.Raw | Symbols.Net6Lowpan.Raw))
                {
                    NetinitMacaddr2 = this.Config<Hex>("NETINIT_MACADDR_2")
                        .Prompt("Fixed MAC address (bytes 4-5/7)")
                        .Default(static () => RuleValue.From("0x00e0"), when: static () => Symbols.NetEthernet.Value)
                        .Default(static () => RuleValue.From("0x00fade00"), when: static () => (RuleValue)(!Symbols.NetEthernet.Value) & Symbols.Net6Lowpan.Raw)
                        .Help("If the hardware has no built-in MAC address and if the NETINIT_SWMAC\noption is selected, then the fixed, software-assigned MAC address\nMAC address must provided with this selection.  This setting provides\nthe least significant 2-4 bytes of the 6-8 byte MAC address.");
                }
            }

            if (Symbols.Net.Raw & Symbols.WirelessWapi.Raw)
            {
                WapiConfiguration = this.Add(new NetinitWapiConfigurationMenu());
            }
        }
    }
}

internal sealed class NetinitIpAddressConfigurationMenu : Menu
{
    public Config<bool> NetinitDhcpc { get; private set; } = null!;
    public Config<Hex> NetinitIpaddr { get; private set; } = null!;
    public Config<Hex> NetinitDripaddr { get; private set; } = null!;
    public Config<Hex> NetinitNetmask { get; private set; } = null!;
    public Config<Hex> NetinitIPv6ADDR1 { get; private set; } = null!;
    public Config<Hex> NetinitIPv6ADDR2 { get; private set; } = null!;
    public Config<Hex> NetinitIPv6ADDR3 { get; private set; } = null!;
    public Config<Hex> NetinitIPv6ADDR4 { get; private set; } = null!;
    public Config<Hex> NetinitIPv6ADDR5 { get; private set; } = null!;
    public Config<Hex> NetinitIPv6ADDR6 { get; private set; } = null!;
    public Config<Hex> NetinitIPv6ADDR7 { get; private set; } = null!;
    public Config<Hex> NetinitIPv6ADDR8 { get; private set; } = null!;
    public Config<Hex> NetinitDRIPv6ADDR1 { get; private set; } = null!;
    public Config<Hex> NetinitDRIPv6ADDR2 { get; private set; } = null!;
    public Config<Hex> NetinitDRIPv6ADDR3 { get; private set; } = null!;
    public Config<Hex> NetinitDRIPv6ADDR4 { get; private set; } = null!;
    public Config<Hex> NetinitDRIPv6ADDR5 { get; private set; } = null!;
    public Config<Hex> NetinitDRIPv6ADDR6 { get; private set; } = null!;
    public Config<Hex> NetinitDRIPv6ADDR7 { get; private set; } = null!;
    public Config<Hex> NetinitDRIPv6ADDR8 { get; private set; } = null!;
    public Config<Hex> NetinitIPv6NETMASK1 { get; private set; } = null!;
    public Config<Hex> NetinitIPv6NETMASK2 { get; private set; } = null!;
    public Config<Hex> NetinitIPv6NETMASK3 { get; private set; } = null!;
    public Config<Hex> NetinitIPv6NETMASK4 { get; private set; } = null!;
    public Config<Hex> NetinitIPv6NETMASK5 { get; private set; } = null!;
    public Config<Hex> NetinitIPv6NETMASK6 { get; private set; } = null!;
    public Config<Hex> NetinitIPv6NETMASK7 { get; private set; } = null!;
    public Config<Hex> NetinitIPv6NETMASK8 { get; private set; } = null!;

    internal NetinitIpAddressConfigurationMenu() : base("IP Address Configuration")
    {
        if (Symbols.NetutilsDhcpc.Value)
        {
            NetinitDhcpc = this.Config<bool>("NETINIT_DHCPC")
                .Prompt("Use DHCP to get IP address")
                .Default(false)
                .Help("Obtain the IP address via DHCP.\n\nPer RFC2131 (p. 9), the DHCP client must be prepared to receive DHCP\nmessages of up to 576 bytes (excluding Ethernet, IP, or UDP headers and FCS).");
        }

        if (Symbols.NetIpv4.Value)
        {
            this.Comment("IPv4 Addresses");

            if (!NetinitDhcpc.Value)
            {
                NetinitIpaddr = this.Config<Hex>("NETINIT_IPADDR")
                    .Prompt("Target IPv4 address")
                    .Default(static () => RuleValue.From("0x0a000002"))
                    .Help("If NETINIT_DHCPC is NOT set, then the static IP address must be provided.\nThis is a 32-bit integer value in host order.  So, as an example,\n0x0a000002 would be 10.0.0.2.");
            }

            NetinitDripaddr = this.Config<Hex>("NETINIT_DRIPADDR")
                .Prompt("Router IPv4 address")
                .Default(static () => RuleValue.From("0x0a000001"))
                .Help("Default router IP address (aka, Gateway).  This is a 32-bit integer\nvalue in host order.  So, as an example, 0x0a000001 would be 10.0.0.1.");

            NetinitNetmask = this.Config<Hex>("NETINIT_NETMASK")
                .Prompt("IPv4 Network mask")
                .Default(static () => RuleValue.From("0xffffff00"))
                .Help("Network mask.  This is a 32-bit integer value in host order.  So, as\nan example, 0xffffff00 would be 255.255.255.0.");
        }

        if (Symbols.NetIpv6.Value && !Symbols.NetIcmpv6Autoconf.Value)
        {
            this.Comment("Target IPv6 address");

            NetinitIPv6ADDR1 = this.Config<Hex>("NETINIT_IPv6ADDR_1")
                .Prompt("[0]")
                .Default(static () => RuleValue.From("0xfc00"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("If NET_ICMPv6_AUTOCONF is NOT set, then the static IP address must be\nprovided. This is a 16-bit integer value in host order.  Each of the\neight values forming the full IP address must be specified\nindividually.  This is the first of the 8-values.  The default for\nall eight values is fc00::2.");

            NetinitIPv6ADDR2 = this.Config<Hex>("NETINIT_IPv6ADDR_2")
                .Prompt("[1]")
                .Default(static () => RuleValue.From("0x0000"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("If NET_ICMPv6_AUTOCONF is NOT set, then the static IP address must be\nprovided. This is a 16-bit integer value in host order.  Each of the\neight values forming the full IP address must be specified\nindividually.  This is the second of the 8-values.  The default for\nall eight values is fc00::2.");

            NetinitIPv6ADDR3 = this.Config<Hex>("NETINIT_IPv6ADDR_3")
                .Prompt("[2]")
                .Default(static () => RuleValue.From("0x0000"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("If NET_ICMPv6_AUTOCONF is NOT set, then the static IP address must be\nprovided. This is a 16-bit integer value in host order.  Each of the\neight values forming the full IP address must be specified\nindividually.  This is the third of the 8-values.  The default for\nall eight values is fc00::2.");

            NetinitIPv6ADDR4 = this.Config<Hex>("NETINIT_IPv6ADDR_4")
                .Prompt("[3]")
                .Default(static () => RuleValue.From("0x0000"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("If NET_ICMPv6_AUTOCONF is NOT set, then the static IP address must be\nprovided. This is a 16-bit integer value in host order.  Each of the\neight values forming the full IP address must be specified\nindividually.  This is the fourth of the 8-values.  The default for\nall eight values is fc00::2.");

            NetinitIPv6ADDR5 = this.Config<Hex>("NETINIT_IPv6ADDR_5")
                .Prompt("[4]")
                .Default(static () => RuleValue.From("0x0000"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("If NET_ICMPv6_AUTOCONF is NOT set, then the static IP address must be\nprovided. This is a 16-bit integer value in host order.  Each of the\neight values forming the full IP address must be specified\nindividually.  This is the fifth of the 8-values.  The default for\nall eight values is fc00::2.");

            NetinitIPv6ADDR6 = this.Config<Hex>("NETINIT_IPv6ADDR_6")
                .Prompt("[5]")
                .Default(static () => RuleValue.From("0x0000"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("If NET_ICMPv6_AUTOCONF is NOT set, then the static IP address must be\nprovided. This is a 16-bit integer value in host order.  Each of the\neight values forming the full IP address must be specified\nindividually.  This is the sixth of the 8-values.  The default for\nall eight values is fc00::2.");

            NetinitIPv6ADDR7 = this.Config<Hex>("NETINIT_IPv6ADDR_7")
                .Prompt("[6]")
                .Default(static () => RuleValue.From("0x0000"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("If NET_ICMPv6_AUTOCONF is NOT set, then the static IP address must be\nprovided. This is a 16-bit integer value in host order.  Each of the\neight values forming the full IP address must be specified\nindividually.  This is the seventh of the 8-values.  The default for\nall eight values is fc00::2.");

            NetinitIPv6ADDR8 = this.Config<Hex>("NETINIT_IPv6ADDR_8")
                .Prompt("[7]")
                .Default(static () => RuleValue.From("0x0002"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("If NET_ICMPv6_AUTOCONF is NOT set, then the static IP address must be\nprovided. This is a 16-bit integer value in host order.  Each of the\neight values forming the full IP address must be specified\nindividually.  This is the last of the 8-values.  The default for\nall eight values is fc00::2.");

            this.Comment("Router IPv6 address");

            NetinitDRIPv6ADDR1 = this.Config<Hex>("NETINIT_DRIPv6ADDR_1")
                .Prompt("[0]")
                .Default(static () => RuleValue.From("0xfc00"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the first of the\n8-values.  The default for all eight values is fc00::1.");

            NetinitDRIPv6ADDR2 = this.Config<Hex>("NETINIT_DRIPv6ADDR_2")
                .Prompt("[1]")
                .Default(static () => RuleValue.From("0x0000"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the second of the\n8-values.  The default for all eight values is fc00::1.");

            NetinitDRIPv6ADDR3 = this.Config<Hex>("NETINIT_DRIPv6ADDR_3")
                .Prompt("[2]")
                .Default(static () => RuleValue.From("0x0000"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the third of the\n8-values.  The default for all eight values is fc00::1.");

            NetinitDRIPv6ADDR4 = this.Config<Hex>("NETINIT_DRIPv6ADDR_4")
                .Prompt("[3]")
                .Default(static () => RuleValue.From("0x0000"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the fourth of the\n8-values.  The default for all eight values is fc00::1.");

            NetinitDRIPv6ADDR5 = this.Config<Hex>("NETINIT_DRIPv6ADDR_5")
                .Prompt("[4]")
                .Default(static () => RuleValue.From("0x0000"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the fifth of the\n8-values.  The default for all eight values is fc00::1.");

            NetinitDRIPv6ADDR6 = this.Config<Hex>("NETINIT_DRIPv6ADDR_6")
                .Prompt("[5]")
                .Default(static () => RuleValue.From("0x0000"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the sixth of the\n8-values.  The default for all eight values is fc00::1.");

            NetinitDRIPv6ADDR7 = this.Config<Hex>("NETINIT_DRIPv6ADDR_7")
                .Prompt("[6]")
                .Default(static () => RuleValue.From("0x0000"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the seventh of the\n8-values.  The default for all eight values is fc00::1.");

            NetinitDRIPv6ADDR8 = this.Config<Hex>("NETINIT_DRIPv6ADDR_8")
                .Prompt("[7]")
                .Default(static () => RuleValue.From("0x0001"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("Default router IP address (aka, Gateway).  This is a 16-bit integer\nvalue in host order.  Each of the eight values forming the full IP\naddress must be specified individually.  This is the last of the\n8-values.  The default for all eight values is fc00::1.");

            this.Comment("IPv6 Network mask");

            NetinitIPv6NETMASK1 = this.Config<Hex>("NETINIT_IPv6NETMASK_1")
                .Prompt("[0]")
                .Default(static () => RuleValue.From("0xffff"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the first of the 8-values.  The default for\nall eight values is fe00::0.");

            NetinitIPv6NETMASK2 = this.Config<Hex>("NETINIT_IPv6NETMASK_2")
                .Prompt("[1]")
                .Default(static () => RuleValue.From("0xffff"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the second of the 8-values.  The default for\nall eight values is fe00::0.");

            NetinitIPv6NETMASK3 = this.Config<Hex>("NETINIT_IPv6NETMASK_3")
                .Prompt("[2]")
                .Default(static () => RuleValue.From("0xffff"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the third of the 8-values.  The default for\nall eight values is fe00::0.");

            NetinitIPv6NETMASK4 = this.Config<Hex>("NETINIT_IPv6NETMASK_4")
                .Prompt("[3]")
                .Default(static () => RuleValue.From("0xffff"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the fourth of the 8-values.  The default for\nall eight values is fe00::0.");

            NetinitIPv6NETMASK5 = this.Config<Hex>("NETINIT_IPv6NETMASK_5")
                .Prompt("[4]")
                .Default(static () => RuleValue.From("0xffff"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the fifth of the 8-values.  The default for\nall eight values is fe00::0.");

            NetinitIPv6NETMASK6 = this.Config<Hex>("NETINIT_IPv6NETMASK_6")
                .Prompt("[5]")
                .Default(static () => RuleValue.From("0xffff"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the sixth of the 8-values.  The default for\nall eight values is fe00::0.");

            NetinitIPv6NETMASK7 = this.Config<Hex>("NETINIT_IPv6NETMASK_7")
                .Prompt("[6]")
                .Default(static () => RuleValue.From("0xffff"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the seventh of the 8-values.  The default for\nall eight values is fe00::0.");

            NetinitIPv6NETMASK8 = this.Config<Hex>("NETINIT_IPv6NETMASK_8")
                .Prompt("[7]")
                .Default(static () => RuleValue.From("0x0000"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("Network mask.  This is a 16-bit integer value in host order.  Each\nof the eight values forming the full IP address must be specified\nindividually.  This is the eighth of the 8-values.  The default for\nall eight values is fe00::0.");
        }
    }
}

internal sealed class NetinitWapiConfigurationMenu : Menu
{
    public enum SelectTheWiFiOperationMode { Auto, Adhoc, Infra, Master, Repeat, Monitor, Mesh }
    public enum SelectTheWpaVersion { Disabled, Wpa, Wpa2, WpaWpa2 }
    public enum SelectTheCipherMode { None, Wep40, Tkip, Ccmp, Wep104, AesCmac }
    public enum SelectTheCryptoAlgorithm { None, Wep, Tkip, Ccmp, Igtk, Pmk, Gcmp, Sms4, Krk, Gcmp256, Ccmp256, Gmac128, Gmac256, Cmac256 }
    public Config<int> NetinitWapiStamode { get; private set; } = null!;
    public Choice<SelectTheWiFiOperationMode> SelectedSelectTheWiFiOperationMode { get; private set; } = null!;
    public Config<Hex> NetinitWapiAuthwpa { get; private set; } = null!;
    public Choice<SelectTheWpaVersion> SelectedSelectTheWpaVersion { get; private set; } = null!;
    public Config<Hex> NetinitWapiCiphermode { get; private set; } = null!;
    public Choice<SelectTheCipherMode> SelectedSelectTheCipherMode { get; private set; } = null!;
    public Config<int> NetinitWapiAlg { get; private set; } = null!;
    public Choice<SelectTheCryptoAlgorithm> SelectedSelectTheCryptoAlgorithm { get; private set; } = null!;
    public Config<string> NetinitWapiSsid { get; private set; } = null!;
    public Config<string> NetinitWapiPassphrase { get; private set; } = null!;

    internal NetinitWapiConfigurationMenu() : base("WAPI Configuration")
    {
        NetinitWapiStamode = this.Config<int>("NETINIT_WAPI_STAMODE")
            .Default(0, when: static () => Symbols.NetinitWapiStamodeAuto.Value)
            .Default(1, when: static () => Symbols.NetinitWapiStamodeAdhoc.Value)
            .Default(2, when: static () => Symbols.NetinitWapiStamodeInfra.Value)
            .Default(3, when: static () => Symbols.NetinitWapiStamodeMaster.Value)
            .Default(4, when: static () => Symbols.NetinitWapiStamodeRepeat.Value)
            .Default(5, when: static () => Symbols.NetinitWapiStamodeMonitor.Value)
            .Default(6, when: static () => Symbols.NetinitWapiStamodeMesh.Value);

        SelectedSelectTheWiFiOperationMode = this.Choice<SelectTheWiFiOperationMode>(choice =>
        {
            choice.Prompt("Select the WiFi Operation Mode");
            choice.Default(SelectTheWiFiOperationMode.Infra);
            choice.Help("Mode of operation.  See the IW_MODE_* definitions in\ninclude/nuttx/wireless/wireless.  The default value corresponds to\nIW_MODE_INFRA");

            choice.Option(SelectTheWiFiOperationMode.Auto, "NETINIT_WAPI_STAMODE_AUTO", "Auto");

            choice.Option(SelectTheWiFiOperationMode.Adhoc, "NETINIT_WAPI_STAMODE_ADHOC", "Adhoc");

            choice.Option(SelectTheWiFiOperationMode.Infra, "NETINIT_WAPI_STAMODE_INFRA", "Infra");

            choice.Option(SelectTheWiFiOperationMode.Master, "NETINIT_WAPI_STAMODE_MASTER", "Master");

            choice.Option(SelectTheWiFiOperationMode.Repeat, "NETINIT_WAPI_STAMODE_REPEAT", "Repeater");

            choice.Option(SelectTheWiFiOperationMode.Monitor, "NETINIT_WAPI_STAMODE_MONITOR", "Monitor");

            choice.Option(SelectTheWiFiOperationMode.Mesh, "NETINIT_WAPI_STAMODE_MESH", "Mesh");
        });

        NetinitWapiAuthwpa = this.Config<Hex>("NETINIT_WAPI_AUTHWPA")
            .Default(static () => RuleValue.From("0x00000001"), when: static () => Symbols.NetinitWapiAuthwpaDisabled.Value)
            .Default(static () => RuleValue.From("0x00000002"), when: static () => Symbols.NetinitWapiAuthwpaWpa.Value)
            .Default(static () => RuleValue.From("0x00000004"), when: static () => Symbols.NetinitWapiAuthwpaWpa2.Value)
            .Default(static () => RuleValue.From("0x00000006"), when: static () => Symbols.NetinitWapiAuthwpaWpaWpa2.Value);

        SelectedSelectTheWpaVersion = this.Choice<SelectTheWpaVersion>(choice =>
        {
            choice.Prompt("Select the WPA Version");
            choice.Default(SelectTheWpaVersion.Wpa2);
            choice.Help("IW_AUTH_WPA_VERSION values.  See the IW_AUTH_WPA_VERSION_* definitions\nin include/nuttx/wireless/wireless.  The default value corresponds to\nIW_AUTH_WPA_VERSION_WPA2.  NOTE that this is a bit-encoded field.  The\nonly valid values are 0x00000001, 0x00000002, and 0x00000004");

            choice.Option(SelectTheWpaVersion.Disabled, "NETINIT_WAPI_AUTHWPA_DISABLED", "Disabled");

            choice.Option(SelectTheWpaVersion.Wpa, "NETINIT_WAPI_AUTHWPA_WPA", "WPA Only");

            choice.Option(SelectTheWpaVersion.Wpa2, "NETINIT_WAPI_AUTHWPA_WPA2", "WPA2 Only");

            choice.Option(SelectTheWpaVersion.WpaWpa2, "NETINIT_WAPI_AUTHWPA_WPA_WPA2", "WPA or WPA2");
        });

        NetinitWapiCiphermode = this.Config<Hex>("NETINIT_WAPI_CIPHERMODE")
            .Default(static () => RuleValue.From("0x00000001"), when: static () => Symbols.NetinitWapiCiphermodeNone.Value)
            .Default(static () => RuleValue.From("0x00000002"), when: static () => Symbols.NetinitWapiCiphermodeWep40.Value)
            .Default(static () => RuleValue.From("0x00000004"), when: static () => Symbols.NetinitWapiCiphermodeTkip.Value)
            .Default(static () => RuleValue.From("0x00000008"), when: static () => Symbols.NetinitWapiCiphermodeCcmp.Value)
            .Default(static () => RuleValue.From("0x00000010"), when: static () => Symbols.NetinitWapiCiphermodeWep104.Value)
            .Default(static () => RuleValue.From("0x00000020"), when: static () => Symbols.NetinitWapiCiphermodeAesCmac.Value);

        SelectedSelectTheCipherMode = this.Choice<SelectTheCipherMode>(choice =>
        {
            choice.Prompt("Select the Cipher Mode");
            choice.Default(SelectTheCipherMode.Ccmp);
            choice.Help("IW_AUTH_PAIRWISE_CIPHER and IW_AUTH_GROUP_CIPHER values. See the\nIW_AUTH_CIPHER_* definitions in include/nuttx/wireless/wireless.\nThe default value corresponds to IW_AUTH_CIPHER_CCMP.  NOTE that\nthis is a bit-encoded field.  The only valid values are 0x00000001,\n0x00000002,0x00000004, ... 0x00000010");

            choice.Option(SelectTheCipherMode.None, "NETINIT_WAPI_CIPHERMODE_NONE", "None");

            choice.Option(SelectTheCipherMode.Wep40, "NETINIT_WAPI_CIPHERMODE_WEP40", "WEP40");

            choice.Option(SelectTheCipherMode.Tkip, "NETINIT_WAPI_CIPHERMODE_TKIP", "TKIP");

            choice.Option(SelectTheCipherMode.Ccmp, "NETINIT_WAPI_CIPHERMODE_CCMP", "CCMP");

            choice.Option(SelectTheCipherMode.Wep104, "NETINIT_WAPI_CIPHERMODE_WEP104", "WEP104");

            choice.Option(SelectTheCipherMode.AesCmac, "NETINIT_WAPI_CIPHERMODE_AES_CMAC", "AES-CMAC");
        });

        NetinitWapiAlg = this.Config<int>("NETINIT_WAPI_ALG")
            .Default(0, when: static () => Symbols.NetinitWapiAlgNone.Value)
            .Default(1, when: static () => Symbols.NetinitWapiAlgWep.Value)
            .Default(2, when: static () => Symbols.NetinitWapiAlgTkip.Value)
            .Default(3, when: static () => Symbols.NetinitWapiAlgCcmp.Value)
            .Default(4, when: static () => Symbols.NetinitWapiAlgIgtk.Value)
            .Default(5, when: static () => Symbols.NetinitWapiAlgPmk.Value)
            .Default(6, when: static () => Symbols.NetinitWapiAlgGcmp.Value)
            .Default(7, when: static () => Symbols.NetinitWapiAlgSms4.Value)
            .Default(8, when: static () => Symbols.NetinitWapiAlgKrk.Value)
            .Default(9, when: static () => Symbols.NetinitWapiAlgGcmp256.Value)
            .Default(10, when: static () => Symbols.NetinitWapiAlgCcmp256.Value)
            .Default(11, when: static () => Symbols.NetinitWapiAlgGmac128.Value)
            .Default(12, when: static () => Symbols.NetinitWapiAlgGmac256.Value)
            .Default(13, when: static () => Symbols.NetinitWapiAlgCmac256.Value);

        SelectedSelectTheCryptoAlgorithm = this.Choice<SelectTheCryptoAlgorithm>(choice =>
        {
            choice.Prompt("Select the Crypto Algorithm");
            choice.Default(SelectTheCryptoAlgorithm.Ccmp);
            choice.Help("Algorithm.  See enum wpa_alg_e in apps/include/wireless/wapi.h.  The\ndefault corresponds to WPA_ALG_CCMP.");

            choice.Option(SelectTheCryptoAlgorithm.None, "NETINIT_WAPI_ALG_NONE", "None");

            choice.Option(SelectTheCryptoAlgorithm.Wep, "NETINIT_WAPI_ALG_WEP", "WEP");

            choice.Option(SelectTheCryptoAlgorithm.Tkip, "NETINIT_WAPI_ALG_TKIP", "TKIP");

            choice.Option(SelectTheCryptoAlgorithm.Ccmp, "NETINIT_WAPI_ALG_CCMP", "CCMP");

            choice.Option(SelectTheCryptoAlgorithm.Igtk, "NETINIT_WAPI_ALG_IGTK", "IGTK");

            choice.Option(SelectTheCryptoAlgorithm.Pmk, "NETINIT_WAPI_ALG_PMK", "PMK");

            choice.Option(SelectTheCryptoAlgorithm.Gcmp, "NETINIT_WAPI_ALG_GCMP", "GCMP");

            choice.Option(SelectTheCryptoAlgorithm.Sms4, "NETINIT_WAPI_ALG_SMS4", "SMS4");

            choice.Option(SelectTheCryptoAlgorithm.Krk, "NETINIT_WAPI_ALG_KRK", "KRK");

            choice.Option(SelectTheCryptoAlgorithm.Gcmp256, "NETINIT_WAPI_ALG_GCMP_256", "GCMP-256");

            choice.Option(SelectTheCryptoAlgorithm.Ccmp256, "NETINIT_WAPI_ALG_CCMP_256", "CCMP-256");

            choice.Option(SelectTheCryptoAlgorithm.Gmac128, "NETINIT_WAPI_ALG_GMAC_128", "GMAC-128");

            choice.Option(SelectTheCryptoAlgorithm.Gmac256, "NETINIT_WAPI_ALG_GMAC_256", "GMAC-256");

            choice.Option(SelectTheCryptoAlgorithm.Cmac256, "NETINIT_WAPI_ALG_CMAC_256", "CMAC-256");
        });

        NetinitWapiSsid = this.Config<string>("NETINIT_WAPI_SSID")
            .Prompt("SSID")
            .Default("");

        NetinitWapiPassphrase = this.Config<string>("NETINIT_WAPI_PASSPHRASE")
            .Prompt("Passprhase")
            .Default("");
    }
}
