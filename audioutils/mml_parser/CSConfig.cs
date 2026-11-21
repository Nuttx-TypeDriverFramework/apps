using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Audioutils.MmlParser;

internal sealed class MmlParserMenu : Menu
{
    public Config<bool> AudioutilsMmlparserLib { get; private set; } = null!;

    internal MmlParserMenu()
    {
        AudioutilsMmlparserLib = this.Config<bool>("AUDIOUTILS_MMLPARSER_LIB")
            .Prompt("Music Macro Language(MML) Library")
            .Default(false)
            .Help("Enable support for the Music Macro Language library.");
    }
}
