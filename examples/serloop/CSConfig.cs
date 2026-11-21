using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Serloop;

internal sealed class SerloopMenu : Menu
{
    public Config<Tristate> ExamplesSerloop { get; private set; } = null!;

    internal SerloopMenu()
    {
        ExamplesSerloop = this.Config<Tristate>("EXAMPLES_SERLOOP")
            .Prompt("Serial loopback example")
            .Default(static () => false)
            .Help("Enable the serial loopback example");

        if (Symbols.ExamplesSerloop.Raw)
        {
        }
    }
}
