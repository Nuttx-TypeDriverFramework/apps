using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Nimble;

internal sealed class NimbleMenu : Menu
{
    public Config<Tristate> ExamplesNimble { get; private set; } = null!;
    public Config<string> ExamplesNimbleProgname { get; private set; } = null!;
    public Config<int> ExamplesNimblePriority { get; private set; } = null!;
    public Config<int> ExamplesNimbleStacksize { get; private set; } = null!;

    internal NimbleMenu()
    {
        ExamplesNimble = this.Config<Tristate>("EXAMPLES_NIMBLE")
            .Prompt("NimBLE example")
            .Default(static () => false)
            .Help("Enable the nimble example");

        if (Symbols.ExamplesNimble.Raw)
        {
            ExamplesNimbleProgname = this.Config<string>("EXAMPLES_NIMBLE_PROGNAME")
                .Prompt("Program name")
                .Default("nimble")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesNimblePriority = this.Config<int>("EXAMPLES_NIMBLE_PRIORITY")
                .Prompt("NimBLE task priority")
                .Default(100);

            ExamplesNimbleStacksize = this.Config<int>("EXAMPLES_NIMBLE_STACKSIZE")
                .Prompt("NimBLE stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
