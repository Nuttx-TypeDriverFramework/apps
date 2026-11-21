using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Ads7046;

internal sealed class Ads7046Menu : Menu
{
    public Config<Tristate> ExamplesAds7046 { get; private set; } = null!;
    public Config<string> ExamplesAds7046Progname { get; private set; } = null!;
    public Config<int> ExamplesAds7046Priority { get; private set; } = null!;
    public Config<int> ExamplesAds7046Stacksize { get; private set; } = null!;
    public Config<string> ExamplesAds7046Devpath { get; private set; } = null!;

    internal Ads7046Menu()
    {
        if (Symbols.AdcAds7046.Value)
        {
            ExamplesAds7046 = this.Config<Tristate>("EXAMPLES_ADS7046")
                .Prompt("ADS7046 ADC example")
                .Default(static () => false)
                .Help("Enable the ADS7046 example");
        }

        if (Symbols.ExamplesAds7046.Raw)
        {
            ExamplesAds7046Progname = this.Config<string>("EXAMPLES_ADS7046_PROGNAME")
                .Prompt("Program name")
                .Default("ads7046")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesAds7046Priority = this.Config<int>("EXAMPLES_ADS7046_PRIORITY")
                .Prompt("ADS7046 task priority")
                .Default(100);

            ExamplesAds7046Stacksize = this.Config<int>("EXAMPLES_ADS7046_STACKSIZE")
                .Prompt("ADS7046 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesAds7046Devpath = this.Config<string>("EXAMPLES_ADS7046_DEVPATH")
                .Prompt("ADS7046 device path")
                .Default("/dev/adc0")
                .Help("The default path to the ADS7046 ADC device");
        }
    }
}
