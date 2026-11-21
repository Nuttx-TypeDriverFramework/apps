using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.I2sloop;

internal sealed class I2sloopMenu : Menu
{
    public Config<Tristate> ExamplesI2sloop { get; private set; } = null!;

    internal I2sloopMenu()
    {
        if (Symbols.I2s.Value && Symbols.Audio.Value && Symbols.DriversAudio.Value && Symbols.AudioI2schar.Value && Symbols.EnableAllSignals.Value)
        {
            ExamplesI2sloop = this.Config<Tristate>("EXAMPLES_I2SLOOP")
                .Prompt("I2S loopback test")
                .Default(static () => false)
                .Help("Enable the I2S loopback test");
        }
    }
}
