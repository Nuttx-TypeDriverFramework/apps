using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.Ramspeed;

internal sealed class RamspeedMenu : Menu
{
    public Config<Tristate> BenchmarkRamspeed { get; private set; } = null!;
    public Config<string> BenchmarkRamspeedProgname { get; private set; } = null!;
    public Config<int> BenchmarkRamspeedPriority { get; private set; } = null!;
    public Config<int> BenchmarkRamspeedStacksize { get; private set; } = null!;

    internal RamspeedMenu()
    {
        if (Symbols.LibcFloatingpoint.Value)
        {
            BenchmarkRamspeed = this.Config<Tristate>("BENCHMARK_RAMSPEED")
                .Prompt("RAM Speed Test")
                .Default(static () => false)
                .Help("Enable a simple RAM speed test.");
        }

        if (Symbols.BenchmarkRamspeed.Raw)
        {
            BenchmarkRamspeedProgname = this.Config<string>("BENCHMARK_RAMSPEED_PROGNAME")
                .Prompt("Program name")
                .Default("ramspeed")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            BenchmarkRamspeedPriority = this.Config<int>("BENCHMARK_RAMSPEED_PRIORITY")
                .Prompt("RAM speed test task priority")
                .Default(100);

            BenchmarkRamspeedStacksize = this.Config<int>("BENCHMARK_RAMSPEED_STACKSIZE")
                .Prompt("RAM speed test stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
