using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.ShvTest;

internal sealed class ShvTestMenu : Menu
{
    public Config<bool> ExamplesShvTest { get; private set; } = null!;
    public Config<string> ExamplesShvTestProgname { get; private set; } = null!;
    public Config<int> ExamplesShvTestPriority { get; private set; } = null!;
    public Config<int> ExamplesShvTestStacksize { get; private set; } = null!;

    internal ShvTestMenu()
    {
        if (Symbols.NetutilsLibshvc.Value)
        {
            ExamplesShvTest = this.Config<bool>("EXAMPLES_SHV_TEST", isMenu: true)
                .Prompt("Silicon Heaven Protocol showcase")
                .Default(false)
                .Help("Enable the shv-test application, to show off the capabilities of the SHV protocol.");
        }

        if (ExamplesShvTest.Value)
        {
            ExamplesShvTestProgname = this.Config<string>("EXAMPLES_SHV_TEST_PROGNAME")
                .Prompt("shv-test App Name")
                .Default("shv_test")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesShvTestPriority = this.Config<int>("EXAMPLES_SHV_TEST_PRIORITY")
                .Prompt("shv-test task priority")
                .Default(100);

            ExamplesShvTestStacksize = this.Config<int>("EXAMPLES_SHV_TEST_STACKSIZE")
                .Prompt("shv-test task stack size")
                .Default(4096);
        }
    }
}
