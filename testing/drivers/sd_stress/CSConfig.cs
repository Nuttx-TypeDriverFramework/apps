using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Drivers.SdStress;

internal sealed class SdStressMenu : Menu
{
    public Config<Tristate> TestingSdStress { get; private set; } = null!;
    public Config<string> TestingSdStressProgname { get; private set; } = null!;
    public Config<int> TestingSdStressPriority { get; private set; } = null!;
    public Config<int> TestingSdStressStacksize { get; private set; } = null!;
    public Config<string> TestingSdStressDevice { get; private set; } = null!;

    internal SdStressMenu()
    {
        if (Symbols.AllowBsdComponents.Value)
        {
            TestingSdStress = this.Config<Tristate>("TESTING_SD_STRESS")
                .Prompt("SD stress program")
                .Default(static () => false)
                .Help("SD stress application based on https://github.com/PX4/PX4-Autopilot/blob/main/src/systemcmds/sd_stress/sd_stress.cpp");
        }

        if (Symbols.TestingSdStress.Raw)
        {
            TestingSdStressProgname = this.Config<string>("TESTING_SD_STRESS_PROGNAME")
                .Prompt("Program name")
                .Default("sdstress")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            TestingSdStressPriority = this.Config<int>("TESTING_SD_STRESS_PRIORITY")
                .Prompt("SD stress task priority")
                .Default(100);

            TestingSdStressStacksize = this.Config<int>("TESTING_SD_STRESS_STACKSIZE")
                .Prompt("SD stress stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            TestingSdStressDevice = this.Config<string>("TESTING_SD_STRESS_DEVICE")
                .Prompt("SD / MMC mount point")
                .Default("/mnt");
        }
    }
}
