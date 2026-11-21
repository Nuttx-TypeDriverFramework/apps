using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.ShmTest;

internal sealed class ShmTestMenu : Menu
{
    public Config<Tristate> ExamplesShm { get; private set; } = null!;
    public Config<string> ExamplesShmProgname { get; private set; } = null!;
    public Config<int> ExamplesShmPriority { get; private set; } = null!;
    public Config<int> ExamplesShmStacksize { get; private set; } = null!;

    internal ShmTestMenu()
    {
        if (Symbols.FsShmfs.Value)
        {
            ExamplesShm = this.Config<Tristate>("EXAMPLES_SHM")
                .Prompt("SHM example")
                .Default(static () => false)
                .Help("Enable the SHM example which has an shm producer and consumer");
        }

        if (Symbols.ExamplesShm.Raw)
        {
            ExamplesShmProgname = this.Config<string>("EXAMPLES_SHM_PROGNAME")
                .Prompt("Program name")
                .Default("shm_test")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesShmPriority = this.Config<int>("EXAMPLES_SHM_PRIORITY")
                .Prompt("SHM task priority")
                .Default(100);

            ExamplesShmStacksize = this.Config<int>("EXAMPLES_SHM_STACKSIZE")
                .Prompt("SHM stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
