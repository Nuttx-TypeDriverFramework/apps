using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Ajoystick;

internal sealed class AjoystickMenu : Menu
{
    public Config<Tristate> ExamplesAjoystick { get; private set; } = null!;
    public Config<string> ExamplesAjoystickDevname { get; private set; } = null!;
    public Config<int> ExamplesAjoystickSigno { get; private set; } = null!;

    internal AjoystickMenu()
    {
        if (Symbols.InputAjoystick.Value)
        {
            ExamplesAjoystick = this.Config<Tristate>("EXAMPLES_AJOYSTICK")
                .Prompt("Analog joystick example")
                .Default(static () => false)
                .Help("Enable the analog joystick example");
        }

        if (Symbols.ExamplesAjoystick.Raw)
        {
            ExamplesAjoystickDevname = this.Config<string>("EXAMPLES_AJOYSTICK_DEVNAME")
                .Prompt("Joystick device name")
                .Default("/dev/ajoy0");

            ExamplesAjoystickSigno = this.Config<int>("EXAMPLES_AJOYSTICK_SIGNO")
                .Prompt("Joystick signal")
                .Default(32);
        }
    }
}
