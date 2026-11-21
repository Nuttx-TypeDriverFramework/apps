using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Hello;

internal sealed class HelloMenu : Menu
{
    public Config<Tristate> ExamplesHello { get; private set; } = null!;
    public Config<string> ExamplesHelloProgname { get; private set; } = null!;
    public Config<int> ExamplesHelloPriority { get; private set; } = null!;
    public Config<int> ExamplesHelloStacksize { get; private set; } = null!;

    internal HelloMenu()
    {
        ExamplesHello = this.Config<Tristate>("EXAMPLES_HELLO")
            .Prompt("\"Hello, World!\" example")
            .Default(static () => false)
            .Help("Enable the \\\"Hello, World!\\\" example");

        if (Symbols.ExamplesHello.Raw)
        {
            ExamplesHelloProgname = this.Config<string>("EXAMPLES_HELLO_PROGNAME")
                .Prompt("Program name")
                .Default("hello")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesHelloPriority = this.Config<int>("EXAMPLES_HELLO_PRIORITY")
                .Prompt("Hello task priority")
                .Default(100);

            ExamplesHelloStacksize = this.Config<int>("EXAMPLES_HELLO_STACKSIZE")
                .Prompt("Hello stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
