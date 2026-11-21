using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.SpinlockBench;

internal sealed class SpinlockBenchMenu : Menu
{
    public Config<bool> BenchmarkSpinlock { get; private set; } = null!;
    public Config<string> SpinlockProgname { get; private set; } = null!;
    public Config<int> SpinlockPriority { get; private set; } = null!;
    public Config<int> SpinlockStacksize { get; private set; } = null!;
    public Config<int> SpinlockMultithread { get; private set; } = null!;
    public Config<int> SpinlockIterations { get; private set; } = null!;

    internal SpinlockBenchMenu()
    {
        if (Symbols.BuildFlat.Value)
        {
            BenchmarkSpinlock = this.Config<bool>("BENCHMARK_SPINLOCK", isMenu: true)
                .Prompt("Spinlock Benchmark")
                .Default(false)
                .Help("Enable the Spinlock benchmark application.");
        }

        if (BenchmarkSpinlock.Value)
        {
            SpinlockProgname = this.Config<string>("SPINLOCK_PROGNAME")
                .Prompt("spinlock benchmark")
                .Default("spinlock_bench")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SpinlockPriority = this.Config<int>("SPINLOCK_PRIORITY")
                .Prompt("Spinlock task priority")
                .Default(100);

            SpinlockStacksize = this.Config<int>("SPINLOCK_STACKSIZE")
                .Prompt("Spinlock task stack size")
                .Default(4096);

            SpinlockMultithread = this.Config<int>("SPINLOCK_MULTITHREAD")
                .Prompt("Number of threads")
                .Default(40)
                .Help("Override the default number of threads to be executed.\nThe default value is 40.");

            SpinlockIterations = this.Config<int>("SPINLOCK_ITERATIONS")
                .Prompt("Number of iterations")
                .Default(100)
                .Help("Default number of iterations for the benchmark on each thread.\nThe default value is 100.");
        }
    }
}
