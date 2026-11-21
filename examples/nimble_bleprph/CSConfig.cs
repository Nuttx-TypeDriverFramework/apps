using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.NimbleBleprph;

internal sealed class NimbleBleprphMenu : Menu
{
    public Config<Tristate> ExamplesNimbleBleprph { get; private set; } = null!;
    public Config<string> ExamplesNimbleBleprphProgname { get; private set; } = null!;
    public Config<int> ExamplesNimbleBleprphPriority { get; private set; } = null!;
    public Config<int> ExamplesNimbleBleprphStacksize { get; private set; } = null!;

    internal NimbleBleprphMenu()
    {
        ExamplesNimbleBleprph = this.Config<Tristate>("EXAMPLES_NIMBLE_BLEPRPH")
            .Prompt("NimBLE peripheral")
            .Default(static () => false)
            .Help("Enable the nimble peripheral example");

        if (Symbols.ExamplesNimbleBleprph.Raw)
        {
            ExamplesNimbleBleprphProgname = this.Config<string>("EXAMPLES_NIMBLE_BLEPRPH_PROGNAME")
                .Prompt("Program name")
                .Default("bleprph")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesNimbleBleprphPriority = this.Config<int>("EXAMPLES_NIMBLE_BLEPRPH_PRIORITY")
                .Prompt("NimBLE task priority")
                .Default(100);

            ExamplesNimbleBleprphStacksize = this.Config<int>("EXAMPLES_NIMBLE_BLEPRPH_STACKSIZE")
                .Prompt("NimBLE stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
