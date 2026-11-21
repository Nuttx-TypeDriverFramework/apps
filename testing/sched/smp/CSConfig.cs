using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Sched.Smp;

internal sealed class SmpMenu : Menu
{
    public Config<Tristate> TestingSmp { get; private set; } = null!;
    public Config<int> TestingSmpNbarrierThreads { get; private set; } = null!;
    public Config<string> TestingSmpProgname { get; private set; } = null!;
    public Config<int> TestingSmpPriority { get; private set; } = null!;
    public Config<int> TestingSmpStacksize { get; private set; } = null!;

    internal SmpMenu()
    {
        if (Symbols.Smp.Value)
        {
            TestingSmp = this.Config<Tristate>("TESTING_SMP")
                .Prompt("SMP example")
                .Default(static () => false)
                .Help("Enable the SMP example.  This example basically extracts the pthread\nbarrier test from apps/testing/ostest and adds some instrumentation\nuseful for debugging SMP implementations.");
        }

        if (Symbols.TestingSmp.Raw)
        {
            TestingSmpNbarrierThreads = this.Config<int>("TESTING_SMP_NBARRIER_THREADS")
                .Prompt("Number of barrier threads")
                .Default(8)
                .Help("Specifies the number of threads to create in the SMP test.  The default\nis 8 but a smaller number may be needed on systems without sufficient memory\nto start so many threads.");

            TestingSmpProgname = this.Config<string>("TESTING_SMP_PROGNAME")
                .Prompt("Program name")
                .Default("smp")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            TestingSmpPriority = this.Config<int>("TESTING_SMP_PRIORITY")
                .Prompt("SMP task priority")
                .Default(100);

            TestingSmpStacksize = this.Config<int>("TESTING_SMP_STACKSIZE")
                .Prompt("SMP stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
