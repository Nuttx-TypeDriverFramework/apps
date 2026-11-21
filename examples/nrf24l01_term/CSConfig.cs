using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Nrf24l01Term;

internal sealed class Nrf24l01TermMenu : Menu
{
    public Config<Tristate> ExamplesNrf24l01term { get; private set; } = null!;

    internal Nrf24l01TermMenu()
    {
        if (Symbols.DriversWireless.Value)
        {
            ExamplesNrf24l01term = this.Config<Tristate>("EXAMPLES_NRF24L01TERM")
                .Prompt("Basic nRF24L01 terminal")
                .Default(static () => false);
        }

        if (Symbols.ExamplesNrf24l01term.Raw)
        {
        }
    }
}
