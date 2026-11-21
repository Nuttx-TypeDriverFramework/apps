using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Mm.Memstress;

internal sealed class MemstressMenu : Menu
{
    public Config<Tristate> TestingMemoryStress { get; private set; } = null!;
    public Config<string> TestingMemoryStressProgname { get; private set; } = null!;
    public Config<int> TestingMemoryStressPriority { get; private set; } = null!;
    public Config<int> TestingMemoryStressStacksize { get; private set; } = null!;

    internal MemstressMenu()
    {
        TestingMemoryStress = this.Config<Tristate>("TESTING_MEMORY_STRESS")
            .Prompt("memory stress test")
            .Default(static () => false)
            .Help("Enable a memory stress test.");

        if (Symbols.TestingMemoryStress.Raw)
        {
            TestingMemoryStressProgname = this.Config<string>("TESTING_MEMORY_STRESS_PROGNAME")
                .Prompt("Program name")
                .Default("memstress")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            TestingMemoryStressPriority = this.Config<int>("TESTING_MEMORY_STRESS_PRIORITY")
                .Prompt("MEMORY stress task priority")
                .Default(100);

            TestingMemoryStressStacksize = this.Config<int>("TESTING_MEMORY_STRESS_STACKSIZE")
                .Prompt("MEMORY stress stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
