using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Veml6070;

internal sealed class Veml6070Menu : Menu
{
    public Config<Tristate> ExamplesVeml6070 { get; private set; } = null!;
    public Config<string> ExamplesVeml6070Progname { get; private set; } = null!;
    public Config<int> ExamplesVeml6070Priority { get; private set; } = null!;
    public Config<int> ExamplesVeml6070Stacksize { get; private set; } = null!;

    internal Veml6070Menu()
    {
        if (Symbols.SensorsVeml6070.Value)
        {
            ExamplesVeml6070 = this.Config<Tristate>("EXAMPLES_VEML6070")
                .Prompt("VEML6070 UltraViolet sensor example")
                .Default(static () => false)
                .Help("Enable the VEML6070 example");
        }

        if (Symbols.ExamplesVeml6070.Raw)
        {
            ExamplesVeml6070Progname = this.Config<string>("EXAMPLES_VEML6070_PROGNAME")
                .Prompt("Program name")
                .Default("veml6070")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesVeml6070Priority = this.Config<int>("EXAMPLES_VEML6070_PRIORITY")
                .Prompt("VEML6070 task priority")
                .Default(100);

            ExamplesVeml6070Stacksize = this.Config<int>("EXAMPLES_VEML6070_STACKSIZE")
                .Prompt("VEML6070 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
