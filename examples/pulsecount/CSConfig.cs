using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Pulsecount;

internal sealed class PulsecountMenu : Menu
{
    public Config<Tristate> ExamplesPulsecount { get; private set; } = null!;
    public Config<string> ExamplesPulsecountDevpath { get; private set; } = null!;
    public Config<int> ExamplesPulsecountHighNs { get; private set; } = null!;
    public Config<int> ExamplesPulsecountLowNs { get; private set; } = null!;
    public Config<int> ExamplesPulsecountCount { get; private set; } = null!;

    internal PulsecountMenu()
    {
        if (Symbols.Pulsecount.Value)
        {
            ExamplesPulsecount = this.Config<Tristate>("EXAMPLES_PULSECOUNT")
                .Prompt("pulsecount example")
                .Default(static () => false)
                .Help("Enable the finite pulsecount example");
        }

        if (Symbols.ExamplesPulsecount.Raw)
        {
            ExamplesPulsecountDevpath = this.Config<string>("EXAMPLES_PULSECOUNT_DEVPATH")
                .Prompt("pulsecount device path")
                .Default("/dev/pulsecount0")
                .Help("The path to the pulsecount device.  Default: /dev/pulsecount0");

            ExamplesPulsecountHighNs = this.Config<int>("EXAMPLES_PULSECOUNT_HIGH_NS")
                .Prompt("Default pulsecount high time")
                .Default(5000000)
                .Help("The default pulsecount high time in nanoseconds.\nDefault: 5000000 ns");

            ExamplesPulsecountLowNs = this.Config<int>("EXAMPLES_PULSECOUNT_LOW_NS")
                .Prompt("Default pulsecount low time")
                .Default(5000000)
                .Help("The default pulsecount low time in nanoseconds.\nDefault: 5000000 ns");

            ExamplesPulsecountCount = this.Config<int>("EXAMPLES_PULSECOUNT_COUNT")
                .Prompt("Default pulsecount count")
                .Default(100)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("2147483647"))
                .Help("The default number of pulses to generate.");
        }
    }
}
