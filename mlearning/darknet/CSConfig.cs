using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Mlearning.Darknet;

internal sealed class DarknetMenu : Menu
{
    public Config<bool> DarknetYolo { get; private set; } = null!;
    public Config<string> DarknetYoloVer { get; private set; } = null!;

    internal DarknetMenu()
    {
        DarknetYolo = this.Config<bool>("DARKNET_YOLO")
            .Prompt("YOLO: Real-Time Object Detection")
            .Default(false)
            .Help("You only look once (YOLO) is a state-of-the-art,\nreal-time object detection system");

        if (DarknetYolo.Value)
        {
            DarknetYoloVer = this.Config<string>("DARKNET_YOLO_VER")
                .Prompt("DARKNET YOLO version")
                .Default("master");
        }
    }
}
