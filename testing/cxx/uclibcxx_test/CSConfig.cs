using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Cxx.UclibcxxTest;

internal sealed class UclibcxxTestMenu : Menu
{
    public Config<Tristate> TestingUclibcxxtest { get; private set; } = null!;

    internal UclibcxxTestMenu()
    {
        TestingUclibcxxtest = this.Config<Tristate>("TESTING_UCLIBCXXTEST")
            .Prompt("uclibcxx test")
            .Default(static () => false)
            .Help("Enable the uclibcxxtest");
    }
}
