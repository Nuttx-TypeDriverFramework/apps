using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.PtyTest;

internal sealed class PtyTestMenu : Menu
{
    public Config<Tristate> ExamplesPtytest { get; private set; } = null!;
    public Config<string> ExamplesPtytestProgname { get; private set; } = null!;
    public Config<bool> ExamplesPtytestPoll { get; private set; } = null!;
    public Config<string> ExamplesPtytestSerialdev { get; private set; } = null!;
    public Config<int> ExamplesPtytestPriority { get; private set; } = null!;
    public Config<int> ExamplesPtytestStacksize { get; private set; } = null!;
    public Config<int> ExamplesPtytestDaemonprio { get; private set; } = null!;
    public Config<bool> ExamplesPtytestWaitConnected { get; private set; } = null!;

    internal PtyTestMenu()
    {
        if (Symbols.Pseudoterm.Value)
        {
            ExamplesPtytest = this.Config<Tristate>("EXAMPLES_PTYTEST")
                .Prompt("Pseudo Terminal test example")
                .Default(static () => false)
                .Help("Enable the PTY example");
            if (Symbols.ExamplesPtytest.Raw)
            {
                Symbols.PseudotermSusv1.Value = true;
            }
        }

        if (Symbols.ExamplesPtytest.Raw)
        {
            ExamplesPtytestProgname = this.Config<string>("EXAMPLES_PTYTEST_PROGNAME")
                .Prompt("Program name")
                .Default("pts")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesPtytestPoll = this.Config<bool>("EXAMPLES_PTYTEST_POLL")
                .Prompt("Test poll() with data transfers")
                .Default(false);

            ExamplesPtytestSerialdev = this.Config<string>("EXAMPLES_PTYTEST_SERIALDEV")
                .Prompt("Test serial device")
                .Default("/dev/ttyS1");

            ExamplesPtytestPriority = this.Config<int>("EXAMPLES_PTYTEST_PRIORITY")
                .Prompt("PTY_Test task priority")
                .Default(100);

            ExamplesPtytestStacksize = this.Config<int>("EXAMPLES_PTYTEST_STACKSIZE")
                .Prompt("PTYTest stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesPtytestDaemonprio = this.Config<int>("EXAMPLES_PTYTEST_DAEMONPRIO")
                .Prompt("PTY_Test daemon task priority")
                .Default(100);

            ExamplesPtytestWaitConnected = this.Config<bool>("EXAMPLES_PTYTEST_WAIT_CONNECTED")
                .Prompt("Keep retrying open serial device")
                .Help("For USB based serial devices, open will fail\nif the other end is not connected (USB cable unplugged).\nEnabling this option will retry the open() call every second\nuntil connected.");
        }
    }
}
