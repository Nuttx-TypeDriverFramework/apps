using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Libuv;

internal sealed class LibuvMenu : Menu
{
    public enum LibuvUtils { None, Test, Benchmark }
    public Config<bool> Libuv { get; private set; } = null!;
    public Config<int> LibuvThreadpoolSize { get; private set; } = null!;
    public Config<int> LibuvThreadStacksize { get; private set; } = null!;
    public Config<int> LibuvThreadpoolPriority { get; private set; } = null!;
    public Config<int> LibuvStreamReadBufSize { get; private set; } = null!;
    public Config<bool> LibuvBackendEpoll { get; private set; } = null!;
    public Config<int> LibuvMaxEpollEvents { get; private set; } = null!;
    public Config<int> LibuvPrepEventSize { get; private set; } = null!;
    public Config<int> LibuvHandleBacktrace { get; private set; } = null!;
    public Choice<LibuvUtils> SelectedLibuvUtils { get; private set; } = null!;
    public Config<int> LibuvUtilsPriority { get; private set; } = null!;
    public Config<int> LibuvUtilsStacksize { get; private set; } = null!;

    internal LibuvMenu()
    {
        if (Symbols.Pipes.Value)
        {
            Libuv = this.Config<bool>("LIBUV")
                .Prompt("libuv asynchronous I/O Library")
                .Default(false)
                .Help("Enable build for libuv asynchronous I/O Library");
        }

        if (Libuv.Value)
        {
            LibuvThreadpoolSize = this.Config<int>("LIBUV_THREADPOOL_SIZE")
                .Prompt("libuv default thread pool size")
                .Default(1);

            LibuvThreadStacksize = this.Config<int>("LIBUV_THREAD_STACKSIZE")
                .Prompt("libuv worker thread stack size")
                .Default(static () => Symbols.PthreadStackDefault.Raw);

            LibuvThreadpoolPriority = this.Config<int>("LIBUV_THREADPOOL_PRIORITY")
                .Prompt("libuv default thread pool priority")
                .Default(100);

            LibuvStreamReadBufSize = this.Config<int>("LIBUV_STREAM_READ_BUF_SIZE")
                .Prompt("libuv stream read buffer size")
                .Default(4096);

            LibuvBackendEpoll = this.Config<bool>("LIBUV_BACKEND_EPOLL")
                .Prompt("Using epoll backend in libuv")
                .Default(true);

            if (LibuvBackendEpoll.Value)
            {
                LibuvMaxEpollEvents = this.Config<int>("LIBUV_MAX_EPOLL_EVENTS")
                    .Prompt("libuv max epoll events")
                    .Default(64);

                LibuvPrepEventSize = this.Config<int>("LIBUV_PREP_EVENT_SIZE")
                    .Prompt("libuv prep event size")
                    .Default(1);
            }

            LibuvHandleBacktrace = this.Config<int>("LIBUV_HANDLE_BACKTRACE")
                .Prompt("the depth of libuv handle backtrace")
                .Default(0)
                .Help("Config the depth of backtrace for libuv handle creation by specified this\nconfig: disable backtrace by 0\nwhen enabled, uv_print_all_handles & uv_print_active_handles will print\nhandle alloc backtrace additionally.\nit's useful for libuv handle leak debugging");

            SelectedLibuvUtils = this.Choice<LibuvUtils>(choice =>
            {
                choice.Prompt("libuv utils");
                choice.Default(LibuvUtils.None);

                choice.Option(LibuvUtils.None, "LIBUV_UTILS_NONE", "none");

                choice.Option(LibuvUtils.Test, "LIBUV_UTILS_TEST", "uv_run_tests");

                choice.Option(LibuvUtils.Benchmark, "LIBUV_UTILS_BENCHMARK", "uv_run_benchmarks");
            });

            if (!SelectedLibuvUtils.Is(LibuvUtils.None))
            {
                LibuvUtilsPriority = this.Config<int>("LIBUV_UTILS_PRIORITY")
                    .Prompt("libuv utils priority")
                    .Default(100);

                LibuvUtilsStacksize = this.Config<int>("LIBUV_UTILS_STACKSIZE")
                    .Prompt("libuv utils stack size")
                    .Default(8192);
            }
        }
    }
}
