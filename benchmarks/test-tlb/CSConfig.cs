using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.TestTlb;

internal sealed class TestTlbMenu : Menu
{
    public Config<Tristate> BenchmarkTesttlb { get; private set; } = null!;
    public Config<int> BenchmarkTesttlbPriority { get; private set; } = null!;
    public Config<int> BenchmarkTesttlbStacksize { get; private set; } = null!;

    internal TestTlbMenu()
    {
        if (Symbols.AllowGplComponents.Value)
        {
            BenchmarkTesttlb = this.Config<Tristate>("BENCHMARK_TESTTLB")
                .Prompt("Memory Latency profiling")
                .Default(static () => false)
                .Help("Measure the memory latency");
        }

        if (Symbols.BenchmarkTesttlb.Raw)
        {
            BenchmarkTesttlbPriority = this.Config<int>("BENCHMARK_TESTTLB_PRIORITY")
                .Prompt("TestTLB task priority")
                .Default(100);

            BenchmarkTesttlbStacksize = this.Config<int>("BENCHMARK_TESTTLB_STACKSIZE")
                .Prompt("TestTLB stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
