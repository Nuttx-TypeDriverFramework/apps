using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Random;

internal sealed class RandomMenu : Menu
{
    public Config<Tristate> ExamplesRandom { get; private set; } = null!;
    public Config<int> ExamplesMaxsamples { get; private set; } = null!;
    public Config<int> ExamplesNsamples { get; private set; } = null!;

    internal RandomMenu()
    {
        if (Symbols.DevRandom.Value)
        {
            ExamplesRandom = this.Config<Tristate>("EXAMPLES_RANDOM")
                .Prompt("/dev/random test")
                .Default(static () => false)
                .Help("Enable a simple test of /dev/random");
        }

        if (Symbols.ExamplesRandom.Raw)
        {
            ExamplesMaxsamples = this.Config<int>("EXAMPLES_MAXSAMPLES")
                .Prompt("I/O buffer size")
                .Default(64)
                .Help("This is the size of the /dev/random I/O buffer in units of 32-bit\nsamples.  Careful!  This buffer is allocated on the stack as needed!");

            ExamplesNsamples = this.Config<int>("EXAMPLES_NSAMPLES")
                .Prompt("Default samples")
                .Default(8)
                .Help("When you execute the rand command, a number of samples ranging from\n1 to EXAMPLES_MAXSAMPLES may be specified.  If no argument is\nspecified, this is the default number of samples that will be\ncollected and displayed.");
        }
    }
}
