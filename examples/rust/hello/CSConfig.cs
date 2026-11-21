using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Rust.Hello;

internal sealed class HelloMenu : Menu
{
    public Config<Tristate> ExamplesHelloRustCargo { get; private set; } = null!;
    public Config<string> ExamplesHelloRustCargoProgname { get; private set; } = null!;
    public Config<int> ExamplesHelloRustCargoPriority { get; private set; } = null!;
    public Config<int> ExamplesHelloRustCargoStacksize { get; private set; } = null!;

    internal HelloMenu()
    {
        ExamplesHelloRustCargo = this.Config<Tristate>("EXAMPLES_HELLO_RUST_CARGO")
            .Prompt("\"Hello, Rust!\" example with Cargo")
            .Default(static () => false)
            .Help("Enable the \\\"Hello, Rust!\\\" example using Cargo to build.");

        if (Symbols.ExamplesHelloRustCargo.Raw)
        {
            ExamplesHelloRustCargoProgname = this.Config<string>("EXAMPLES_HELLO_RUST_CARGO_PROGNAME")
                .Prompt("Program name")
                .Default("hello_rust_cargo")
                .Help("This is the name of the program that will be used when the\nprogram is installed.");

            ExamplesHelloRustCargoPriority = this.Config<int>("EXAMPLES_HELLO_RUST_CARGO_PRIORITY")
                .Prompt("Hello Rust task priority")
                .Default(100);

            ExamplesHelloRustCargoStacksize = this.Config<int>("EXAMPLES_HELLO_RUST_CARGO_STACKSIZE")
                .Prompt("Hello Rust stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
