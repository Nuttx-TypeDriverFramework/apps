using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Cmocka;

internal sealed class CmockaMenu : Menu
{
    public Config<bool> TestingCmocka { get; private set; } = null!;
    public Config<Tristate> TestingCmockaProg { get; private set; } = null!;
    public Config<string> TestingCmockaProgname { get; private set; } = null!;
    public Config<int> TestingCmockaPriority { get; private set; } = null!;
    public Config<int> TestingCmockaStacksize { get; private set; } = null!;
    public Config<bool> TestingCmockaLeakdetect { get; private set; } = null!;

    internal CmockaMenu()
    {
        if (Symbols.LibcRegex.Value)
        {
            TestingCmocka = this.Config<bool>("TESTING_CMOCKA")
                .Prompt("Enable libcmocka")
                .Default(false)
                .Help("Enable libcmocka and run all testcases");
        }

        if (TestingCmocka.Value)
        {
            TestingCmockaProg = this.Config<Tristate>("TESTING_CMOCKA_PROG")
                .Prompt("Compile cmocka binary")
                .Default(static () => false)
                .Help("Instead of just compiling cmocka as a library, the 'cmocka' binary is\nalso included.");

            if (Symbols.TestingCmockaProg.Raw)
            {
                TestingCmockaProgname = this.Config<string>("TESTING_CMOCKA_PROGNAME")
                    .Prompt("Program name")
                    .Default("cmocka")
                    .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

                TestingCmockaPriority = this.Config<int>("TESTING_CMOCKA_PRIORITY")
                    .Prompt("cmocka test task priority")
                    .Default(100);

                TestingCmockaStacksize = this.Config<int>("TESTING_CMOCKA_STACKSIZE")
                    .Prompt("cmocka test stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);
            }

            TestingCmockaLeakdetect = this.Config<bool>("TESTING_CMOCKA_LEAKDETECT")
                .Prompt("Detect leaks")
                .Default(false)
                .Help("Memory leaks can be checked using cmocka, please use in a local\nenvironment.");
        }
    }
}
