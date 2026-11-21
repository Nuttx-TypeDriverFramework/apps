using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Cctype;

internal sealed class CctypeMenu : Menu
{
    public Config<Tristate> ExamplesCctype { get; private set; } = null!;

    internal CctypeMenu()
    {
        ExamplesCctype = this.Config<Tristate>("EXAMPLES_CCTYPE")
            .Prompt("Verify C++ cctype operations")
            .Default(static () => false)
            .Help("Enable the a simple test to verify C++ cctype operations.");
    }
}
