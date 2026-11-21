using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Apds9960;

internal sealed class Apds9960Menu : Menu
{
    public Config<Tristate> ExamplesApds9960 { get; private set; } = null!;
    public Config<string> ExamplesApds9960Progname { get; private set; } = null!;
    public Config<string> ExamplesApds9960Devname { get; private set; } = null!;
    public Config<int> ExamplesApds9960Priority { get; private set; } = null!;
    public Config<int> ExamplesApds9960Stacksize { get; private set; } = null!;

    internal Apds9960Menu()
    {
        if (Symbols.SensorsApds9960.Value)
        {
            ExamplesApds9960 = this.Config<Tristate>("EXAMPLES_APDS9960")
                .Prompt("APDS-9960 Test Application")
                .Default(static () => false)
                .Help("Enable the APDS-9960 test application.");
        }

        if (Symbols.ExamplesApds9960.Raw)
        {
            ExamplesApds9960Progname = this.Config<string>("EXAMPLES_APDS9960_PROGNAME")
                .Prompt("APDS-9960 Test Program name")
                .Default("apds9960")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesApds9960Devname = this.Config<string>("EXAMPLES_APDS9960_DEVNAME")
                .Prompt("APDS-9960 device file name")
                .Default("/dev/gest0")
                .Help("This is the name of device file name created by APDS9960 driver.");

            ExamplesApds9960Priority = this.Config<int>("EXAMPLES_APDS9960_PRIORITY")
                .Prompt("APDS-9960 Test task priority")
                .Default(100);

            ExamplesApds9960Stacksize = this.Config<int>("EXAMPLES_APDS9960_STACKSIZE")
                .Prompt("APDS-9960 Test stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
