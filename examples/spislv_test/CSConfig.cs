using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.SpislvTest;

internal sealed class SpislvTestMenu : Menu
{
    public Config<Tristate> ExamplesSpislv { get; private set; } = null!;
    public Config<string> ExamplesSpislvDefaultPath { get; private set; } = null!;
    public Config<string> ExamplesSpislvProgname { get; private set; } = null!;
    public Config<int> ExamplesSpislvPriority { get; private set; } = null!;
    public Config<int> ExamplesSpislvStacksize { get; private set; } = null!;

    internal SpislvTestMenu()
    {
        ExamplesSpislv = this.Config<Tristate>("EXAMPLES_SPISLV")
            .Prompt("\"SPI Slave Test\" example")
            .Default(static () => false)
            .Help("Enable the \"SPI Slave Test\" example.\nThis tool can be used together with the SPI tool to validate communication between two devices.");

        if (Symbols.ExamplesSpislv.Raw)
        {
            ExamplesSpislvDefaultPath = this.Config<string>("EXAMPLES_SPISLV_DEFAULT_PATH")
                .Prompt("Default SPI Slave device path")
                .Default("/dev/spislv0")
                .Help("Default path for SPI Slave device");

            ExamplesSpislvProgname = this.Config<string>("EXAMPLES_SPISLV_PROGNAME")
                .Prompt("Program name")
                .Default("spislv")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesSpislvPriority = this.Config<int>("EXAMPLES_SPISLV_PRIORITY")
                .Prompt("Spislv task priority")
                .Default(100);

            ExamplesSpislvStacksize = this.Config<int>("EXAMPLES_SPISLV_STACKSIZE")
                .Prompt("Spislv stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
