using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.HelloNim;

internal sealed class HelloNimMenu : Menu
{
    public Config<Tristate> ExamplesHelloNim { get; private set; } = null!;
    public Config<string> ExamplesHelloNimProgname { get; private set; } = null!;
    public Config<int> ExamplesHelloNimPriority { get; private set; } = null!;
    public Config<int> ExamplesHelloNimStacksize { get; private set; } = null!;

    internal HelloNimMenu()
    {
        ExamplesHelloNim = this.Config<Tristate>("EXAMPLES_HELLO_NIM")
            .Prompt("\"Hello, Nim!\" example")
            .Default(static () => false)
            .Help("Enable the \\\"Hello, Nim!\\\" example in Nim language");

        if (Symbols.ExamplesHelloNim.Raw)
        {
            ExamplesHelloNimProgname = this.Config<string>("EXAMPLES_HELLO_NIM_PROGNAME")
                .Prompt("Program name")
                .Default("hello_nim")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesHelloNimPriority = this.Config<int>("EXAMPLES_HELLO_NIM_PRIORITY")
                .Prompt("Hello task priority")
                .Default(100);

            ExamplesHelloNimStacksize = this.Config<int>("EXAMPLES_HELLO_NIM_STACKSIZE")
                .Prompt("Hello stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
