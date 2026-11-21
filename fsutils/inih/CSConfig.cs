using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Fsutils.Inih;

internal sealed class InihMenu : Menu
{
    public Config<bool> FsutilsInih { get; private set; } = null!;
    public Config<bool> InihMultiLineEntries { get; private set; } = null!;
    public Config<bool> InihUseMalloc { get; private set; } = null!;
    public Config<int> InihInitialAlloc { get; private set; } = null!;
    public Config<int> InihMaxLine { get; private set; } = null!;

    internal InihMenu()
    {
        FsutilsInih = this.Config<bool>("FSUTILS_INIH", isMenu: true)
            .Prompt("inih ini file parser")
            .Default(false)
            .Help("inih (INI Not Invented Here) is a simple .INI file parser written in C.\nhttps://github.com/benhoyt/inih\n\nLibrary is licensed under the New BSD license. See LICENSE.txt file in\nthe downloaded code for license details");

        if (FsutilsInih.Value)
        {
            InihMultiLineEntries = this.Config<bool>("INIH_MULTI_LINE_ENTRIES")
                .Prompt("Enable multiline entries")
                .Default(false)
                .Help("This makes inih to support multi-line entries in the style of Python's\nConfigParser.");

            InihUseMalloc = this.Config<bool>("INIH_USE_MALLOC")
                .Prompt("Enable use of malloc()")
                .Default(false)
                .Help("If you enable this, inih will be using malloc() and realloc() to\nallocate needed memory for line-by-line file parsing.\n\nIf you disable this, inih will be using only stack allocated memory\nfor parsing file.");

            if (InihUseMalloc.Value)
            {
                InihInitialAlloc = this.Config<int>("INIH_INITIAL_ALLOC")
                    .Prompt("Initial allocation size")
                    .Default(128)
                    .Help("inih will allocate this amount of memory and will double it when\nline is bigger than currently allocated memory.");
            }

            InihMaxLine = this.Config<int>("INIH_MAX_LINE")
                .Prompt("Maximum line size")
                .Default(80)
                .Range(static () => RuleValue.From("4"), static () => RuleValue.From("4096"))
                .Help("Maximum size of a single line. It doesn't matter if you have malloc()\nenabled or not, you can't exceed this value.");
        }
    }
}
