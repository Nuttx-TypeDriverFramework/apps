using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Mm.Heaptest;

internal sealed class HeaptestMenu : Menu
{
    public Config<Tristate> TestingHeap { get; private set; } = null!;
    public Config<string> TestingHeapProgname { get; private set; } = null!;
    public Config<int> TestingHeapPriority { get; private set; } = null!;
    public Config<int> TestingHeapStacksize { get; private set; } = null!;
    public Config<bool> TestingHeapPoweroff { get; private set; } = null!;

    internal HeaptestMenu()
    {
        TestingHeap = this.Config<Tristate>("TESTING_HEAP")
            .Prompt("Memory management test")
            .Default(static () => false)
            .Help("Enable the memory management test");

        if (Symbols.TestingHeap.Raw)
        {
            TestingHeapProgname = this.Config<string>("TESTING_HEAP_PROGNAME")
                .Prompt("Program name")
                .Default("heap")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            TestingHeapPriority = this.Config<int>("TESTING_HEAP_PRIORITY")
                .Prompt("Task priority")
                .Default(100);

            TestingHeapStacksize = this.Config<int>("TESTING_HEAP_STACKSIZE")
                .Prompt("Stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            if (Symbols.BoardctlPoweroff.Value)
            {
                TestingHeapPoweroff = this.Config<bool>("TESTING_HEAP_POWEROFF")
                    .Prompt("Terminate on test completion")
                    .Default(false);
            }
        }
    }
}
