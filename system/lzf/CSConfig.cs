using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Lzf;

internal sealed class LzfMenu : Menu
{
    public Config<Tristate> SystemLzf { get; private set; } = null!;
    public Config<int> SystemLzfBlog { get; private set; } = null!;
    public Config<string> SystemLzfProgname { get; private set; } = null!;
    public Config<int> SystemLzfPriority { get; private set; } = null!;
    public Config<int> SystemLzfStacksize { get; private set; } = null!;

    internal LzfMenu()
    {
        if (Symbols.LibcLzf.Value)
        {
            SystemLzf = this.Config<Tristate>("SYSTEM_LZF")
                .Prompt("LZF compression tool")
                .Default(static () => false)
                .Help("Enable the LZF compression tool");
        }

        if (Symbols.SystemLzf.Raw)
        {
            SystemLzfBlog = this.Config<int>("SYSTEM_LZF_BLOG")
                .Prompt("Log2 of block size")
                .Default(10)
                .Range(static () => RuleValue.From("9"), static () => RuleValue.From("12"))
                .Help("This example uses two buffers of size a little more than\n(1 << CONFIG_SYSTEM_LZF_BLOG) to compress and decompress data in\nchunks. Slightly better compression should be obtainable with larger\nchunks.\n\nNOTE:  This is a static memory allocation and will take add a little\nmore than 2 * (1 << CONFIG_SYSTEM_LZF_BLOG) bytes to the size of the\n.bss section used by the program.\n\nNOTE:  This represents a maximum blocksize.  The use may select a\nsmaller blocksize using the 'lzf -b' option.");

            SystemLzfProgname = this.Config<string>("SYSTEM_LZF_PROGNAME")
                .Prompt("Program name")
                .Default("lzf")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SystemLzfPriority = this.Config<int>("SYSTEM_LZF_PRIORITY")
                .Prompt("LZF tool task priority")
                .Default(100);

            SystemLzfStacksize = this.Config<int>("SYSTEM_LZF_STACKSIZE")
                .Prompt("LZF tool stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
