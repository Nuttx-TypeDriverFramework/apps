using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Zerocross;

internal sealed class ZerocrossMenu : Menu
{
    public Config<Tristate> ExamplesZerocross { get; private set; } = null!;
    public Config<string> ExamplesZerocrossDevname { get; private set; } = null!;
    public Config<int> ExamplesZerocrossSigno { get; private set; } = null!;

    internal ZerocrossMenu()
    {
        if (Symbols.SensorsZerocross.Value && Symbols.EnableAllSignals.Value)
        {
            ExamplesZerocross = this.Config<Tristate>("EXAMPLES_ZEROCROSS")
                .Prompt("Zero Cross Detection example")
                .Default(static () => false)
                .Help("Enable the zero cross detection example");
        }

        if (Symbols.ExamplesZerocross.Raw)
        {
            ExamplesZerocrossDevname = this.Config<string>("EXAMPLES_ZEROCROSS_DEVNAME")
                .Prompt("Zero Cross device name")
                .Default("/dev/zc0");

            ExamplesZerocrossSigno = this.Config<int>("EXAMPLES_ZEROCROSS_SIGNO")
                .Prompt("Zero Cross signal")
                .Default(32);
        }
    }
}
