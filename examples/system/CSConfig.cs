using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.System;

internal sealed class SystemMenu : Menu
{
    public Config<Tristate> ExamplesSystem { get; private set; } = null!;
    public Config<string> ExamplesSystemProgname { get; private set; } = null!;
    public Config<int> ExamplesSystemPriority { get; private set; } = null!;
    public Config<int> ExamplesSystemStacksize { get; private set; } = null!;

    internal SystemMenu()
    {
        if (Symbols.SystemSystem.Value)
        {
            ExamplesSystem = this.Config<Tristate>("EXAMPLES_SYSTEM")
                .Prompt("System() example")
                .Default(static () => false)
                .Help("Enable the system() example");
        }

        if (Symbols.ExamplesSystem.Raw)
        {
            ExamplesSystemProgname = this.Config<string>("EXAMPLES_SYSTEM_PROGNAME")
                .Prompt("Program name")
                .Default("system")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesSystemPriority = this.Config<int>("EXAMPLES_SYSTEM_PRIORITY")
                .Prompt("System task priority")
                .Default(100);

            ExamplesSystemStacksize = this.Config<int>("EXAMPLES_SYSTEM_STACKSIZE")
                .Prompt("System stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
