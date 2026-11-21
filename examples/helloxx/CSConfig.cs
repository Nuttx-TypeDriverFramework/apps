using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Helloxx;

internal sealed class HelloxxMenu : Menu
{
    public Config<Tristate> ExamplesHelloxx { get; private set; } = null!;

    internal HelloxxMenu()
    {
        if (Symbols.HaveCxx.Value)
        {
            ExamplesHelloxx = this.Config<Tristate>("EXAMPLES_HELLOXX")
                .Prompt("\"Hello, World!\" C++ example")
                .Default(static () => false)
                .Help("Enable the \\\"Hello, World!\\\" C++ example");
        }
    }
}
