using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Fs.Epoll;

internal sealed class EpollMenu : Menu
{
    public Config<Tristate> TestingEpoll { get; private set; } = null!;
    public Config<int> TestingEpollPriority { get; private set; } = null!;
    public Config<int> TestingEpollStacksize { get; private set; } = null!;

    internal EpollMenu()
    {
        if (Symbols.TestingCmocka.Value && Symbols.TimerFd.Value && Symbols.NetLocal.Value)
        {
            TestingEpoll = this.Config<Tristate>("TESTING_EPOLL")
                .Prompt("cmocka epoll test")
                .Default(static () => false)
                .Help("Enable the cmocka driver test");
        }

        if (Symbols.TestingEpoll.Raw)
        {
            TestingEpollPriority = this.Config<int>("TESTING_EPOLL_PRIORITY")
                .Prompt("Task priority")
                .Default(100);

            TestingEpollStacksize = this.Config<int>("TESTING_EPOLL_STACKSIZE")
                .Prompt("Stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
