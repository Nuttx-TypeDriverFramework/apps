using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Libc.OpenMemstream;

internal sealed class OpenMemstreamMenu : Menu
{
    public Config<Tristate> TestingOpenMemstream { get; private set; } = null!;

    internal OpenMemstreamMenu()
    {
        TestingOpenMemstream = this.Config<Tristate>("TESTING_OPEN_MEMSTREAM")
            .Prompt("open_memstream test tool")
            .Default(static () => false)
            .Help("Performs a basic operations with open_memstream call.");

        if (Symbols.TestingOpenMemstream.Raw)
        {
        }
    }
}
