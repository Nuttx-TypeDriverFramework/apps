using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Ws2812esp32rmt;

internal sealed class Ws2812esp32rmtMenu : Menu
{
    public Config<Tristate> ExamplesWs2812Esp32Rmt { get; private set; } = null!;
    public Config<string> ExamplesWs2812Esp32RmtProgname { get; private set; } = null!;
    public Config<int> ExamplesWs2812Esp32RmtPriority { get; private set; } = null!;
    public Config<int> ExamplesWs2812Esp32RmtStacksize { get; private set; } = null!;

    internal Ws2812esp32rmtMenu()
    {
        if (Symbols.Esp32Rmt.Raw)
        {
            ExamplesWs2812Esp32Rmt = this.Config<Tristate>("EXAMPLES_WS2812_ESP32_RMT")
                .Prompt("ws2812 Demo Program using ESP32_RMT")
                .Default(static () => false)
                .Help("Enable the ws2812 demo, using ESP32 RMT peripheral to generate the pulses");
        }

        if (Symbols.ExamplesWs2812Esp32Rmt.Raw)
        {
            ExamplesWs2812Esp32RmtProgname = this.Config<string>("EXAMPLES_WS2812_ESP32_RMT_PROGNAME")
                .Prompt("Program Name")
                .Default("ws2812esp32")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesWs2812Esp32RmtPriority = this.Config<int>("EXAMPLES_WS2812_ESP32_RMT_PRIORITY")
                .Prompt("Task Priority")
                .Default(100);

            ExamplesWs2812Esp32RmtStacksize = this.Config<int>("EXAMPLES_WS2812_ESP32_RMT_STACKSIZE")
                .Prompt("Stack Size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
