using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.XbcTest;

internal sealed class XbcTestMenu : Menu
{
    public Config<Tristate> ExamplesXbcTest { get; private set; } = null!;
    public Config<string> ExamplesXbcTestProgname { get; private set; } = null!;
    public Config<string> ExamplesXbcDevname { get; private set; } = null!;
    public Config<int> ExamplesXbcTestPriority { get; private set; } = null!;
    public Config<int> ExamplesXbcTestStacksize { get; private set; } = null!;

    internal XbcTestMenu()
    {
        if (Symbols.Usbhost.Value)
        {
            if (!Symbols.UsbhostIntDisable.Value)
            {
                ExamplesXbcTest = this.Config<Tristate>("EXAMPLES_XBC_TEST")
                    .Prompt("XBox Controller Test example")
                    .Default(static () => false)
                    .Help("Enable the XBox Controller Test example");
            }
        }

        if (Symbols.ExamplesXbcTest.Raw)
        {
            ExamplesXbcTestProgname = this.Config<string>("EXAMPLES_XBC_TEST_PROGNAME")
                .Prompt("Program name")
                .Default("xbc_test")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesXbcDevname = this.Config<string>("EXAMPLES_XBC_DEVNAME")
                .Prompt("XBox Controller Device Name")
                .Default("/dev/xboxa")
                .Help("Name of XBox controller device to be used. Default: \"/dev/xboxa\"");

            ExamplesXbcTestPriority = this.Config<int>("EXAMPLES_XBC_TEST_PRIORITY")
                .Prompt("Xbc_test task priority")
                .Default(100);

            ExamplesXbcTestStacksize = this.Config<int>("EXAMPLES_XBC_TEST_STACKSIZE")
                .Prompt("XBox Controller Test stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
