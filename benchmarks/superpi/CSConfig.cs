using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.Superpi;

internal sealed class SuperpiMenu : Menu
{
    public Config<Tristate> BenchmarkSuperpi { get; private set; } = null!;
    public Config<string> BenchmarkSuperpiProgname { get; private set; } = null!;
    public Config<int> BenchmarkSuperpiStacksize { get; private set; } = null!;
    public Config<int> BenchmarkSuperpiPriority { get; private set; } = null!;

    internal SuperpiMenu()
    {
        BenchmarkSuperpi = this.Config<Tristate>("BENCHMARK_SUPERPI")
            .Prompt("SuperPI test")
            .Default(static () => false);

        if (Symbols.BenchmarkSuperpi.Raw)
        {
            BenchmarkSuperpiProgname = this.Config<string>("BENCHMARK_SUPERPI_PROGNAME")
                .Prompt("Program Name")
                .Default("pi_css5");

            BenchmarkSuperpiStacksize = this.Config<int>("BENCHMARK_SUPERPI_STACKSIZE")
                .Prompt("SuperPI stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            BenchmarkSuperpiPriority = this.Config<int>("BENCHMARK_SUPERPI_PRIORITY")
                .Prompt("Task PRIORITY")
                .Default(100)
                .Help("The higher the priority value, the lower the priority.");
        }
    }
}
