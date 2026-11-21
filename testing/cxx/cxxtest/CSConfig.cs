using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Cxx.Cxxtest;

internal sealed class CxxtestMenu : Menu
{
    public Config<Tristate> TestingCxxtest { get; private set; } = null!;

    internal CxxtestMenu()
    {
        if (Symbols.HaveCxx.Value)
        {
            TestingCxxtest = this.Config<Tristate>("TESTING_CXXTEST")
                .Prompt("C++ test program")
                .Default(static () => false)
                .Help("Enable the C++ test program");
        }
    }
}
