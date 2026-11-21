using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.WamrModule;

internal sealed class WamrModuleMenu : Menu
{
    public Config<Tristate> ExamplesWamrModule { get; private set; } = null!;

    internal WamrModuleMenu()
    {
        ExamplesWamrModule = this.Config<Tristate>("EXAMPLES_WAMR_MODULE")
            .Prompt("WAMR module example")
            .Default(static () => false)
            .Help("This example demonstrates how to register a external module\ninto WAMR runtime.");
    }
}
