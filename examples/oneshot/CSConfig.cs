using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Oneshot;

internal sealed class OneshotMenu : Menu
{
    public Config<Tristate> ExamplesOneshot { get; private set; } = null!;
    public Config<string> ExamplesOneshotDevname { get; private set; } = null!;
    public Config<int> ExamplesOneshotDelay { get; private set; } = null!;
    public Config<int> ExamplesOneshotSigno { get; private set; } = null!;
    public Config<int> ExamplesOneshotStacksize { get; private set; } = null!;
    public Config<int> ExamplesOneshotPriority { get; private set; } = null!;
    public Config<string> ExamplesOneshotProgname { get; private set; } = null!;

    internal OneshotMenu()
    {
        if (Symbols.Oneshot.Value && Symbols.EnableAllSignals.Value)
        {
            ExamplesOneshot = this.Config<Tristate>("EXAMPLES_ONESHOT")
                .Prompt("Oneshot timer example")
                .Default(static () => false)
                .Help("Enable the oneshot timer driver example");
        }

        if (Symbols.ExamplesOneshot.Raw)
        {
            ExamplesOneshotDevname = this.Config<string>("EXAMPLES_ONESHOT_DEVNAME")
                .Prompt("Oneshot time device name")
                .Default("/dev/oneshot")
                .Help("This is the default name of the timer device that will be tested if\none is not specified on the command line.");

            ExamplesOneshotDelay = this.Config<int>("EXAMPLES_ONESHOT_DELAY")
                .Prompt("Sample delay (microseconds)")
                .Default(2000000)
                .Help("This is the default delay samples in microseconds if one is not\nspecified on the command line");

            ExamplesOneshotSigno = this.Config<int>("EXAMPLES_ONESHOT_SIGNO")
                .Prompt("Signal number")
                .Default(32)
                .Help("This is the number of the signal that will be used in the oneshot\nnotification.");

            ExamplesOneshotStacksize = this.Config<int>("EXAMPLES_ONESHOT_STACKSIZE")
                .Prompt("Oneshot timer stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("This is the stack size allocated when the oneshot timer task runs");

            ExamplesOneshotPriority = this.Config<int>("EXAMPLES_ONESHOT_PRIORITY")
                .Prompt("Oneshot timer task priority")
                .Default(100)
                .Help("This is the priority of the oneshot timer task");

            ExamplesOneshotProgname = this.Config<string>("EXAMPLES_ONESHOT_PROGNAME")
                .Prompt("Oneshot timer program name")
                .Default("oneshot")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");
        }
    }
}
