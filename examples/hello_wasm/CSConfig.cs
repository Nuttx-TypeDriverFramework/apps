using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.HelloWasm;

internal sealed class HelloWasmMenu : Menu
{
    public Config<Tristate> ExamplesHelloWasm { get; private set; } = null!;
    public Config<string> ExamplesHelloWasmProgname { get; private set; } = null!;
    public Config<int> ExamplesHelloWasmPriority { get; private set; } = null!;
    public Config<int> ExamplesHelloWasmStacksize { get; private set; } = null!;
    public Config<bool> ExamplesHelloWasmBuildWasm { get; private set; } = null!;
    public Config<bool> ExamplesHelloWasmBuildNative { get; private set; } = null!;

    internal HelloWasmMenu()
    {
        ExamplesHelloWasm = this.Config<Tristate>("EXAMPLES_HELLO_WASM")
            .Prompt("\"Hello, WebAssembly!\" example")
            .Default(static () => false)
            .Help("Enable the \\\"Hello, WebAssembly!\\\" example");

        if (Symbols.ExamplesHelloWasm.Raw)
        {
            ExamplesHelloWasmProgname = this.Config<string>("EXAMPLES_HELLO_WASM_PROGNAME")
                .Prompt("Program name")
                .Default("hello_wasm")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesHelloWasmPriority = this.Config<int>("EXAMPLES_HELLO_WASM__PRIORITY")
                .Prompt("Hello wasm task priority")
                .Default(100);

            ExamplesHelloWasmStacksize = this.Config<int>("EXAMPLES_HELLO_WASM_STACKSIZE")
                .Prompt("Hello wasm stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesHelloWasmBuildWasm = this.Config<bool>("EXAMPLES_HELLO_WASM_BUILD_WASM")
                .Prompt("Build as WebAssembly module")
                .Default(true)
                .Help("Build the WebAssembly binary from the C source code.");

            ExamplesHelloWasmBuildNative = this.Config<bool>("EXAMPLES_HELLO_WASM_BUILD_NATIVE")
                .Prompt("Build as native program")
                .Default(false)
                .Help("Build the native binary from the C source code.");
        }
    }
}
