using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Vi;

internal sealed class ViMenu : Menu
{
    public Config<Tristate> SystemVi { get; private set; } = null!;
    public Config<int> SystemViCols { get; private set; } = null!;
    public Config<int> SystemViRows { get; private set; } = null!;
    public Config<int> SystemViDebuglevel { get; private set; } = null!;
    public Config<int> SystemViStacksize { get; private set; } = null!;
    public Config<int> SystemViPriority { get; private set; } = null!;
    public Config<bool> SystemViIncludeCommandRepeat { get; private set; } = null!;

    internal ViMenu()
    {
        SystemVi = this.Config<Tristate>("SYSTEM_VI", isMenu: true)
            .Prompt("VI Work-Alike Text Editor")
            .Default(static () => false)
            .Help("Enable support for NuttX tiny VI work-alike editor.\n\nOmitted features:\n        - No keypad cursor control support\n        - No word oriented operations.\n\nAssumptions and Limitations:\n        - A VT100 host terminal is assumed.  At 115200 BAUD, screen\n          update times with a 24x64 edit region are noticeable but\n          acceptable.\n        - A fixed width character set (like Courier) is assumed\n        - Files are edited in memory so unless you have a lot of memory\n          to spare, this editor will only be useful for very small files.\n\nSize: As of 2013-01-30, it appears that the size will vary from\nabout 8.5 to 10.5KB, depending upon the efficiency of the\nunderlying architecture.");
        if (Symbols.SystemVi.Raw)
        {
            Symbols.SystemTermcurses.Value = true;
        }

        if (Symbols.SystemVi.Raw)
        {
            SystemViCols = this.Config<int>("SYSTEM_VI_COLS")
                .Prompt("Display width (columns)")
                .Default(64)
                .Help("The editor does not have the capability to query the display for\nits width or height.  This setting provides the default width of\nthe display in columns.  The actually width can be overridden using\ncommand line options.\n\nThe default column width for a VT100 terminal is 80 characters.  The\ndefault for this setting is smaller, 64, so that a smaller in-memory\nbuffer is used.  You might have a better experience with a column\nwidth of 80 (if the terminal width is not controllable from your\nterminal application).");

            SystemViRows = this.Config<int>("SYSTEM_VI_ROWS")
                .Prompt("Display height (rows)")
                .Default(16)
                .Help("The editor does not have the capability to query the display for\nits width or height.  This setting provides the default height of\nthe display in rows.  The actually width can be overridden using\ncommand line options.\n\nThe default height for a VT100 terminal is 64 rows.  The default\nfor this setting is smaller, 16, so that a smaller in-memory\nbuffer is used.  You might have a better experience with a height\nof 64 rows (if the terminal height is not controllable from your\nterminal application).");

            SystemViDebuglevel = this.Config<int>("SYSTEM_VI_DEBUGLEVEL")
                .Prompt("Debug level")
                .Default(0)
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("2"))
                .Help("0=Debug off; 1=Print errors on console; 2=Print debug information\non the console.\n\nDebug output is generated with syslog.  The editor works on\n/dev/console.  In order to get both a usable display and also\nreadable debug output, syslog'ing should sent to some device other\nthan /dev/console (which is the default).");

            SystemViStacksize = this.Config<int>("SYSTEM_VI_STACKSIZE")
                .Prompt("Builtin task stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("Size of the task to configure when started VI from NSH");

            SystemViPriority = this.Config<int>("SYSTEM_VI_PRIORITY")
                .Prompt("Builtin task priority")
                .Default(100)
                .Help("Priority of the task to configure when started VI from NSH");

            SystemViIncludeCommandRepeat = this.Config<bool>("SYSTEM_VI_INCLUDE_COMMAND_REPEAT")
                .Prompt("Include support for '.' command repeat key")
                .Default(true);
        }
    }
}
