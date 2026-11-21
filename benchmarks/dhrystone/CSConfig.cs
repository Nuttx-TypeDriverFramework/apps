using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.Dhrystone;

internal sealed class DhrystoneMenu : Menu
{
    public Config<Tristate> BenchmarkDhrystone { get; private set; } = null!;
    public Config<string> BenchmarkDhrystoneProgname { get; private set; } = null!;
    public Config<int> BenchmarkDhrystoneStacksize { get; private set; } = null!;
    public Config<int> BenchmarkDhrystonePriority { get; private set; } = null!;

    internal DhrystoneMenu()
    {
        BenchmarkDhrystone = this.Config<Tristate>("BENCHMARK_DHRYSTONE")
            .Prompt("dhrystone benchmark")
            .Default(static () => false)
            .Help("Dhrystone is one of the most common benchmark programs\nfor measuring the computing power of processors and is commonly\nused to measure the performance of integer computing on processors.");

        if (Symbols.BenchmarkDhrystone.Raw)
        {
            BenchmarkDhrystoneProgname = this.Config<string>("BENCHMARK_DHRYSTONE_PROGNAME")
                .Prompt("Program Name")
                .Default("dhrystone");

            BenchmarkDhrystoneStacksize = this.Config<int>("BENCHMARK_DHRYSTONE_STACKSIZE")
                .Prompt("utils dhrystone stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            BenchmarkDhrystonePriority = this.Config<int>("BENCHMARK_DHRYSTONE_PRIORITY")
                .Prompt("Task PRIORITY")
                .Default(100);
        }
    }
}
