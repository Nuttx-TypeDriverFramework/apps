using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.Tinymembench;

internal sealed class TinymembenchMenu : Menu
{
    public Config<Tristate> BenchmarkTinyMembench { get; private set; } = null!;
    public Config<int> BenchmarkTinyMembenchPriority { get; private set; } = null!;
    public Config<int> BenchmarkTinyMembenchStacksize { get; private set; } = null!;

    internal TinymembenchMenu()
    {
        BenchmarkTinyMembench = this.Config<Tristate>("BENCHMARK_TINY_MEMBENCH")
            .Prompt("TinyMemBench")
            .Default(static () => false)
            .Help("Measure the memory bandwidth and latency");

        if (Symbols.BenchmarkTinyMembench.Raw)
        {
            BenchmarkTinyMembenchPriority = this.Config<int>("BENCHMARK_TINY_MEMBENCH_PRIORITY")
                .Prompt("TinyMemBench task priority")
                .Default(100);

            BenchmarkTinyMembenchStacksize = this.Config<int>("BENCHMARK_TINY_MEMBENCH_STACKSIZE")
                .Prompt("TinyMemBench stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
