using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Rust.Slint;

internal sealed class SlintMenu : Menu
{
    public Config<Tristate> ExamplesRustSlint { get; private set; } = null!;
    public Config<string> ExamplesRustSlintProgname { get; private set; } = null!;
    public Config<int> ExamplesRustSlintPriority { get; private set; } = null!;
    public Config<int> ExamplesRustSlintStacksize { get; private set; } = null!;

    internal SlintMenu()
    {
        ExamplesRustSlint = this.Config<Tristate>("EXAMPLES_RUST_SLINT")
            .Prompt("Slint Basic Example")
            .Default(static () => false)
            .Help("Enable the basic Slint example.");

        if (Symbols.ExamplesRustSlint.Raw)
        {
            ExamplesRustSlintProgname = this.Config<string>("EXAMPLES_RUST_SLINT_PROGNAME")
                .Prompt("Program name")
                .Default("slint")
                .Help("This is the name of the program that will be used when the\nprogram is installed.");

            ExamplesRustSlintPriority = this.Config<int>("EXAMPLES_RUST_SLINT_PRIORITY")
                .Prompt("Task priority")
                .Default(100);

            ExamplesRustSlintStacksize = this.Config<int>("EXAMPLES_RUST_SLINT_STACKSIZE")
                .Prompt("Stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
