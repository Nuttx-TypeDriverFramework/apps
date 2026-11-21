using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.Cachespeed;

internal sealed class CachespeedMenu : Menu
{
    public Config<Tristate> BenchmarkCachespeed { get; private set; } = null!;
    public Config<string> BenchmarkCachespeedProgname { get; private set; } = null!;
    public Config<int> BenchmarkCachespeedPriority { get; private set; } = null!;
    public Config<int> BenchmarkCachespeedStacksize { get; private set; } = null!;
    public Config<bool> CachespeedMonotonicTime { get; private set; } = null!;

    internal CachespeedMenu()
    {
        if (Symbols.ArchIcache.Value && Symbols.ArchDcache.Value)
        {
            BenchmarkCachespeed = this.Config<Tristate>("BENCHMARK_CACHESPEED")
                .Prompt("CACHE Speed Test")
                .Default(static () => false)
                .Help("Enable a simple CACHE speed test.");
        }

        if (Symbols.BenchmarkCachespeed.Raw)
        {
            BenchmarkCachespeedProgname = this.Config<string>("BENCHMARK_CACHESPEED_PROGNAME")
                .Prompt("Program name")
                .Default("cachespeed")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            BenchmarkCachespeedPriority = this.Config<int>("BENCHMARK_CACHESPEED_PRIORITY")
                .Prompt("CACHE speed test task priority")
                .Default(100);

            BenchmarkCachespeedStacksize = this.Config<int>("BENCHMARK_CACHESPEED_STACKSIZE")
                .Prompt("CACHE speed test stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            CachespeedMonotonicTime = this.Config<bool>("CACHESPEED_MONOTONIC_TIME")
                .Prompt("Using Clock Gettime")
                .Default(false)
                .Help("When you turn on this option, your test loop will go from 10000 -> 1000 times\nPlease consider the following scenario:\n1. By default (PERFTIME) will have a relatively high precision, but this also\n        tends to cause failure in getting values on some smaller bytes, so reducing\n        the precision with this option can make it easier to get data values.\n2. whether to compare data with the content of other tools (using CLOCK\n        GETTIME method), if so, it is recommended to turn on, so as to ensure that\n        the data precision of both consistent.");
        }
    }
}
