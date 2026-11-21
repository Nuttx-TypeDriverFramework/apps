using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Readline;

internal sealed class ReadlineMenu : Menu
{
    public Config<bool> SystemReadline { get; private set; } = null!;
    public Config<bool> ReadlineHaveExtmatch { get; private set; } = null!;
    public Config<bool> ReadlineEcho { get; private set; } = null!;
    public Config<bool> ReadlineTabcompletion { get; private set; } = null!;
    public Config<int> ReadlineMaxBuiltins { get; private set; } = null!;
    public Config<int> ReadlineMaxExtcmds { get; private set; } = null!;
    public Config<bool> ReadlineCmdHistory { get; private set; } = null!;
    public Config<int> ReadlineCmdHistoryLinelen { get; private set; } = null!;
    public Config<int> ReadlineCmdHistoryLen { get; private set; } = null!;

    internal ReadlineMenu()
    {
        SystemReadline = this.Config<bool>("SYSTEM_READLINE", isMenu: true)
            .Prompt("readline() Support")
            .Default(false)
            .Help("Enable support for the readline() function.");

        if (SystemReadline.Value)
        {
            ReadlineHaveExtmatch = this.Config<bool>("READLINE_HAVE_EXTMATCH")
                .Default(false);

            ReadlineEcho = this.Config<bool>("READLINE_ECHO")
                .Prompt("Echo character input")
                .Default(true)
                .Help("Echo received character input back via stdout.  This is normal\nbehavior and should be selected unless the source of stdin input\nalready has local echo support or you need to suppress the back-channel\nresponses for any other reason.");

            if (ReadlineEcho.Value)
            {
                if (Symbols.Builtin.Value || ReadlineHaveExtmatch.Value)
                {
                    ReadlineTabcompletion = this.Config<bool>("READLINE_TABCOMPLETION")
                        .Prompt("Tab completion")
                        .Default(false)
                        .Help("Build in support for Unix-style tab completion.  This feature was\noriginally provided by Nghia Ho.");
                }

                if (ReadlineTabcompletion.Value)
                {
                    if (Symbols.Builtin.Value)
                    {
                        ReadlineMaxBuiltins = this.Config<int>("READLINE_MAX_BUILTINS")
                            .Prompt("Maximum built-in matches")
                            .Default(64)
                            .Help("This the maximum number of matching names of builtin commands that\nwill be displayed.");
                    }

                    if (ReadlineHaveExtmatch.Value)
                    {
                        ReadlineMaxExtcmds = this.Config<int>("READLINE_MAX_EXTCMDS")
                            .Prompt("Maximum external command matches")
                            .Default(64)
                            .Help("This the maximum number of matching names of external commands that\nwill be displayed.");
                    }
                }

                ReadlineCmdHistory = this.Config<bool>("READLINE_CMD_HISTORY")
                    .Prompt("Command line history")
                    .Default(false)
                    .Help("Build in support for Unix-style command history using up and down\narrow keys.  This feature was originally provided by Nghia Ho.\n\nNOTE: Command line history is kept in an in-memory array and is\nshared.  In the FLAT or PROTECTED builds, this history is shared by\nall threads; in the KERNEL build, the command line history is shared\nby all threads in the process.  This means that in a FLAT build, for\nexample, a built-in application started from NSH will have the same\nhistory as does NSH if it also uses readline().  This also means\nthat different NSH sessions on serial, USB, or Telnet will also\nshare the same history array.\n\nIn a KERNEL build, each process will have a separately allocated\nhistory array so the issue is lessened.  History would still be\nshared amount pthreads within the same process, however.");

                if (ReadlineCmdHistory.Value)
                {
                    ReadlineCmdHistoryLinelen = this.Config<int>("READLINE_CMD_HISTORY_LINELEN")
                        .Prompt("Command line history length")
                        .Default(64, when: static () => Symbols.DefaultSmall.Value)
                        .Default(80, when: static () => !Symbols.DefaultSmall.Value)
                        .Help("The maximum length of one command line in the in-memory array.  The\ntotal memory usage for the command line array will be\nREADLINE_CMD_HISTORY_LINELEN x READLINE_CMD_HISTORY_LEN. Default:\n64/80");

                    ReadlineCmdHistoryLen = this.Config<int>("READLINE_CMD_HISTORY_LEN")
                        .Prompt("Command line history records")
                        .Default(4, when: static () => Symbols.DefaultSmall.Value)
                        .Default(16, when: static () => !Symbols.DefaultSmall.Value)
                        .Help("The number of lines of history that will be buffered in the in-\nmemory array.  The total memory usage for the command line array\nwill be READLINE_CMD_HISTORY_LINELEN x READLINE_CMD_HISTORY_LEN.\nDefault: 16");
                }
            }
        }
    }
}
