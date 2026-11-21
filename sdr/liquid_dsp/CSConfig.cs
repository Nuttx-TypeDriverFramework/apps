using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Sdr.LiquidDsp;

internal sealed class LiquidDspMenu : Menu
{
    public Config<bool> SdrLiquidDsp { get; private set; } = null!;

    internal LiquidDspMenu()
    {
        SdrLiquidDsp = this.Config<bool>("SDR_LIQUID_DSP")
            .Prompt("Liquid DSP Library")
            .Default(false)
            .Help("Enable the Liquid DSP Library - https://liquidsdr.org");
    }
}
