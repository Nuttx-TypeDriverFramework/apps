using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.Mtd;

internal sealed class MtdMenu : Menu
{
    public Config<Tristate> BenchmarkMtd { get; private set; } = null!;

    internal MtdMenu()
    {
        if (Symbols.BuildFlat.Value && Symbols.Mtd.Value && Symbols.LibcFloatingpoint.Value)
        {
            BenchmarkMtd = this.Config<Tristate>("BENCHMARK_MTD")
                .Prompt("MTD test and transfer rate benchmark")
                .Default(static () => false)
                .Help("This testing/benchmark application performs an erase/write\noperation to evaluate write transfer rate and then reads the\nwritten content back to evaluate the read transfer rate. Finally,\nit compares the read data with the previously written data to\nensure the MTD device is working as expected.\n\nNOTE:  This application uses internal OS interfaces and so it is not\navailable in the NuttX kernel build.");
        }
    }
}
