using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Timer;

internal sealed class TimerMenu : Menu
{
    public Config<Tristate> ExamplesTimer { get; private set; } = null!;
    public Config<string> ExamplesTimerDevname { get; private set; } = null!;
    public Config<int> ExamplesTimerInterval { get; private set; } = null!;
    public Config<int> ExamplesTimerDelay { get; private set; } = null!;
    public Config<int> ExamplesTimerNsamples { get; private set; } = null!;
    public Config<int> ExamplesTimerSigno { get; private set; } = null!;
    public Config<int> ExamplesTimerStacksize { get; private set; } = null!;
    public Config<int> ExamplesTimerPriority { get; private set; } = null!;
    public Config<string> ExamplesTimerProgname { get; private set; } = null!;

    internal TimerMenu()
    {
        if (Symbols.Timer.Value)
        {
            ExamplesTimer = this.Config<Tristate>("EXAMPLES_TIMER")
                .Prompt("Timer example")
                .Default(static () => false)
                .Help("Enable the timer example");
        }

        if (Symbols.ExamplesTimer.Raw)
        {
            ExamplesTimerDevname = this.Config<string>("EXAMPLES_TIMER_DEVNAME")
                .Prompt("Timer device name")
                .Default("/dev/timer0")
                .Help("This is the name of the timer device that will be tested.");

            ExamplesTimerInterval = this.Config<int>("EXAMPLES_TIMER_INTERVAL")
                .Prompt("Timer interval (microseconds)")
                .Default(1000000)
                .Help("This is the timer interval in microseconds.");

            ExamplesTimerDelay = this.Config<int>("EXAMPLES_TIMER_DELAY")
                .Prompt("Sample delay (microseconds)")
                .Default(100000)
                .Help("This is the delay between timer samples in microseconds");

            ExamplesTimerNsamples = this.Config<int>("EXAMPLES_TIMER_NSAMPLES")
                .Prompt("Number of samples")
                .Default(20)
                .Help("This is the number of timer samples that will be collected");

            ExamplesTimerSigno = this.Config<int>("EXAMPLES_TIMER_SIGNO")
                .Prompt("Notification signal number")
                .Default(32)
                .Help("This is the signal number that is used to notify the test of\ntimer expiration events.");

            ExamplesTimerStacksize = this.Config<int>("EXAMPLES_TIMER_STACKSIZE")
                .Prompt("Timer stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("This is the stack size allocated when the timer task runs");

            ExamplesTimerPriority = this.Config<int>("EXAMPLES_TIMER_PRIORITY")
                .Prompt("Timer task priority")
                .Default(100)
                .Help("This is the priority of the timer task");

            ExamplesTimerProgname = this.Config<string>("EXAMPLES_TIMER_PROGNAME")
                .Prompt("Timer program name")
                .Default("timer")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");
        }
    }
}
