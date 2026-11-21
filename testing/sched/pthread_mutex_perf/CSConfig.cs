using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Sched.PthreadMutexPerf;

internal sealed class PthreadMutexPerfMenu : Menu
{
    public Config<bool> TestingPthreadMutexPerf { get; private set; } = null!;
    public Config<string> TestingPthreadMutexPerfProgname { get; private set; } = null!;
    public Config<int> TestingPthreadMutexPerfPriority { get; private set; } = null!;
    public Config<int> TestingPthreadMutexPerfStacksize { get; private set; } = null!;

    internal PthreadMutexPerfMenu()
    {
        TestingPthreadMutexPerf = this.Config<bool>("TESTING_PTHREAD_MUTEX_PERF")
            .Prompt("Pthread Mutex Performance (pmutexp) testing")
            .Default(false)
            .Help("Pthread Mutex Performance (pmp) helps to analyze the pthread\nmutex performance, by calling the function many times.");

        if (TestingPthreadMutexPerf.Value)
        {
            TestingPthreadMutexPerfProgname = this.Config<string>("TESTING_PTHREAD_MUTEX_PERF_PROGNAME")
                .Prompt("Program name")
                .Default("pmutexp")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            TestingPthreadMutexPerfPriority = this.Config<int>("TESTING_PTHREAD_MUTEX_PERF_PRIORITY")
                .Prompt("Priority of pmutexp process")
                .Default(100);

            TestingPthreadMutexPerfStacksize = this.Config<int>("TESTING_PTHREAD_MUTEX_PERF_STACKSIZE")
                .Prompt("Stack size of pmutexp process")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
