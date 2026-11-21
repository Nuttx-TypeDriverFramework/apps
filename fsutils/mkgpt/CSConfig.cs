using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Fsutils.Mkgpt;

internal sealed class MkgptMenu : Menu
{
    public Config<bool> FsutilsMkgpt { get; private set; } = null!;

    internal MkgptMenu()
    {
        FsutilsMkgpt = this.Config<bool>("FSUTILS_MKGPT")
            .Prompt("mkgpt utility")
            .Default(false)
            .Help("Enables support for the mkgpt utility");
        if (Symbols.FsutilsMkgpt.Value)
        {
            Symbols.Bch.Value = true;
            Symbols.DevUrandom.Value = true;
        }
    }
}
