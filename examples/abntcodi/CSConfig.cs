using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Abntcodi;

internal sealed class AbntcodiMenu : Menu
{
    public Config<Tristate> ExamplesAbntcodi { get; private set; } = null!;
    public Config<string> ExamplesAbntcodiProgname { get; private set; } = null!;
    public Config<int> ExamplesAbntcodiPriority { get; private set; } = null!;
    public Config<int> ExamplesAbntcodiStacksize { get; private set; } = null!;

    internal AbntcodiMenu()
    {
        ExamplesAbntcodi = this.Config<Tristate>("EXAMPLES_ABNTCODI")
            .Prompt("ABNT CODI example")
            .Default(static () => false)
            .Help("Enable the ABNT CODI test example");
        if (Symbols.ExamplesAbntcodi.Raw)
        {
            Symbols.IndustryAbntCodiLib.Value = true;
        }

        if (Symbols.ExamplesAbntcodi.Raw)
        {
            ExamplesAbntcodiProgname = this.Config<string>("EXAMPLES_ABNTCODI_PROGNAME")
                .Prompt("Program name")
                .Default("abntcodi")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesAbntcodiPriority = this.Config<int>("EXAMPLES_ABNTCODI_PRIORITY")
                .Prompt("ABNTCODI task priority")
                .Default(100);

            ExamplesAbntcodiStacksize = this.Config<int>("EXAMPLES_ABNTCODI_STACKSIZE")
                .Prompt("ABNTCODI stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
