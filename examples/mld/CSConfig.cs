using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Mld;

internal sealed class MldMenu : Menu
{
    public Config<Tristate> ExamplesMld { get; private set; } = null!;
    public Config<string> ExamplesMldProgname { get; private set; } = null!;
    public Config<int> ExamplesMldPriority { get; private set; } = null!;
    public Config<int> ExamplesMldStacksize { get; private set; } = null!;
    public Config<bool> ExamplesMldInit { get; private set; } = null!;
    public Config<Hex> ExamplesMldIpaddr { get; private set; } = null!;
    public Config<Hex> ExamplesMldDripaddr { get; private set; } = null!;
    public Config<bool> ExamplesMldNomac { get; private set; } = null!;
    public Config<Hex> ExamplesMldGrpaddr { get; private set; } = null!;

    internal MldMenu()
    {
        if (Symbols.NetUdp.Value && Symbols.NetMld.Value)
        {
            ExamplesMld = this.Config<Tristate>("EXAMPLES_MLD")
                .Prompt("MLD example")
                .Default(static () => false)
                .Help("Enable the MLD example");
        }

        if (Symbols.ExamplesMld.Raw)
        {
            ExamplesMldProgname = this.Config<string>("EXAMPLES_MLD_PROGNAME")
                .Prompt("Program name")
                .Default("mld")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesMldPriority = this.Config<int>("EXAMPLES_MLD_PRIORITY")
                .Prompt("MLD example task priority")
                .Default(100);

            ExamplesMldStacksize = this.Config<int>("EXAMPLES_MLD_STACKSIZE")
                .Prompt("MLD example stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesMldInit = this.Config<bool>("EXAMPLES_MLD_INIT")
                .Prompt("Initialize network")
                .Default(static () => !Symbols.NshNetinit.Value)
                .Help("Include logic to initialize the network.  This should not be done if\nthe network is already initialized when nettest runs.  This is\nusually the case, for example, when nettest is run as an NSH built-\nin task.");

            if (ExamplesMldInit.Value)
            {
                ExamplesMldIpaddr = this.Config<Hex>("EXAMPLES_MLD_IPADDR")
                    .Prompt("Target Link-Local address")
                    .Default(static () => RuleValue.From("0x00000002"))
                    .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                    .Help("Last 16-bits of the target link-local, unicast in host order.  Given\n\n        CONFIG_EXAMPLES_MLD_IPADDR=0xXXXX\n\nthe full IPv6 link local address will be fe80::00ff:fe00:XXXX (host order)");

                ExamplesMldDripaddr = this.Config<Hex>("EXAMPLES_MLD_DRIPADDR")
                    .Prompt("Default Router IP address (Gateway)")
                    .Default(static () => RuleValue.From("0x00000001"))
                    .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                    .Help("Last 16-bits of the default link-local, unicast in host order.  Given\n\n        CONFIG_EXAMPLES_MLD_DRIPADDR=0xXXXX\n\nthe full IPv6 link local address will be fe80::00ff:fe00:XXXX (host order)");

                ExamplesMldNomac = this.Config<bool>("EXAMPLES_MLD_NOMAC")
                    .Prompt("Use Canned MAC Address")
                    .Default(false);
            }

            ExamplesMldGrpaddr = this.Config<Hex>("EXAMPLES_MLD_GRPADDR")
                .Prompt("Group address")
                .Default(static () => RuleValue.From("0xE0000181"))
                .Range(static () => RuleValue.From("0x0"), static () => RuleValue.From("0xffff"))
                .Help("Last 16-bits of the group link-local, multicast address in host order.  Given\n\n        CONFIG_EXAMPLES_MLD_GRPADDR=0xXXXX\n\nthe full IPv6 link local address will be ff02::0000:0000:XXXX (host order)");
        }
    }
}
