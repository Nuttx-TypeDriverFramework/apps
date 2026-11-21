using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.RtTests;

internal sealed class RtTestsMenu : Menu
{
    public Config<Tristate> BenchmarkRttests { get; private set; } = null!;
    public Config<int> BenchmarkRttestsPriority { get; private set; } = null!;
    public Config<int> BenchmarkRttestsStacksize { get; private set; } = null!;

    internal RtTestsMenu()
    {
        if (Symbols.Pipes.Value && Symbols.AllowGplComponents.Value)
        {
            BenchmarkRttests = this.Config<Tristate>("BENCHMARK_RTTESTS")
                .Prompt("RT-Tests")
                .Default(static () => false)
                .Help("Measure the timer jitter");
        }

        if (Symbols.BenchmarkRttests.Raw)
        {
            BenchmarkRttestsPriority = this.Config<int>("BENCHMARK_RTTESTS_PRIORITY")
                .Prompt("RT-Tests task priority")
                .Default(200);

            BenchmarkRttestsStacksize = this.Config<int>("BENCHMARK_RTTESTS_STACKSIZE")
                .Prompt("RT-Tests stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
