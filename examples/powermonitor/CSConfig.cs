using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Powermonitor;

internal sealed class PowermonitorMenu : Menu
{
    public Config<Tristate> ExamplesPowermonitor { get; private set; } = null!;

    internal PowermonitorMenu()
    {
        if (Symbols.SensorsLtc4151.Value)
        {
            ExamplesPowermonitor = this.Config<Tristate>("EXAMPLES_POWERMONITOR")
                .Prompt("LTC4151 powermonitor example")
                .Default(static () => false);
        }

        if (Symbols.ExamplesPowermonitor.Raw)
        {
        }
    }
}
