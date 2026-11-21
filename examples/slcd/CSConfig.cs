using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Slcd;

internal sealed class SlcdMenu : Menu
{
    public Config<Tristate> ExamplesSlcd { get; private set; } = null!;
    public Config<string> ExamplesSlcdDevname { get; private set; } = null!;
    public Config<int> ExamplesSlcdBufsize { get; private set; } = null!;

    internal SlcdMenu()
    {
        if (Symbols.Slcd.Value)
        {
            ExamplesSlcd = this.Config<Tristate>("EXAMPLES_SLCD")
                .Prompt("Segment LCD test")
                .Default(static () => false)
                .Help("Enables a simple test of an alphanumer, segment LCD");
        }

        if (Symbols.ExamplesSlcd.Raw)
        {
            ExamplesSlcdDevname = this.Config<string>("EXAMPLES_SLCD_DEVNAME")
                .Prompt("SLCD device path")
                .Default("/dev/slcd0")
                .Help("The full path to the SLCD device to be tested");

            ExamplesSlcdBufsize = this.Config<int>("EXAMPLES_SLCD_BUFSIZE")
                .Prompt("I/O buffer size")
                .Default(64)
                .Help("The size of the I/O buffer to use in the test (not a critical setting)");
        }
    }
}
