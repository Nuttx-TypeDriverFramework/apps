using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Popen;

internal sealed class PopenMenu : Menu
{
    public Config<Tristate> ExamplesPopen { get; private set; } = null!;
    public Config<string> ExamplesPopenProgname { get; private set; } = null!;
    public Config<int> ExamplesPopenPriority { get; private set; } = null!;
    public Config<int> ExamplesPopenStacksize { get; private set; } = null!;

    internal PopenMenu()
    {
        if (Symbols.SystemPopen.Value)
        {
            if (!Symbols.DisablePosixTimers.Value)
            {
                ExamplesPopen = this.Config<Tristate>("EXAMPLES_POPEN")
                    .Prompt("popen() example")
                    .Default(static () => false)
                    .Help("Enable the popen() example");
            }
        }

        if (Symbols.ExamplesPopen.Raw)
        {
            ExamplesPopenProgname = this.Config<string>("EXAMPLES_POPEN_PROGNAME")
                .Prompt("Program name")
                .Default("popen")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesPopenPriority = this.Config<int>("EXAMPLES_POPEN_PRIORITY")
                .Prompt("Popen task priority")
                .Default(100);

            ExamplesPopenStacksize = this.Config<int>("EXAMPLES_POPEN_STACKSIZE")
                .Prompt("Popen stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
