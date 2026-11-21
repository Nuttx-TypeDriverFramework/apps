using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Fsutils.Mkfatfs;

internal sealed class MkfatfsMenu : Menu
{
    public Config<bool> FsutilsMkfatfs { get; private set; } = null!;
    public Config<int> MkfatfsBufferAlignment { get; private set; } = null!;

    internal MkfatfsMenu()
    {
        if (Symbols.FsFat.Value && !Symbols.DisablePseudofsOperations.Value)
        {
            FsutilsMkfatfs = this.Config<bool>("FSUTILS_MKFATFS")
                .Prompt("mkfatfs utility")
                .Default(true)
                .Help("Enables support for the mkfatfs utility");
            if (Symbols.FsutilsMkfatfs.Value)
            {
                Symbols.Bch.Value = true;
            }
        }

        if (FsutilsMkfatfs.Value)
        {
            MkfatfsBufferAlignment = this.Config<int>("MKFATFS_BUFFER_ALIGNMENT")
                .Prompt("Buffer alignment")
                .Default(0)
                .Help("Enables alignment of the buffers used by the mkfatfs application\nto N bytes. This may be needed for systems with cache or buffer\nalignment constraints.");
        }
    }
}
