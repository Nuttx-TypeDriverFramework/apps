using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Audioutils.Fmsynth;

internal sealed class FmsynthMenu : Menu
{
    public Config<bool> AudioutilsFmsynthLib { get; private set; } = null!;

    internal FmsynthMenu()
    {
        AudioutilsFmsynthLib = this.Config<bool>("AUDIOUTILS_FMSYNTH_LIB")
            .Prompt("FM Synthesizer Library")
            .Default(false)
            .Help("Enable support for the FM Synthesizer library.");
    }
}
