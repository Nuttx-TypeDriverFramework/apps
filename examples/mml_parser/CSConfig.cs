using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.MmlParser;

internal sealed class MmlParserMenu : Menu
{
    public Config<Tristate> ExamplesMmlparser { get; private set; } = null!;

    internal MmlParserMenu()
    {
        ExamplesMmlparser = this.Config<Tristate>("EXAMPLES_MMLPARSER")
            .Prompt("mml_parser example")
            .Default(static () => false)
            .Help("Enable the mml_parser example");
    }
}
