using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Fsutils.Mksmartfs;

internal sealed class MksmartfsMenu : Menu
{
    public Config<bool> FsutilsMksmartfs { get; private set; } = null!;

    internal MksmartfsMenu()
    {
        if (Symbols.FsSmartfs.Value && !Symbols.DisablePseudofsOperations.Value)
        {
            FsutilsMksmartfs = this.Config<bool>("FSUTILS_MKSMARTFS")
                .Prompt("mksmartfs utility")
                .Default(true)
                .Help("Enables support for the mksmartfs utility");
            if (Symbols.FsutilsMksmartfs.Value)
            {
                Symbols.Bch.Value = true;
            }
        }
    }
}
