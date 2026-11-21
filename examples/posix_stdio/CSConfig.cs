using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.PosixStdio;

internal sealed class PosixStdioMenu : Menu
{
    public Config<bool> ExamplesPosixStdio { get; private set; } = null!;
    public Config<string> ExamplesPosixStdioProgname { get; private set; } = null!;
    public Config<int> ExamplesPosixStdioPriority { get; private set; } = null!;
    public Config<int> ExamplesPosixStdioStacksize { get; private set; } = null!;

    internal PosixStdioMenu()
    {
        ExamplesPosixStdio = this.Config<bool>("EXAMPLES_POSIX_STDIO")
            .Prompt("Posix stdio example")
            .Default(false)
            .Help("Enable POSIX stdio example that shows how to use open(), write() and\nclose() via /dev/console.");

        if (ExamplesPosixStdio.Value)
        {
            ExamplesPosixStdioProgname = this.Config<string>("EXAMPLES_POSIX_STDIO_PROGNAME")
                .Prompt("Program name")
                .Default("posix_stdio");
        }

        if (ExamplesPosixStdio.Value)
        {
            ExamplesPosixStdioPriority = this.Config<int>("EXAMPLES_POSIX_STDIO_PRIORITY")
                .Prompt("POSIX_STDIO priority")
                .Default(100);
        }

        if (ExamplesPosixStdio.Value)
        {
            ExamplesPosixStdioStacksize = this.Config<int>("EXAMPLES_POSIX_STDIO_STACKSIZE")
                .Prompt("POSIX_STDIO stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
