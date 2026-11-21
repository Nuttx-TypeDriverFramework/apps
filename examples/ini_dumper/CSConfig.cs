using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.IniDumper;

internal sealed class IniDumperMenu : Menu
{
    public Config<Tristate> ExamplesIniDumper { get; private set; } = null!;
    public Config<string> ExamplesIniDumperProgname { get; private set; } = null!;
    public Config<int> ExamplesIniDumperPriority { get; private set; } = null!;
    public Config<int> ExamplesIniDumperStacksize { get; private set; } = null!;

    internal IniDumperMenu()
    {
        if (Symbols.FsutilsInih.Value)
        {
            ExamplesIniDumper = this.Config<Tristate>("EXAMPLES_INI_DUMPER")
                .Prompt("ini dumper example")
                .Default(static () => false)
                .Help("Enable ini dumper example program which uses inih");

            if (Symbols.ExamplesIniDumper.Raw)
            {
                ExamplesIniDumperProgname = this.Config<string>("EXAMPLES_INI_DUMPER_PROGNAME")
                    .Prompt("Program name")
                    .Default("ini_dumper")
                    .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

                ExamplesIniDumperPriority = this.Config<int>("EXAMPLES_INI_DUMPER_PRIORITY")
                    .Prompt("ini dumper example task priority")
                    .Default(100);

                ExamplesIniDumperStacksize = this.Config<int>("EXAMPLES_INI_DUMPER_STACKSIZE")
                    .Prompt("ini dumper example stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);
            }
        }
    }
}
