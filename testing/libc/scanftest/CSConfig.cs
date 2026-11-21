using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Libc.Scanftest;

internal sealed class ScanftestMenu : Menu
{
    public Config<Tristate> TestingScanftest { get; private set; } = null!;
    public Config<string> TestingScanftestProgname { get; private set; } = null!;
    public Config<int> TestingScanftestPriority { get; private set; } = null!;
    public Config<int> TestingScanftestStacksize { get; private set; } = null!;
    public Config<string> TestingScanftestFname { get; private set; } = null!;

    internal ScanftestMenu()
    {
        if (Symbols.LibcScanset.Value)
        {
            TestingScanftest = this.Config<Tristate>("TESTING_SCANFTEST")
                .Prompt("sscanf() test")
                .Default(static () => false)
                .Help("Enable sscanf() test\n\nFor all tests to be successful, you need to enable\nCONFIG_LIBC_FLOATINGPOINT and CONFIG_LIBC_SCANSET in addition.");
        }

        if (Symbols.TestingScanftest.Raw)
        {
            TestingScanftestProgname = this.Config<string>("TESTING_SCANFTEST_PROGNAME")
                .Prompt("Program name")
                .Default("scanftest")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            TestingScanftestPriority = this.Config<int>("TESTING_SCANFTEST_PRIORITY")
                .Prompt("Scanftest task priority")
                .Default(100);

            TestingScanftestStacksize = this.Config<int>("TESTING_SCANFTEST_STACKSIZE")
                .Prompt("Scanftest stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            TestingScanftestFname = this.Config<string>("TESTING_SCANFTEST_FNAME")
                .Prompt("Scanftest file name")
                .Default("/mnt/fs/test.txt")
                .Help("Path to the file for test writes/reads.");
        }
    }
}
