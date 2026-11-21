using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Noteprintf;

internal sealed class NoteprintfMenu : Menu
{
    public Config<Tristate> ExamplesNoteprintf { get; private set; } = null!;
    public Config<string> ExamplesNoteprintfProgname { get; private set; } = null!;
    public Config<int> ExamplesNoteprintfPriority { get; private set; } = null!;
    public Config<int> ExamplesNoteprintfStacksize { get; private set; } = null!;

    internal NoteprintfMenu()
    {
        if (Symbols.SchedInstrumentationDump.Value)
        {
            ExamplesNoteprintf = this.Config<Tristate>("EXAMPLES_NOTEPRINTF")
                .Prompt("\"Note printf!\" example")
                .Default(static () => false)
                .Help("Enable the \\\"Note printf!\\\" example");
        }

        if (Symbols.ExamplesNoteprintf.Raw)
        {
            ExamplesNoteprintfProgname = this.Config<string>("EXAMPLES_NOTEPRINTF_PROGNAME")
                .Prompt("Program name")
                .Default("noteprintf")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesNoteprintfPriority = this.Config<int>("EXAMPLES_NOTEPRINTF_PRIORITY")
                .Prompt("Note printf task priority")
                .Default(100);

            ExamplesNoteprintfStacksize = this.Config<int>("EXAMPLES_NOTEPRINTF_STACKSIZE")
                .Prompt("Note printf stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
