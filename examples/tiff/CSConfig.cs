using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Tiff;

internal sealed class TiffMenu : Menu
{
    public Config<Tristate> ExamplesTiff { get; private set; } = null!;

    internal TiffMenu()
    {
        ExamplesTiff = this.Config<Tristate>("EXAMPLES_TIFF")
            .Prompt("TIFF file generation example")
            .Default(static () => false)
            .Help("Enable the TIFF file generation example");

        if (Symbols.ExamplesTiff.Raw)
        {
        }
    }
}
