using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.Iozone;

internal sealed class IozoneMenu : Menu
{
    public Config<Tristate> BenchmarkIozone { get; private set; } = null!;
    public Config<string> BenchmarkIozoneProgname { get; private set; } = null!;
    public Config<int> BenchmarkIozonePriority { get; private set; } = null!;
    public Config<int> BenchmarkIozoneStacksize { get; private set; } = null!;
    public Config<string> BenchmarkIozoneVersion { get; private set; } = null!;

    internal IozoneMenu()
    {
        BenchmarkIozone = this.Config<Tristate>("BENCHMARK_IOZONE")
            .Prompt("IOzone, filesystem benchmark tool")
            .Default(static () => false)
            .Help("https://www.iozone.org/");

        if (Symbols.BenchmarkIozone.Raw)
        {
            BenchmarkIozoneProgname = this.Config<string>("BENCHMARK_IOZONE_PROGNAME")
                .Prompt("Program name")
                .Default("iozone");

            BenchmarkIozonePriority = this.Config<int>("BENCHMARK_IOZONE_PRIORITY")
                .Prompt("IOzone task priority")
                .Default(100);

            BenchmarkIozoneStacksize = this.Config<int>("BENCHMARK_IOZONE_STACKSIZE")
                .Prompt("IOzone stack size")
                .Default(8192);

            BenchmarkIozoneVersion = this.Config<string>("BENCHMARK_IOZONE_VERSION")
                .Prompt("iozone version")
                .Default("3_493");
        }
    }
}
