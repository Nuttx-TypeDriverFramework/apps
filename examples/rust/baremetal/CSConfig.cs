using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Rust.Baremetal;

internal sealed class BaremetalMenu : Menu
{
    public Config<Tristate> ExamplesHelloRust { get; private set; } = null!;
    public Config<string> ExamplesHelloRustProgname { get; private set; } = null!;
    public Config<int> ExamplesHelloRustPriority { get; private set; } = null!;
    public Config<int> ExamplesHelloRustStacksize { get; private set; } = null!;

    internal BaremetalMenu()
    {
        ExamplesHelloRust = this.Config<Tristate>("EXAMPLES_HELLO_RUST")
            .Prompt("\"Hello, Rust!\" example")
            .Default(static () => false)
            .Help("Enable the \\\"Hello, Rust!\\\" example to show how to build\nand run a baremetal Rust application with rustc.");

        if (Symbols.ExamplesHelloRust.Raw)
        {
            ExamplesHelloRustProgname = this.Config<string>("EXAMPLES_HELLO_RUST_PROGNAME")
                .Prompt("Program name")
                .Default("hello_rust")
                .Help("This is the name of the program that will be used when the\nprogram is installed.");

            ExamplesHelloRustPriority = this.Config<int>("EXAMPLES_HELLO_RUST_PRIORITY")
                .Prompt("Hello Rust task priority")
                .Default(100);

            ExamplesHelloRustStacksize = this.Config<int>("EXAMPLES_HELLO_RUST_STACKSIZE")
                .Prompt("Hello Rust stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
