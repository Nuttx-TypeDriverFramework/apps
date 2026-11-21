using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Libc.Fopencookie;

internal sealed class FopencookieMenu : Menu
{
    public Config<Tristate> TestingFopencookieTest { get; private set; } = null!;

    internal FopencookieMenu()
    {
        TestingFopencookieTest = this.Config<Tristate>("TESTING_FOPENCOOKIE_TEST")
            .Prompt("Fopencookie test tool")
            .Default(static () => false)
            .Help("Performs a basic operations with fopencookie call.");

        if (Symbols.TestingFopencookieTest.Raw)
        {
        }
    }
}
