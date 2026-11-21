using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Libtest;

internal sealed class LibtestMenu : Menu
{
    public Config<bool> ExamplesLibtest { get; private set; } = null!;
    public Config<Tristate> ExamplesLibtestCmdtool { get; private set; } = null!;
    public Config<string> ExamplesLibtestProgname { get; private set; } = null!;
    public Config<int> ExamplesLibtestPriority { get; private set; } = null!;
    public Config<int> ExamplesLibtestStacksize { get; private set; } = null!;

    internal LibtestMenu()
    {
        ExamplesLibtest = this.Config<bool>("EXAMPLES_LIBTEST")
            .Prompt("Static library Example")
            .Default(false)
            .Help("Enable the static library example");

        if (ExamplesLibtest.Value)
        {
            ExamplesLibtestCmdtool = this.Config<Tristate>("EXAMPLES_LIBTEST_CMDTOOL")
                .Prompt("Static library Command Line Tool")
                .Default(static () => false)
                .Help("By default, static library example is build as only a library.\nIf this option is selected than a simple command line tool that\ncan be ran from NSH will also be generated.");

            ExamplesLibtestProgname = this.Config<string>("EXAMPLES_LIBTEST_PROGNAME")
                .Prompt("Static library program name")
                .Default("libtest")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesLibtestPriority = this.Config<int>("EXAMPLES_LIBTEST_PRIORITY")
                .Prompt("Static library task priority")
                .Default(100);

            ExamplesLibtestStacksize = this.Config<int>("EXAMPLES_LIBTEST_STACKSIZE")
                .Prompt("Static library stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
