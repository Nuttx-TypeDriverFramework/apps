using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Ostest;

internal sealed class OstestMenu : Menu
{
    public Config<Tristate> TestingOstest { get; private set; } = null!;
    public Config<int> TestingOstestLoops { get; private set; } = null!;
    public Config<int> TestingOstestStacksize { get; private set; } = null!;
    public Config<int> TestingOstestNbarrierThreads { get; private set; } = null!;
    public Config<bool> TestingOstestAio { get; private set; } = null!;
    public Config<string> TestingOstestAiopath { get; private set; } = null!;
    public Config<int> TestingOstestRrRange { get; private set; } = null!;
    public Config<int> TestingOstestRrRuns { get; private set; } = null!;
    public Config<bool> TestingOstestFputestdisable { get; private set; } = null!;
    public Config<int> TestingOstestFpuloops { get; private set; } = null!;
    public Config<int> TestingOstestFpumsdelay { get; private set; } = null!;
    public Config<int> TestingOstestFpupriority { get; private set; } = null!;
    public Config<int> TestingOstestFpustacksize { get; private set; } = null!;
    public Config<bool> TestingOstestWaitresult { get; private set; } = null!;
    public Config<bool> TestingOstestPoweroff { get; private set; } = null!;
    public Config<int> TestingOstestSpinlockThreads { get; private set; } = null!;
    public Config<int> TestLoopScale { get; private set; } = null!;

    internal OstestMenu()
    {
        TestingOstest = this.Config<Tristate>("TESTING_OSTEST")
            .Prompt("OS test example")
            .Default(static () => false)
            .Help("Enable the OS test example");

        if (Symbols.TestingOstest.Raw)
        {
            TestingOstestLoops = this.Config<int>("TESTING_OSTEST_LOOPS")
                .Prompt("OS test loop")
                .Default(1)
                .Help("Used to control the number of executions of the test.  If undefined, the test\nexecutes one time.  If defined to be zero, the test runs forever.");

            TestingOstestStacksize = this.Config<int>("TESTING_OSTEST_STACKSIZE")
                .Prompt("OS test stack size")
                .Default(8192)
                .Help("Size of the stack used to create the ostest task.  Default is 8192.");

            TestingOstestNbarrierThreads = this.Config<int>("TESTING_OSTEST_NBARRIER_THREADS")
                .Prompt("Number of barrier threads")
                .Default(8)
                .Help("Specifies the number of threads to create in the barrier test.  The default\nis 8 but a smaller number may be needed on systems without sufficient memory\nto start so many threads.");

            if (Symbols.FsAio.Value)
            {
                TestingOstestAio = this.Config<bool>("TESTING_OSTEST_AIO")
                    .Prompt("Asynchronous I/O Tests")
                    .Default(false)
                    .Help("Enables test of asynchronous I/O.  You must have a mounted, writable\ndirectory in place to use this test.");
            }

            if (TestingOstestAio.Value)
            {
                TestingOstestAiopath = this.Config<string>("TESTING_OSTEST_AIOPATH")
                    .Prompt("Scratch file path")
                    .Default("/tmp")
                    .Help("This is the location of a directory in a mounted file system that\nthe AIO test can write into.");
            }

            TestingOstestRrRange = this.Config<int>("TESTING_OSTEST_RR_RANGE")
                .Prompt("Round-robin test - end of search range")
                .Default(30000)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("32767"))
                .Help("During round-robin scheduling test two threads are created. Each of the threads\nsearches for prime numbers in the configurable range, doing that configurable\nnumber of times.\n\nThis value specifies the end of search range and together with number of runs\nallows to configure the length of this test - it should last at least a few\ntens of seconds. Allowed values [1; 32767], default 30000");

            TestingOstestRrRuns = this.Config<int>("TESTING_OSTEST_RR_RUNS")
                .Prompt("Round-robin test - number of runs")
                .Default(10)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("32767"))
                .Help("During round-robin scheduling test two threads are created. Each of the threads\nsearches for prime numbers in the configurable range, doing that configurable\nnumber of times.\n\nThis value specifies the number of times the thread searches the range for\nprime numbers and together with end of search range allows to configure the\nlength of this test - it should last at least a few tens of seconds. Allowed\nvalues [1; 32767], default 10");

            if (Symbols.ArchFpu.Value && Symbols.SchedWaitpid.Value)
            {
                TestingOstestFputestdisable = this.Config<bool>("TESTING_OSTEST_FPUTESTDISABLE")
                    .Prompt("Disable FPU test")
                    .Default(false);

                if (!TestingOstestFputestdisable.Value)
                {
                    TestingOstestFpuloops = this.Config<int>("TESTING_OSTEST_FPULOOPS")
                        .Prompt("Number of FPU test loops")
                        .Default(16);

                    TestingOstestFpumsdelay = this.Config<int>("TESTING_OSTEST_FPUMSDELAY")
                        .Prompt("FPU test delay (MSec)")
                        .Default(750);

                    TestingOstestFpupriority = this.Config<int>("TESTING_OSTEST_FPUPRIORITY")
                        .Prompt("FPU test thread priority")
                        .Default(100);

                    TestingOstestFpustacksize = this.Config<int>("TESTING_OSTEST_FPUSTACKSIZE")
                        .Prompt("FPU test thread stack size")
                        .Default(static () => Symbols.DefaultTaskStacksize.Raw);
                }
            }

            if (Symbols.SchedWaitpid.Value)
            {
                TestingOstestWaitresult = this.Config<bool>("TESTING_OSTEST_WAITRESULT")
                    .Prompt("Wait and return test result")
                    .Default(true);
            }

            if (Symbols.BoardctlPoweroff.Value && TestingOstestWaitresult.Value)
            {
                TestingOstestPoweroff = this.Config<bool>("TESTING_OSTEST_POWEROFF")
                    .Prompt("Terminate on test completion")
                    .Default(false);
            }

            TestingOstestSpinlockThreads = this.Config<int>("TESTING_OSTEST_SPINLOCK_THREADS")
                .Prompt("Number of spinlock test threads")
                .Default(2)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("32"));

            TestLoopScale = this.Config<int>("TEST_LOOP_SCALE")
                .Prompt("Loop scale of spinlock test (N x 10,000)")
                .Default(100);
        }
    }
}
