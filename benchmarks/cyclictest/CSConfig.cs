using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.Cyclictest;

internal sealed class CyclictestMenu : Menu
{
    public Config<bool> BenchmarkCyclictest { get; private set; } = null!;
    public Config<string> BenchmarkCyclictestProgname { get; private set; } = null!;
    public Config<int> BenchmarkCyclictestPriority { get; private set; } = null!;
    public Config<int> BenchmarkCyclictestStacksize { get; private set; } = null!;

    internal CyclictestMenu()
    {
        BenchmarkCyclictest = this.Config<bool>("BENCHMARK_CYCLICTEST", isMenu: true)
            .Prompt("Cyclictest")
            .Default(false)
            .Help("Enable the cyclictest application.");

        if (BenchmarkCyclictest.Value)
        {
            BenchmarkCyclictestProgname = this.Config<string>("BENCHMARK_CYCLICTEST_PROGNAME")
                .Prompt("Cyclictest App Name")
                .Default("cyclictest")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            BenchmarkCyclictestPriority = this.Config<int>("BENCHMARK_CYCLICTEST_PRIORITY")
                .Prompt("Cyclictest task priority")
                .Default(100);

            BenchmarkCyclictestStacksize = this.Config<int>("BENCHMARK_CYCLICTEST_STACKSIZE")
                .Prompt("Cyclictest task stack size")
                .Default(4096);
        }
    }
}
