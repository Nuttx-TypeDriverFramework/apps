using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Watched;

internal sealed class WatchedMenu : Menu
{
    public Config<Tristate> ExamplesWatched { get; private set; } = null!;
    public Config<string> ExamplesWatchedProgname { get; private set; } = null!;
    public Config<int> ExamplesWatchedPriority { get; private set; } = null!;
    public Config<int> ExamplesWatchedStacksize { get; private set; } = null!;

    internal WatchedMenu()
    {
        if (Symbols.ExamplesWatcher.Raw)
        {
            ExamplesWatched = this.Config<Tristate>("EXAMPLES_WATCHED")
                .Prompt("Watched example")
                .Default(static () => true)
                .Help("This application works with the watcher example and plays\nthe role of the watched task. This process will create 2\nwatched tasks. These tasks will subscribe to be watched.\nOne task will feed the dog and the other will starve the dog.\nSo, the watchdog timer will expire and the offending task will\nbe printed.");
        }

        if (Symbols.ExamplesWatched.Raw)
        {
            ExamplesWatchedProgname = this.Config<string>("EXAMPLES_WATCHED_PROGNAME")
                .Prompt("Program name")
                .Default("watched")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesWatchedPriority = this.Config<int>("EXAMPLES_WATCHED_PRIORITY")
                .Prompt("Watched task priority")
                .Default(100);

            ExamplesWatchedStacksize = this.Config<int>("EXAMPLES_WATCHED_STACKSIZE")
                .Prompt("Watched stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
