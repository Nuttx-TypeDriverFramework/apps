using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.ShvNxbootUpdater;

internal sealed class ShvNxbootUpdaterMenu : Menu
{
    public Config<bool> ExamplesShvNxbootUpdater { get; private set; } = null!;
    public Config<string> ExamplesShvNxbootUpdaterProgname { get; private set; } = null!;
    public Config<int> ExamplesShvNxbootUpdaterPriority { get; private set; } = null!;
    public Config<int> ExamplesShvNxbootUpdaterStacksize { get; private set; } = null!;

    internal ShvNxbootUpdaterMenu()
    {
        if (Symbols.NetutilsLibshvc.Value && Symbols.EnableAllSignals.Value)
        {
            ExamplesShvNxbootUpdater = this.Config<bool>("EXAMPLES_SHV_NXBOOT_UPDATER", isMenu: true)
                .Prompt("Silicon Heaven Firmware updates for NXBoot")
                .Default(false)
                .Help("Enable the shv-nxboot-updater application.");
        }

        if (ExamplesShvNxbootUpdater.Value)
        {
            ExamplesShvNxbootUpdaterProgname = this.Config<string>("EXAMPLES_SHV_NXBOOT_UPDATER_PROGNAME")
                .Prompt("shv-nxboot-updater App Name")
                .Default("shv_nxboot_updater")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesShvNxbootUpdaterPriority = this.Config<int>("EXAMPLES_SHV_NXBOOT_UPDATER_PRIORITY")
                .Prompt("shv-nxboot-updater task priority")
                .Default(100);

            ExamplesShvNxbootUpdaterStacksize = this.Config<int>("EXAMPLES_SHV_NXBOOT_UPDATER_STACKSIZE")
                .Prompt("shv-nxboot-updater task stack size")
                .Default(4096);
        }
    }
}
