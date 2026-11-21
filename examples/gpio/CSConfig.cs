using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Gpio;

internal sealed class GpioMenu : Menu
{
    public Config<Tristate> ExamplesGpio { get; private set; } = null!;
    public Config<string> ExamplesGpioProgname { get; private set; } = null!;
    public Config<int> ExamplesGpioPriority { get; private set; } = null!;
    public Config<int> ExamplesGpioStacksize { get; private set; } = null!;

    internal GpioMenu()
    {
        if (Symbols.DevGpio.Value)
        {
            ExamplesGpio = this.Config<Tristate>("EXAMPLES_GPIO")
                .Prompt("GPIO driver example")
                .Default(static () => false)
                .Help("Enable the GPIO driver example");
        }

        if (Symbols.ExamplesGpio.Raw)
        {
            ExamplesGpioProgname = this.Config<string>("EXAMPLES_GPIO_PROGNAME")
                .Prompt("Program name")
                .Default("gpio")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesGpioPriority = this.Config<int>("EXAMPLES_GPIO_PRIORITY")
                .Prompt("GPIO task priority")
                .Default(100);

            ExamplesGpioStacksize = this.Config<int>("EXAMPLES_GPIO_STACKSIZE")
                .Prompt("GPIO stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
