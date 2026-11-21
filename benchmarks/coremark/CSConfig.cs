using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Benchmarks.Coremark;

internal sealed class CoremarkMenu : Menu
{
    public Config<Tristate> BenchmarkCoremark { get; private set; } = null!;
    public Config<string> CoremarkProgname { get; private set; } = null!;
    public Config<int> CoremarkPriority { get; private set; } = null!;
    public Config<int> CoremarkStacksize { get; private set; } = null!;
    public Config<int> CoremarkSeedMethod { get; private set; } = null!;
    public Config<int> CoremarkMemMethod { get; private set; } = null!;
    public Config<int> CoremarkDebug { get; private set; } = null!;
    public Config<bool> CoremarkPrintArgs { get; private set; } = null!;
    public Config<bool> CoremarkMultithreadOverride { get; private set; } = null!;
    public Config<int> CoremarkMultithreadCount { get; private set; } = null!;
    public Config<bool> CoremarkIterationsOverride { get; private set; } = null!;
    public Config<int> CoremarkIterationsCount { get; private set; } = null!;

    internal CoremarkMenu()
    {
        BenchmarkCoremark = this.Config<Tristate>("BENCHMARK_COREMARK", isMenu: true)
            .Prompt("CoreMark Benchmark")
            .Default(static () => false)
            .Help("Enable support for the EEMBC's CoreMark benchmark application.");
        if (Symbols.BenchmarkCoremark.Raw)
        {
            Symbols.LibcFloatingpoint.Value = true;
        }

        if (Symbols.BenchmarkCoremark.Raw)
        {
            CoremarkProgname = this.Config<string>("COREMARK_PROGNAME")
                .Prompt("CoreMark program name")
                .Default("coremark")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            CoremarkPriority = this.Config<int>("COREMARK_PRIORITY")
                .Prompt("CoreMark task priority")
                .Default(100);

            CoremarkStacksize = this.Config<int>("COREMARK_STACKSIZE")
                .Prompt("CoreMark task stack size")
                .Default(4096);

            CoremarkSeedMethod = this.Config<int>("COREMARK_SEED_METHOD")
                .Prompt("Coremark Seed Method")
                .Default(2)
                .Help("Set Coremark Seed Method:\n0: SEED_ARG\n1: SEED_FUNC\n2: SEED_VOLATILE");

            CoremarkMemMethod = this.Config<int>("COREMARK_MEM_METHOD")
                .Prompt("Coremark Memory Method")
                .Default(1)
                .Help("Set Coremark Memory Method:\n0: MEM_STATIC\n1: MEM_MALLOC\n2: MEM_STACK");

            CoremarkDebug = this.Config<int>("COREMARK_DEBUG")
                .Prompt("Coremark Core Debug")
                .Default(0)
                .Help("Enable the Core Debug:\n0: Disable\n1: Enable");

            CoremarkPrintArgs = this.Config<bool>("COREMARK_PRINT_ARGS")
                .Prompt("Print CoreMark arguments when executing")
                .Default(false)
                .Help("Print the command line arguments passed on to coremark.");

            CoremarkMultithreadOverride = this.Config<bool>("COREMARK_MULTITHREAD_OVERRIDE")
                .Prompt("Override number of threads")
                .Default(false)
                .Help("Override the default number of threads to be executed.\nThe default value is the same as the number of CPU cores.");

            if (CoremarkMultithreadOverride.Value)
            {
                CoremarkMultithreadCount = this.Config<int>("COREMARK_MULTITHREAD_COUNT")
                    .Prompt("Number of threads to be executed")
                    .Default(1);
            }

            CoremarkIterationsOverride = this.Config<bool>("COREMARK_ITERATIONS_OVERRIDE")
                .Prompt("Override number of iterations")
                .Default(false)
                .Help("Override the default number of iterations for the benchmark.\nThe default value is defined by the application based on the system.");

            if (CoremarkIterationsOverride.Value)
            {
                CoremarkIterationsCount = this.Config<int>("COREMARK_ITERATIONS_COUNT")
                    .Prompt("Number of iterations")
                    .Default(100);
            }
        }
    }
}
