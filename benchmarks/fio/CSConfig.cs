using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.Fio;

internal sealed class FioMenu : Menu
{
    public Config<Tristate> BenchmarkFio { get; private set; } = null!;
    public Config<int> BenchmarkFioPriority { get; private set; } = null!;
    public Config<int> BenchmarkFioStacksize { get; private set; } = null!;

    internal FioMenu()
    {
        if (Symbols.LibcElf.Value && Symbols.LibcDlfcn.Value)
        {
            BenchmarkFio = this.Config<Tristate>("BENCHMARK_FIO")
                .Prompt("Flexible I/O Tester")
                .Default(static () => false)
                .Help("https://github.com/axboe/fio Fio spawns a number of threads or processes\ndoing a particular type of I/O action as specified by the user.");
        }

        if (Symbols.BenchmarkFio.Raw)
        {
            BenchmarkFioPriority = this.Config<int>("BENCHMARK_FIO_PRIORITY")
                .Prompt("fio task priority")
                .Default(100);

            BenchmarkFioStacksize = this.Config<int>("BENCHMARK_FIO_STACKSIZE")
                .Prompt("fio stack size")
                .Default(65536);
        }
    }
}
