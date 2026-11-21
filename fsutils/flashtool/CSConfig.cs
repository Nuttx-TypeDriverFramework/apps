using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Fsutils.Flashtool;

internal sealed class FlashtoolMenu : Menu
{
    public Config<Tristate> FsutilsFlashtool { get; private set; } = null!;
    public Config<int> FsutilsFlashtoolStacksize { get; private set; } = null!;
    public Config<int> FsutilsFlashtoolPriority { get; private set; } = null!;

    internal FlashtoolMenu()
    {
        if (Symbols.Mtd.Value)
        {
            if (Symbols.Bch.Value)
            {
                FsutilsFlashtool = this.Config<Tristate>("FSUTILS_FLASHTOOL")
                    .Prompt("FLASH Tool Command")
                    .Default(static () => false)
                    .Help("Enable support for the FLASH tool.");
            }
        }

        if (Symbols.FsutilsFlashtool.Raw)
        {
            FsutilsFlashtoolStacksize = this.Config<int>("FSUTILS_FLASHTOOL_STACKSIZE")
                .Prompt("flashtool stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("This is the stack size that will be used when starting the flashtool.");

            FsutilsFlashtoolPriority = this.Config<int>("FSUTILS_FLASHTOOL_PRIORITY")
                .Prompt("flashtool priority")
                .Default(100)
                .Help("This is the task priority that will be used when starting the flashtool.");
        }
    }
}
