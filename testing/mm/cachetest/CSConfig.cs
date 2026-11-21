using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Mm.Cachetest;

internal sealed class CachetestMenu : Menu
{
    public Config<Tristate> TestingCachetest { get; private set; } = null!;
    public Config<string> TestingCachetestProgname { get; private set; } = null!;
    public Config<int> TestingCachetestPriority { get; private set; } = null!;
    public Config<int> TestingCachetestStacksize { get; private set; } = null!;

    internal CachetestMenu()
    {
        TestingCachetest = this.Config<Tristate>("TESTING_CACHETEST")
            .Prompt("Cache Test")
            .Default(static () => false)
            .Help("Enable a simple Cache test.");

        if (Symbols.TestingCachetest.Raw)
        {
            TestingCachetestProgname = this.Config<string>("TESTING_CACHETEST_PROGNAME")
                .Prompt("Program name")
                .Default("cachetest")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            TestingCachetestPriority = this.Config<int>("TESTING_CACHETEST_PRIORITY")
                .Prompt("Cache test task priority")
                .Default(100);

            TestingCachetestStacksize = this.Config<int>("TESTING_CACHETEST_STACKSIZE")
                .Prompt("Cache test stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
