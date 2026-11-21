using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Screenshot;

internal sealed class ScreenshotMenu : Menu
{
    public Config<Tristate> GraphicsScreenshot { get; private set; } = null!;
    public Config<int> ScreenshotWidth { get; private set; } = null!;
    public Config<int> ScreenshotHeight { get; private set; } = null!;
    public Config<int> ScreenshotFormat { get; private set; } = null!;

    internal ScreenshotMenu()
    {
        if (Symbols.Tiff.Value && Symbols.Nx.Value)
        {
            GraphicsScreenshot = this.Config<Tristate>("GRAPHICS_SCREENSHOT")
                .Prompt("TIFF screenshot utility")
                .Default(static () => false)
                .Help("Generate a NX screenshot utility based on the TIFF library.");
        }

        if (Symbols.GraphicsScreenshot.Raw)
        {
            ScreenshotWidth = this.Config<int>("SCREENSHOT_WIDTH")
                .Prompt("Screenshot width (in pixels)")
                .Default(320)
                .Help("The width of the screenshot in pixels/columns.");

            ScreenshotHeight = this.Config<int>("SCREENSHOT_HEIGHT")
                .Prompt("Screenshot height (in lines)")
                .Default(240)
                .Help("The height of the screenshot in pixels/rows.");

            ScreenshotFormat = this.Config<int>("SCREENSHOT_FORMAT")
                .Prompt("Screenshot color format")
                .Default(9)
                .Help("See include/nuttx/video/fb.h for a list of color formats.  The default\nvalue of 9 corresponds to FB_FMT_RGB16_565");
        }
    }
}
