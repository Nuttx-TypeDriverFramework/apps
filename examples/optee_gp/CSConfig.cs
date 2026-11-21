using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.OpteeGp;

internal sealed class OpteeGpMenu : Menu
{
    public Config<Tristate> ExamplesOpteeGp { get; private set; } = null!;
    public Config<string> ExamplesOpteeGpProgname { get; private set; } = null!;
    public Config<int> ExamplesOpteeGpPriority { get; private set; } = null!;
    public Config<int> ExamplesOpteeGpStacksize { get; private set; } = null!;

    internal OpteeGpMenu()
    {
        if (Symbols.Libteec.Value)
        {
            ExamplesOpteeGp = this.Config<Tristate>("EXAMPLES_OPTEE_GP")
                .Prompt("OP-TEE GP API client example")
                .Default(static () => false)
                .Help("Enable the OP-TEE GP API client example which uses libteec");
        }

        if (Symbols.ExamplesOpteeGp.Raw)
        {
            ExamplesOpteeGpProgname = this.Config<string>("EXAMPLES_OPTEE_GP_PROGNAME")
                .Prompt("Program name")
                .Default("optee_gp")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesOpteeGpPriority = this.Config<int>("EXAMPLES_OPTEE_GP_PRIORITY")
                .Prompt("OP-TEE GP task priority")
                .Default(100);

            ExamplesOpteeGpStacksize = this.Config<int>("EXAMPLES_OPTEE_GP_STACKSIZE")
                .Prompt("OP-TEE GP stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
