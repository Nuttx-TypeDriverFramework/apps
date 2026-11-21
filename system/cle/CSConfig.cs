using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Cle;

internal sealed class CleMenu : Menu
{
    public Config<bool> SystemCle { get; private set; } = null!;
    public Config<bool> SystemColorCle { get; private set; } = null!;
    public Config<bool> SystemCleCmdHistory { get; private set; } = null!;
    public Config<int> SystemCleCmdHistoryLinelen { get; private set; } = null!;
    public Config<int> SystemCleCmdHistoryLen { get; private set; } = null!;
    public Config<int> SystemCleDebuglevel { get; private set; } = null!;

    internal CleMenu()
    {
        SystemCle = this.Config<bool>("SYSTEM_CLE", isMenu: true)
            .Prompt("EMACS-like Command Line Editor")
            .Default(false)
            .Help("Enable support for NuttX tiny EMACS-like command line editor.\n\nOmitted features:\n        - No keypad cursor control support\n        - No word oriented operations.\n\nAssumptions and Limitations:\n        - A VT100 host terminal is assumed.\n        - A fixed width character set (like Courier) is assumed\n\nMemory Usage:  Looks like 1.5-2KB");

        if (SystemCle.Value)
        {
            SystemColorCle = this.Config<bool>("SYSTEM_COLOR_CLE")
                .Prompt("Simple color support in the CLE")
                .Default(false)
                .Help("Adds some simple color highlighting into the CLE.");

            SystemCleCmdHistory = this.Config<bool>("SYSTEM_CLE_CMD_HISTORY")
                .Prompt("Command line history")
                .Default(false)
                .Help("Build in support for Unix-style command history using up and down\narrow keys.  This feature was originally provided by Nghia Ho.\n\nNOTE: Command line history is kept in an in-memory array and is\nshared.  In the FLAT or PROTECTED builds, this history is shared by\nall threads; in the KERNEL build, the command line history is shared\nby all threads in the process.  This means that in a FLAT build, for\nexample, a built-in application started from NSH will have the same\nhistory as does NSH if it also uses the CLE.  This also means\nthat different NSH sessions on serial, USB, or Telnet will also\nshare the same history array.\n\nIn a KERNEL build, each process will have a separately allocated\nhistory array so the issue is lessened.  History would still be\nshared amount pthreads within the same process, however.");

            if (SystemCleCmdHistory.Value)
            {
                SystemCleCmdHistoryLinelen = this.Config<int>("SYSTEM_CLE_CMD_HISTORY_LINELEN")
                    .Prompt("Command line history length")
                    .Default(64, when: static () => Symbols.DefaultSmall.Value)
                    .Default(80, when: static () => !Symbols.DefaultSmall.Value)
                    .Help("The maximum length of one command line in the in-memory array.  The\ntotal memory usage for the command line array will be\nSYSTEM_CLE_CMD_HISTORY_LINELEN x SYSTEM_CLE_CMD_HISTORY_LEN. Default:\n64/80");

                SystemCleCmdHistoryLen = this.Config<int>("SYSTEM_CLE_CMD_HISTORY_LEN")
                    .Prompt("Command line history records")
                    .Default(4, when: static () => Symbols.DefaultSmall.Value)
                    .Default(16, when: static () => !Symbols.DefaultSmall.Value)
                    .Help("The number of lines of history that will be buffered in the in-\nmemory array.  The total memory usage for the command line array\nwill be SYSTEM_CLE_CMD_HISTORY_LINELEN x SYSTEM_CLE_CMD_HISTORY_LEN.\nDefault: 16");
            }

            SystemCleDebuglevel = this.Config<int>("SYSTEM_CLE_DEBUGLEVEL")
                .Prompt("Debug level")
                .Default(0)
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("2"))
                .Help("0=Debug off; 1=Print errors on console; 2=Print debug information\non the console.\n\nDebug output is generated with syslog.  The editor works on\n/dev/console.  In order to get both a usable display and also\nreadable debug output, syslog'ing should sent to some device other\nthan /dev/console (which is the default).");
        }
    }
}
