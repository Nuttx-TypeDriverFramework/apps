using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Nxwidgets;

internal sealed class NxwidgetsMenu : Menu
{
    public NxwidgetsNxWidgetsMenu NxWidgets { get; private set; } = null!;

    internal NxwidgetsMenu()
    {
        NxWidgets = this.Add(new NxwidgetsNxWidgetsMenu());
    }
}

internal sealed class NxwidgetsNxWidgetsMenu : Menu
{
    public Config<bool> Nxwidgets { get; private set; } = null!;
    public NxwidgetsNxServerDeviceConfigurationMenu NxServerDeviceConfiguration { get; private set; } = null!;
    public NxwidgetsNXWidgetConfigurationMenu NXWidgetConfiguration { get; private set; } = null!;

    internal NxwidgetsNxWidgetsMenu() : base("NxWidgets")
    {
        if (Symbols.Nx.Value && Symbols.HaveCxx.Value)
        {
            Nxwidgets = this.Config<bool>("NXWIDGETS")
                .Prompt("Enable NxWidgets")
                .Default(false)
                .Help("Enable support for NxWidgets");
        }

        if (Nxwidgets.Value)
        {
            NxServerDeviceConfiguration = this.Add(new NxwidgetsNxServerDeviceConfigurationMenu());

            NXWidgetConfiguration = this.Add(new NxwidgetsNXWidgetConfigurationMenu());
        }
    }
}

internal sealed class NxwidgetsNxServerDeviceConfigurationMenu : Menu
{
    public Config<bool> NxwidgetsFlickerfree { get; private set; } = null!;
    public Config<bool> NxwidgetServerinit { get; private set; } = null!;
    public Config<int> NxwidgetsClientprio { get; private set; } = null!;
    public Config<int> NxwidgetsListenerprio { get; private set; } = null!;
    public Config<int> NxwidgetsListenerstack { get; private set; } = null!;
    public Config<bool> NxwidgetEventwait { get; private set; } = null!;

    internal NxwidgetsNxServerDeviceConfigurationMenu() : base("NX Server/Device Configuration")
    {
        NxwidgetsFlickerfree = this.Config<bool>("NXWIDGETS_FLICKERFREE")
            .Prompt("Enable Flicker Reduction Logic")
            .Default(static () => Symbols.NxLcddriver.Value)
            .Help("Because of their performance an in the manner in which they are\nupdated, LCDs may be prone to \"flicker\" in the displays when Widgets\nare updated.  Often more complex (and slower) options are available\nto reduce the flicker.  Enabling this option will enabled those\nlower-performance flicker-reductions measures where-ever they may\nbe available.");

        NxwidgetServerinit = this.Config<bool>("NXWIDGET_SERVERINIT")
            .Prompt("Start server")
            .Default(true)
            .Help("If this option is selected, then the NxWidgets::CNxServer class will\nbring up the NX server when it is initialized.  If this option is\nnot selected then the NxWidgets::CNxServer constructor\ninitialization logic will assume that the NX server has been started\nby other, external logic and will simply attempt to connect to the\nserver.");

        NxwidgetsClientprio = this.Config<int>("NXWIDGETS_CLIENTPRIO")
            .Prompt("NX Client Priority")
            .Default(100)
            .Help("The thread that calls CNxServer::connect() will be re-prioritized to\nthis priority. Default: 100");

        NxwidgetsListenerprio = this.Config<int>("NXWIDGETS_LISTENERPRIO")
            .Prompt("NX Listener Priority")
            .Default(100)
            .Help("Priority of the NX event listener thread.  Default: 100");

        NxwidgetsListenerstack = this.Config<int>("NXWIDGETS_LISTENERSTACK")
            .Prompt("NX Listener Stack Size")
            .Default(static () => Symbols.DefaultTaskStacksize.Raw)
            .Help("NX listener thread stack size (in multi-user mode).  Default 2048");

        NxwidgetEventwait = this.Config<bool>("NXWIDGET_EVENTWAIT")
            .Prompt("Event Waiting")
            .Default(false)
            .Help("Build in support for external window event, modal loop management\nlogic.  This includes methods to wait for windows events to occur\nso that looping logic can sleep until something interesting happens\nwith the window.");
    }
}

internal sealed class NxwidgetsNXWidgetConfigurationMenu : Menu
{
    public Config<int> NxwidgetsBpp { get; private set; } = null!;
    public Config<bool> NxwidgetsGreyscale { get; private set; } = null!;
    public Config<int> NxwidgetsSizeofchar { get; private set; } = null!;
    public Config<bool> NxwidgetsSystemCustomFontid { get; private set; } = null!;
    public Config<int> NxwidgetsDefaultFontid { get; private set; } = null!;
    public Config<int> NxwidgetsTnxarrayInitialsize { get; private set; } = null!;
    public Config<int> NxwidgetsTnxarraySizeincrement { get; private set; } = null!;
    public Config<bool> NxwidgetsCustomFillcolors { get; private set; } = null!;
    public Config<Hex> NxwidgetsDefaultBackgroundcolor { get; private set; } = null!;
    public Config<Hex> NxwidgetsDefaultSelectedbackgroundcolor { get; private set; } = null!;
    public Config<Hex> NxwidgetsDefaultHighlightcolor { get; private set; } = null!;
    public Config<bool> NxwidgetsCustomEdgecolors { get; private set; } = null!;
    public Config<Hex> NxwidgetsDefaultShineedgecolor { get; private set; } = null!;
    public Config<Hex> NxwidgetsDefaultShadowedgecolor { get; private set; } = null!;
    public Config<bool> NxwidgetsCustomTextcolors { get; private set; } = null!;
    public Config<Hex> NxwidgetsDefaultDisabledtextcolor { get; private set; } = null!;
    public Config<Hex> NxwidgetsDefaultEnabledtextcolor { get; private set; } = null!;
    public Config<Hex> NxwidgetsDefaultSelectedtextcolor { get; private set; } = null!;
    public Config<Hex> NxwidgetsDefaultFontcolor { get; private set; } = null!;
    public Config<Hex> NxwidgetsTransparentColor { get; private set; } = null!;
    public Config<int> NxwidgetsFirstRepeatTime { get; private set; } = null!;
    public Config<int> NxwidgetsContinueRepeatTime { get; private set; } = null!;
    public Config<int> NxwidgetsDoubleclickTime { get; private set; } = null!;
    public Config<int> NxwidgetsKbdbufferSize { get; private set; } = null!;
    public Config<int> NxwidgetsCursorcontrolSize { get; private set; } = null!;

    internal NxwidgetsNXWidgetConfigurationMenu() : base("NXWidget Configuration")
    {
        NxwidgetsBpp = this.Config<int>("NXWIDGETS_BPP")
            .Prompt("BPP")
            .Help("Supported bits-per-pixel {8, 16, 24, 32}.  Default: The smallest\nBPP configuration supported by NX.");

        NxwidgetsGreyscale = this.Config<bool>("NXWIDGETS_GREYSCALE")
            .Prompt("Greyscale (vs RGB)")
            .Default(false)
            .Help("Select to use a greyscale vs RGB color image.  This option is ignored if\nCONFIG_NXWIDGETS_BPP > 8");

        NxwidgetsSizeofchar = this.Config<int>("NXWIDGETS_SIZEOFCHAR")
            .Prompt("Size of a character (1 or 2 bytes)")
            .Range(static () => RuleValue.From("1"), static () => RuleValue.From("2"))
            .Help("Size of character {1 or 2 bytes}.  Default Determined by\nNXWIDGETS_SIZEOFCHAR");

        this.Comment("NXWidget Default Values");

        NxwidgetsSystemCustomFontid = this.Config<bool>("NXWIDGETS_SYSTEM_CUSTOM_FONTID")
            .Prompt("Use a Custom Default Font")
            .Default(false)
            .Help("Set to override the system default font id (NXFONT_DEFAULT).");

        if (NxwidgetsSystemCustomFontid.Value)
        {
            NxwidgetsDefaultFontid = this.Config<int>("NXWIDGETS_DEFAULT_FONTID")
                .Prompt("Default Font ID")
                .Default(0)
                .Help("Use this default NxWidgets font ID instead of the system font ID\n(NXFONT_DEFAULT).  Default: 0");
        }

        NxwidgetsTnxarrayInitialsize = this.Config<int>("NXWIDGETS_TNXARRAY_INITIALSIZE")
            .Prompt("Initial Size of Dynamic Arrays")
            .Default(16)
            .Help("Default dynamic array size (in entries).  Default: 16");

        NxwidgetsTnxarraySizeincrement = this.Config<int>("NXWIDGETS_TNXARRAY_SIZEINCREMENT")
            .Prompt("Dyanamic Array Reallocation Size Increment")
            .Default(8)
            .Help("Default dynamic array reallocation increment (in entries).  Default: 8");

        NxwidgetsCustomFillcolors = this.Config<bool>("NXWIDGETS_CUSTOM_FILLCOLORS")
            .Prompt("Custom Default Fill Colors")
            .Default(false)
            .Help("Select custom default colors for the widget background.  If defined,\nthe hexadecimal values for all filled colors must be provided\n(there are no default colors because the hexadecimal representation\nof the default colors depend on the pixel depth). Default: n");

        if (NxwidgetsCustomFillcolors.Value)
        {
            NxwidgetsDefaultBackgroundcolor = this.Config<Hex>("NXWIDGETS_DEFAULT_BACKGROUNDCOLOR")
                .Prompt("Default Normal Background Color")
                .Help("Normal background color.  Default: RGB(148,189,215)");

            NxwidgetsDefaultSelectedbackgroundcolor = this.Config<Hex>("NXWIDGETS_DEFAULT_SELECTEDBACKGROUNDCOLOR")
                .Prompt("Default Selected Background Color")
                .Help("Default selected background color. Default: RGB(206,227,241)");

            NxwidgetsDefaultHighlightcolor = this.Config<Hex>("NXWIDGETS_DEFAULT_HIGHLIGHTCOLOR")
                .Prompt("Default Highlight Color")
                .Help("Highlight color.  Currently this color is only used in clist\nboxes, progress bars, and slider grips.  Default: RGB(192,192,192)");
        }

        NxwidgetsCustomEdgecolors = this.Config<bool>("NXWIDGETS_CUSTOM_EDGECOLORS")
            .Prompt("Custom Default Edge Colors")
            .Default(false)
            .Help("Select custom default colors for the widget edges.  If defined,\nthen hexadecimal values for all edge colors must be provided\n(there are no default colors because the hexadecimal representation\nof the default colors depend on the pixel depth). Default: n.");

        if (NxwidgetsCustomEdgecolors.Value)
        {
            NxwidgetsDefaultShineedgecolor = this.Config<Hex>("NXWIDGETS_DEFAULT_SHINEEDGECOLOR")
                .Prompt("Default Shiny Edge Color")
                .Help("Shiny side boarder color. Default: RGB(248,248,248)");

            NxwidgetsDefaultShadowedgecolor = this.Config<Hex>("NXWIDGETS_DEFAULT_SHADOWEDGECOLOR")
                .Prompt("Default Shadow Edge Color")
                .Help("Shadowed side border color. Default: RGB(35,58,73)");
        }

        NxwidgetsCustomTextcolors = this.Config<bool>("NXWIDGETS_CUSTOM_TEXTCOLORS")
            .Prompt("Custom Default Text colors")
            .Default(false)
            .Help("Select custom colors for the widget text.  If defined, then\nhexadecimal values for all text colors must be provided\n(there are no default colors because the hexadecimal representation\nof the default colors depend on the pixel depth). Default: n.");

        if (NxwidgetsCustomTextcolors.Value)
        {
            NxwidgetsDefaultDisabledtextcolor = this.Config<Hex>("NXWIDGETS_DEFAULT_DISABLEDTEXTCOLOR")
                .Prompt("Default Disabled Text Color")
                .Help("Text color on a disabled widget: Default: RGB(192,192,192)");

            NxwidgetsDefaultEnabledtextcolor = this.Config<Hex>("NXWIDGETS_DEFAULT_ENABLEDTEXTCOLOR")
                .Prompt("Default Enabled Text Color")
                .Help("Text color on a enabled widget. Default: RGB(248,248,248)");

            NxwidgetsDefaultSelectedtextcolor = this.Config<Hex>("NXWIDGETS_DEFAULT_SELECTEDTEXTCOLOR")
                .Prompt("Default Selected Text Color")
                .Help("Text color on a selected widget. Default: RGB(0,0,0)");

            NxwidgetsDefaultFontcolor = this.Config<Hex>("NXWIDGETS_DEFAULT_FONTCOLOR")
                .Prompt("Default Default Font Color")
                .Help("Default font color. Default: RGB(255,255,255)");
        }

        NxwidgetsTransparentColor = this.Config<Hex>("NXWIDGETS_TRANSPARENT_COLOR")
            .Prompt("Transparent Color")
            .Default(static () => RuleValue.From("0x0"))
            .Help("Transparent color. Default: RGB(0,0,0)");

        this.Comment("Keypad behavior");

        NxwidgetsFirstRepeatTime = this.Config<int>("NXWIDGETS_FIRST_REPEAT_TIME")
            .Prompt("First Repeat Time")
            .Default(500)
            .Help("Time taken before a key starts repeating (in milliseconds).  Default: 500");

        NxwidgetsContinueRepeatTime = this.Config<int>("NXWIDGETS_CONTINUE_REPEAT_TIME")
            .Prompt("Continue Repeat Time")
            .Default(200)
            .Help("Time taken before a repeating key repeats again (in milliseconds).\nDefault: 200");

        NxwidgetsDoubleclickTime = this.Config<int>("NXWIDGETS_DOUBLECLICK_TIME")
            .Prompt("Double Click Time")
            .Default(350)
            .Help("Left button release-press time for double click (in milliseconds).\nDefault: 350");

        NxwidgetsKbdbufferSize = this.Config<int>("NXWIDGETS_KBDBUFFER_SIZE")
            .Prompt("Keyboard Buffer Size")
            .Default(16)
            .Help("Size of incoming character buffer, i.e., the maximum number of\ncharacters that can be entered between NX polling cycles without\nlosing data.");

        NxwidgetsCursorcontrolSize = this.Config<int>("NXWIDGETS_CURSORCONTROL_SIZE")
            .Prompt("Cursor Control Buffer Size")
            .Default(4)
            .Help("Size of incoming cursor control buffer, i.e., the maximum number\nof cursor controls that can between entered by NX polling cycles\nwithout losing data.  Default: 4");
    }
}
