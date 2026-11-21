using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Capture;

internal sealed class CaptureMenu : Menu
{
    public Config<Tristate> ExamplesCapture { get; private set; } = null!;
    public Config<string> ExamplesCaptureDevpath { get; private set; } = null!;
    public Config<int> ExamplesCaptureNsamples { get; private set; } = null!;
    public Config<int> ExamplesCaptureDelay { get; private set; } = null!;

    internal CaptureMenu()
    {
        if (Symbols.Capture.Value)
        {
            ExamplesCapture = this.Config<Tristate>("EXAMPLES_CAPTURE")
                .Prompt("PWM Capture example")
                .Default(static () => false)
                .Help("Enable the pwm capture example");
        }

        if (Symbols.ExamplesCapture.Raw)
        {
            ExamplesCaptureDevpath = this.Config<string>("EXAMPLES_CAPTURE_DEVPATH")
                .Prompt("Capture device path")
                .Default("/dev/capture0")
                .Help("The default path to the capture device");

            ExamplesCaptureNsamples = this.Config<int>("EXAMPLES_CAPTURE_NSAMPLES")
                .Prompt("Number of samples")
                .Default(0)
                .Help("This number of samples is collected and the program\nterminates. If the value is 0, samples are collected indefinitely.");

            ExamplesCaptureDelay = this.Config<int>("EXAMPLES_CAPTURE_DELAY")
                .Prompt("Delay between samples")
                .Default(100)
                .Help("This value provides the delay (in milliseconds) between each sample.\nIf CONFIG_NSH_BUILTIN_APPS is defined, then this value is the default\ndelay if no other delay is provided on the command line.");
        }
    }
}
