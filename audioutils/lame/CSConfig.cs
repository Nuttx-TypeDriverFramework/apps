using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Audioutils.Lame;

internal sealed class LameMenu : Menu
{
    public Config<bool> AudioutilsLame { get; private set; } = null!;

    internal LameMenu()
    {
        AudioutilsLame = this.Config<bool>("AUDIOUTILS_LAME")
            .Prompt("Enable LAME MP3 Encoder")
            .Default(false);
    }
}
