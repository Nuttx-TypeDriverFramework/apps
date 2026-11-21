using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Nxplayer;

internal sealed class NxplayerMenu : Menu
{
    public Config<bool> SystemNxplayer { get; private set; } = null!;
    public Config<int> NxplayerMainthreadStacksize { get; private set; } = null!;
    public Config<int> NxplayerPlaythreadStacksize { get; private set; } = null!;
    public Config<Tristate> NxplayerCommandLine { get; private set; } = null!;
    public Config<bool> NxplayerIncludeHelp { get; private set; } = null!;
    public Config<bool> NxplayerIncludeDeviceSearch { get; private set; } = null!;
    public Config<bool> NxplayerIncludePreferredDevice { get; private set; } = null!;
    public Config<bool> NxplayerFmtFromExt { get; private set; } = null!;
    public Config<bool> NxplayerFmtFromHeader { get; private set; } = null!;
    public Config<bool> NxplayerIncludeMediadir { get; private set; } = null!;
    public Config<string> NxplayerDefaultMediadir { get; private set; } = null!;
    public Config<bool> NxplayerRecursiveMediaSearch { get; private set; } = null!;
    public Config<bool> NxplayerIncludeSystemReset { get; private set; } = null!;
    public Config<bool> NxplayerHttpStreamingSupport { get; private set; } = null!;
    public Config<int> NxplayerHttpMaxhostname { get; private set; } = null!;
    public Config<int> NxplayerHttpMaxfilename { get; private set; } = null!;

    internal NxplayerMenu()
    {
        if (Symbols.Audio.Value)
        {
            SystemNxplayer = this.Config<bool>("SYSTEM_NXPLAYER")
                .Prompt("NxPlayer Media Player")
                .Default(false)
                .Help("Enable support for the NxPlayer media player library and optional\ncommand line interface.");
        }

        if (SystemNxplayer.Value)
        {
            NxplayerMainthreadStacksize = this.Config<int>("NXPLAYER_MAINTHREAD_STACKSIZE")
                .Prompt("NxPlayer main thread stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("Stack size to use with the NxPlayer main thread.");

            NxplayerPlaythreadStacksize = this.Config<int>("NXPLAYER_PLAYTHREAD_STACKSIZE")
                .Prompt("NxPlayer thread stack size")
                .Default(static () => Symbols.PthreadStackDefault.Raw)
                .Help("Stack size to use with the NxPlayer play thread.");

            NxplayerCommandLine = this.Config<Tristate>("NXPLAYER_COMMAND_LINE")
                .Prompt("Include nxplayer command line application")
                .Default(static () => true)
                .Help("Compiles in code for the nxplayer command line control.\nThis is a text-based command line interface that uses\nthe nxplayer library to play media files, control the\nvolume, balance, bass, etc.");

            if (Symbols.NxplayerCommandLine.Raw)
            {
                NxplayerIncludeHelp = this.Config<bool>("NXPLAYER_INCLUDE_HELP")
                    .Prompt("Include HELP command and text")
                    .Default(true)
                    .Help("Compiles in the NxPlayer help text to provide online help\nfor available commands with syntax.");
            }

            NxplayerIncludeDeviceSearch = this.Config<bool>("NXPLAYER_INCLUDE_DEVICE_SEARCH")
                .Prompt("Include audio device search code")
                .Default(true)
                .Help("Compiles in extra code to search the audio device directory\nfor a suitable audio device to play the specified file.\nDisabling this feature saves some code space, but it will\nmean the calling application must specify the path of the\naudio device to use before performing any other operations.");

            NxplayerIncludePreferredDevice = this.Config<bool>("NXPLAYER_INCLUDE_PREFERRED_DEVICE")
                .Prompt("Include preferred audio device specification code")
                .Default(true)
                .Help("Adds support for identifying a specific audio device  to use\nfor audio operations.  If this feature is not enabled, then\nan audio device search will be performed.");

            NxplayerFmtFromExt = this.Config<bool>("NXPLAYER_FMT_FROM_EXT")
                .Prompt("Include code to determine Audio format from extension")
                .Default(true)
                .Help("Compiles in extra code to determine audio format based\non the filename extension for known file types.\nThis feature is used if the format is not manually\nspecified, and will take priority over the more lengthy\nfile content detection approach.");

            NxplayerFmtFromHeader = this.Config<bool>("NXPLAYER_FMT_FROM_HEADER")
                .Prompt("Include code to find Audio format from file content")
                .Default(false)
                .Help("Compiles in extra code to determine audio format based\non the header content of a file for known file types.\nThis feature is used when the format type cannot be\ndetermined from the filename extension.");

            NxplayerIncludeMediadir = this.Config<bool>("NXPLAYER_INCLUDE_MEDIADIR")
                .Prompt("Include support for specifying a media directory")
                .Default(true)
                .Help("Compiles in extra code to set a media directory which\nwill be searched when a request is made to play a file\nwhich is not fully qualified.");

            if (NxplayerIncludeMediadir.Value)
            {
                NxplayerDefaultMediadir = this.Config<string>("NXPLAYER_DEFAULT_MEDIADIR")
                    .Prompt("Default root directory to search for media files")
                    .Default("/music")
                    .Help("Specifies a root directory to search for media files\nwhen an absolute path is not provided.  This can be\nchanged at the nxplayer command line, but will default\nto this value each time nxplayer is launched.");

                NxplayerRecursiveMediaSearch = this.Config<bool>("NXPLAYER_RECURSIVE_MEDIA_SEARCH")
                    .Prompt("Perform recursive directory search for media files")
                    .Default(false)
                    .Help("When enabled, this feature will add code to perform\na complete recursive directory search within the\nMEDIADIR for any media files that do not have a\nqualified path (i.e. contain no '/' characters).");
            }

            NxplayerIncludeSystemReset = this.Config<bool>("NXPLAYER_INCLUDE_SYSTEM_RESET")
                .Prompt("Include support for system / hardware reset")
                .Default(false)
                .Help("When enabled, this feature will add code to enable issuing\na HW reset via program call.  The system reset will perform\na reset on all registered audio devices.");

            if (Symbols.NetIpv4.Value && Symbols.NetTcp.Value)
            {
                NxplayerHttpStreamingSupport = this.Config<bool>("NXPLAYER_HTTP_STREAMING_SUPPORT")
                    .Prompt("Include support for http streaming")
                    .Default(false)
                    .Help("When enabled, this feature will add code to enable HTTP\naudio streaming as well as local file playback.");
            }
        }

        if (NxplayerHttpStreamingSupport.Value)
        {
            NxplayerHttpMaxhostname = this.Config<int>("NXPLAYER_HTTP_MAXHOSTNAME")
                .Prompt("Max host name in URL")
                .Default(40);

            NxplayerHttpMaxfilename = this.Config<int>("NXPLAYER_HTTP_MAXFILENAME")
                .Prompt("Max file name in URL")
                .Default(100);
        }
    }
}
