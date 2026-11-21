using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Keyboard;

internal sealed class KeyboardMenu : Menu
{
    public Config<Tristate> ExamplesKeyboard { get; private set; } = null!;
    public Config<string> ExamplesKeyboardDevpath { get; private set; } = null!;

    internal KeyboardMenu()
    {
        ExamplesKeyboard = this.Config<Tristate>("EXAMPLES_KEYBOARD")
            .Prompt("Keyboard example")
            .Default(static () => false)
            .Help("Enable the keyboard example");

        if (Symbols.ExamplesKeyboard.Raw)
        {
            ExamplesKeyboardDevpath = this.Config<string>("EXAMPLES_KEYBOARD_DEVPATH")
                .Prompt("Keyboard device path")
                .Default("/dev/kbd0")
                .Help("The path to the keyboard device. Default: \"/dev/kbd0\"");
        }
    }
}
