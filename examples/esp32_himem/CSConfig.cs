using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Esp32Himem;

internal sealed class Esp32HimemMenu : Menu
{
    public Config<Tristate> ExamplesEsp32Himem { get; private set; } = null!;
    public Config<string> ExamplesEsp32HimemProgname { get; private set; } = null!;
    public Config<int> ExamplesEsp32HimemPriority { get; private set; } = null!;
    public Config<int> ExamplesEsp32HimemStacksize { get; private set; } = null!;

    internal Esp32HimemMenu()
    {
        ExamplesEsp32Himem = this.Config<Tristate>("EXAMPLES_ESP32_HIMEM")
            .Prompt("ESP32 HIMEM Example")
            .Default(static () => false)
            .Help("ESP32 HIMEM Example");

        if (Symbols.ExamplesEsp32Himem.Raw)
        {
            ExamplesEsp32HimemProgname = this.Config<string>("EXAMPLES_ESP32_HIMEM_PROGNAME")
                .Prompt("Program name")
                .Default("esp32himem")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesEsp32HimemPriority = this.Config<int>("EXAMPLES_ESP32_HIMEM_PRIORITY")
                .Prompt("ESP32 HIMEM task priority")
                .Default(100);

            ExamplesEsp32HimemStacksize = this.Config<int>("EXAMPLES_ESP32_HIMEM_STACKSIZE")
                .Prompt("ESP32 HIMEM stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
