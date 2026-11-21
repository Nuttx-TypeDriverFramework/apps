using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Mm.Memtester;

internal sealed class MemtesterMenu : Menu
{
    public Config<Tristate> UtilsMemtester { get; private set; } = null!;
    public Config<string> UtilsMemtesterProgname { get; private set; } = null!;
    public Config<int> UtilsMemtesterStacksize { get; private set; } = null!;
    public Config<int> UtilsMemtesterPriority { get; private set; } = null!;
    public Config<bool> UtilsMemtesterNarrow { get; private set; } = null!;

    internal MemtesterMenu()
    {
        UtilsMemtester = this.Config<Tristate>("UTILS_MEMTESTER")
            .Prompt("utils_memtester")
            .Default(static () => false);

        if (Symbols.UtilsMemtester.Raw)
        {
            UtilsMemtesterProgname = this.Config<string>("UTILS_MEMTESTER_PROGNAME")
                .Prompt("Program Name")
                .Default("memtester");

            UtilsMemtesterStacksize = this.Config<int>("UTILS_MEMTESTER_STACKSIZE")
                .Prompt("utils memtester stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            UtilsMemtesterPriority = this.Config<int>("UTILS_MEMTESTER_PRIORITY")
                .Prompt("Task PRIORITY")
                .Default(90);

            UtilsMemtesterNarrow = this.Config<bool>("UTILS_MEMTESTER_NARROW")
                .Prompt("TEST_NARROW")
                .Default(false)
                .Help("Turn on the \"test_8bit_wide_random test_16bit_wide_random\" tests, which\nmay result in unaligned access on some platforms.");
        }
    }
}
