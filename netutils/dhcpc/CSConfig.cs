using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Dhcpc;

internal sealed class DhcpcMenu : Menu
{
    public Config<bool> NetutilsDhcpc { get; private set; } = null!;
    public Config<string> NetutilsDhcpcHostName { get; private set; } = null!;
    public Config<int> NetutilsDhcpcRecvTimeoutMs { get; private set; } = null!;
    public Config<int> NetutilsDhcpcRetries { get; private set; } = null!;
    public Config<Hex> NetutilsDhcpcBootpFlags { get; private set; } = null!;
    public Config<int> NetutilsDhcpcReleaseRetries { get; private set; } = null!;
    public Config<int> NetutilsDhcpcReleaseTransmissionDelayMs { get; private set; } = null!;
    public Config<bool> NetutilsDhcpcReleaseEnsureTransmission { get; private set; } = null!;
    public Config<bool> NetutilsDhcpcReleaseClearIp { get; private set; } = null!;

    internal DhcpcMenu()
    {
        if (Symbols.NetUdp.Value)
        {
            NetutilsDhcpc = this.Config<bool>("NETUTILS_DHCPC")
                .Prompt("DHCP client")
                .Default(false)
                .Help("Enable support for the DHCP client.");
            if (Symbols.NetutilsDhcpc.Value)
            {
                if (!Symbols.NetUdpNoStack.Value)
                {
                    Symbols.NetBindtodevice.Value = true;
                }
            }
        }

        if (NetutilsDhcpc.Value)
        {
            NetutilsDhcpcHostName = this.Config<string>("NETUTILS_DHCPC_HOST_NAME")
                .Prompt("DHCP client host name")
                .Default("nuttx");

            NetutilsDhcpcRecvTimeoutMs = this.Config<int>("NETUTILS_DHCPC_RECV_TIMEOUT_MS")
                .Prompt("Number of receive timeout in millisecond")
                .Default(3000)
                .Help("This is the timeout value when dhcp client receives response");

            NetutilsDhcpcRetries = this.Config<int>("NETUTILS_DHCPC_RETRIES")
                .Prompt("Number of retries for dhcp client request")
                .Default(3)
                .Help("This setting determines how many times resolver retries request\nuntil failing.");

            NetutilsDhcpcBootpFlags = this.Config<Hex>("NETUTILS_DHCPC_BOOTP_FLAGS")
                .Prompt("Flags of Bootstrap")
                .Default(static () => RuleValue.From("0x0000"), when: static () => !Symbols.NetIpforward.Value)
                .Default(static () => RuleValue.From("0x8000"), when: static () => Symbols.NetIpforward.Value)
                .Help("This setting to set the BOOTP broadcast flags.\nReference RFC1542: Clarifications and Extensions for the\nBootstrap Protocol.\n\nNote: We're not always able to receive unicast traffic before\nbeing fully configured, e.g. with forward enabled. Then we need\nto enable the broadcast flag under these situations.");

            NetutilsDhcpcReleaseRetries = this.Config<int>("NETUTILS_DHCPC_RELEASE_RETRIES")
                .Prompt("DHCP Release send retries")
                .Default(3)
                .Help("Number of times to retry sending DHCPRELEASE message if sendto() fails.\nDefault is 3 attempts.");

            NetutilsDhcpcReleaseTransmissionDelayMs = this.Config<int>("NETUTILS_DHCPC_RELEASE_TRANSMISSION_DELAY_MS")
                .Prompt("DHCP Release transmission delay (milliseconds)")
                .Default(10)
                .Help("Delay in milliseconds used for:\n1. Between DHCPRELEASE retry attempts when sendto() fails\n2. To ensure packet transmission before socket closure (if IP clearing enabled)\nSince UDP is connectionless, this delay gives the network stack\ntime to actually send the packet. Set to 0 to disable delays\n(not recommended). Default is 10ms.");

            NetutilsDhcpcReleaseEnsureTransmission = this.Config<bool>("NETUTILS_DHCPC_RELEASE_ENSURE_TRANSMISSION")
                .Prompt("Ensure DHCP Release message transmission")
                .Default(true)
                .Help("Add a delay after successfully sending DHCPRELEASE message to ensure\nthe packet is actually transmitted before the function returns.\nSince DHCP RELEASE has no ACK response from server, this delay helps\nensure the release message reaches the server before closing the socket.\nUses the same delay value as CONFIG_NETUTILS_DHCPC_RELEASE_TRANSMISSION_DELAY_MS.");

            NetutilsDhcpcReleaseClearIp = this.Config<bool>("NETUTILS_DHCPC_RELEASE_CLEAR_IP")
                .Prompt("Clear IP address after DHCP release")
                .Default(false)
                .Help("Clear all network configuration from the interface after sending\nDHCPRELEASE message. This includes IP address, subnet mask, default\ngateway. RFC 2131 doesn't mandate immediate clearing, so this is\ndisabled by default to maintain connectivity.\nEnable this for scenarios where complete network reset is required.");
        }
    }
}
