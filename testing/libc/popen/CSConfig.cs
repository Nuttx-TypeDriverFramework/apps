using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Libc.Popen;

internal sealed class PopenMenu : Menu
{
    public Config<Tristate> TestingPopen { get; private set; } = null!;

    internal PopenMenu()
    {
        if (Symbols.SystemPopen.Value)
        {
            TestingPopen = this.Config<Tristate>("TESTING_POPEN")
                .Prompt("popen()/dpopen() test")
                .Default(static () => false)
                .Help("Test popen()/pclose() and dpopen()/dpclose() in both shell\nand no-shell modes. The test binary doubles as its own\npopen/dpopen target via --echo.");
        }

        if (Symbols.TestingPopen.Raw)
        {
        }
    }
}
