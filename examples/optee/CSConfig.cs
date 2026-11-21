using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Optee;

internal sealed class OpteeMenu : Menu
{
    public Config<Tristate> ExamplesOptee { get; private set; } = null!;
    public Config<string> ExamplesOpteeProgname { get; private set; } = null!;
    public Config<int> ExamplesOpteePriority { get; private set; } = null!;
    public Config<int> ExamplesOpteeStacksize { get; private set; } = null!;

    internal OpteeMenu()
    {
        ExamplesOptee = this.Config<Tristate>("EXAMPLES_OPTEE")
            .Prompt("OP-TEE client example")
            .Default(static () => false)
            .Help("Enable the OP-TEE client example");

        if (Symbols.ExamplesOptee.Raw)
        {
            ExamplesOpteeProgname = this.Config<string>("EXAMPLES_OPTEE_PROGNAME")
                .Prompt("Program name")
                .Default("optee")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesOpteePriority = this.Config<int>("EXAMPLES_OPTEE_PRIORITY")
                .Prompt("OP-TEE task priority")
                .Default(100);

            ExamplesOpteeStacksize = this.Config<int>("EXAMPLES_OPTEE_STACKSIZE")
                .Prompt("OP-TEE stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
