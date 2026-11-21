using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Cordic;

internal sealed class CordicMenu : Menu
{
    public Config<Tristate> ExamplesCordic { get; private set; } = null!;
    public Config<string> ExamplesCordicDevpath { get; private set; } = null!;
    public Config<string> ExamplesCordicProgname { get; private set; } = null!;
    public Config<int> ExamplesCordicPriority { get; private set; } = null!;
    public Config<int> ExamplesCordicStacksize { get; private set; } = null!;

    internal CordicMenu()
    {
        ExamplesCordic = this.Config<Tristate>("EXAMPLES_CORDIC")
            .Prompt("CORDIC example")
            .Default(static () => false)
            .Help("Enable the CORDIC example");

        if (Symbols.ExamplesCordic.Raw)
        {
            ExamplesCordicDevpath = this.Config<string>("EXAMPLES_CORDIC_DEVPATH")
                .Prompt("CORDIC Device Path")
                .Default("/dev/cordic0")
                .Help("The device path");

            ExamplesCordicProgname = this.Config<string>("EXAMPLES_CORDIC_PROGNAME")
                .Prompt("Program name")
                .Default("cordic")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesCordicPriority = this.Config<int>("EXAMPLES_CORDIC_PRIORITY")
                .Prompt("CORDIC task priority")
                .Default(100);

            ExamplesCordicStacksize = this.Config<int>("EXAMPLES_CORDIC_STACKSIZE")
                .Prompt("CORDIC stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
