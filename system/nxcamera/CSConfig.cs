using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Nxcamera;

internal sealed class NxcameraMenu : Menu
{
    public Config<bool> SystemNxcamera { get; private set; } = null!;
    public Config<int> NxcameraMainthreadStacksize { get; private set; } = null!;
    public Config<int> NxcameraLoopthreadStacksize { get; private set; } = null!;
    public Config<int> NxcameraMsgPrio { get; private set; } = null!;
    public Config<bool> NxcameraIncludeHelp { get; private set; } = null!;

    internal NxcameraMenu()
    {
        if (Symbols.Video.Value)
        {
            SystemNxcamera = this.Config<bool>("SYSTEM_NXCAMERA")
                .Prompt("NxCamera video test application")
                .Default(false)
                .Help("Enable support for the NxCam media tester library and optional\ncommand line interface.");
        }

        if (SystemNxcamera.Value)
        {
            NxcameraMainthreadStacksize = this.Config<int>("NXCAMERA_MAINTHREAD_STACKSIZE")
                .Prompt("NxCamera main thread stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("Stack size to use with the NxCamera main thread.");

            NxcameraLoopthreadStacksize = this.Config<int>("NXCAMERA_LOOPTHREAD_STACKSIZE")
                .Prompt("NxCamera thread stack size")
                .Default(static () => Symbols.PthreadStackDefault.Raw)
                .Help("Stack size to use with the NxCamera play thread.");

            NxcameraMsgPrio = this.Config<int>("NXCAMERA_MSG_PRIO")
                .Prompt("NxCamera priority of message queen")
                .Default(1)
                .Help("Priority of stop message to notice NxCamera thread.");

            NxcameraIncludeHelp = this.Config<bool>("NXCAMERA_INCLUDE_HELP")
                .Prompt("Include HELP command and text")
                .Default(true)
                .Help("Compiles in the NxCamera help text to provide online help\nfor available commands with syntax.");
        }
    }
}
