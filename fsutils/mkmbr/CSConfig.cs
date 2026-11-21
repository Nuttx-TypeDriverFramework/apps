using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Fsutils.Mkmbr;

internal sealed class MkmbrMenu : Menu
{
    public Config<bool> FsutilsMkmbr { get; private set; } = null!;

    internal MkmbrMenu()
    {
        FsutilsMkmbr = this.Config<bool>("FSUTILS_MKMBR")
            .Prompt("mkmbr utility")
            .Default(false)
            .Help("Enables support for the mkmbr utility");
        if (Symbols.FsutilsMkmbr.Value)
        {
            Symbols.Bch.Value = true;
        }
    }
}
