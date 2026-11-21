using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Relays;

internal sealed class RelaysMenu : Menu
{
    public Config<Tristate> ExamplesRelays { get; private set; } = null!;
    public Config<int> ExamplesRelaysNrelays { get; private set; } = null!;

    internal RelaysMenu()
    {
        if (Symbols.NetutilsJson.Raw)
        {
            ExamplesRelays = this.Config<Tristate>("EXAMPLES_RELAYS")
                .Prompt("wget JSON Example")
                .Default(static () => false)
                .Help("Enable the wget JSON example");
        }

        if (Symbols.ExamplesRelays.Raw)
        {
            if (Symbols.ArchRelays.Raw)
            {
                ExamplesRelaysNrelays = this.Config<int>("EXAMPLES_RELAYS_NRELAYS")
                    .Prompt("Number of Relays")
                    .Default(2);
            }
        }
    }
}
