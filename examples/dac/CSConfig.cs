using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Dac;

internal sealed class DacMenu : Menu
{
    public Config<Tristate> ExamplesDac { get; private set; } = null!;
    public Config<string> ExamplesDacDevpath { get; private set; } = null!;

    internal DacMenu()
    {
        if (Symbols.Dac.Value)
        {
            ExamplesDac = this.Config<Tristate>("EXAMPLES_DAC")
                .Prompt("DAC tool")
                .Default(static () => false)
                .Help("Enable support for the DAC tool.");
        }

        if (Symbols.ExamplesDac.Raw)
        {
            ExamplesDacDevpath = this.Config<string>("EXAMPLES_DAC_DEVPATH")
                .Prompt("DAC device path")
                .Default("/dev/dac0")
                .Help("The default path to the DAC device. Default: /dev/dac0");
        }
    }
}
