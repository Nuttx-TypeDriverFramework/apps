using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Ipforward;

internal sealed class IpforwardMenu : Menu
{
    public enum L3Protocol { Tcp, ICMPv6 }
    public Config<Tristate> ExamplesIpforward { get; private set; } = null!;
    public Choice<L3Protocol> SelectedL3Protocol { get; private set; } = null!;
    public Config<string> ExamplesIpforwardProgname { get; private set; } = null!;
    public Config<int> ExamplesIpforwardPriority { get; private set; } = null!;
    public Config<int> ExamplesIpforwardStacksize { get; private set; } = null!;

    internal IpforwardMenu()
    {
        if (Symbols.NetTun.Value && (Symbols.NetTcp.Value || Symbols.NetIcmpv6.Value))
        {
            ExamplesIpforward = this.Config<Tristate>("EXAMPLES_IPFORWARD")
                .Prompt("IP forwarding example")
                .Default(static () => false)
                .Help("Enable the IP forwarding example");
        }

        if (Symbols.ExamplesIpforward.Raw)
        {
            SelectedL3Protocol = this.Choice<L3Protocol>(choice =>
            {
                choice.Prompt("L3 protocol");
                choice.Default(L3Protocol.Tcp, when: static () => Symbols.NetTcp.Value);
                choice.Default(L3Protocol.ICMPv6, when: static () => !Symbols.NetTcp.Value);

                if (Symbols.NetTcp.Value)
                {
                    choice.Option(L3Protocol.Tcp, "EXAMPLES_IPFORWARD_TCP", "TCP");
                }

                if (Symbols.NetIcmpv6.Value)
                {
                    choice.Option(L3Protocol.ICMPv6, "EXAMPLES_IPFORWARD_ICMPv6", "ICMPv6");
                }
            });

            ExamplesIpforwardProgname = this.Config<string>("EXAMPLES_IPFORWARD_PROGNAME")
                .Prompt("IP forwarding rogram name")
                .Default("ipfwd")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesIpforwardPriority = this.Config<int>("EXAMPLES_IPFORWARD_PRIORITY")
                .Prompt("IP forwarding task priority")
                .Default(100);

            ExamplesIpforwardStacksize = this.Config<int>("EXAMPLES_IPFORWARD_STACKSIZE")
                .Prompt("IP forwarding stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
