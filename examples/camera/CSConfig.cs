using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Camera;

internal sealed class CameraMenu : Menu
{
    public Config<Tristate> ExamplesCamera { get; private set; } = null!;
    public Config<string> ExamplesCameraProgname { get; private set; } = null!;
    public Config<int> ExamplesCameraPriority { get; private set; } = null!;
    public Config<int> ExamplesCameraStacksize { get; private set; } = null!;
    public Config<bool> ExamplesCameraOutputLcd { get; private set; } = null!;

    internal CameraMenu()
    {
        if (Symbols.DriversVideo.Value)
        {
            ExamplesCamera = this.Config<Tristate>("EXAMPLES_CAMERA")
                .Prompt("Camera example")
                .Default(static () => false)
                .Help("Enable the camera example");
        }

        if (Symbols.ExamplesCamera.Raw)
        {
            ExamplesCameraProgname = this.Config<string>("EXAMPLES_CAMERA_PROGNAME")
                .Prompt("Program name")
                .Default("camera")
                .Help("This is the name of the program that will be use when the NSH ELF\nprogram is installed.");

            ExamplesCameraPriority = this.Config<int>("EXAMPLES_CAMERA_PRIORITY")
                .Prompt("Camera task priority")
                .Default(100);

            ExamplesCameraStacksize = this.Config<int>("EXAMPLES_CAMERA_STACKSIZE")
                .Prompt("Camera stack size")
                .Default(2048);

            ExamplesCameraOutputLcd = this.Config<bool>("EXAMPLES_CAMERA_OUTPUT_LCD")
                .Prompt("Output to LCD")
                .Default(false)
                .Help("This enables to output the captured RGB565 image to LCD.");
        }
    }
}
