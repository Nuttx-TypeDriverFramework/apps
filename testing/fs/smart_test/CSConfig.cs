using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Fs.SmartTest;

internal sealed class SmartTestMenu : Menu
{
    public Config<Tristate> TestingSmartTest { get; private set; } = null!;

    internal SmartTestMenu()
    {
        TestingSmartTest = this.Config<Tristate>("TESTING_SMART_TEST")
            .Prompt("SMART filesystem test tool")
            .Default(static () => false)
            .Help("Performs a file-based test on a SMART (or any) filesystem. Validates\nseek, append and seek-with-write operations.");

        if (Symbols.TestingSmartTest.Raw)
        {
        }
    }
}
