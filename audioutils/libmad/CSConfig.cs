using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Audioutils.Libmad;

internal sealed class LibmadMenu : Menu
{
    public Config<bool> AudioutilsLibmad { get; private set; } = null!;

    internal LibmadMenu()
    {
        AudioutilsLibmad = this.Config<bool>("AUDIOUTILS_LIBMAD")
            .Prompt("Enable libmad")
            .Default(false);
    }
}
