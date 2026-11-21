using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Fs.Fatutf8;

internal sealed class Fatutf8Menu : Menu
{
    public Config<Tristate> TestingFatutf8 { get; private set; } = null!;
    public Config<string> TestingFatutf8Progname { get; private set; } = null!;
    public Config<int> TestingFatutf8Priority { get; private set; } = null!;
    public Config<int> TestingFatutf8Stacksize { get; private set; } = null!;

    internal Fatutf8Menu()
    {
        TestingFatutf8 = this.Config<Tristate>("TESTING_FATUTF8")
            .Prompt("FAT UTF8 test")
            .Default(static () => false)
            .Help("Enable FAT UTF8 test\n\nFor the tests to be successful, you need to enable\nCONFIG_FAT_LFN, CONFIG_FAT_LFN_UTF8.");

        if (Symbols.TestingFatutf8.Raw)
        {
            TestingFatutf8Progname = this.Config<string>("TESTING_FATUTF8_PROGNAME")
                .Prompt("Program name")
                .Default("fatutf8")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            TestingFatutf8Priority = this.Config<int>("TESTING_FATUTF8_PRIORITY")
                .Prompt("FAT UTF8 test task priority")
                .Default(100);

            TestingFatutf8Stacksize = this.Config<int>("TESTING_FATUTF8_STACKSIZE")
                .Prompt("FAT UTF8 test stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
