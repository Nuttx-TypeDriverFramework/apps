using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Fsutils.Inifile;

internal sealed class InifileMenu : Menu
{
    public Config<bool> FsutilsInifile { get; private set; } = null!;
    public Config<int> FsutilsInifileMaxline { get; private set; } = null!;
    public Config<int> FsutilsInifileDebuglevel { get; private set; } = null!;

    internal InifileMenu()
    {
        FsutilsInifile = this.Config<bool>("FSUTILS_INIFILE", isMenu: true)
            .Prompt("INI File Parser")
            .Default(false)
            .Help("Enable support for a simple INI file parser.");

        if (FsutilsInifile.Value)
        {
            FsutilsInifileMaxline = this.Config<int>("FSUTILS_INIFILE_MAXLINE")
                .Prompt("Max line length")
                .Default(256)
                .Help("The largest line that the parser can expect to see in an INI file.");

            FsutilsInifileDebuglevel = this.Config<int>("FSUTILS_INIFILE_DEBUGLEVEL")
                .Prompt("Debug level")
                .Default(0)
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("2"))
                .Help("0=Debug off; 1=Print errors on console; 2=Print debug information\non the console.");
        }
    }
}
