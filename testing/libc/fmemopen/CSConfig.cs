using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Libc.Fmemopen;

internal sealed class FmemopenMenu : Menu
{
    public Config<Tristate> TestingFmemopenTest { get; private set; } = null!;

    internal FmemopenMenu()
    {
        TestingFmemopenTest = this.Config<Tristate>("TESTING_FMEMOPEN_TEST")
            .Prompt("Fmemopen test tool")
            .Default(static () => false)
            .Help("Performs a basic operations with fmemopen call.");

        if (Symbols.TestingFmemopenTest.Raw)
        {
        }
    }
}
