using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Json;

internal sealed class JsonMenu : Menu
{
    public Config<Tristate> ExamplesJson { get; private set; } = null!;

    internal JsonMenu()
    {
        if (Symbols.NetutilsCjson.Raw | Symbols.NetutilsJson.Raw)
        {
            ExamplesJson = this.Config<Tristate>("EXAMPLES_JSON")
                .Prompt("JSON example")
                .Default(static () => false)
                .Help("An example for the netutils/json library.");
        }

        if (Symbols.ExamplesJson.Raw)
        {
        }
    }
}
