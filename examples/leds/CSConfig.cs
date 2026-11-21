using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Leds;

internal sealed class LedsMenu : Menu
{
    public Config<Tristate> ExamplesLeds { get; private set; } = null!;
    public Config<string> ExamplesLedsProgname { get; private set; } = null!;
    public Config<int> ExamplesLedsPriority { get; private set; } = null!;
    public Config<int> ExamplesLedsStacksize { get; private set; } = null!;
    public Config<string> ExamplesLedsDevpath { get; private set; } = null!;
    public Config<Hex> ExamplesLedsLedset { get; private set; } = null!;

    internal LedsMenu()
    {
        if (Symbols.Userled.Value)
        {
            ExamplesLeds = this.Config<Tristate>("EXAMPLES_LEDS")
                .Prompt("LED driver example")
                .Default(static () => false)
                .Help("Enable the LED driversexample");
        }

        if (Symbols.ExamplesLeds.Raw)
        {
            ExamplesLedsProgname = this.Config<string>("EXAMPLES_LEDS_PROGNAME")
                .Prompt("Program name")
                .Default("leds")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesLedsPriority = this.Config<int>("EXAMPLES_LEDS_PRIORITY")
                .Prompt("LED task priority")
                .Default(100);

            ExamplesLedsStacksize = this.Config<int>("EXAMPLES_LEDS_STACKSIZE")
                .Prompt("LED stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesLedsDevpath = this.Config<string>("EXAMPLES_LEDS_DEVPATH")
                .Prompt("LED device path")
                .Default("/dev/userleds");

            ExamplesLedsLedset = this.Config<Hex>("EXAMPLES_LEDS_LEDSET")
                .Prompt("Subset of LEDs to use")
                .Default(static () => RuleValue.From("0x0f"));
        }
    }
}
