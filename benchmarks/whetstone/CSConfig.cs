using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.Whetstone;

internal sealed class WhetstoneMenu : Menu
{
    public Config<Tristate> BenchmarkWhetstone { get; private set; } = null!;
    public Config<string> BenchmarkWhetstoneProgname { get; private set; } = null!;
    public Config<int> BenchmarkWhetstonePriority { get; private set; } = null!;
    public Config<int> BenchmarkWhetstoneStacksize { get; private set; } = null!;

    internal WhetstoneMenu()
    {
        if (Symbols.AllowCustomPermissiveComponents.Value)
        {
            BenchmarkWhetstone = this.Config<Tristate>("BENCHMARK_WHETSTONE")
                .Prompt("Double Precision Benchmark")
                .Default(static () => false)
                .Help("Enable a Whetstone test.\n\nThis benchmark is based on the C converted version from\nhttps://www.netlib.org/benchmark/whetstone.c which has a\ncustom permissive license requiring attribution.");
        }

        if (Symbols.BenchmarkWhetstone.Raw)
        {
            BenchmarkWhetstoneProgname = this.Config<string>("BENCHMARK_WHETSTONE_PROGNAME")
                .Prompt("Program name")
                .Default("whetstone")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            BenchmarkWhetstonePriority = this.Config<int>("BENCHMARK_WHETSTONE_PRIORITY")
                .Prompt("Whetstone test task priority")
                .Default(100);

            BenchmarkWhetstoneStacksize = this.Config<int>("BENCHMARK_WHETSTONE_STACKSIZE")
                .Prompt("Whetstone test stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
