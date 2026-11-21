using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.HelloSwift;

internal sealed class HelloSwiftMenu : Menu
{
    public Config<Tristate> ExamplesHelloSwift { get; private set; } = null!;
    public Config<string> ExamplesHelloSwiftProgname { get; private set; } = null!;
    public Config<int> ExamplesHelloSwiftPriority { get; private set; } = null!;
    public Config<int> ExamplesHelloSwiftStacksize { get; private set; } = null!;

    internal HelloSwiftMenu()
    {
        ExamplesHelloSwift = this.Config<Tristate>("EXAMPLES_HELLO_SWIFT")
            .Prompt("\"Hello, Swift!\" Swift embedded example")
            .Default(static () => false)
            .Help("Enable the \\\"Hello, Swift!\\\" Swift embedded example");

        if (Symbols.ExamplesHelloSwift.Raw)
        {
            ExamplesHelloSwiftProgname = this.Config<string>("EXAMPLES_HELLO_SWIFT_PROGNAME")
                .Prompt("Program name")
                .Default("hello_swift")
                .Help("This is the name of the program that will be used when the\nprogram is installed.");

            ExamplesHelloSwiftPriority = this.Config<int>("EXAMPLES_HELLO_SWIFT_PRIORITY")
                .Prompt("Hello Swift task priority")
                .Default(100);

            ExamplesHelloSwiftStacksize = this.Config<int>("EXAMPLES_HELLO_SWIFT_STACKSIZE")
                .Prompt("Hello Swift stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
