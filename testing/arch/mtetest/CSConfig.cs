using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Arch.Mtetest;

internal sealed class MtetestMenu : Menu
{
    public Config<Tristate> TestingMte { get; private set; } = null!;
    public Config<int> TestingMtePriority { get; private set; } = null!;

    internal MtetestMenu()
    {
        if (Symbols.Arm64Mte.Value)
        {
            TestingMte = this.Config<Tristate>("TESTING_MTE")
                .Prompt("MTE instruction set test")
                .Default(static () => false)
                .Help("Enable MTE instruction set test");
        }

        if (Symbols.TestingMte.Raw)
        {
            TestingMtePriority = this.Config<int>("TESTING_MTE_PRIORITY")
                .Prompt("Task priority")
                .Default(101);
        }
    }
}
