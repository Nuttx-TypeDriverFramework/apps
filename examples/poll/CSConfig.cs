using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Poll;

internal sealed class PollMenu : Menu
{
    public Config<Tristate> ExamplesPoll { get; private set; } = null!;
    public Config<bool> ExamplesPollNomac { get; private set; } = null!;
    public Config<Hex> ExamplesPollIpaddr { get; private set; } = null!;
    public Config<Hex> ExamplesPollDripaddr { get; private set; } = null!;
    public Config<Hex> ExamplesPollNetmask { get; private set; } = null!;

    internal PollMenu()
    {
        if (Symbols.Pipes.Value)
        {
            ExamplesPoll = this.Config<Tristate>("EXAMPLES_POLL")
                .Prompt("Poll example")
                .Default(static () => false)
                .Help("Enable the poll example");
        }

        if (Symbols.ExamplesPoll.Raw)
        {
            ExamplesPollNomac = this.Config<bool>("EXAMPLES_POLL_NOMAC")
                .Prompt("Use Canned MAC Address")
                .Default(false);

            ExamplesPollIpaddr = this.Config<Hex>("EXAMPLES_POLL_IPADDR")
                .Prompt("Target IP address")
                .Default(static () => RuleValue.From("0x0a000002"));

            ExamplesPollDripaddr = this.Config<Hex>("EXAMPLES_POLL_DRIPADDR")
                .Prompt("Default Router IP address (Gateway)")
                .Default(static () => RuleValue.From("0x0a000001"));

            ExamplesPollNetmask = this.Config<Hex>("EXAMPLES_POLL_NETMASK")
                .Prompt("Network Mask")
                .Default(static () => RuleValue.From("0xffffff00"));
        }
    }
}
