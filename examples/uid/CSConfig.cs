using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Uid;

internal sealed class UidMenu : Menu
{
    public Config<Tristate> ExamplesUid { get; private set; } = null!;
    public Config<string> ExamplesUidProgname { get; private set; } = null!;
    public Config<int> ExamplesUidPriority { get; private set; } = null!;
    public Config<int> ExamplesUidStacksize { get; private set; } = null!;

    internal UidMenu()
    {
        ExamplesUid = this.Config<Tristate>("EXAMPLES_UID")
            .Prompt("UID/GID example")
            .Default(static () => false)
            .Help("Enable the UID/GID example");

        if (Symbols.ExamplesUid.Raw)
        {
            ExamplesUidProgname = this.Config<string>("EXAMPLES_UID_PROGNAME")
                .Prompt("Program name")
                .Default("uid")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesUidPriority = this.Config<int>("EXAMPLES_UID_PRIORITY")
                .Prompt("UID/GID task priority")
                .Default(100);

            ExamplesUidStacksize = this.Config<int>("EXAMPLES_UID_STACKSIZE")
                .Prompt("UID/GID stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
