using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Nxrecorder;

internal sealed class NxrecorderMenu : Menu
{
    public Config<bool> SystemNxrecorder { get; private set; } = null!;
    public Config<int> NxrecorderMainthreadStacksize { get; private set; } = null!;
    public Config<int> NxrecorderRecordthreadStacksize { get; private set; } = null!;
    public Config<Tristate> NxrecorderCommandLine { get; private set; } = null!;
    public Config<bool> NxrecorderIncludeHelp { get; private set; } = null!;
    public Config<bool> NxrecorderFmtFromExt { get; private set; } = null!;

    internal NxrecorderMenu()
    {
        if (Symbols.Audio.Value)
        {
            SystemNxrecorder = this.Config<bool>("SYSTEM_NXRECORDER")
                .Prompt("NxRecorder pcm raw data Recorder")
                .Default(false)
                .Help("Enable support for the NxRecorder pcm raw data recorder library\nand optional command line interface.");
        }

        if (SystemNxrecorder.Value)
        {
            NxrecorderMainthreadStacksize = this.Config<int>("NXRECORDER_MAINTHREAD_STACKSIZE")
                .Prompt("NxRecoder main thread stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("Stack size to use with the NxRecoder main thread.");

            NxrecorderRecordthreadStacksize = this.Config<int>("NXRECORDER_RECORDTHREAD_STACKSIZE")
                .Prompt("NxRecorder thread stack size")
                .Default(static () => Symbols.PthreadStackDefault.Raw)
                .Help("Stack size to use with the NxRecorder record thread.");

            NxrecorderCommandLine = this.Config<Tristate>("NXRECORDER_COMMAND_LINE")
                .Prompt("Include nxrecorder command line application")
                .Default(static () => true)
                .Help("Compiles in code for the nxrecorder command line control.\nThis is a text-based command line interface that uses\nthe nxrecorder library to record pcm raw data, control the\nvolume, balance, bass, etc.");

            if (Symbols.NxrecorderCommandLine.Raw)
            {
                NxrecorderIncludeHelp = this.Config<bool>("NXRECORDER_INCLUDE_HELP")
                    .Prompt("Include HELP command and text")
                    .Default(true)
                    .Help("Compiles in the NxRecorder help text to provide online help\nfor available commands with syntax.");

                NxrecorderFmtFromExt = this.Config<bool>("NXRECORDER_FMT_FROM_EXT")
                    .Prompt("Include code to determine Audio format from extension")
                    .Default(true)
                    .Help("Compiles in extra code to determine audio format based\non the filename extension for known file types.\nThis feature is used if the format is not manually\nspecified, and will take priority over the more lengthy\nfile content detection approach.");
            }
        }
    }
}
