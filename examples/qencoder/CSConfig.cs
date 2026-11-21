using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Qencoder;

internal sealed class QencoderMenu : Menu
{
    public Config<Tristate> ExamplesQencoder { get; private set; } = null!;
    public Config<string> ExamplesQencoderDevpath { get; private set; } = null!;
    public Config<int> ExamplesQencoderNsamples { get; private set; } = null!;
    public Config<int> ExamplesQencoderDelay { get; private set; } = null!;
    public Config<bool> ExamplesQencoderHaveMaxpos { get; private set; } = null!;
    public Config<int> ExamplesQencoderMaxpos { get; private set; } = null!;

    internal QencoderMenu()
    {
        if (Symbols.SensorsQencoder.Value)
        {
            ExamplesQencoder = this.Config<Tristate>("EXAMPLES_QENCODER")
                .Prompt("Quadrature encoder example")
                .Default(static () => false)
                .Help("Enable the quadrature encoder example");
        }

        if (Symbols.ExamplesQencoder.Raw)
        {
            ExamplesQencoderDevpath = this.Config<string>("EXAMPLES_QENCODER_DEVPATH")
                .Prompt("QE device path")
                .Default("/dev/qe0")
                .Help("The default path to the QE device");

            ExamplesQencoderNsamples = this.Config<int>("EXAMPLES_QENCODER_NSAMPLES")
                .Prompt("Number of samples")
                .Default(0)
                .Help("This number of samples is collected and the program\nterminates. If the value is 0, samples are collected indefinitely.");

            ExamplesQencoderDelay = this.Config<int>("EXAMPLES_QENCODER_DELAY")
                .Prompt("Delay between samples")
                .Default(100)
                .Help("This value provides the delay (in milliseconds) between each sample.\nIf CONFIG_NSH_BUILTIN_APPS is defined, then this value is the default\ndelay if no other delay is provided on the command line.");

            ExamplesQencoderHaveMaxpos = this.Config<bool>("EXAMPLES_QENCODER_HAVE_MAXPOS")
                .Prompt("Enable the maximum encoder position")
                .Default(false);

            if (ExamplesQencoderHaveMaxpos.Value)
            {
                ExamplesQencoderMaxpos = this.Config<int>("EXAMPLES_QENCODER_MAXPOS")
                    .Prompt("Maximum encoder position")
                    .Default(0);
            }
        }
    }
}
