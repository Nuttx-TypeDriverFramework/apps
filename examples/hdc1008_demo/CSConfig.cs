using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Hdc1008Demo;

internal sealed class Hdc1008DemoMenu : Menu
{
    public Config<Tristate> ExamplesHdc1008 { get; private set; } = null!;

    internal Hdc1008DemoMenu()
    {
        if (Symbols.SensorsHdc1008.Value)
        {
            ExamplesHdc1008 = this.Config<Tristate>("EXAMPLES_HDC1008")
                .Prompt("HDC1008 driver example")
                .Default(static () => false)
                .Help("Enable the example application");
        }
    }
}
