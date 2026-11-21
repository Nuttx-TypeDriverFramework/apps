using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Rng90;

internal sealed class Rng90Menu : Menu
{
    public Config<Tristate> ExamplesRng90 { get; private set; } = null!;
    public Config<string> ExamplesRng90Progname { get; private set; } = null!;
    public Config<string> ExamplesRng90Devpath { get; private set; } = null!;
    public Config<int> ExamplesRng90Priority { get; private set; } = null!;
    public Config<int> ExamplesRng90Stacksize { get; private set; } = null!;

    internal Rng90Menu()
    {
        if (Symbols.DevRng90.Value)
        {
            ExamplesRng90 = this.Config<Tristate>("EXAMPLES_RNG90")
                .Prompt("Microchip RNG90 TRNG example")
                .Default(static () => false)
                .Help("Enable the RNG90 example.  It opens the RNG90 character device,\nruns the built-in self-test and reads random bytes from it.");
        }

        if (Symbols.ExamplesRng90.Raw)
        {
            ExamplesRng90Progname = this.Config<string>("EXAMPLES_RNG90_PROGNAME")
                .Prompt("Program name")
                .Default("rng90")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesRng90Devpath = this.Config<string>("EXAMPLES_RNG90_DEVPATH")
                .Prompt("RNG90 device path")
                .Default("/dev/rng0")
                .Help("The default path of the RNG90 character device.");

            ExamplesRng90Priority = this.Config<int>("EXAMPLES_RNG90_PRIORITY")
                .Prompt("RNG90 task priority")
                .Default(100);

            ExamplesRng90Stacksize = this.Config<int>("EXAMPLES_RNG90_STACKSIZE")
                .Prompt("RNG90 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
