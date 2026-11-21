using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Nxwm;

internal sealed class NxwmMenu : Menu
{
    public NxwmNxWMMenu NxWM { get; private set; } = null!;

    internal NxwmMenu()
    {
        NxWM = this.Add(new NxwmNxWMMenu());
    }
}

internal sealed class NxwmNxWMMenu : Menu
{
    public Config<Tristate> Nxwm { get; private set; } = null!;
    public NxwmNxWMGeneralSettingsMenu NxWMGeneralSettings { get; private set; } = null!;
    public NxwmNxWMTaskbarConfigurationMenu NxWMTaskbarConfiguration { get; private set; } = null!;
    public NxwmNxWMToolbarConfigurationMenu NxWMToolbarConfiguration { get; private set; } = null!;
    public NxwmNxWMApplicationWindowConfigurationMenu NxWMApplicationWindowConfiguration { get; private set; } = null!;
    public NxwmNxWMStartWindowConfigurationMenu NxWMStartWindowConfiguration { get; private set; } = null!;
    public NxwmNxTermWindowSettingsMenu NxTermWindowSettings { get; private set; } = null!;
    public NxwmNxWMTouchscreenConfigurationMenu NxWMTouchscreenConfiguration { get; private set; } = null!;
    public NxwmNxWMKeyboardConfigurationMenu NxWMKeyboardConfiguration { get; private set; } = null!;
    public NxwmNxWMCalibrationDisplaySettingsMenu NxWMCalibrationDisplaySettings { get; private set; } = null!;
    public NxwmNxWMHexCalculatorDisplaySettingsMenu NxWMHexCalculatorDisplaySettings { get; private set; } = null!;
    public NxwmNxWMMediaPlayerDisplaySettingsMenu NxWMMediaPlayerDisplaySettings { get; private set; } = null!;

    internal NxwmNxWMMenu() : base("NxWM")
    {
        if (Symbols.Nxwidgets.Value)
        {
            Nxwm = this.Config<Tristate>("NXWM")
                .Prompt("NxWM")
                .Default(static () => false)
                .Help("Enable support for the NuttX Tiny Window Manager (NxWM)");
        }

        if (Symbols.Nxwm.Raw)
        {
            NxWMGeneralSettings = this.Add(new NxwmNxWMGeneralSettingsMenu());

            NxWMTaskbarConfiguration = this.Add(new NxwmNxWMTaskbarConfigurationMenu());

            NxWMToolbarConfiguration = this.Add(new NxwmNxWMToolbarConfigurationMenu());

            NxWMApplicationWindowConfiguration = this.Add(new NxwmNxWMApplicationWindowConfigurationMenu());

            NxWMStartWindowConfiguration = this.Add(new NxwmNxWMStartWindowConfigurationMenu());

            NxTermWindowSettings = this.Add(new NxwmNxTermWindowSettingsMenu());

            NxWMTouchscreenConfiguration = this.Add(new NxwmNxWMTouchscreenConfigurationMenu());

            NxWMKeyboardConfiguration = this.Add(new NxwmNxWMKeyboardConfigurationMenu());

            NxWMCalibrationDisplaySettings = this.Add(new NxwmNxWMCalibrationDisplaySettingsMenu());

            NxWMHexCalculatorDisplaySettings = this.Add(new NxwmNxWMHexCalculatorDisplaySettingsMenu());

            NxWMMediaPlayerDisplaySettings = this.Add(new NxwmNxWMMediaPlayerDisplaySettingsMenu());
        }
    }
}

internal sealed class NxwmNxWMGeneralSettingsMenu : Menu
{
    public Config<bool> NxwmLargeIcons { get; private set; } = null!;
    public Config<bool> NxwmCustomFontid { get; private set; } = null!;
    public Config<int> NxwmDefaultFontid { get; private set; } = null!;
    public Config<bool> NxwmCustomFillcolors { get; private set; } = null!;
    public Config<Hex> NxwmDefaultBackgroundcolor { get; private set; } = null!;
    public Config<Hex> NxwmDefaultSelectedbackgroundcolor { get; private set; } = null!;
    public Config<bool> NxwmCustomEdgecolors { get; private set; } = null!;
    public Config<Hex> NxwmDefaultShineedgecolor { get; private set; } = null!;
    public Config<Hex> NxwmDefaultShadowedgecolor { get; private set; } = null!;
    public Config<bool> NxwmCustomTextcolors { get; private set; } = null!;
    public Config<Hex> NxwmDefaultFontcolor { get; private set; } = null!;
    public Config<Hex> NxwmTransparentColor { get; private set; } = null!;
    public Config<bool> NxwmDisableBackgroundImage { get; private set; } = null!;
    public Config<string> NxwmBackgroundImage { get; private set; } = null!;

    internal NxwmNxWMGeneralSettingsMenu() : base("NxWM General Settings")
    {
        NxwmLargeIcons = this.Config<bool>("NXWM_LARGE_ICONS")
            .Prompt("Use large icons")
            .Default(false)
            .Help("The default icons are nominally 25x25 pixels for a small\nresolution/display, this is a good selection.  For example, a\n320x240 display that is 4.5cm x 3.375 would have a resolution of\nabout 71 dots per cm.  In this case, the icon would be 0.35cm.\n\nIf you use a larger display, these smaller icons may seem\ninappropriately small.  In this case, you have two options:  (1)\nEnable image scaling which will make the icons \"fuzzy\" looking, or\n(2) select this option to enable use of larger icons.");
        if (Symbols.NxwmLargeIcons.Value)
        {
            Symbols.NxglyphsLargeIcons.Value = true;
        }

        NxwmCustomFontid = this.Config<bool>("NXWM_CUSTOM_FONTID")
            .Prompt("Use Custom Default Font")
            .Default(false)
            .Help("Set to override the system default font id (NXFONT_DEFAULT).");

        if (NxwmCustomFontid.Value)
        {
            NxwmDefaultFontid = this.Config<int>("NXWM_DEFAULT_FONTID")
                .Prompt("Font ID")
                .Default(0)
                .Help("Use this NxWM default font ID instead of the system font ID\n(NXFONT_DEFAULT).  Default: 0");
        }

        this.Comment("Color configuration");

        NxwmCustomFillcolors = this.Config<bool>("NXWM_CUSTOM_FILLCOLORS")
            .Prompt("Custom Default Fill Colors")
            .Default(false)
            .Help("Select custom default colors for the widget background.  If defined,\nthe hexadecimal values for all filled colors must be provided\n(there are no default colors because the hexadecimal representation\nof the default colors depend on the pixel depth). Default: n");

        if (NxwmCustomFillcolors.Value)
        {
            NxwmDefaultBackgroundcolor = this.Config<Hex>("NXWM_DEFAULT_BACKGROUNDCOLOR")
                .Prompt("Background Color")
                .Help("Normal background color.  Default: RGB(148,189,215)");

            NxwmDefaultSelectedbackgroundcolor = this.Config<Hex>("NXWM_DEFAULT_SELECTEDBACKGROUNDCOLOR")
                .Prompt("Normal Background Color")
                .Help("Select background color. Default:  RGB(206,227,241)");
        }

        NxwmCustomEdgecolors = this.Config<bool>("NXWM_CUSTOM_EDGECOLORS")
            .Prompt("Custom Default Edge Colors")
            .Default(false)
            .Help("Select custom default colors for the widget edges.  If defined,\nthen hexadecimal values for all edge colors must be provided\n(there are no default colors because the hexadecimal representation\nof the default colors depend on the pixel depth). Default: n.");

        if (NxwmCustomEdgecolors.Value)
        {
            NxwmDefaultShineedgecolor = this.Config<Hex>("NXWM_DEFAULT_SHINEEDGECOLOR")
                .Prompt("Shiny Edge Color")
                .Help("Color of the bright edge of a border. Default: RGB(255,255,255)");

            NxwmDefaultShadowedgecolor = this.Config<Hex>("NXWM_DEFAULT_SHADOWEDGECOLOR")
                .Prompt("Shadow Edge Color")
                .Help("Color of the shadowed edge of a border. Default: RGB(0,0,0)");
        }

        NxwmCustomTextcolors = this.Config<bool>("NXWM_CUSTOM_TEXTCOLORS")
            .Prompt("Custom Default Text colors")
            .Default(false)
            .Help("Select custom colors for the widget text.  If defined, then\nhexadecimal values for all text colors must be provided\n(there are no default colors because the hexadecimal representation\nof the default colors depend on the pixel depth). Default: n.");

        if (NxwmCustomTextcolors.Value)
        {
            NxwmDefaultFontcolor = this.Config<Hex>("NXWM_DEFAULT_FONTCOLOR")
                .Prompt("Default Font Color")
                .Help("Default fong color.  Default: RGB(0,0,0)");

            NxwmTransparentColor = this.Config<Hex>("NXWM_TRANSPARENT_COLOR")
                .Prompt("Transparent Color")
                .Default(static () => RuleValue.From("0x0"))
                .Help("The \"transparent\" color.  Default: RGB(0,0,0)");
        }

        this.Comment("Background Image");

        NxwmDisableBackgroundImage = this.Config<bool>("NXWM_DISABLE_BACKGROUND_IMAGE")
            .Prompt("Disable Background Image")
            .Default(static () => Symbols.NxwmDisableMinimize.Value)
            .Help("Disable support for the \"Desktop\" background image.");

        if (!NxwmDisableBackgroundImage.Value)
        {
            NxwmBackgroundImage = this.Config<string>("NXWM_BACKGROUND_IMAGE")
                .Prompt("Background Image")
                .Default("NXWidgets::g_nuttxBitmap160x160")
                .Help("The name of the image to use in the background window.  Default:\n\"NXWidgets::g_nuttxBitmap160x160\"");
        }
    }
}

internal sealed class NxwmNxWMTaskbarConfigurationMenu : Menu
{
    public enum NxwmTaskbarLocation { Top, Bottom, Left, Right }
    public Config<int> NxwmTaskbarVspacing { get; private set; } = null!;
    public Config<int> NxwmTaskbarHspacing { get; private set; } = null!;
    public Choice<NxwmTaskbarLocation> SelectedNxwmTaskbarLocation { get; private set; } = null!;
    public Config<bool> NxwmCustomTaskbarWidth { get; private set; } = null!;
    public Config<int> NxwmTaskbarWidth { get; private set; } = null!;
    public Config<bool> NxwmTaskbarIconscale { get; private set; } = null!;
    public Config<int> NxwmTaskbarIconwidth { get; private set; } = null!;
    public Config<int> NxwmTaskbarIconheight { get; private set; } = null!;
    public Config<bool> NxwmDisableMinimize { get; private set; } = null!;
    public Config<bool> NxwmTaskbarNoBorder { get; private set; } = null!;

    internal NxwmNxWMTaskbarConfigurationMenu() : base("NxWM Taskbar Configuration")
    {
        this.Comment("Horizontal and vertical spacing of icons in the task bar");

        NxwmTaskbarVspacing = this.Config<int>("NXWM_TASKBAR_VSPACING")
            .Prompt("Vertical Spacing")
            .Default(2)
            .Help("Vertical spacing.  Default: 2 pixels");

        NxwmTaskbarHspacing = this.Config<int>("NXWM_TASKBAR_HSPACING")
            .Prompt("Horizontal Spacing")
            .Default(2)
            .Help("Horizontal spacing.  Default: 2 rows");

        SelectedNxwmTaskbarLocation = this.Choice<NxwmTaskbarLocation>("NXWM_TASKBAR_LOCATION", choice =>
        {
            choice.Prompt("Taskbar Location");
            choice.Default(NxwmTaskbarLocation.Top);

            choice.Option(NxwmTaskbarLocation.Top, "NXWM_TASKBAR_TOP", "Top")
                .Help("Task bar is at the top of the display");

            choice.Option(NxwmTaskbarLocation.Bottom, "NXWM_TASKBAR_BOTTOM", "Bottom")
                .Help("Task bar is at the bottom of the display");

            choice.Option(NxwmTaskbarLocation.Left, "NXWM_TASKBAR_LEFT", "Left")
                .Help("Task bar is on the left side of the display");

            choice.Option(NxwmTaskbarLocation.Right, "NXWM_TASKBAR_RIGHT", "Right")
                .Help("Task bar is on the right side of the display");
        });

        NxwmCustomTaskbarWidth = this.Config<bool>("NXWM_CUSTOM_TASKBAR_WIDTH")
            .Prompt("Use Custom Taskbar width")
            .Default(false)
            .Help("Set to override the default taskbar thickness (either vertical or\nhorizontal).  The default depends on the selected horizontal or\nvertical spacing. Default: 25 + 2*spacing");

        if (NxwmCustomTaskbarWidth.Value)
        {
            NxwmTaskbarWidth = this.Config<int>("NXWM_TASKBAR_WIDTH")
                .Prompt("Taskbar Width")
                .Default(29, when: static () => !Symbols.NxwmLargeIcons.Value)
                .Default(54, when: static () => !Symbols.NxwmLargeIcons.Value)
                .Help("Task bar thickness (either vertical or horizontal).  Default: 25 + 2*2");
        }

        NxwmTaskbarIconscale = this.Config<bool>("NXWM_TASKBAR_ICONSCALE")
            .Prompt("Scale Icons")
            .Default(false)
            .Help("Enable scaling of icons in the task bar");

        if (NxwmTaskbarIconscale.Value)
        {
            NxwmTaskbarIconwidth = this.Config<int>("NXWM_TASKBAR_ICONWIDTH")
                .Prompt("Icon Width (pixels)")
                .Default(50)
                .Help("Scaled width of each taskbar ICON in pixels.");

            NxwmTaskbarIconheight = this.Config<int>("NXWM_TASKBAR_ICONHEIGHT")
                .Prompt("Icon Height (rows)")
                .Default(42)
                .Help("Scaled height of each taskbar ICON in pixels.");
        }

        NxwmDisableMinimize = this.Config<bool>("NXWM_DISABLE_MINIMIZE")
            .Prompt("Disable Minimize Button")
            .Default(false)
            .Help("If the \"desktop\" is empty, users have no need to minimize any\nwindows. If the buttons are small, it's easy to hit minimize\nbutton accidentally when trying to close an application.");

        NxwmTaskbarNoBorder = this.Config<bool>("NXWM_TASKBAR_NO_BORDER")
            .Prompt("Suppress Taskbar border")
            .Default(false)
            .Help("Suppress drawing a the border around the taskbar.");
    }
}

internal sealed class NxwmNxWMToolbarConfigurationMenu : Menu
{
    public Config<bool> NxwmCustomToolbarHeight { get; private set; } = null!;
    public Config<int> NxwmToolbarHeight { get; private set; } = null!;
    public Config<bool> NxwmToolbarCustomFontid { get; private set; } = null!;
    public Config<int> NxwmToolbarFontid { get; private set; } = null!;

    internal NxwmNxWMToolbarConfigurationMenu() : base("NxWM Toolbar Configuration")
    {
        NxwmCustomToolbarHeight = this.Config<bool>("NXWM_CUSTOM_TOOLBAR_HEIGHT")
            .Prompt("Use Custom Toolbar Height")
            .Default(false)
            .Help("Set to override the default tooldar height The default depends on\nthe selected horizontal or vertical spacing. Default: 21 + 2*spacing\nor 42 + 2*spacing if large icons are selected");

        if (NxwmCustomToolbarHeight.Value)
        {
            NxwmToolbarHeight = this.Config<int>("NXWM_TOOLBAR_HEIGHT")
                .Prompt("Toolbar Height")
                .Default(25, when: static () => !Symbols.NxwmLargeIcons.Value)
                .Default(46, when: static () => Symbols.NxwmLargeIcons.Value)
                .Help("The height of the tool bar in each application window. At present,\nall icons are 21 pixels in height and, hence, require a task bar of\nat least that size.  Default:  21 + 2*2or 42 + 2*spacing if large\nicons are selected");
        }

        NxwmToolbarCustomFontid = this.Config<bool>("NXWM_TOOLBAR_CUSTOM_FONTID")
            .Prompt("Use Custom Toolbar Font")
            .Default(false)
            .Help("Set to override the NxWM default font id (NXWM_DEFAULT_FONTID).");

        if (NxwmToolbarCustomFontid.Value)
        {
            NxwmToolbarFontid = this.Config<int>("NXWM_TOOLBAR_FONTID")
                .Prompt("Toolbar Font ID")
                .Default(0)
                .Help("Use this default font ID in the NxTerm window instead of the\nNxWM font ID (NXWM_DEFAULT_FONTID).  Default: 0 (maybe invalid)");
        }
    }
}

internal sealed class NxwmNxWMApplicationWindowConfigurationMenu : Menu
{
    public Config<bool> NxwmCustomAppwindowIcons { get; private set; } = null!;
    public Config<string> NxwmStopBitmap { get; private set; } = null!;
    public Config<string> NxwmMinimizeBitmap { get; private set; } = null!;

    internal NxwmNxWMApplicationWindowConfigurationMenu() : base("NxWM Application Window Configuration")
    {
        NxwmCustomAppwindowIcons = this.Config<bool>("NXWM_CUSTOM_APPWINDOW_ICONS")
            .Prompt("Custom Start/Stop Application Window Icons")
            .Default(false)
            .Help("Select to override the default Application Window Stop and Minimize Icons.");

        if (NxwmCustomAppwindowIcons.Value)
        {
            NxwmStopBitmap = this.Config<string>("NXWM_STOP_BITMAP")
                .Prompt("Stop Icon")
                .Default("NXWidgets::g_stopBitmap")
                .Help("The glyph to use as the Stop icon.  Default: NXWidgets::g_stopBitmap");

            NxwmMinimizeBitmap = this.Config<string>("NXWM_MINIMIZE_BITMAP")
                .Prompt("Minimize Icon")
                .Default("NXWidgets::g_minimizeBitmap")
                .Help("The glyph to use as the Minimize icon.  Default: NXWidgets::g_minimizeBitmap");
        }
    }
}

internal sealed class NxwmNxWMStartWindowConfigurationMenu : Menu
{
    public Config<int> NxwmStartwindowVspacing { get; private set; } = null!;
    public Config<int> NxwmStartwindowHspacing { get; private set; } = null!;
    public Config<bool> NxwmCustomStartwindowIcon { get; private set; } = null!;
    public Config<string> NxwmStartwindowIcon { get; private set; } = null!;
    public Config<string> NxwmStartwindowMqname { get; private set; } = null!;
    public Config<int> NxwmStartwindowMxmsgs { get; private set; } = null!;
    public Config<int> NxwmStartwindowMxmprio { get; private set; } = null!;
    public Config<int> NxwmStartwindowPrio { get; private set; } = null!;
    public Config<int> NxwmStartwindowStacksize { get; private set; } = null!;

    internal NxwmNxWMStartWindowConfigurationMenu() : base("NxWM Start Window Configuration")
    {
        this.Comment("Horizontal and vertical spacing of icons in the task bar");

        NxwmStartwindowVspacing = this.Config<int>("NXWM_STARTWINDOW_VSPACING")
            .Prompt("Vertical Spacing")
            .Default(4)
            .Help("Vertical spacing.  Default: 4 pixels");

        NxwmStartwindowHspacing = this.Config<int>("NXWM_STARTWINDOW_HSPACING")
            .Prompt("Horizontal Spacing")
            .Default(4)
            .Help("Horizontal spacing.  Default: 4 rows");

        NxwmCustomStartwindowIcon = this.Config<bool>("NXWM_CUSTOM_STARTWINDOW_ICON")
            .Prompt("Custom Start Window Icon")
            .Default(false)
            .Help("Select to override the default Start Window Icon: NXWidgets::g_playBitmap");

        if (NxwmCustomStartwindowIcon.Value)
        {
            NxwmStartwindowIcon = this.Config<string>("NXWM_STARTWINDOW_ICON")
                .Prompt("StartWindow Icon")
                .Default("NXWidgets::g_playBitmap")
                .Help("The glyph to use as the start window icon.  Default: NXWidgets::g_playBitmap");
        }

        NxwmStartwindowMqname = this.Config<string>("NXWM_STARTWINDOW_MQNAME")
            .Prompt("Message Queue Name")
            .Default("nxwm")
            .Help("The well known name of the message queue. Used to communicated from\nCWindowMessenger to the start window thread.  Default: \"nxwm\"");

        NxwmStartwindowMxmsgs = this.Config<int>("NXWM_STARTWINDOW_MXMSGS")
            .Prompt("Max Messages")
            .Default(32)
            .Help("The maximum number of messages to queue before blocking.  Default 32");

        NxwmStartwindowMxmprio = this.Config<int>("NXWM_STARTWINDOW_MXMPRIO")
            .Prompt("Message Priority")
            .Default(42)
            .Help("The message priority. Default: 42.");

        NxwmStartwindowPrio = this.Config<int>("NXWM_STARTWINDOW_PRIO")
            .Prompt("StartWindow Task Priority")
            .Default(100)
            .Help("Priority of the StartWindow task.  Default: 100.\n\nNOTE:  This priority should be less than NXSTART_SERVERPRIO or else\nthere may be data overrun errors. Such errors would most likely appear\nas duplicated rows of data on the display.");

        NxwmStartwindowStacksize = this.Config<int>("NXWM_STARTWINDOW_STACKSIZE")
            .Prompt("StartWindow Task Stack Size")
            .Default(static () => Symbols.DefaultTaskStacksize.Raw)
            .Help("The stack size to use when starting the StartWindow task.  Default:\n2048 bytes.");
    }
}

internal sealed class NxwmNxTermWindowSettingsMenu : Menu
{
    public Config<bool> NxwmNxterm { get; private set; } = null!;
    public Config<int> NxwmNxtermPrio { get; private set; } = null!;
    public Config<int> NxwmNxtermStacksize { get; private set; } = null!;
    public Config<bool> NxwmNxtermCustomColors { get; private set; } = null!;
    public Config<Hex> NxwmNxtermWcolor { get; private set; } = null!;
    public Config<Hex> NxwmNxtermFontcolor { get; private set; } = null!;
    public Config<bool> NxwmNxtermCustomFontid { get; private set; } = null!;
    public Config<int> NxwmNxtermFontid { get; private set; } = null!;
    public Config<bool> NxwmCustomNxtermIcon { get; private set; } = null!;
    public Config<string> NxwmNxtermIcon { get; private set; } = null!;

    internal NxwmNxTermWindowSettingsMenu() : base("NxTerm Window Settings")
    {
        NxwmNxterm = this.Config<bool>("NXWM_NXTERM")
            .Prompt("NxTerm Window")
            .Default(true)
            .Help("Enable support for the NxTerm window which provides a text window\nin which you can interact with NSH.");

        if (NxwmNxterm.Value)
        {
            NxwmNxtermPrio = this.Config<int>("NXWM_NXTERM_PRIO")
                .Prompt("NxTerm Task Priority")
                .Default(100)
                .Help("Priority of the NxTerm task.  Default:  100.\n\nNOTE:  This priority should be less than NXSTART_SERVERPRIO or\nelse there may be data overrun errors. Such errors would most likely\nappear as duplicated rows of data on the display.");

            NxwmNxtermStacksize = this.Config<int>("NXWM_NXTERM_STACKSIZE")
                .Prompt("NxTerm Task Stack Size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The stack size to use when starting the NxTerm task.  Default:\n2048 bytes.");

            NxwmNxtermCustomColors = this.Config<bool>("NXWM_NXTERM_CUSTOM_COLORS")
                .Prompt("Custom NxTerm Colors")
                .Default(false)
                .Help("Select custom default colors for the NxTerm window.  If defined,\nthe hexadecimal values for all NxTerm colors must be provided\n(there are no default colors because the hexadecimal representation\nof the default colors depend on the pixel depth). Default: n");

            if (NxwmNxtermCustomColors.Value)
            {
                NxwmNxtermWcolor = this.Config<Hex>("NXWM_NXTERM_WCOLOR")
                    .Prompt("NxTerm Background Color")
                    .Help("The color of the NxTerm window background. Default:\nRGB(192,192,192)");

                NxwmNxtermFontcolor = this.Config<Hex>("NXWM_NXTERM_FONTCOLOR")
                    .Prompt("NxTerm Font Color")
                    .Help("The color of the fonts to use in the NxTerm window.\nDefault: RGB(0,0,0)");
            }

            NxwmNxtermCustomFontid = this.Config<bool>("NXWM_NXTERM_CUSTOM_FONTID")
                .Prompt("Use Custom Default Font")
                .Default(false)
                .Help("Set to override the NxWM default font id (NXWM_DEFAULT_FONTID).");

            if (NxwmNxtermCustomFontid.Value)
            {
                NxwmNxtermFontid = this.Config<int>("NXWM_NXTERM_FONTID")
                    .Prompt("NxTerm Font ID")
                    .Default(0)
                    .Help("Use this default font ID in the NxTerm window instead of the\nNxWM font ID (NXWM_DEFAULT_FONTID).  Default: 0");
            }

            NxwmCustomNxtermIcon = this.Config<bool>("NXWM_CUSTOM_NXTERM_ICON")
                .Prompt("Custom NxTerm Icon")
                .Default(false)
                .Help("Select to override the default NxTerm Window Icon: NXWidgets::g_cmdBitmap");

            if (NxwmCustomNxtermIcon.Value)
            {
                NxwmNxtermIcon = this.Config<string>("NXWM_NXTERM_ICON")
                    .Prompt("NxTerm Icon")
                    .Default("NXWidgets::g_cmdBitmap")
                    .Help("The glyph to use as the NxTerm icon.  Default: NXWidgets::g_cmdBitmap");
            }
        }
    }
}

internal sealed class NxwmNxWMTouchscreenConfigurationMenu : Menu
{
    public Config<bool> NxwmTouchscreen { get; private set; } = null!;
    public Config<int> NxwmTouchscreenDevno { get; private set; } = null!;
    public Config<string> NxwmTouchscreenDevpath { get; private set; } = null!;
    public Config<int> NxwmTouchscreenSigno { get; private set; } = null!;
    public Config<int> NxwmTouchscreenListenerprio { get; private set; } = null!;
    public Config<int> NxwmTouchscreenListenerstack { get; private set; } = null!;
    public Config<bool> NxwmTouchscreenConfigdata { get; private set; } = null!;

    internal NxwmNxWMTouchscreenConfigurationMenu() : base("NxWM Touchscreen Configuration")
    {
        NxwmTouchscreen = this.Config<bool>("NXWM_TOUCHSCREEN")
            .Prompt("Touchscreen Support")
            .Default(static () => Symbols.Input.Value)
            .Help("Define to build in touchscreen support.");

        if (NxwmTouchscreen.Value)
        {
            this.Comment("Touchscreen Device Settings");

            NxwmTouchscreenDevno = this.Config<int>("NXWM_TOUCHSCREEN_DEVNO")
                .Prompt("Touchscreen Device Number")
                .Default(0)
                .Help("Touchscreen device minor number, i.e., the N in /dev/inputN.\nDefault: 0");

            NxwmTouchscreenDevpath = this.Config<string>("NXWM_TOUCHSCREEN_DEVPATH")
                .Prompt("Touchscreen Device Path")
                .Default("/dev/input0")
                .Help("The full path to the touchscreen device. Default: \"/dev/input0\"");

            NxwmTouchscreenSigno = this.Config<int>("NXWM_TOUCHSCREEN_SIGNO")
                .Prompt("Touchscreen Signal Number")
                .Default(32)
                .Help("The realtime signal used to wake up the touchscreen listener\nthread.  Default: 32");

            NxwmTouchscreenListenerprio = this.Config<int>("NXWM_TOUCHSCREEN_LISTENERPRIO")
                .Prompt("Touchscreen Listener Task Priority")
                .Default(120)
                .Help("Priority of the touchscreen listener thread.  This listener should\nhave a higher priority than most display-related tsks otherwise it\nmay miss touchscreen events. Default: 120");

            NxwmTouchscreenListenerstack = this.Config<int>("NXWM_TOUCHSCREEN_LISTENERSTACK")
                .Prompt("Touchscreen Listener Task Stack Size")
                .Default(1024)
                .Help("Touchscreen listener thread stack size.  Default 1024");

            if (Symbols.PlatformConfigdata.Value)
            {
                NxwmTouchscreenConfigdata = this.Config<bool>("NXWM_TOUCHSCREEN_CONFIGDATA")
                    .Prompt("Touchscreen configuration data")
                    .Default(false)
                    .Help("If the architecture supports retention of configuration data, then\nyou may select this option to save touchscreen configuration data.\nOtherwise, the touchscreen calibration must be performed each time\nthat you boot the system.");
            }
        }
    }
}

internal sealed class NxwmNxWMKeyboardConfigurationMenu : Menu
{
    public Config<bool> NxwmKeyboard { get; private set; } = null!;
    public Config<string> NxwmKeyboardDevpath { get; private set; } = null!;
    public Config<bool> NxwmKeyboardUsbhost { get; private set; } = null!;
    public Config<int> NxwmKeyboardSigno { get; private set; } = null!;
    public Config<int> NxwmKeyboardBufsize { get; private set; } = null!;
    public Config<int> NxwmKeyboardListenerprio { get; private set; } = null!;
    public Config<int> NxwmKeyboardListenerstack { get; private set; } = null!;

    internal NxwmNxWMKeyboardConfigurationMenu() : base("NxWM Keyboard Configuration")
    {
        NxwmKeyboard = this.Config<bool>("NXWM_KEYBOARD")
            .Prompt("Keyboard Support")
            .Default(false)
            .Help("Define to build in keyboard support.");

        if (NxwmKeyboard.Value)
        {
            this.Comment("Keyboard Device Settings");

            NxwmKeyboardDevpath = this.Config<string>("NXWM_KEYBOARD_DEVPATH")
                .Prompt("Keyboard Device Path")
                .Default("/dev/console")
                .Help("The full path to the keyboard device. Default: \"/dev/console\"");

            NxwmKeyboardUsbhost = this.Config<bool>("NXWM_KEYBOARD_USBHOST")
                .Prompt("USB Keyboard Device")
                .Default(false)
                .Help("This setting indicates that NXWM_KEYBOARD_DEVPATH is a USB keyboard.\nA USB Keyboard is a removable device. When it is inserted, then\ndevice at NXWM_KEYBOARD_DEVPATH will appear; when it removed,\nkeyboard reads will fail and the device at NXWM_KEYBOARD_DEVPATH\nwill disappear.  Selecting this option builds additional logic into\nthe keyboard listener thread in order to handle this case.");

            NxwmKeyboardSigno = this.Config<int>("NXWM_KEYBOARD_SIGNO")
                .Prompt("Keyboard Task Signal Number")
                .Default(33)
                .Help("The realtime signal used to wake up the keyboard listener thread.\nDefault: 33");

            NxwmKeyboardBufsize = this.Config<int>("NXWM_KEYBOARD_BUFSIZE")
                .Prompt("Keyboard Buffer Size")
                .Default(16)
                .Help("The size of the keyboard read data buffer. Default: 16");

            NxwmKeyboardListenerprio = this.Config<int>("NXWM_KEYBOARD_LISTENERPRIO")
                .Prompt("Keyboard Listener Task Priority")
                .Default(120)
                .Help("Priority of the keyboard listener thread. This listener should\nhave a higher priority than most display-related tasks otherwise it\nmay miss keyboard input (not really very likely because keyboard\ninput is relatively slow). Default: 120");

            NxwmKeyboardListenerstack = this.Config<int>("NXWM_KEYBOARD_LISTENERSTACK")
                .Prompt("Keyboard Listener Task Stack Size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("Keyboard listener thread stack size.  Default: 1024");
        }
    }
}

internal sealed class NxwmNxWMCalibrationDisplaySettingsMenu : Menu
{
    public Config<int> NxwmCalibrationMargin { get; private set; } = null!;
    public Config<bool> NxwmCalibrationCustomColors { get; private set; } = null!;
    public Config<Hex> NxwmCalibrationBackgroundcolor { get; private set; } = null!;
    public Config<Hex> NxwmCalibrationLinecolor { get; private set; } = null!;
    public Config<Hex> NxwmCalibrationCirclecolor { get; private set; } = null!;
    public Config<Hex> NxwmCalibrationTouchedcolor { get; private set; } = null!;
    public Config<bool> NxwmCalibrationMessages { get; private set; } = null!;
    public Config<bool> NxwmCalibrationCustomFontid { get; private set; } = null!;
    public Config<int> NxwmCalibrationFontid { get; private set; } = null!;
    public Config<bool> NxwmCalibrationAverage { get; private set; } = null!;
    public Config<int> NxwmCalibrationNsamples { get; private set; } = null!;
    public Config<bool> NxwmCalibrationDiscardMinmax { get; private set; } = null!;
    public Config<bool> NxwmCalibrationAnisotropic { get; private set; } = null!;
    public Config<bool> NxwmCustomCalibrationIcon { get; private set; } = null!;
    public Config<string> NxwmCalibrationIcon { get; private set; } = null!;
    public Config<int> NxwmCalibrationSigno { get; private set; } = null!;
    public Config<int> NxwmCalibrationListenerprio { get; private set; } = null!;
    public Config<int> NxwmCalibrationListenerstack { get; private set; } = null!;

    internal NxwmNxWMCalibrationDisplaySettingsMenu() : base("NxWM Calibration Display Settings")
    {
        NxwmCalibrationMargin = this.Config<int>("NXWM_CALIBRATION_MARGIN")
            .Prompt("Calibration Margin")
            .Default(40)
            .Help("The Calbration display consists of a target press offset from the edges\nof the display by this number of pixels (in the horizontal direction)\nor rows (in the vertical).  The closer that you can comfortably\nposition the press positions to the edge, the more accurate will be the\nlinear interpolation (provide that the hardware provides equally good\nmeasurements near the edges).");

        NxwmCalibrationCustomColors = this.Config<bool>("NXWM_CALIBRATION_CUSTOM_COLORS")
            .Prompt("Custom Calibration Colors")
            .Default(false)
            .Help("Select custom default colors for the calibration window.  If\ndefined, the hexadecimal values for all calibration window\ncolors must be provided (there are no default colors because\nthe hexadecimal representation of the default colors depend\non the pixel depth). Default: n");

        if (NxwmCalibrationCustomColors.Value)
        {
            NxwmCalibrationBackgroundcolor = this.Config<Hex>("NXWM_CALIBRATION_BACKGROUNDCOLOR")
                .Prompt("Background Color")
                .Help("The background color of the touchscreen calibration display.\nDefault:  Same as NXWM_DEFAULT_BACKGROUNDCOLOR.");

            NxwmCalibrationLinecolor = this.Config<Hex>("NXWM_CALIBRATION_LINECOLOR")
                .Prompt("Line Color")
                .Help("The color of the lines used in the touchscreen calibration display.\nDefault:  RGB(0, 0, 128) (dark blue)");

            NxwmCalibrationCirclecolor = this.Config<Hex>("NXWM_CALIBRATION_CIRCLECOLOR")
                .Prompt("Normal Circle Color")
                .Help("The color of the circle in the touchscreen calibration display.\nDefault:  RGB(255, 255, 255) (white)");

            NxwmCalibrationTouchedcolor = this.Config<Hex>("NXWM_CALIBRATION_TOUCHEDCOLOR")
                .Prompt("Touched Circle Color")
                .Help("The color of the circle in the touchscreen calibration display after\nthe touch is recorder.  Default: RGB(255, 255, 96) (very light yellow)");
        }

        NxwmCalibrationMessages = this.Config<bool>("NXWM_CALIBRATION_MESSAGES")
            .Prompt("Add Instructions in Center")
            .Default(false)
            .Help("By default, the calibration screen is clear except for the\ncalibration touchpoints.  If this options are enabled, then\ninstructions when to touch and when to release the touch will\nbe added in the center of the display,");

        if (NxwmCalibrationMessages.Value)
        {
            NxwmCalibrationCustomFontid = this.Config<bool>("NXWM_CALIBRATION_CUSTOM_FONTID")
                .Prompt("Use a Custom Font in Calibration Display")
                .Default(false)
                .Help("Set to override the system default font id (NXFONT_DEFAULT).");

            if (NxwmCalibrationCustomFontid.Value)
            {
                NxwmCalibrationFontid = this.Config<int>("NXWM_CALIBRATION_FONTID")
                    .Prompt("Calibration Font ID")
                    .Default(0)
                    .Help("Use this default NxWidgets font ID instead of the system font ID\n(NXFONT_DEFAULT).  Default: 0");
            }

            NxwmCalibrationAverage = this.Config<bool>("NXWM_CALIBRATION_AVERAGE")
                .Prompt("Average Samples")
                .Default(false)
                .Help("Collect multiple samples at each calibration position and use the\naverage of the samples.  NOTE that is option is not available if we are\nnot providing instructions on the display.  That is because it would\nbe impossible to know what to do if we are collecting multiple samples\nat each position.");

            if (NxwmCalibrationAverage.Value)
            {
                NxwmCalibrationNsamples = this.Config<int>("NXWM_CALIBRATION_NSAMPLES")
                    .Prompt("Number of Samples in Average")
                    .Default(4)
                    .Range(static () => RuleValue.From("2"), static () => RuleValue.From("255"))
                    .Help("This is the number of samples to use in the average.");

                NxwmCalibrationDiscardMinmax = this.Config<bool>("NXWM_CALIBRATION_DISCARD_MINMAX")
                    .Prompt("Discard minimum and maximum values")
                    .Default(false)
                    .Help("Discard the largest and smallest values before averaging.  This\nsetting is ignored if NXWM_CALIBRATION_NSAMPLES < 3.");
            }
        }

        NxwmCalibrationAnisotropic = this.Config<bool>("NXWM_CALIBRATION_ANISOTROPIC")
            .Prompt("Anisotropic Scaling")
            .Default(false)
            .Help("Most touchscreens have the property that the X value consistent across\nthe entire vertical range of the display, i.e., if you press in the\nupper left of the display and in the low right of the display, then\nonly the Y value will change.  This is true of some touchscreens:\nFor some touchscreens the X values in the same vertical column will\nchange as the Y values change.  Here I use the term anisotropic to\ndescribe that (that is not really the correct use of term term, but\nI have not yet thought of a better name).\n\nIf you have such an LCD, then you may select this option to enable\nsome much more complex scaling alorithms to handle this case.  Not\nonly are these algorithms more complex, but they are (currently)\nimplemented using floating point.  As a result, you should not select\nthis option if you have a lower end MCU without hardware floating\npoint support.");

        NxwmCustomCalibrationIcon = this.Config<bool>("NXWM_CUSTOM_CALIBRATION_ICON")
            .Prompt("Custom Calibration Icon")
            .Default(false)
            .Help("Select to override the default Calibration Window Icon:\nNXWidgets::g_calibrationBitmap");

        if (NxwmCustomCalibrationIcon.Value)
        {
            NxwmCalibrationIcon = this.Config<string>("NXWM_CALIBRATION_ICON")
                .Prompt("Calibration Icon")
                .Default("NXWidgets::g_calibrationBitmap")
                .Help("The ICON to use for the touchscreen calibration application. Default:\nNXWidgets::g_calibrationBitmap");
        }

        NxwmCalibrationSigno = this.Config<int>("NXWM_CALIBRATION_SIGNO")
            .Prompt("Calibration Signal Number")
            .Default(32)
            .Help("The realtime signal used to wake up the touchscreen calibration\nthread.  Default: 32");

        NxwmCalibrationListenerprio = this.Config<int>("NXWM_CALIBRATION_LISTENERPRIO")
            .Prompt("Calibration Task Priority")
            .Default(100)
            .Help("Priority of the calibration listener thread.  Default: 100");

        NxwmCalibrationListenerstack = this.Config<int>("NXWM_CALIBRATION_LISTENERSTACK")
            .Prompt("Calibration Task Stack Size")
            .Default(static () => Symbols.DefaultTaskStacksize.Raw)
            .Help("Calibration listener thread stack size.  Default 2048");
    }
}

internal sealed class NxwmNxWMHexCalculatorDisplaySettingsMenu : Menu
{
    public Config<bool> NxwmHexcalculatorCustomColors { get; private set; } = null!;
    public Config<Hex> NxwmHexcalculatorBackgroundcolor { get; private set; } = null!;
    public Config<bool> NxwmCustomHexcalculatorIcon { get; private set; } = null!;
    public Config<string> NxwmHexcalculatorIcon { get; private set; } = null!;
    public Config<bool> NxwmHexcalculatorCustomFontid { get; private set; } = null!;
    public Config<int> NxwmHexcalculatorFontid { get; private set; } = null!;

    internal NxwmNxWMHexCalculatorDisplaySettingsMenu() : base("NxWM Hex Calculator Display Settings")
    {
        NxwmHexcalculatorCustomColors = this.Config<bool>("NXWM_HEXCALCULATOR_CUSTOM_COLORS")
            .Prompt("Custom Hex Calculator Colors")
            .Default(false)
            .Help("Select custom default colors for the Hex Calculator window.  If\ndefined, the hexadecimal values for all hex calculator colors\nmust be provided (there are no default colors because the\nhexadecimal representation of the default colors depend on the\npixel depth). Default: n");

        if (NxwmHexcalculatorCustomColors.Value)
        {
            NxwmHexcalculatorBackgroundcolor = this.Config<Hex>("NXWM_HEXCALCULATOR_BACKGROUNDCOLOR")
                .Prompt("Calculator Background Color")
                .Help("The background color of the calculator display.  Default:  Same\nas NXWM_DEFAULT_BACKGROUNDCOLOR");
        }

        NxwmCustomHexcalculatorIcon = this.Config<bool>("NXWM_CUSTOM_HEXCALCULATOR_ICON")
            .Prompt("Custom Hex Calculator Icon")
            .Default(false)
            .Help("Select to override the default Hex Calculator Window Icon:\nNXWidgets::g_calculatorBitmap");

        if (NxwmCustomHexcalculatorIcon.Value)
        {
            NxwmHexcalculatorIcon = this.Config<string>("NXWM_HEXCALCULATOR_ICON")
                .Prompt("Calculator Icon")
                .Default("NXWidgets::g_calculatorBitmap")
                .Help("The ICON to use for the hex calculator application.  Default:\n\"NXWidgets::g_calculatorBitmap\"");
        }

        NxwmHexcalculatorCustomFontid = this.Config<bool>("NXWM_HEXCALCULATOR_CUSTOM_FONTID")
            .Prompt("Use Custom Default Font")
            .Default(false)
            .Help("Set to override the NxWM default font id (NXWM_DEFAULT_FONTID).");

        if (NxwmHexcalculatorCustomFontid.Value)
        {
            NxwmHexcalculatorFontid = this.Config<int>("NXWM_HEXCALCULATOR_FONTID")
                .Prompt("Calculator Font ID")
                .Default(0)
                .Help("Use this default font ID in the calculator window instead of the\nNxWM font ID (NXWM_DEFAULT_FONTID).  Default: 0");
        }
    }
}

internal sealed class NxwmNxWMMediaPlayerDisplaySettingsMenu : Menu
{
    public Config<bool> NxwmMediaplayer { get; private set; } = null!;
    public NxwmNxPlayerIntegrationMenu NxPlayerIntegration { get; private set; } = null!;
    public NxwmMediaFileConfigurationMenu MediaFileConfiguration { get; private set; } = null!;
    public NxwmGeneralLookAndFeelMenu GeneralLookAndFeel { get; private set; } = null!;
    public NxwmVolumeControlConfigurationMenu VolumeControlConfiguration { get; private set; } = null!;

    internal NxwmNxWMMediaPlayerDisplaySettingsMenu() : base("NxWM Media Player Display Settings")
    {
        if (Symbols.SystemNxplayer.Value)
        {
            NxwmMediaplayer = this.Config<bool>("NXWM_MEDIAPLAYER")
                .Prompt("NxWM Media Player")
                .Default(false)
                .Help("Enable support for the MP3 Media Player.  This features requires\na board that includes an MP3 Codec chip, such as the Mikromedia\nboards available from MikroElektronica, along with a NuttX port\nwith a device driver for the MP3 codec.\n\nNOTE:  This application is currently under development and just\na shell of an app which will be developed soon.");
        }

        if (NxwmMediaplayer.Value)
        {
            NxPlayerIntegration = this.Add(new NxwmNxPlayerIntegrationMenu());

            MediaFileConfiguration = this.Add(new NxwmMediaFileConfigurationMenu());

            GeneralLookAndFeel = this.Add(new NxwmGeneralLookAndFeelMenu());

            VolumeControlConfiguration = this.Add(new NxwmVolumeControlConfigurationMenu());
        }
    }
}

internal sealed class NxwmNxPlayerIntegrationMenu : Menu
{
    public Config<string> NxwmMediaplayerPreferredDevice { get; private set; } = null!;

    internal NxwmNxPlayerIntegrationMenu() : base("NxPlayer Integration")
    {
        if (Symbols.NxplayerIncludePreferredDevice.Value)
        {
            NxwmMediaplayerPreferredDevice = this.Config<string>("NXWM_MEDIAPLAYER_PREFERRED_DEVICE")
                .Prompt("Preferred audio device")
                .Default("pcm0")
                .Help("NxPlayer expects us to specify a preferred audio device.  This\nselection allows us to identify that preferred audio device.  This\ndevice is identified by a simple name string that corresponds to an\naudio device that can be found under /dev/audio.");
        }
    }
}

internal sealed class NxwmMediaFileConfigurationMenu : Menu
{
    public Config<string> NxwmMediaplayerMediapath { get; private set; } = null!;
    public Config<bool> NxwmMediaplayerNofilter { get; private set; } = null!;
    public Config<bool> NxwmMediaplayerFilter { get; private set; } = null!;
    public Config<bool> NxwmMediaplayerFilterAc3 { get; private set; } = null!;
    public Config<bool> NxwmMediaplayerFilterDts { get; private set; } = null!;
    public Config<bool> NxwmMediaplayerFilterWav { get; private set; } = null!;
    public Config<bool> NxwmMediaplayerFilterPcm { get; private set; } = null!;
    public Config<bool> NxwmMediaplayerFilterMp3 { get; private set; } = null!;
    public Config<bool> NxwmMediaplayerFilterMidi { get; private set; } = null!;
    public Config<bool> NxwmMediaplayerFilterWma { get; private set; } = null!;
    public Config<bool> NxwmMediaplayerFilterOggvorbis { get; private set; } = null!;

    internal NxwmMediaFileConfigurationMenu() : base("Media File Configuration")
    {
        NxwmMediaplayerMediapath = this.Config<string>("NXWM_MEDIAPLAYER_MEDIAPATH")
            .Prompt("Path to media")
            .Default("/mnt/sdcard")
            .Help("This is the full path to the mount point of the storage device\ncontaining all of the media files accessible by the media player.");

        NxwmMediaplayerNofilter = this.Config<bool>("NXWM_MEDIAPLAYER_NOFILTER")
            .Prompt("Disable filtering by file name extension")
            .Default(true);

        NxwmMediaplayerFilter = this.Config<bool>("NXWM_MEDIAPLAYER_FILTER")
            .Default(false);

        if (!NxwmMediaplayerNofilter.Value)
        {
            NxwmMediaplayerFilterAc3 = this.Config<bool>("NXWM_MEDIAPLAYER_FILTER_AC3")
                .Prompt("Accept .ac3 extension")
                .Default(false);
            if (Symbols.NxwmMediaplayerFilterAc3.Value)
            {
                Symbols.NxwmMediaplayerFilter.Value = true;
            }

            NxwmMediaplayerFilterDts = this.Config<bool>("NXWM_MEDIAPLAYER_FILTER_DTS")
                .Prompt("Accept .dts extension")
                .Default(false);
            if (Symbols.NxwmMediaplayerFilterDts.Value)
            {
                Symbols.NxwmMediaplayerFilter.Value = true;
            }

            NxwmMediaplayerFilterWav = this.Config<bool>("NXWM_MEDIAPLAYER_FILTER_WAV")
                .Prompt("Accept .wav extension")
                .Default(true);
            if (Symbols.NxwmMediaplayerFilterWav.Value)
            {
                Symbols.NxwmMediaplayerFilter.Value = true;
            }

            NxwmMediaplayerFilterPcm = this.Config<bool>("NXWM_MEDIAPLAYER_FILTER_PCM")
                .Prompt("Accept .pcm extension")
                .Default(false);
            if (Symbols.NxwmMediaplayerFilterPcm.Value)
            {
                Symbols.NxwmMediaplayerFilter.Value = true;
            }

            NxwmMediaplayerFilterMp3 = this.Config<bool>("NXWM_MEDIAPLAYER_FILTER_MP3")
                .Prompt("Accept .mp3 extension")
                .Default(false);
            if (Symbols.NxwmMediaplayerFilterMp3.Value)
            {
                Symbols.NxwmMediaplayerFilter.Value = true;
            }

            NxwmMediaplayerFilterMidi = this.Config<bool>("NXWM_MEDIAPLAYER_FILTER_MIDI")
                .Prompt("Accept .mid extension")
                .Default(false);
            if (Symbols.NxwmMediaplayerFilterMidi.Value)
            {
                Symbols.NxwmMediaplayerFilter.Value = true;
            }

            NxwmMediaplayerFilterWma = this.Config<bool>("NXWM_MEDIAPLAYER_FILTER_WMA")
                .Prompt("Accept .wma extension")
                .Default(false);
            if (Symbols.NxwmMediaplayerFilterWma.Value)
            {
                Symbols.NxwmMediaplayerFilter.Value = true;
            }

            NxwmMediaplayerFilterOggvorbis = this.Config<bool>("NXWM_MEDIAPLAYER_FILTER_OGGVORBIS")
                .Prompt("Accept .ogg extension")
                .Default(false);
            if (Symbols.NxwmMediaplayerFilterOggvorbis.Value)
            {
                Symbols.NxwmMediaplayerFilter.Value = true;
            }
        }
    }
}

internal sealed class NxwmGeneralLookAndFeelMenu : Menu
{
    public Config<int> NxwmMediaplayerXspacing { get; private set; } = null!;
    public Config<int> NxwmMediaplayerYspacing { get; private set; } = null!;
    public Config<bool> NxwmMediaplayerCustomColors { get; private set; } = null!;
    public Config<Hex> NxwmMediaplayerVolumecolor { get; private set; } = null!;
    public Config<bool> NxwmMediaplayerBorders { get; private set; } = null!;

    internal NxwmGeneralLookAndFeelMenu() : base("General Look and Feel")
    {
        NxwmMediaplayerXspacing = this.Config<int>("NXWM_MEDIAPLAYER_XSPACING")
            .Prompt("Media Player Horizontal Spacing")
            .Default(12)
            .Help("This is the space between play, forward, and reverse controls in\nunits of pixels.");

        NxwmMediaplayerYspacing = this.Config<int>("NXWM_MEDIAPLAYER_YSPACING")
            .Prompt("Media Player Vertical Spacing")
            .Default(8)
            .Help("This is the space between vertical element: (1) list box, (2) play,\nforward, and reverse controls, and the volume slider in units of\nlines.");

        NxwmMediaplayerCustomColors = this.Config<bool>("NXWM_MEDIAPLAYER_CUSTOM_COLORS")
            .Prompt("Select Custom Media Player Colors")
            .Default(false);

        if (NxwmMediaplayerCustomColors.Value)
        {
            NxwmMediaplayerVolumecolor = this.Config<Hex>("NXWM_MEDIAPLAYER_VOLUMECOLOR")
                .Prompt("Media Volume Slide Color")
                .Default(static () => RuleValue.From("0x0"));
        }

        NxwmMediaplayerBorders = this.Config<bool>("NXWM_MEDIAPLAYER_BORDERS")
            .Prompt("Media Player Button Borders")
            .Default(false)
            .Help("If you have nice graphics, then borderless would probably be the\nbetter choice.  If you graphics is really more of a button label,\nthen have buttons with boarders might make more sense.");
    }
}

internal sealed class NxwmVolumeControlConfigurationMenu : Menu
{
    public Config<int> NxwmMediaplayerVolumestep { get; private set; } = null!;
    public Config<int> NxwmMediaplayerMinvolumeheight { get; private set; } = null!;

    internal NxwmVolumeControlConfigurationMenu() : base("Volume Control Configuration")
    {
        NxwmMediaplayerVolumestep = this.Config<int>("NXWM_MEDIAPLAYER_VOLUMESTEP")
            .Prompt("Media Player Volume Step")
            .Default(5)
            .Help("This increment in volume, up or down, when the volume bar is clicked.");

        NxwmMediaplayerMinvolumeheight = this.Config<int>("NXWM_MEDIAPLAYER_MINVOLUMEHEIGHT")
            .Prompt("Minimum Player Volume Minimum Height")
            .Default(6)
            .Help("The height of the slider is automatically calculated from the height\nof the grip image.  However, we will not let the height of the grip\nget smaller than this value.\n\nNOTE: This width includes the size of the slider upper and lower\nborders.");
    }
}
