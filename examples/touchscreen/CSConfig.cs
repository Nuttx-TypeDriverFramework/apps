using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Touchscreen;

internal sealed class TouchscreenMenu : Menu
{
    public Config<Tristate> ExamplesTouchscreen { get; private set; } = null!;
    public Config<int> ExamplesTouchscreenMinor { get; private set; } = null!;
    public Config<string> ExamplesTouchscreenDevpath { get; private set; } = null!;
    public Config<int> ExamplesTouchscreenNsamples { get; private set; } = null!;
    public Config<bool> ExamplesTouchscreenMouse { get; private set; } = null!;

    internal TouchscreenMenu()
    {
        ExamplesTouchscreen = this.Config<Tristate>("EXAMPLES_TOUCHSCREEN")
            .Prompt("Touchscreen example")
            .Default(static () => false)
            .Help("Enable the touchscreen example");

        if (Symbols.ExamplesTouchscreen.Raw)
        {
            ExamplesTouchscreenMinor = this.Config<int>("EXAMPLES_TOUCHSCREEN_MINOR")
                .Prompt("Touchscreen minor device number")
                .Default(0)
                .Help("The minor device number.  Minor=N corresponds to touchscreen device\n/dev/inputN.  Note this value must with EXAMPLES_TOUCHSCREEN_DEVPATH.\nDefault 0.");

            ExamplesTouchscreenDevpath = this.Config<string>("EXAMPLES_TOUCHSCREEN_DEVPATH")
                .Prompt("Touchscreen device path")
                .Default("/dev/input0")
                .Help("The path to the touchscreen device.  This must be consistent with\nEXAMPLES_TOUCHSCREEN_MINOR. Default: \"/dev/input0\"");

            ExamplesTouchscreenNsamples = this.Config<int>("EXAMPLES_TOUCHSCREEN_NSAMPLES")
                .Prompt("Number of samples")
                .Default(0)
                .Help("This number of samples is collected and the program.\nterminates.  Default:  Zero (Samples are collected indefinitely).");

            ExamplesTouchscreenMouse = this.Config<bool>("EXAMPLES_TOUCHSCREEN_MOUSE")
                .Prompt("Mouse interface")
                .Default(false)
                .Help("The touchscreen test can also be configured to work with a mouse\ndriver by setting this option.");
        }
    }
}
