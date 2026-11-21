using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Unionfs;

internal sealed class UnionfsMenu : Menu
{
    public Config<Tristate> ExamplesUnionfs { get; private set; } = null!;
    public Config<string> ExamplesUnionfsMountpt { get; private set; } = null!;
    public Config<int> ExamplesUnionfsRamdevnoA { get; private set; } = null!;
    public Config<int> ExamplesUnionfsRamdevnoB { get; private set; } = null!;
    public Config<int> ExamplesUnionfsSectorsize { get; private set; } = null!;
    public Config<string> ExamplesUnionfsTmpa { get; private set; } = null!;
    public Config<string> ExamplesUnionfsTmpb { get; private set; } = null!;

    internal UnionfsMenu()
    {
        if (Symbols.FsRomfs.Value && Symbols.FsUnionfs.Value && Symbols.BuildFlat.Value)
        {
            ExamplesUnionfs = this.Config<Tristate>("EXAMPLES_UNIONFS")
                .Prompt("Union file system example")
                .Default(static () => false)
                .Help("Enable the Union File System example");
        }

        if (Symbols.ExamplesUnionfs.Raw)
        {
            ExamplesUnionfsMountpt = this.Config<string>("EXAMPLES_UNIONFS_MOUNTPT")
                .Prompt("Union FS mount point")
                .Default("/mnt/unionfs");

            ExamplesUnionfsRamdevnoA = this.Config<int>("EXAMPLES_UNIONFS_RAMDEVNO_A")
                .Prompt("File system 1 RAM disk device number")
                .Default(1);

            ExamplesUnionfsRamdevnoB = this.Config<int>("EXAMPLES_UNIONFS_RAMDEVNO_B")
                .Prompt("File system 1 RAM disk device number")
                .Default(2);

            ExamplesUnionfsSectorsize = this.Config<int>("EXAMPLES_UNIONFS_SECTORSIZE")
                .Prompt("ROMFS sector size")
                .Default(64);

            ExamplesUnionfsTmpa = this.Config<string>("EXAMPLES_UNIONFS_TMPA")
                .Prompt("File system 1 temporary point")
                .Default("/mnt/a");

            ExamplesUnionfsTmpb = this.Config<string>("EXAMPLES_UNIONFS_TMPB")
                .Prompt("File system 2 temporary point")
                .Default("/mnt/b");
        }
    }
}
