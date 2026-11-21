using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Adc;

internal sealed class AdcMenu : Menu
{
    public Config<Tristate> ExamplesAdc { get; private set; } = null!;
    public Config<string> ExamplesAdcDevpath { get; private set; } = null!;
    public Config<int> ExamplesAdcNsamples { get; private set; } = null!;
    public Config<int> ExamplesAdcGroupsize { get; private set; } = null!;
    public Config<bool> ExamplesAdcSwtrig { get; private set; } = null!;

    internal AdcMenu()
    {
        if (Symbols.Adc.Value && Symbols.Boardctl.Value)
        {
            ExamplesAdc = this.Config<Tristate>("EXAMPLES_ADC")
                .Prompt("ADC example")
                .Default(static () => false)
                .Help("Enable the ADC example");
        }

        if (Symbols.ExamplesAdc.Raw)
        {
            ExamplesAdcDevpath = this.Config<string>("EXAMPLES_ADC_DEVPATH")
                .Prompt("ADC device path")
                .Default("/dev/adc0")
                .Help("The default path to the ADC device. Default: /dev/adc0");

            ExamplesAdcNsamples = this.Config<int>("EXAMPLES_ADC_NSAMPLES")
                .Prompt("Number of Sample Groups")
                .Default(0)
                .Help("This number of samples is collected and the program terminates.\nDefault:  0 (samples are collected indefinitely).");

            ExamplesAdcGroupsize = this.Config<int>("EXAMPLES_ADC_GROUPSIZE")
                .Prompt("Number of Samples per Group")
                .Default(4)
                .Help("The number of samples to read at once. Default: 4");

            ExamplesAdcSwtrig = this.Config<bool>("EXAMPLES_ADC_SWTRIG")
                .Prompt("Use software trigger")
                .Default(false)
                .Help("Some ADCs may be configured so there is no automatic or periodic\nconversion of samples.  Rather, the ADC sampling must be trigger by\nsoftware via an ioctl command.  Select this option only if\napplicable for your ADC configuration.  In this case, the test will\nissue the software trigger ioctl before attempting to read from the\nADC.");
        }
    }
}
