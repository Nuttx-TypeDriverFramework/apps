using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Fs.Fstest;

internal sealed class FstestMenu : Menu
{
    public Config<Tristate> TestingFstest { get; private set; } = null!;
    public Config<string> TestingFstestProgname { get; private set; } = null!;
    public Config<int> TestingFstestPriority { get; private set; } = null!;
    public Config<int> TestingFstestStacksize { get; private set; } = null!;
    public Config<int> TestingFstestMaxname { get; private set; } = null!;
    public Config<int> TestingFstestMaxfile { get; private set; } = null!;
    public Config<int> TestingFstestMaxio { get; private set; } = null!;
    public Config<int> TestingFstestMaxopen { get; private set; } = null!;
    public Config<string> TestingFstestMountpt { get; private set; } = null!;
    public Config<int> TestingFstestNloops { get; private set; } = null!;
    public Config<bool> TestingFstestSpiffs { get; private set; } = null!;
    public Config<bool> TestingFstestVerbose { get; private set; } = null!;
    public Config<bool> TestingFstestPoweroff { get; private set; } = null!;

    internal FstestMenu()
    {
        TestingFstest = this.Config<Tristate>("TESTING_FSTEST")
            .Prompt("Generic file system test")
            .Default(static () => false)
            .Help("Enable the generic file system test");

        if (Symbols.TestingFstest.Raw)
        {
            TestingFstestProgname = this.Config<string>("TESTING_FSTEST_PROGNAME")
                .Prompt("Program name")
                .Default("fstest")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            TestingFstestPriority = this.Config<int>("TESTING_FSTEST_PRIORITY")
                .Prompt("FS test task priority")
                .Default(100);

            TestingFstestStacksize = this.Config<int>("TESTING_FSTEST_STACKSIZE")
                .Prompt("FS test stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            TestingFstestMaxname = this.Config<int>("TESTING_FSTEST_MAXNAME")
                .Prompt("Max name size")
                .Default(32)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("255"))
                .Help("Determines the maximum size of names used in the filesystem");

            TestingFstestMaxfile = this.Config<int>("TESTING_FSTEST_MAXFILE")
                .Prompt("Max file size")
                .Default(8192)
                .Help("Determines the maximum size of a file");

            TestingFstestMaxio = this.Config<int>("TESTING_FSTEST_MAXIO")
                .Prompt("Max I/O")
                .Default(347);

            TestingFstestMaxopen = this.Config<int>("TESTING_FSTEST_MAXOPEN")
                .Prompt("Max open files")
                .Default(512);

            TestingFstestMountpt = this.Config<string>("TESTING_FSTEST_MOUNTPT")
                .Prompt("FSTEST mountpoint");

            TestingFstestNloops = this.Config<int>("TESTING_FSTEST_NLOOPS")
                .Prompt("Number of test loops")
                .Default(100);

            if (Symbols.FsSpiffs.Value && Symbols.Experimental.Value)
            {
                TestingFstestSpiffs = this.Config<bool>("TESTING_FSTEST_SPIFFS")
                    .Prompt("Enable SPIFFS testing")
                    .Default(true)
                    .Help("SPIFFS garbage collection and integrity checking will be performed\nafter each pass through the test.\n\nIf this option is not selected then the SPIFFS FLASH will be be\nreclaimed on-demand when there is no longer any available FLASH.\n\nMarked EXPERIMENTAL because it interferes with test performance.");
            }

            TestingFstestVerbose = this.Config<bool>("TESTING_FSTEST_VERBOSE")
                .Prompt("Verbose output")
                .Default(false);

            if (Symbols.BoardctlPoweroff.Value)
            {
                TestingFstestPoweroff = this.Config<bool>("TESTING_FSTEST_POWEROFF")
                    .Prompt("Terminate on test completion")
                    .Default(false);
            }
        }
    }
}
