using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Cxx.Cxxsize;

internal sealed class CxxsizeMenu : Menu
{
    public Config<Tristate> TestingCxxsize { get; private set; } = null!;

    internal CxxsizeMenu()
    {
        if (Symbols.HaveCxx.Value)
        {
            TestingCxxsize = this.Config<Tristate>("TESTING_CXXSIZE")
                .Prompt("Test c++ code size program")
                .Default(static () => false);
        }
    }
}
