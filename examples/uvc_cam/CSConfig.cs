using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.UvcCam;

internal sealed class UvcCamMenu : Menu
{
    public Config<Tristate> ExamplesUvcCam { get; private set; } = null!;
    public Config<string> ExamplesUvcCamProgname { get; private set; } = null!;
    public Config<int> ExamplesUvcCamPriority { get; private set; } = null!;
    public Config<int> ExamplesUvcCamStacksize { get; private set; } = null!;
    public Config<int> ExamplesUvcCamNframes { get; private set; } = null!;

    internal UvcCamMenu()
    {
        if (Symbols.Usbuvc.Value && Symbols.Video.Value)
        {
            ExamplesUvcCam = this.Config<Tristate>("EXAMPLES_UVC_CAM")
                .Prompt("UVC Camera streaming example")
                .Default(static () => false)
                .Help("Captures frames from V4L2 camera and streams to USB host\nvia UVC gadget driver (/dev/uvc0).");
        }

        if (Symbols.ExamplesUvcCam.Raw)
        {
            ExamplesUvcCamProgname = this.Config<string>("EXAMPLES_UVC_CAM_PROGNAME")
                .Prompt("Program name")
                .Default("uvc_cam");

            ExamplesUvcCamPriority = this.Config<int>("EXAMPLES_UVC_CAM_PRIORITY")
                .Prompt("Task priority")
                .Default(100);

            ExamplesUvcCamStacksize = this.Config<int>("EXAMPLES_UVC_CAM_STACKSIZE")
                .Prompt("Stack size")
                .Default(4096);

            ExamplesUvcCamNframes = this.Config<int>("EXAMPLES_UVC_CAM_NFRAMES")
                .Prompt("Number of frames (0=infinite)")
                .Default(0);
        }
    }
}
