using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.TimerGpio;

internal sealed class TimerGpioMenu : Menu
{
    public Config<Tristate> ExamplesTimerGpio { get; private set; } = null!;
    public Config<string> ExamplesTimerGpioTimDevname { get; private set; } = null!;
    public Config<string> ExamplesTimerGpioGpioDevname { get; private set; } = null!;
    public Config<int> ExamplesTimerGpioInterval { get; private set; } = null!;
    public Config<int> ExamplesTimerGpioSigno { get; private set; } = null!;
    public Config<int> ExamplesTimerGpioStacksize { get; private set; } = null!;
    public Config<int> ExamplesTimerGpioPriority { get; private set; } = null!;
    public Config<string> ExamplesTimerGpioProgname { get; private set; } = null!;

    internal TimerGpioMenu()
    {
        if (Symbols.Timer.Value && Symbols.DevGpio.Value)
        {
            ExamplesTimerGpio = this.Config<Tristate>("EXAMPLES_TIMER_GPIO")
                .Prompt("Timer GPIO example")
                .Default(static () => false)
                .Help("Enable the timer-gpio example. This example uses the timer interrupt\nto periodically change the state of a digital output. The digital\noutput may be a relay, a led or anything else. This example can be\nvery useful to validate timer drivers by using a logic analyzer\nconnected to the digital output. This example differs from the timer\nexample because it waits on a sigwaitinfo() instead of using a signal\nhandler. This approach ensures a deterministic wake-up time when the\nsignal occurs.");
        }

        if (Symbols.ExamplesTimerGpio.Raw)
        {
            ExamplesTimerGpioTimDevname = this.Config<string>("EXAMPLES_TIMER_GPIO_TIM_DEVNAME")
                .Prompt("Timer device name")
                .Default("/dev/timer0")
                .Help("This is the name of the timer device that will be used.");

            ExamplesTimerGpioGpioDevname = this.Config<string>("EXAMPLES_TIMER_GPIO_GPIO_DEVNAME")
                .Prompt("GPIO device name")
                .Default("/dev/gpio0")
                .Help("This is the name of the gpio device that will be used.");

            ExamplesTimerGpioInterval = this.Config<int>("EXAMPLES_TIMER_GPIO_INTERVAL")
                .Prompt("Timer interval (microseconds)")
                .Default(1000000)
                .Help("This is the timer interval in microseconds.");

            ExamplesTimerGpioSigno = this.Config<int>("EXAMPLES_TIMER_GPIO_SIGNO")
                .Prompt("Notification signal number")
                .Default(32)
                .Help("This is the signal number that is used to notify that a timer\ninterrupt occurred.");

            ExamplesTimerGpioStacksize = this.Config<int>("EXAMPLES_TIMER_GPIO_STACKSIZE")
                .Prompt("Timer stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("This is the stack size allocated when the timer task runs.");

            ExamplesTimerGpioPriority = this.Config<int>("EXAMPLES_TIMER_GPIO_PRIORITY")
                .Prompt("Timer task priority")
                .Default(255)
                .Help("This is the priority of the timer task.");

            ExamplesTimerGpioProgname = this.Config<string>("EXAMPLES_TIMER_GPIO_PROGNAME")
                .Prompt("Timer GPIO program name")
                .Default("timer_gpio")
                .Help("This is the name of the program that will be used from the nsh.");
        }
    }
}
