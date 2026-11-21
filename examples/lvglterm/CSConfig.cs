using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Lvglterm;

internal sealed class LvgltermMenu : Menu
{
    public Config<Tristate> ExamplesLvglterm { get; private set; } = null!;
    public Config<int> ExamplesLvgltermPriority { get; private set; } = null!;
    public Config<int> ExamplesLvgltermStacksize { get; private set; } = null!;

    internal LvgltermMenu()
    {
        if (Symbols.GraphicsLvgl.Value)
        {
            ExamplesLvglterm = this.Config<Tristate>("EXAMPLES_LVGLTERM", isMenu: true)
                .Prompt("LVGL Terminal")
                .Default(static () => false)
                .Help("Enable LVGL Terminal");
        }

        if (Symbols.ExamplesLvglterm.Raw)
        {
            ExamplesLvgltermPriority = this.Config<int>("EXAMPLES_LVGLTERM_PRIORITY")
                .Prompt("lvglterm task priority")
                .Default(100);

            ExamplesLvgltermStacksize = this.Config<int>("EXAMPLES_LVGLTERM_STACKSIZE")
                .Prompt("lvglterm stack size")
                .Default(16384);
        }
    }
}
