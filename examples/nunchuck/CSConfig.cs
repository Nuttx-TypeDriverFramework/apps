using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Nunchuck;

internal sealed class NunchuckMenu : Menu
{
    public Config<Tristate> ExamplesNunchuck { get; private set; } = null!;
    public Config<string> ExamplesNunchuckDevname { get; private set; } = null!;

    internal NunchuckMenu()
    {
        if (Symbols.InputNunchuck.Value)
        {
            ExamplesNunchuck = this.Config<Tristate>("EXAMPLES_NUNCHUCK")
                .Prompt("Nunchuck joystick example")
                .Default(static () => false)
                .Help("Enable the nunchuck joystick example");
        }

        if (Symbols.ExamplesNunchuck.Raw)
        {
            ExamplesNunchuckDevname = this.Config<string>("EXAMPLES_NUNCHUCK_DEVNAME")
                .Prompt("Joystick device name")
                .Default("/dev/nunchuck0");
        }
    }
}
