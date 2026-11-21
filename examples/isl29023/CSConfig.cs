using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Isl29023;

internal sealed class Isl29023Menu : Menu
{
    public Config<Tristate> ExamplesIsl29023 { get; private set; } = null!;

    internal Isl29023Menu()
    {
        if (Symbols.SensorsIsl29023.Value)
        {
            ExamplesIsl29023 = this.Config<Tristate>("EXAMPLES_ISL29023")
                .Prompt("ISL29023 driver example")
                .Default(static () => false)
                .Help("Enable the example application");
        }
    }
}
