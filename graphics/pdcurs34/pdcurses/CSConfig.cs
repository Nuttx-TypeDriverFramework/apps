using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Pdcurs34.Pdcurses;

internal sealed class PdcursesMenu : Menu
{
    public Config<bool> PdcursesWide { get; private set; } = null!;
    public Config<bool> PdcursesForceUtf8 { get; private set; } = null!;
    public Config<bool> PdcursesChtypeLong { get; private set; } = null!;
    public Config<bool> PdcursesDebug { get; private set; } = null!;
    public Config<bool> PdcursesPanelDebug { get; private set; } = null!;
    public Config<bool> PdcursesMultithread { get; private set; } = null!;
    public Config<bool> PdcursesMultithreadHash { get; private set; } = null!;
    public Config<bool> PdcursesShortAltcharset { get; private set; } = null!;

    internal PdcursesMenu()
    {
        if (Symbols.Experimental.Value)
        {
            PdcursesWide = this.Config<bool>("PDCURSES_WIDE")
                .Prompt("Wide character support")
                .Default(false);
        }

        if (PdcursesWide.Value)
        {
            PdcursesForceUtf8 = this.Config<bool>("PDCURSES_FORCE_UTF8")
                .Prompt("Force UTF8 character set")
                .Default(false);
        }

        PdcursesChtypeLong = this.Config<bool>("PDCURSES_CHTYPE_LONG")
            .Prompt("32-bit chtype")
            .Default(false);

        PdcursesDebug = this.Config<bool>("PDCURSES_DEBUG")
            .Prompt("Enable pdcurses debug output")
            .Default(false);

        PdcursesPanelDebug = this.Config<bool>("PDCURSES_PANEL_DEBUG")
            .Prompt("Enable special debug output for panels")
            .Default(false);

        PdcursesMultithread = this.Config<bool>("PDCURSES_MULTITHREAD")
            .Prompt("Enable code for running pdcurses from multiple threads (removes global variables).")
            .Default(false)
            .Help("The base pdcurses code uses global and function static variables,\npreventing multiple tasks from using pdcurses in a FLAT model.\nThis option collects all those variables into a thread specific\ndynamically allocated context, enabling multiple tasks to use\npdcurses concurrently at the cost of a slight execution speed\npenalty for performing per task context lookup.");

        if (PdcursesMultithread.Value)
        {
            PdcursesMultithreadHash = this.Config<bool>("PDCURSES_MULTITHREAD_HASH")
                .Prompt("Use PID HASH lookup for thread specific pdcurses context data.")
                .Default(false)
                .Help("Without this option, the per task pdcurses logic uses a linked list\nof allocated contexts, keeping RAM usage to a minimum at the expense\nof execution time for semaphore locking / unlocking and list traversal.\nThis option enables a PID hash lookup option which eliminates the\nneed for this extra logic by using a statically allocated array of\ncontext pointers whose size is dictated by the MAX_TASKS config variable.\n\nEnabling this option allows simple hash calculation and array lookup at\nthe expense of extra RAM usage for the static array of context pointers.");
        }

        if (!PdcursesChtypeLong.Value && !PdcursesForceUtf8.Value)
        {
            PdcursesShortAltcharset = this.Config<bool>("PDCURSES_SHORT_ALTCHARSET")
                .Prompt("Allow alternate character set with short 16-bit chtype")
                .Default(true)
                .Help("The alternate character set includes graphic line drawing characters\nused for drawing box borders.  When using 16-bit chtype, the base\npdcurses does not define a bit for A_ALTCHARSET.  This option uses\nthe MSB of the 8-bit character code as A_ALTCHARSET to enable line\ndrawing characters.\n\nEnabling this means limiting the usable normal character set to the\nbase 7-bit ASCII characters, however for most VT-100 / ANSI emulators,\nthe upper bits are either not defined or not critical.");
        }
    }
}
