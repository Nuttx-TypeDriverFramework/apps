using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Telnetd;

internal sealed class TelnetdMenu : Menu
{
    public Config<Tristate> ExamplesTelnetd { get; private set; } = null!;
    public Config<bool> ExamplesTelnetdNomac { get; private set; } = null!;
    public Config<Hex> ExamplesTelnetdIpaddr { get; private set; } = null!;
    public Config<Hex> ExamplesTelnetdDripaddr { get; private set; } = null!;
    public Config<Hex> ExamplesTelnetdNetmask { get; private set; } = null!;
    public Config<int> ExamplesTelnetdDaemonprio { get; private set; } = null!;
    public Config<int> ExamplesTelnetdDaemonstacksize { get; private set; } = null!;
    public Config<int> ExamplesTelnetdClientprio { get; private set; } = null!;
    public Config<int> ExamplesTelnetdClientstacksize { get; private set; } = null!;

    internal TelnetdMenu()
    {
        if (Symbols.NetutilsTelnetd.Value)
        {
            ExamplesTelnetd = this.Config<Tristate>("EXAMPLES_TELNETD")
                .Prompt("Telnet daemon example")
                .Default(static () => false)
                .Help("Enable the Telnet daemon example");
        }

        if (Symbols.ExamplesTelnetd.Raw)
        {
            ExamplesTelnetdNomac = this.Config<bool>("EXAMPLES_TELNETD_NOMAC")
                .Prompt("Use Canned MAC Address")
                .Default(false)
                .Help("If the hardware has no MAC address of its own, define this =y to\nprovide a bogus address for testing.");

            ExamplesTelnetdIpaddr = this.Config<Hex>("EXAMPLES_TELNETD_IPADDR")
                .Prompt("Target IP address")
                .Default(static () => RuleValue.From("0x0a000002"))
                .Help("The target IP address.  Default 10.0.0.2 (0x0a000002)");

            ExamplesTelnetdDripaddr = this.Config<Hex>("EXAMPLES_TELNETD_DRIPADDR")
                .Prompt("Default Router IP address (Gateway)")
                .Default(static () => RuleValue.From("0x0a000001"))
                .Help("The default router address. Default 10.0.0.1 (0x0a000001)");

            ExamplesTelnetdNetmask = this.Config<Hex>("EXAMPLES_TELNETD_NETMASK")
                .Prompt("Network Mask")
                .Default(static () => RuleValue.From("0xffffff00"))
                .Help("The network mask.  Default: 255.255.255.0 (0xffffff00)");

            ExamplesTelnetdDaemonprio = this.Config<int>("EXAMPLES_TELNETD_DAEMONPRIO")
                .Prompt("Telnet daemon priority")
                .Default(100)
                .Help("Priority of the Telnetd server daemon.  Default: 100");

            ExamplesTelnetdDaemonstacksize = this.Config<int>("EXAMPLES_TELNETD_DAEMONSTACKSIZE")
                .Prompt("Telnet daemon stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("Stack size allocated for the Telnet daemon. Default: 2048");

            ExamplesTelnetdClientprio = this.Config<int>("EXAMPLES_TELNETD_CLIENTPRIO")
                .Prompt("Telnet client priority")
                .Default(100)
                .Help("Priority of the Telnet client.  Default: 100");

            ExamplesTelnetdClientstacksize = this.Config<int>("EXAMPLES_TELNETD_CLIENTSTACKSIZE")
                .Prompt("Telnet client stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("Stack size allocated for the Telnet client. Default: 2048");
        }
    }
}
