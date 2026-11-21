using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Null;

internal sealed class NullMenu : Menu
{
    public Config<Tristate> ExamplesNull { get; private set; } = null!;

    internal NullMenu()
    {
        ExamplesNull = this.Config<Tristate>("EXAMPLES_NULL")
            .Prompt("NULL example")
            .Default(static () => false)
            .Help("Enable the NULL example");

        if (Symbols.ExamplesNull.Raw)
        {
        }
    }
}
