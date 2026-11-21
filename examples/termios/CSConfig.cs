using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Termios;

internal sealed class TermiosMenu : Menu
{
    public Config<Tristate> ExamplesTermios { get; private set; } = null!;
    public Config<int> ExamplesTermiosPriority { get; private set; } = null!;
    public Config<int> ExamplesTermiosStacksize { get; private set; } = null!;
    public Config<bool> ExamplesTermiosDisHwFc { get; private set; } = null!;

    internal TermiosMenu()
    {
        ExamplesTermios = this.Config<Tristate>("EXAMPLES_TERMIOS")
            .Prompt("Termios example")
            .Default(static () => false)
            .Help("Enable the Termios example. This example\nshows how to change serial parameters like baud rate,\nstop bits, data length and parity using the termios interface.");

        if (Symbols.ExamplesTermios.Raw)
        {
            ExamplesTermiosPriority = this.Config<int>("EXAMPLES_TERMIOS_PRIORITY")
                .Prompt("Termios task priority")
                .Default(100);

            ExamplesTermiosStacksize = this.Config<int>("EXAMPLES_TERMIOS_STACKSIZE")
                .Prompt("Termios stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesTermiosDisHwFc = this.Config<bool>("EXAMPLES_TERMIOS_DIS_HW_FC")
                .Prompt("Disable HW flow control")
                .Default(false)
                .Help("Disable HW flow control using TERMIOS.");
        }
    }
}
