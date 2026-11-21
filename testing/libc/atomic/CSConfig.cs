using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Libc.Atomic;

internal sealed class AtomicMenu : Menu
{
    public Config<Tristate> TestingAtomic { get; private set; } = null!;
    public Config<string> TestingAtomicProgname { get; private set; } = null!;
    public Config<int> TestingAtomicPriority { get; private set; } = null!;
    public Config<int> TestingAtomicStacksize { get; private set; } = null!;

    internal AtomicMenu()
    {
        TestingAtomic = this.Config<Tristate>("TESTING_ATOMIC")
            .Prompt("\"Test atomic\" testing")
            .Default(static () => false)
            .Help("Enable the \\\"Test atomic!\\\" testing.");

        if (Symbols.TestingAtomic.Raw)
        {
            TestingAtomicProgname = this.Config<string>("TESTING_ATOMIC_PROGNAME")
                .Prompt("Program name")
                .Default("atomic")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is atomic.");

            TestingAtomicPriority = this.Config<int>("TESTING_ATOMIC_PRIORITY")
                .Prompt("Atomic task priority")
                .Default(100);

            TestingAtomicStacksize = this.Config<int>("TESTING_ATOMIC_STACKSIZE")
                .Prompt("Atomic stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
