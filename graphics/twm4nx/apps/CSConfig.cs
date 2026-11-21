using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Twm4nx.Apps;

internal sealed class AppsMenu : Menu
{
    public Config<bool> Twm4nxCalibration { get; private set; } = null!;
    public Config<bool> Tw4nxStartupCalib { get; private set; } = null!;
    public Config<bool> Twm4nxNxterm { get; private set; } = null!;
    public Config<bool> Twm4nxClock { get; private set; } = null!;
    public Config<int> Twm4nxClockHeight { get; private set; } = null!;

    internal AppsMenu()
    {
        this.Comment("Twm4Nx Applications");

        if (Symbols.Twm4nxTouchscreen.Value)
        {
            Twm4nxCalibration = this.Config<bool>("TWM4NX_CALIBRATION")
                .Prompt("Touchscreen")
                .Default(true)
                .Help("Enable support for the touchscreen calibration display.");
        }

        if (Twm4nxCalibration.Value)
        {
            Tw4nxStartupCalib = this.Config<bool>("TW4NX_STARTUP_CALIB")
                .Prompt("Calibrate on startup")
                .Default(false)
                .Help("Bring up the calibration display automatically on startup.  This\noption is necessary if no stored calibration data is provided and\nthe window manager is not usable without calibration.  Otherwise,\ncalibration can be performed later via the Twm4Nx main menu.");
        }

        if (Symbols.Nxterm.Value && Symbols.NshLibrary.Value)
        {
            Twm4nxNxterm = this.Config<bool>("TWM4NX_NXTERM")
                .Prompt("NxTerm Window")
                .Default(true)
                .Help("Enable support for the NxTerm window which provides a text window\nin which you can interact with NSH.");
        }

        if (Twm4nxNxterm.Value)
        {
        }

        Twm4nxClock = this.Config<bool>("TWM4NX_CLOCK")
            .Prompt("Retro segment LCD clock")
            .Default(true)
            .Help("Enable support for the LCD clock window based on the retro segment\nLCD driver of apps/graphics/slcd.");
        if (Symbols.Twm4nxClock.Value)
        {
            Symbols.GraphicsSlcd.Value = true;
        }

        if (Twm4nxClock.Value)
        {
            Twm4nxClockHeight = this.Config<int>("TWM4NX_CLOCK_HEIGHT")
                .Prompt("LCD clock height")
                .Default(64)
                .Help("Fixed height of the LCD clock.  The clock window is not re-sizeable.");
        }
    }
}
