using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Arch.HimemTest;

internal sealed class HimemTestMenu : Menu
{
    public Config<Tristate> TestingHimemTest { get; private set; } = null!;
    public Config<string> TestingHimemTestProgname { get; private set; } = null!;
    public Config<int> TestingHimemTestPriority { get; private set; } = null!;
    public Config<int> TestingHimemTestStacksize { get; private set; } = null!;

    internal HimemTestMenu()
    {
        if (Symbols.Esp32SpiramBankswitchEnable.Value)
        {
            TestingHimemTest = this.Config<Tristate>("TESTING_HIMEM_TEST")
                .Prompt("HIMEM TEST APP")
                .Default(static () => false)
                .Help("Enable the himem cdev test");
        }

        if (Symbols.TestingHimemTest.Raw)
        {
            TestingHimemTestProgname = this.Config<string>("TESTING_HIMEM_TEST_PROGNAME")
                .Prompt("Program name")
                .Default("esp32himem_cdev")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            TestingHimemTestPriority = this.Config<int>("TESTING_HIMEM_TEST_PRIORITY")
                .Prompt("himem test app task priority")
                .Default(100);

            TestingHimemTestStacksize = this.Config<int>("TESTING_HIMEM_TEST_STACKSIZE")
                .Prompt("himem test app stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
