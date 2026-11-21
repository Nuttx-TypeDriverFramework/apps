using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Sx127xDemo;

internal sealed class Sx127xDemoMenu : Menu
{
    public Config<Tristate> ExamplesSx127x { get; private set; } = null!;
    public Config<int> ExamplesSx127xRffreq { get; private set; } = null!;
    public Config<int> ExamplesSx127xTxpower { get; private set; } = null!;
    public Config<int> ExamplesSx127xTxdata { get; private set; } = null!;
    public Config<int> ExamplesSx127xTime { get; private set; } = null!;
    public Config<int> ExamplesSx127xInterval { get; private set; } = null!;

    internal Sx127xDemoMenu()
    {
        if (Symbols.LpwanSx127x.Value)
        {
            ExamplesSx127x = this.Config<Tristate>("EXAMPLES_SX127X")
                .Prompt("SX127x example")
                .Default(static () => false);
        }

        if (Symbols.ExamplesSx127x.Raw)
        {
            ExamplesSx127xRffreq = this.Config<int>("EXAMPLES_SX127X_RFFREQ")
                .Prompt("SX127x RF frequency")
                .Default(930000000);

            ExamplesSx127xTxpower = this.Config<int>("EXAMPLES_SX127X_TXPOWER")
                .Prompt("SX127x TX power")
                .Default(14);

            ExamplesSx127xTxdata = this.Config<int>("EXAMPLES_SX127X_TXDATA")
                .Prompt("SX127x TX data length")
                .Default(5);

            ExamplesSx127xTime = this.Config<int>("EXAMPLES_SX127X_TIME")
                .Prompt("SX127x demo time, 0 for infinity")
                .Default(0);

            ExamplesSx127xInterval = this.Config<int>("EXAMPLES_SX127X_INTERVAL")
                .Prompt("SX127x time interval for modem operations")
                .Default(5);
        }
    }
}
