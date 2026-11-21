using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.SdBench;

internal sealed class SdBenchMenu : Menu
{
    public Config<Tristate> BenchmarkSdBench { get; private set; } = null!;
    public Config<string> BenchmarkSdBenchProgname { get; private set; } = null!;
    public Config<int> BenchmarkSdBenchPriority { get; private set; } = null!;
    public Config<int> BenchmarkSdBenchStacksize { get; private set; } = null!;
    public Config<string> BenchmarkSdBenchDevice { get; private set; } = null!;
    public Config<int> TestingSdMemAlignBytes { get; private set; } = null!;

    internal SdBenchMenu()
    {
        if (Symbols.AllowBsdComponents.Value)
        {
            BenchmarkSdBench = this.Config<Tristate>("BENCHMARK_SD_BENCH")
                .Prompt("SD benchmark program")
                .Default(static () => false)
                .Help("SD benchmark application based on https://github.com/PX4/PX4-Autopilot/blob/main/src/systemcmds/sd_bench/sd_bench.cpp");
        }

        if (Symbols.BenchmarkSdBench.Raw)
        {
            BenchmarkSdBenchProgname = this.Config<string>("BENCHMARK_SD_BENCH_PROGNAME")
                .Prompt("Program name")
                .Default("sdbench")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            BenchmarkSdBenchPriority = this.Config<int>("BENCHMARK_SD_BENCH_PRIORITY")
                .Prompt("SD bench task priority")
                .Default(100);

            BenchmarkSdBenchStacksize = this.Config<int>("BENCHMARK_SD_BENCH_STACKSIZE")
                .Prompt("SD bench stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            BenchmarkSdBenchDevice = this.Config<string>("BENCHMARK_SD_BENCH_DEVICE")
                .Prompt("SD / MMC mount point")
                .Default("/mnt");

            TestingSdMemAlignBytes = this.Config<int>("TESTING_SD_MEM_ALIGN_BYTES")
                .Prompt("Allocated memory alignment")
                .Help("Specifies the memory alignment (bytes) used for allocated buffers, when enabled with the -a argument.")
                .Default(512);
        }
    }
}
