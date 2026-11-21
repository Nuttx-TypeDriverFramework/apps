using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.TacleBench;

internal sealed class TacleBenchMenu : Menu
{
    public Config<Tristate> BenchmarkTaclebench { get; private set; } = null!;
    public Config<int> BenchmarkTaclebenchPriority { get; private set; } = null!;
    public Config<int> BenchmarkTaclebenchStacksize { get; private set; } = null!;

    internal TacleBenchMenu()
    {
        BenchmarkTaclebench = this.Config<Tristate>("BENCHMARK_TACLEBENCH")
            .Prompt("TacleBench")
            .Default(static () => false)
            .Help("A real-time benchmark from WCET'16.");

        if (Symbols.BenchmarkTaclebench.Raw)
        {
            BenchmarkTaclebenchPriority = this.Config<int>("BENCHMARK_TACLEBENCH_PRIORITY")
                .Prompt("TacleBench task priority")
                .Default(100);

            BenchmarkTaclebenchStacksize = this.Config<int>("BENCHMARK_TACLEBENCH_STACKSIZE")
                .Prompt("TacleBench stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
