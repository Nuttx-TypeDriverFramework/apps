using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Charger;

internal sealed class ChargerMenu : Menu
{
    public Config<bool> ExamplesCharger { get; private set; } = null!;
    public Config<string> ExamplesChargerDevname { get; private set; } = null!;
    public Config<string> ExamplesChargerProgname { get; private set; } = null!;
    public Config<int> ExamplesChargerPriority { get; private set; } = null!;
    public Config<int> ExamplesChargerStacksize { get; private set; } = null!;

    internal ChargerMenu()
    {
        ExamplesCharger = this.Config<bool>("EXAMPLES_CHARGER")
            .Prompt("Battery charger example")
            .Default(false)
            .Help("This application is an example of using charger device.");

        if (ExamplesCharger.Value)
        {
            ExamplesChargerDevname = this.Config<string>("EXAMPLES_CHARGER_DEVNAME")
                .Prompt("Charger device name")
                .Default("/dev/bat")
                .Help("Set create charger device name.");

            ExamplesChargerProgname = this.Config<string>("EXAMPLES_CHARGER_PROGNAME")
                .Prompt("Program name")
                .Default("charger")
                .Help("This is the name of the program that will be use when the NSH ELF\nprogram is installed.");

            ExamplesChargerPriority = this.Config<int>("EXAMPLES_CHARGER_PRIORITY")
                .Prompt("charger task priority")
                .Default(100);

            ExamplesChargerStacksize = this.Config<int>("EXAMPLES_CHARGER_STACKSIZE")
                .Prompt("charger stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
