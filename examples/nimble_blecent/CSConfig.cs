using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.NimbleBlecent;

internal sealed class NimbleBlecentMenu : Menu
{
    public Config<Tristate> ExamplesNimbleBlecent { get; private set; } = null!;
    public Config<string> ExamplesNimbleBlecentProgname { get; private set; } = null!;
    public Config<int> ExamplesNimbleBlecentPriority { get; private set; } = null!;
    public Config<int> ExamplesNimbleBlecentStacksize { get; private set; } = null!;

    internal NimbleBlecentMenu()
    {
        ExamplesNimbleBlecent = this.Config<Tristate>("EXAMPLES_NIMBLE_BLECENT")
            .Prompt("NimBLE central")
            .Default(static () => false)
            .Help("Enable the nimble central example");

        if (Symbols.ExamplesNimbleBlecent.Raw)
        {
            ExamplesNimbleBlecentProgname = this.Config<string>("EXAMPLES_NIMBLE_BLECENT_PROGNAME")
                .Prompt("Program name")
                .Default("blecent")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesNimbleBlecentPriority = this.Config<int>("EXAMPLES_NIMBLE_BLECENT_PRIORITY")
                .Prompt("NimBLE task priority")
                .Default(100);

            ExamplesNimbleBlecentStacksize = this.Config<int>("EXAMPLES_NIMBLE_BLECENT_STACKSIZE")
                .Prompt("NimBLE stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
