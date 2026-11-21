using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Jpgresizetool;

internal sealed class JpgresizetoolMenu : Menu
{
    public Config<bool> GraphicsJpgresizetool { get; private set; } = null!;

    internal JpgresizetoolMenu()
    {
        if (Symbols.libjpeg.Raw)
        {
            GraphicsJpgresizetool = this.Config<bool>("GRAPHICS_JPGRESIZETOOL")
                .Prompt("JPGResizeTool")
                .Default(false)
                .Help("Libjpeg JPEG resizer");
        }
    }
}
