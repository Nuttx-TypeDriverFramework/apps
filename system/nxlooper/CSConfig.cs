using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Nxlooper;

internal sealed class NxlooperMenu : Menu
{
    public Config<bool> SystemNxlooper { get; private set; } = null!;
    public Config<int> NxlooperMainthreadStacksize { get; private set; } = null!;
    public Config<int> NxlooperLoopthreadStacksize { get; private set; } = null!;
    public Config<int> NxlooperMsgPrio { get; private set; } = null!;
    public Config<Tristate> NxlooperCommandLine { get; private set; } = null!;
    public Config<bool> NxlooperIncludeHelp { get; private set; } = null!;
    public Config<bool> NxlooperIncludeDeviceSearch { get; private set; } = null!;
    public Config<bool> NxlooperIncludePreferredDevice { get; private set; } = null!;
    public Config<bool> NxlooperIncludeSystemReset { get; private set; } = null!;

    internal NxlooperMenu()
    {
        if (Symbols.Audio.Value)
        {
            SystemNxlooper = this.Config<bool>("SYSTEM_NXLOOPER")
                .Prompt("NxLooper audio test application")
                .Default(false)
                .Help("Enable support for the NxLoop media tester library and optional\ncommand line interface.");
        }

        if (SystemNxlooper.Value)
        {
            NxlooperMainthreadStacksize = this.Config<int>("NXLOOPER_MAINTHREAD_STACKSIZE")
                .Prompt("NxLooper main thread stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("Stack size to use with the NxLooper main thread.");

            NxlooperLoopthreadStacksize = this.Config<int>("NXLOOPER_LOOPTHREAD_STACKSIZE")
                .Prompt("NxLooper thread stack size")
                .Default(static () => Symbols.PthreadStackDefault.Raw)
                .Help("Stack size to use with the NxLooper play thread.");

            NxlooperMsgPrio = this.Config<int>("NXLOOPER_MSG_PRIO")
                .Prompt("NxLooper priority of message queen")
                .Default(1)
                .Help("Priority of stop message to notice NxLooper thread.");

            NxlooperCommandLine = this.Config<Tristate>("NXLOOPER_COMMAND_LINE")
                .Prompt("Include nxlooper command line application")
                .Default(static () => true)
                .Help("Compiles in code for the nxlooper command line control.\nThis is a text-based command line interface that uses\nthe nxlooper library to play media files, control the\nvolume, balance, bass, etc.");

            if (Symbols.NxlooperCommandLine.Raw)
            {
                NxlooperIncludeHelp = this.Config<bool>("NXLOOPER_INCLUDE_HELP")
                    .Prompt("Include HELP command and text")
                    .Default(true)
                    .Help("Compiles in the NxLooper help text to provide online help\nfor available commands with syntax.");
            }

            NxlooperIncludeDeviceSearch = this.Config<bool>("NXLOOPER_INCLUDE_DEVICE_SEARCH")
                .Prompt("Include audio device search code")
                .Default(true)
                .Help("Compiles in extra code to search the audio device directory\nfor a suitable audio device to play the specified file.\nDisabling this feature saves some code space, but it will\nmean the calling application must specify the path of the\naudio device to use before performing any other operations.");

            NxlooperIncludePreferredDevice = this.Config<bool>("NXLOOPER_INCLUDE_PREFERRED_DEVICE")
                .Prompt("Include preferred audio device specification code")
                .Default(true)
                .Help("Adds support for identifying a specific audio device  to use\nfor audio operations.  If this feature is not enabled, then\nan audio device search will be performed.");

            NxlooperIncludeSystemReset = this.Config<bool>("NXLOOPER_INCLUDE_SYSTEM_RESET")
                .Prompt("Include support for system / hardware reset")
                .Default(false)
                .Help("When enabled, this feature will add code to enable issuing\na HW reset via program call.  The system reset will perform\na reset on all registered audio devices.");
        }
    }
}
