using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Mm.Stressapptest;

internal sealed class StressapptestMenu : Menu
{
    public Config<bool> TestingStressapptest { get; private set; } = null!;
    public Config<string> TestingStressapptestVersion { get; private set; } = null!;
    public Config<int> TestingStressapptestPriority { get; private set; } = null!;
    public Config<int> TestingStressapptestStacksize { get; private set; } = null!;

    internal StressapptestMenu()
    {
        TestingStressapptest = this.Config<bool>("TESTING_STRESSAPPTEST")
            .Prompt("stressapptest")
            .Default(false)
            .Help("stressapptest is a userspace memory and CPU stress test tool. It\nexercises the memory and CPU subsystem stressing for cache misses,\nTLB misses, memory allocation, memory freeing, etc. It has been\nused to find hardware bugs, test operating system reliability, and\ntest system stability.\nhttp://people.redhat.com/~fche/stressapptest/");

        if (TestingStressapptest.Value)
        {
            TestingStressapptestVersion = this.Config<string>("TESTING_STRESSAPPTEST_VERSION")
                .Prompt("Version of stressapptest")
                .Default("1.0.11");

            TestingStressapptestPriority = this.Config<int>("TESTING_STRESSAPPTEST_PRIORITY")
                .Prompt("Priority of stressapptest process")
                .Default(100);

            TestingStressapptestStacksize = this.Config<int>("TESTING_STRESSAPPTEST_STACKSIZE")
                .Prompt("Stack size of stressapptest process")
                .Default(8192);
        }
    }
}
