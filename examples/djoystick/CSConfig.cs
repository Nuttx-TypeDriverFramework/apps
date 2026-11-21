using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Djoystick;

internal sealed class DjoystickMenu : Menu
{
    public Config<Tristate> ExamplesDjoystick { get; private set; } = null!;
    public Config<string> ExamplesDjoystickDevname { get; private set; } = null!;
    public Config<int> ExamplesDjoystickSigno { get; private set; } = null!;

    internal DjoystickMenu()
    {
        if (Symbols.InputDjoystick.Value && Symbols.EnableAllSignals.Value)
        {
            ExamplesDjoystick = this.Config<Tristate>("EXAMPLES_DJOYSTICK")
                .Prompt("Discrete joystick example")
                .Default(static () => false)
                .Help("Enable the discrete joystick example");
        }

        if (Symbols.ExamplesDjoystick.Raw)
        {
            ExamplesDjoystickDevname = this.Config<string>("EXAMPLES_DJOYSTICK_DEVNAME")
                .Prompt("Joystick device name")
                .Default("/dev/djoy0");

            ExamplesDjoystickSigno = this.Config<int>("EXAMPLES_DJOYSTICK_SIGNO")
                .Prompt("Joystick signal")
                .Default(32);
        }
    }
}
