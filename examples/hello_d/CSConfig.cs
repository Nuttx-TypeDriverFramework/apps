using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.HelloD;

internal sealed class HelloDMenu : Menu
{
    public Config<Tristate> ExamplesHelloD { get; private set; } = null!;
    public Config<string> ExamplesHelloDProgname { get; private set; } = null!;
    public Config<int> ExamplesHelloDPriority { get; private set; } = null!;
    public Config<int> ExamplesHelloDStacksize { get; private set; } = null!;

    internal HelloDMenu()
    {
        ExamplesHelloD = this.Config<Tristate>("EXAMPLES_HELLO_D")
            .Prompt("\"Hello, D!\" D example")
            .Default(static () => false)
            .Help("Enable the \\\"Hello, D!\\\" D example");

        if (Symbols.ExamplesHelloD.Raw)
        {
            ExamplesHelloDProgname = this.Config<string>("EXAMPLES_HELLO_D_PROGNAME")
                .Prompt("Program name")
                .Default("hello_d")
                .Help("This is the name of the program that will be used when the\nprogram is installed.");

            ExamplesHelloDPriority = this.Config<int>("EXAMPLES_HELLO_D_PRIORITY")
                .Prompt("Hello D task priority")
                .Default(100);

            ExamplesHelloDStacksize = this.Config<int>("EXAMPLES_HELLO_D_STACKSIZE")
                .Prompt("Hello D stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
