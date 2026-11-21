using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Lvgldemo;

internal sealed class LvgldemoMenu : Menu
{
    public Config<Tristate> ExamplesLvgldemo { get; private set; } = null!;
    public Config<int> ExamplesLvgldemoPriority { get; private set; } = null!;
    public Config<int> ExamplesLvgldemoStacksize { get; private set; } = null!;
    public Config<string> ExamplesLvgldemoInputDevpath { get; private set; } = null!;

    internal LvgldemoMenu()
    {
        if (Symbols.GraphicsLvgl.Value)
        {
            ExamplesLvgldemo = this.Config<Tristate>("EXAMPLES_LVGLDEMO", isMenu: true)
                .Prompt("LVGL Demo")
                .Default(static () => false)
                .Help("Enable build the Light and Versatile Graphics Library Demo programs");
        }

        if (Symbols.ExamplesLvgldemo.Raw)
        {
            ExamplesLvgldemoPriority = this.Config<int>("EXAMPLES_LVGLDEMO_PRIORITY")
                .Prompt("lvgldemo task priority")
                .Default(100);

            ExamplesLvgldemoStacksize = this.Config<int>("EXAMPLES_LVGLDEMO_STACKSIZE")
                .Prompt("lvgldemo stack size")
                .Default(16384);

            if (Symbols.InputTouchscreen.Value)
            {
                ExamplesLvgldemoInputDevpath = this.Config<string>("EXAMPLES_LVGLDEMO_INPUT_DEVPATH")
                    .Prompt("Touchscreen device path")
                    .Default("/dev/input0")
                    .Help("The path to the touchscreen device. Default: \"/dev/input0\"");
            }
        }
    }
}
