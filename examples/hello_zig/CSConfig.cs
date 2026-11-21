using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.HelloZig;

internal sealed class HelloZigMenu : Menu
{
    public Config<Tristate> ExamplesHelloZig { get; private set; } = null!;
    public Config<string> ExamplesHelloZigProgname { get; private set; } = null!;
    public Config<int> ExamplesHelloZigPriority { get; private set; } = null!;
    public Config<int> ExamplesHelloZigStacksize { get; private set; } = null!;

    internal HelloZigMenu()
    {
        ExamplesHelloZig = this.Config<Tristate>("EXAMPLES_HELLO_ZIG")
            .Prompt("\"Hello, Zig!\" example")
            .Default(static () => false)
            .Help("Enable the \\\"Hello, Zig!\\\" example");

        if (Symbols.ExamplesHelloZig.Raw)
        {
            ExamplesHelloZigProgname = this.Config<string>("EXAMPLES_HELLO_ZIG_PROGNAME")
                .Prompt("Program name")
                .Default("hello_zig")
                .Help("This is the name of the program that will be used when the\nprogram is installed.");

            ExamplesHelloZigPriority = this.Config<int>("EXAMPLES_HELLO_ZIG_PRIORITY")
                .Prompt("Hello Zig task priority")
                .Default(100);

            ExamplesHelloZigStacksize = this.Config<int>("EXAMPLES_HELLO_ZIG_STACKSIZE")
                .Prompt("Hello Zig stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
