using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.Osperf;

internal sealed class OsperfMenu : Menu
{
    public Config<Tristate> BenchmarkOsperf { get; private set; } = null!;
    public Config<int> BenchmarkOsperfPriority { get; private set; } = null!;
    public Config<int> BenchmarkOsperfStacksize { get; private set; } = null!;

    internal OsperfMenu()
    {
        if (Symbols.Pipes.Value)
        {
            if (Symbols.SchedHpwork.Value)
            {
                BenchmarkOsperf = this.Config<Tristate>("BENCHMARK_OSPERF")
                    .Prompt("System performance profiling")
                    .Default(static () => false)
                    .Help("Measure the performance of core system functions, such as thread\nswitching and the time required for semaphore execution");
            }
        }

        if (Symbols.BenchmarkOsperf.Raw)
        {
            BenchmarkOsperfPriority = this.Config<int>("BENCHMARK_OSPERF_PRIORITY")
                .Prompt("OS profiling task priority")
                .Default(100);

            BenchmarkOsperfStacksize = this.Config<int>("BENCHMARK_OSPERF_STACKSIZE")
                .Prompt("OS profiling stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
