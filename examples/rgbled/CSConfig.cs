using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Rgbled;

internal sealed class RgbledMenu : Menu
{
    public Config<Tristate> ExamplesRgbled { get; private set; } = null!;
    public Config<string> ExamplesRgbledDevname { get; private set; } = null!;
    public Config<string> ExamplesRgbledProgname { get; private set; } = null!;
    public Config<int> ExamplesRgbledPriority { get; private set; } = null!;
    public Config<int> ExamplesRgbledStacksize { get; private set; } = null!;

    internal RgbledMenu()
    {
        ExamplesRgbled = this.Config<Tristate>("EXAMPLES_RGBLED")
            .Prompt("RGB LED Test")
            .Default(static () => false)
            .Help("Enable the RGB LED example");

        if (Symbols.ExamplesRgbled.Raw)
        {
            ExamplesRgbledDevname = this.Config<string>("EXAMPLES_RGBLED_DEVNAME")
                .Prompt("RGB LED device name")
                .Default("/dev/rgbled0");

            ExamplesRgbledProgname = this.Config<string>("EXAMPLES_RGBLED_PROGNAME")
                .Prompt("Program name")
                .Default("rgbled")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesRgbledPriority = this.Config<int>("EXAMPLES_RGBLED_PRIORITY")
                .Prompt("RGBLED task priority")
                .Default(100);

            ExamplesRgbledStacksize = this.Config<int>("EXAMPLES_RGBLED_STACKSIZE")
                .Prompt("RGBLED stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
