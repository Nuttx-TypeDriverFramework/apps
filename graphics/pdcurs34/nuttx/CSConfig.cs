using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Pdcurs34.Nuttx;

internal sealed class NuttxMenu : Menu
{
    public enum TuiFontSelection { Value4x6, Value5x7, Value5x8, Value6x9, Value6x10, Value6x12, Value6x13, Value7x13, Value7x14, Value8x13, Value9x15, Value9x18, Value10x20 }
    public enum ColorFormatSelection { Y1, Y2, Y4, Rgb332, Rgb565, Rgb888 }
    public Config<string> PdcursesFbdev { get; private set; } = null!;
    public Choice<TuiFontSelection> SelectedTuiFontSelection { get; private set; } = null!;
    public Config<bool> PdcursesMono { get; private set; } = null!;
    public Choice<ColorFormatSelection> SelectedColorFormatSelection { get; private set; } = null!;
    public NuttxInitialScreenColorMenu InitialScreenColor { get; private set; } = null!;
    public Config<bool> PdcursesHaveInput { get; private set; } = null!;
    public NuttxInputDevicesMenu InputDevices { get; private set; } = null!;

    internal NuttxMenu()
    {
        PdcursesFbdev = this.Config<string>("PDCURSES_FBDEV")
            .Prompt("Framebuffer device")
            .Default("/dev/fb0");

        SelectedTuiFontSelection = this.Choice<TuiFontSelection>(choice =>
        {
            choice.Prompt("TUI Font Selection");
            choice.Default(TuiFontSelection.Value6x13);

            choice.Option(TuiFontSelection.Value4x6, "PDCURSES_FONT_4X6", "4x6")
                .Help("Enables font ID FONTID_X11_MISC_FIXED_4X6 == 21.");
            if (choice.Is(TuiFontSelection.Value4x6))
            {
                Symbols.NxfontX11MiscFixed4X6.Value = true;
            }

            choice.Option(TuiFontSelection.Value5x7, "PDCURSES_FONT_5X7", "5x7")
                .Help("Enables font ID FONTID_X11_MISC_FIXED_5X7 == 22.");
            if (choice.Is(TuiFontSelection.Value5x7))
            {
                Symbols.NxfontX11MiscFixed5X7.Value = true;
            }

            choice.Option(TuiFontSelection.Value5x8, "PDCURSES_FONT_5X8", "5x8")
                .Help("Enables font ID FONTID_X11_MISC_FIXED_5X8 == 23.");
            if (choice.Is(TuiFontSelection.Value5x8))
            {
                Symbols.NxfontX11MiscFixed5X8.Value = true;
            }

            choice.Option(TuiFontSelection.Value6x9, "PDCURSES_FONT_6X9", "6x9")
                .Help("Enables font ID FONTID_X11_MISC_FIXED_6X9 == 24.");
            if (choice.Is(TuiFontSelection.Value6x9))
            {
                Symbols.NxfontX11MiscFixed6X9.Value = true;
            }

            choice.Option(TuiFontSelection.Value6x10, "PDCURSES_FONT_6X10", "6x10")
                .Help("Enables font ID FONTID_X11_MISC_FIXED_6X10 == 25.");
            if (choice.Is(TuiFontSelection.Value6x10))
            {
                Symbols.NxfontX11MiscFixed6X10.Value = true;
            }

            choice.Option(TuiFontSelection.Value6x12, "PDCURSES_FONT_6X12", "6x12")
                .Help("Enables font ID FONTID_X11_MISC_FIXED_6X12 == 26.");
            if (choice.Is(TuiFontSelection.Value6x12))
            {
                Symbols.NxfontX11MiscFixed6X12.Value = true;
            }

            choice.Option(TuiFontSelection.Value6x13, "PDCURSES_FONT_6X13", "6x13")
                .Help("Enables font ID FONTID_X11_MISC_FIXED_6X13 == 27 and\nbold font ID FONTID_X11_MISC_FIXED_6X13B == 28.");
            if (choice.Is(TuiFontSelection.Value6x13))
            {
                Symbols.NxfontX11MiscFixed6X13.Value = true;
                Symbols.NxfontX11MiscFixed6X13b.Value = true;
            }

            choice.Option(TuiFontSelection.Value7x13, "PDCURSES_FONT_7X13", "7x13")
                .Help("Enables font ID FONTID_X11_MISC_FIXED_7X13 == 30 and\nbold font ID FONTID_X11_MISC_FIXED_7X13B == 31.");
            if (choice.Is(TuiFontSelection.Value7x13))
            {
                Symbols.NxfontX11MiscFixed7X13.Value = true;
                Symbols.NxfontX11MiscFixed7X13b.Value = true;
            }

            choice.Option(TuiFontSelection.Value7x14, "PDCURSES_FONT_7X14", "7x14")
                .Help("Enables font ID FONTID_X11_MISC_FIXED_7X14 == 33 and\nbold font ID FONTID_X11_MISC_FIXED_7X14B == 34.");
            if (choice.Is(TuiFontSelection.Value7x14))
            {
                Symbols.NxfontX11MiscFixed7X14.Value = true;
                Symbols.NxfontX11MiscFixed7X14b.Value = true;
            }

            choice.Option(TuiFontSelection.Value8x13, "PDCURSES_FONT_8X13", "8x13")
                .Help("Enables font ID FONTID_X11_MISC_FIXED_8X13 == 35 and\nbold font ID FONTID_X11_MISC_FIXED_8X13B == 36.");
            if (choice.Is(TuiFontSelection.Value8x13))
            {
                Symbols.NxfontX11MiscFixed8X13.Value = true;
                Symbols.NxfontX11MiscFixed8X13b.Value = true;
            }

            choice.Option(TuiFontSelection.Value9x15, "PDCURSES_FONT_9X15", "9x15")
                .Help("Enables font ID FONTID_X11_MISC_FIXED_9X15 == 38 and\nbold font ID FONTID_X11_MISC_FIXED_9X15B == 39.");
            if (choice.Is(TuiFontSelection.Value9x15))
            {
                Symbols.NxfontX11MiscFixed9X15.Value = true;
                Symbols.NxfontX11MiscFixed9X15b.Value = true;
            }

            choice.Option(TuiFontSelection.Value9x18, "PDCURSES_FONT_9X18", "9x18")
                .Help("Enables font ID FONTID_X11_MISC_FIXED_9X18 == 40 and\nbold font ID FONTID_X11_MISC_FIXED_9X18B == 41.");
            if (choice.Is(TuiFontSelection.Value9x18))
            {
                Symbols.NxfontX11MiscFixed9X18.Value = true;
                Symbols.NxfontX11MiscFixed9X18b.Value = true;
            }

            choice.Option(TuiFontSelection.Value10x20, "PDCURSES_FONT_10X20", "10x20")
                .Help("Enables font ID FONTID_X11_MISC_FIXED_10X20 == 42.");
            if (choice.Is(TuiFontSelection.Value10x20))
            {
                Symbols.NxfontX11MiscFixed10X20.Value = true;
            }
        });

        PdcursesMono = this.Config<bool>("PDCURSES_MONO")
            .Default(false);

        SelectedColorFormatSelection = this.Choice<ColorFormatSelection>(choice =>
        {
            choice.Prompt("Color Format Selection");
            choice.Default(ColorFormatSelection.Rgb565);

            choice.Option(ColorFormatSelection.Y1, "PDCURSES_COLORFMT_Y1", "BPP=1 Monochrome");
            if (choice.Is(ColorFormatSelection.Y1))
            {
                Symbols.PdcursesMono.Value = true;
            }

            choice.Option(ColorFormatSelection.Y2, "PDCURSES_COLORFMT_Y2", "BPP=2 Greyscale");
            if (choice.Is(ColorFormatSelection.Y2))
            {
                Symbols.PdcursesMono.Value = true;
            }

            choice.Option(ColorFormatSelection.Y4, "PDCURSES_COLORFMT_Y4", "BPP=4 Greyscale");
            if (choice.Is(ColorFormatSelection.Y4))
            {
                Symbols.PdcursesMono.Value = true;
            }

            choice.Option(ColorFormatSelection.Rgb332, "PDCURSES_COLORFMT_RGB332", "BPP=8 RGB332");

            choice.Option(ColorFormatSelection.Rgb565, "PDCURSES_COLORFMT_RGB565", "BPP=16 RGB565");

            choice.Option(ColorFormatSelection.Rgb888, "PDCURSES_COLORFMT_RGB888", "BPP=32 RGB888");
        });

        InitialScreenColor = this.Add(new NuttxInitialScreenColorMenu());

        PdcursesHaveInput = this.Config<bool>("PDCURSES_HAVE_INPUT")
            .Default(false);

        InputDevices = this.Add(new NuttxInputDevicesMenu());
    }
}

internal sealed class NuttxInitialScreenColorMenu : Menu
{
    public Config<int> PdcursesBgcolorGreylevel { get; private set; } = null!;
    public Config<int> PdcursesBgcolorRed { get; private set; } = null!;
    public Config<int> PdcursesBgcolorGreen { get; private set; } = null!;
    public Config<int> PdcursesBgcolorBlue { get; private set; } = null!;

    internal NuttxInitialScreenColorMenu() : base("Initial Screen Color")
    {
        if (Symbols.PdcursesMono.Value)
        {
            PdcursesBgcolorGreylevel = this.Config<int>("PDCURSES_BGCOLOR_GREYLEVEL")
                .Prompt("Grey Level")
                .Default(0);
        }

        if (!Symbols.PdcursesMono.Value)
        {
            PdcursesBgcolorRed = this.Config<int>("PDCURSES_BGCOLOR_RED")
                .Prompt("Red Component")
                .Default(0);
        }

        if (!Symbols.PdcursesMono.Value)
        {
            PdcursesBgcolorGreen = this.Config<int>("PDCURSES_BGCOLOR_GREEN")
                .Prompt("Green Component")
                .Default(0);
        }

        if (!Symbols.PdcursesMono.Value)
        {
            PdcursesBgcolorBlue = this.Config<int>("PDCURSES_BGCOLOR_BLUE")
                .Prompt("Blue Component")
                .Default(0);
        }
    }
}

internal sealed class NuttxInputDevicesMenu : Menu
{
    public Config<bool> PdcursesDjoystick { get; private set; } = null!;
    public Config<string> PdcursesDjoydev { get; private set; } = null!;
    public Config<bool> PdcursesKeyboard { get; private set; } = null!;
    public Config<bool> PdcursesMouse { get; private set; } = null!;
    public Config<bool> PdcursesTerminput { get; private set; } = null!;

    internal NuttxInputDevicesMenu() : base("Input Devices")
    {
        if (Symbols.InputDjoystick.Value)
        {
            PdcursesDjoystick = this.Config<bool>("PDCURSES_DJOYSTICK")
                .Prompt("Discrete Joystick")
                .Default(false);
            if (Symbols.PdcursesDjoystick.Value)
            {
                Symbols.PdcursesHaveInput.Value = true;
            }
        }

        if (PdcursesDjoystick.Value)
        {
            PdcursesDjoydev = this.Config<string>("PDCURSES_DJOYDEV")
                .Prompt("Discrete Joystick Device")
                .Default("/dev/djoy0");
        }

        if (Symbols.UsbhostHidkbd.Value && Symbols.Experimental.Value)
        {
            PdcursesKeyboard = this.Config<bool>("PDCURSES_KEYBOARD")
                .Prompt("Discrete Joystick")
                .Default(false);
            if (Symbols.PdcursesKeyboard.Value)
            {
                Symbols.PdcursesHaveInput.Value = true;
            }
        }

        if (Symbols.Mouse.Raw & Symbols.Experimental.Raw)
        {
            PdcursesMouse = this.Config<bool>("PDCURSES_MOUSE")
                .Prompt("Discrete Joystick")
                .Default(false);
            if (Symbols.PdcursesMouse.Value)
            {
                Symbols.PdcursesHaveInput.Value = true;
            }
        }

        if (Symbols.SystemTermcurses.Value)
        {
            PdcursesTerminput = this.Config<bool>("PDCURSES_TERMINPUT")
                .Prompt("Terminal Input")
                .Default(true);
            if (Symbols.PdcursesTerminput.Value)
            {
                Symbols.PdcursesHaveInput.Value = true;
            }
        }
    }
}
