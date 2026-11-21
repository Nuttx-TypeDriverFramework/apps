using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Userfs;

internal sealed class UserfsMenu : Menu
{
    public Config<Tristate> ExamplesUserfs { get; private set; } = null!;
    public Config<string> ExamplesUserfsProgname { get; private set; } = null!;
    public Config<int> ExamplesUserfsPriority { get; private set; } = null!;
    public Config<int> ExamplesUserfsStacksize { get; private set; } = null!;

    internal UserfsMenu()
    {
        if (Symbols.FsUserfs.Value)
        {
            ExamplesUserfs = this.Config<Tristate>("EXAMPLES_USERFS")
                .Prompt("UserFS test")
                .Default(static () => false)
                .Help("Enables a simple test of the UserFS");
        }

        if (Symbols.ExamplesUserfs.Raw)
        {
            ExamplesUserfsProgname = this.Config<string>("EXAMPLES_USERFS_PROGNAME")
                .Prompt("Program name")
                .Default("userfs")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesUserfsPriority = this.Config<int>("EXAMPLES_USERFS_PRIORITY")
                .Prompt("UserFS task priority")
                .Default(100);

            ExamplesUserfsStacksize = this.Config<int>("EXAMPLES_USERFS_STACKSIZE")
                .Prompt("UserFS stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
