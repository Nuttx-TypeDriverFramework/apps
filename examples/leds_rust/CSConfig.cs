using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.LedsRust;

internal sealed class LedsRustMenu : Menu
{
    public Config<Tristate> ExamplesLedsRust { get; private set; } = null!;
    public Config<string> ExamplesLedsRustProgname { get; private set; } = null!;
    public Config<int> ExamplesLedsRustPriority { get; private set; } = null!;
    public Config<int> ExamplesLedsRustStacksize { get; private set; } = null!;

    internal LedsRustMenu()
    {
        if (Symbols.Userled.Value)
        {
            ExamplesLedsRust = this.Config<Tristate>("EXAMPLES_LEDS_RUST")
                .Prompt("\"LEDs Rust\" example")
                .Default(static () => false)
                .Help("Enable the \\\"LEDs Rust\\\" example");
        }

        if (Symbols.ExamplesLedsRust.Raw)
        {
            ExamplesLedsRustProgname = this.Config<string>("EXAMPLES_LEDS_RUST_PROGNAME")
                .Prompt("Program name")
                .Default("leds_rust")
                .Help("This is the name of the program that will be used when the\nprogram is installed.");

            ExamplesLedsRustPriority = this.Config<int>("EXAMPLES_LEDS_RUST_PRIORITY")
                .Prompt("LEDs Rust task priority")
                .Default(100);

            ExamplesLedsRustStacksize = this.Config<int>("EXAMPLES_LEDS_RUST_STACKSIZE")
                .Prompt("LEDs Rust stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
