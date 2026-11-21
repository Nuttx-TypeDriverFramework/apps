using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Testsuites;

internal sealed class TestsuitesMenu : Menu
{
    public Config<Tristate> TestsTestsuites { get; private set; } = null!;
    public TestsuitesTestsuiteCasesMenu TestsuiteCases { get; private set; } = null!;

    internal TestsuitesMenu()
    {
        if (Symbols.TestingCmocka.Value)
        {
            TestsTestsuites = this.Config<Tristate>("TESTS_TESTSUITES")
                .Prompt("vela test suite")
                .Default(static () => false)
                .Help("Enable testsuites for the vela");
        }

        if (Symbols.TestsTestsuites.Raw)
        {
            TestsuiteCases = this.Add(new TestsuitesTestsuiteCasesMenu());
        }
    }
}

internal sealed class TestsuitesTestsuiteCasesMenu : Menu
{
    public Config<string> TestsTestsuitesMountDir { get; private set; } = null!;
    public Config<int> TestsTestsuitesPriority { get; private set; } = null!;
    public Config<int> TestsTestsuitesStacksize { get; private set; } = null!;
    public Config<bool> CmFsTest { get; private set; } = null!;
    public Config<bool> CmSchedTest { get; private set; } = null!;
    public Config<bool> CmMmTest { get; private set; } = null!;
    public Config<bool> CmTimeTest { get; private set; } = null!;
    public Config<bool> CmPthreadTest { get; private set; } = null!;
    public Config<bool> CmSocketTest { get; private set; } = null!;
    public Config<bool> CmSyscallTest { get; private set; } = null!;
    public Config<bool> CmMutexTest { get; private set; } = null!;

    internal TestsuitesTestsuiteCasesMenu() : base("Testsuite cases")
    {
        TestsTestsuitesMountDir = this.Config<string>("TESTS_TESTSUITES_MOUNT_DIR")
            .Prompt("Mount directory for the testsuites")
            .Default("/data");

        TestsTestsuitesPriority = this.Config<int>("TESTS_TESTSUITES_PRIORITY")
            .Prompt("Testsuites task priority")
            .Default(99);

        TestsTestsuitesStacksize = this.Config<int>("TESTS_TESTSUITES_STACKSIZE")
            .Prompt("Testsuites stack size")
            .Default(16384);

        if (Symbols.PseudofsSoftlinks.Value)
        {
            CmFsTest = this.Config<bool>("CM_FS_TEST")
                .Prompt("enable fs test")
                .Default(false);
        }

        CmSchedTest = this.Config<bool>("CM_SCHED_TEST")
            .Prompt("enable schedule test")
            .Default(false);

        CmMmTest = this.Config<bool>("CM_MM_TEST")
            .Prompt("enable MM test")
            .Default(false);

        if (!Symbols.DisablePosixTimers.Value && Symbols.SigEvthread.Value)
        {
            CmTimeTest = this.Config<bool>("CM_TIME_TEST")
                .Prompt("enable time test")
                .Default(false);
        }

        CmPthreadTest = this.Config<bool>("CM_PTHREAD_TEST")
            .Prompt("enable pthread test")
            .Default(false);

        if (Symbols.Net.Value && Symbols.NetdevLateinit.Value)
        {
            CmSocketTest = this.Config<bool>("CM_SOCKET_TEST")
                .Prompt("enable socket test")
                .Default(false);
        }

        if (Symbols.Pipes.Value && Symbols.SchedHaveParent.Value && Symbols.FsTmpfs.Value && Symbols.ArchSetjmpH.Value && Symbols.PseudofsSoftlinks.Value)
        {
            CmSyscallTest = this.Config<bool>("CM_SYSCALL_TEST")
                .Prompt("enable syscall test")
                .Default(false);
        }

        CmMutexTest = this.Config<bool>("CM_MUTEX_TEST")
            .Prompt("enable mutex test")
            .Default(false);
    }
}
