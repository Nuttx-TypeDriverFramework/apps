using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Obd2;

internal sealed class Obd2Menu : Menu
{
    public Config<Tristate> ExamplesObd2 { get; private set; } = null!;

    internal Obd2Menu()
    {
        ExamplesObd2 = this.Config<Tristate>("EXAMPLES_OBD2")
            .Prompt("OBD-II application example")
            .Default(static () => false)
            .Help("Enable the OBD-II application example.");
        if (Symbols.ExamplesObd2.Raw)
        {
            Symbols.CanutilsLibobd2.Value = true;
        }

        if (Symbols.ExamplesObd2.Raw)
        {
        }
    }
}
