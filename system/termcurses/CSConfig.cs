using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Termcurses;

internal sealed class TermcursesMenu : Menu
{
    public Config<bool> SystemTermcurses { get; private set; } = null!;
    public Config<bool> SystemTermcursesVt100 { get; private set; } = null!;
    public Config<bool> SystemTermcursesVt100OsxAltCodes { get; private set; } = null!;
    public Config<bool> SystemTermcursesDebugKeycodes { get; private set; } = null!;
    public Config<bool> SystemTermcursesIncludeTerminfoName { get; private set; } = null!;

    internal TermcursesMenu()
    {
        if (Symbols.Serial.Raw | Symbols.Telnet.Raw)
        {
            SystemTermcurses = this.Config<bool>("SYSTEM_TERMCURSES")
                .Prompt("Terminal Curses control support")
                .Default(false)
                .Help("Terminal emulation library for curses support on TTY type consoles\nsuch as serial port, CDCACM, telnet, etc.");

            if (SystemTermcurses.Value)
            {
                SystemTermcursesVt100 = this.Config<bool>("SYSTEM_TERMCURSES_VT100")
                    .Prompt("Terminal pdcurses support for VT-100")
                    .Default(true);
            }

            if (SystemTermcursesVt100.Value)
            {
                SystemTermcursesVt100OsxAltCodes = this.Config<bool>("SYSTEM_TERMCURSES_VT100_OSX_ALT_CODES")
                    .Prompt("Support Mac OSX ALT keycodes in vt100 emulation.")
                    .Default(true);
            }

            if (SystemTermcurses.Value)
            {
                SystemTermcursesDebugKeycodes = this.Config<bool>("SYSTEM_TERMCURSES_DEBUG_KEYCODES")
                    .Prompt("Print raw terminal escape sequences for debug.")
                    .Default(false);
            }

            if (SystemTermcurses.Value)
            {
                SystemTermcursesIncludeTerminfoName = this.Config<bool>("SYSTEM_TERMCURSES_INCLUDE_TERMINFO_NAME")
                    .Prompt("Compile in static const 'terminfo' key names (for future use).")
                    .Default(false);
            }
        }
    }
}
