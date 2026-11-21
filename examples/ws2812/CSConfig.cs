using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Ws2812;

internal sealed class Ws2812Menu : Menu
{
    public Config<Tristate> ExamplesWs2812 { get; private set; } = null!;
    public Config<string> ExamplesWs2812Progname { get; private set; } = null!;
    public Config<int> ExamplesWs2812Priority { get; private set; } = null!;
    public Config<int> ExamplesWs2812Stacksize { get; private set; } = null!;
    public Config<string> ExamplesWs2812DefaultDev { get; private set; } = null!;

    internal Ws2812Menu()
    {
        if (Symbols.Ws2812.Value)
        {
            ExamplesWs2812 = this.Config<Tristate>("EXAMPLES_WS2812")
                .Prompt("ws2812 Demo Program")
                .Default(static () => false)
                .Help("Enable the ws2812 demo");
        }

        if (Symbols.ExamplesWs2812.Raw)
        {
            ExamplesWs2812Progname = this.Config<string>("EXAMPLES_WS2812_PROGNAME")
                .Prompt("Program Name")
                .Default("ws2812")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesWs2812Priority = this.Config<int>("EXAMPLES_WS2812_PRIORITY")
                .Prompt("Task Priority")
                .Default(100);

            ExamplesWs2812Stacksize = this.Config<int>("EXAMPLES_WS2812_STACKSIZE")
                .Prompt("Stack Size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesWs2812DefaultDev = this.Config<string>("EXAMPLES_WS2812_DEFAULT_DEV")
                .Prompt("Default Device")
                .Default("/dev/leds0");
        }
    }
}
