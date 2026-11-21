using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Watcher;

internal sealed class WatcherMenu : Menu
{
    public Config<Tristate> ExamplesWatcher { get; private set; } = null!;
    public Config<string> ExamplesWatcherProgname { get; private set; } = null!;
    public Config<int> ExamplesWatcherPriority { get; private set; } = null!;
    public Config<int> ExamplesWatcherStacksize { get; private set; } = null!;
    public Config<string> ExamplesWatcherDevpath { get; private set; } = null!;
    public Config<int> ExamplesWatcherTimeout { get; private set; } = null!;
    public Config<int> ExamplesWatcherSignal { get; private set; } = null!;
    public Config<int> ExamplesWatcherSignalLog { get; private set; } = null!;

    internal WatcherMenu()
    {
        if (Symbols.DriversNoteram.Value)
        {
            if (Symbols.FsutilsMkfatfs.Value)
            {
                ExamplesWatcher = this.Config<Tristate>("EXAMPLES_WATCHER")
                    .Prompt("Watcher example")
                    .Default(static () => false)
                    .Help("Enable the watcher example. The watcher is a task that will monitor\nother tasks that have previously subscribed to be watched. If the\nwatched tasks don't signal the watcher during the watchdog time period,\nthe watchdog timer will expire and the watcher will print the tasks that\ndid not signal and the ones that signaled. This example will only be supported\nby the chips that supports interrupt on timeout, i.e., which have the \\\"capture\\\"\ncommand implemented.");
            }
        }

        if (Symbols.ExamplesWatcher.Raw)
        {
            ExamplesWatcherProgname = this.Config<string>("EXAMPLES_WATCHER_PROGNAME")
                .Prompt("Program name")
                .Default("watcher")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesWatcherPriority = this.Config<int>("EXAMPLES_WATCHER_PRIORITY")
                .Prompt("Watcher task priority")
                .Default(100);

            ExamplesWatcherStacksize = this.Config<int>("EXAMPLES_WATCHER_STACKSIZE")
                .Prompt("Watcher stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesWatcherDevpath = this.Config<string>("EXAMPLES_WATCHER_DEVPATH")
                .Prompt("Watchdog device path")
                .Default("/dev/watchdog0");

            ExamplesWatcherTimeout = this.Config<int>("EXAMPLES_WATCHER_TIMEOUT")
                .Prompt("Watchdog timeout in ms")
                .Default(5000);

            ExamplesWatcherSignal = this.Config<int>("EXAMPLES_WATCHER_SIGNAL")
                .Prompt("Signal Number for communication")
                .Default(18)
                .Help("This is the Signal Number used for communication between the watcher task and the watched tasks.");

            ExamplesWatcherSignalLog = this.Config<int>("EXAMPLES_WATCHER_SIGNAL_LOG")
                .Prompt("Signal Number for logging")
                .Default(19)
                .Help("This is the Signal Number used by the wdt handler to notify the signal handler to log the tasks.");
        }
    }
}
