using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.LedsZig;

internal sealed class LedsZigMenu : Menu
{
    public Config<Tristate> ExamplesLedsZig { get; private set; } = null!;
    public Config<string> ExamplesLedsZigProgname { get; private set; } = null!;
    public Config<int> ExamplesLedsZigPriority { get; private set; } = null!;
    public Config<int> ExamplesLedsZigStacksize { get; private set; } = null!;

    internal LedsZigMenu()
    {
        if (Symbols.Userled.Value)
        {
            ExamplesLedsZig = this.Config<Tristate>("EXAMPLES_LEDS_ZIG")
                .Prompt("\"LEDs Zig\" example")
                .Default(static () => false)
                .Help("Enable the \\\"LEDs Zig\\\" example");
        }

        if (Symbols.ExamplesLedsZig.Raw)
        {
            ExamplesLedsZigProgname = this.Config<string>("EXAMPLES_LEDS_ZIG_PROGNAME")
                .Prompt("Program name")
                .Default("leds_zig")
                .Help("This is the name of the program that will be used when the\nprogram is installed.");

            ExamplesLedsZigPriority = this.Config<int>("EXAMPLES_LEDS_ZIG_PRIORITY")
                .Prompt("LEDs Zig task priority")
                .Default(100);

            ExamplesLedsZigStacksize = this.Config<int>("EXAMPLES_LEDS_ZIG_STACKSIZE")
                .Prompt("LEDs Zig stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
