using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Libc.Wcstombs;

internal sealed class WcstombsMenu : Menu
{
    public Config<Tristate> TestingWcstombs { get; private set; } = null!;
    public Config<string> TestingWcstombsProgname { get; private set; } = null!;
    public Config<int> TestingWcstombsPriority { get; private set; } = null!;
    public Config<int> TestingWcstombsStacksize { get; private set; } = null!;

    internal WcstombsMenu()
    {
        if (Symbols.LibcLocale.Value)
        {
            TestingWcstombs = this.Config<Tristate>("TESTING_WCSTOMBS")
                .Prompt("wcstombs() test")
                .Default(static () => false)
                .Help("Enable wcstombs() test");
        }

        if (Symbols.TestingWcstombs.Raw)
        {
            TestingWcstombsProgname = this.Config<string>("TESTING_WCSTOMBS_PROGNAME")
                .Prompt("Program name")
                .Default("wcstombs")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            TestingWcstombsPriority = this.Config<int>("TESTING_WCSTOMBS_PRIORITY")
                .Prompt("wcstombs task priority")
                .Default(100);

            TestingWcstombsStacksize = this.Config<int>("TESTING_WCSTOMBS_STACKSIZE")
                .Prompt("wcstombs stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
