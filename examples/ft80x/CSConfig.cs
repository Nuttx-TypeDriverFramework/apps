using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Ft80x;

internal sealed class Ft80xMenu : Menu
{
    public Config<Tristate> ExamplesFt80x { get; private set; } = null!;
    public Config<string> ExamplesFt80xDevpath { get; private set; } = null!;
    public Config<bool> ExamplesFt80xPrimitives { get; private set; } = null!;
    public Config<bool> ExamplesFt80xExcludeBitmaps { get; private set; } = null!;
    public Config<string> ExamplesFt80xProgname { get; private set; } = null!;
    public Config<int> ExamplesFt80xPriority { get; private set; } = null!;
    public Config<int> ExamplesFt80xStacksize { get; private set; } = null!;

    internal Ft80xMenu()
    {
        if (Symbols.LcdFt80x.Value)
        {
            ExamplesFt80x = this.Config<Tristate>("EXAMPLES_FT80X")
                .Prompt("FT80x example")
                .Default(static () => false)
                .Help("Enable the FT80X example");
            if (Symbols.ExamplesFt80x.Raw)
            {
                Symbols.GraphicsFt80x.Value = true;
            }
        }

        if (Symbols.ExamplesFt80x.Raw)
        {
            ExamplesFt80xDevpath = this.Config<string>("EXAMPLES_FT80X_DEVPATH")
                .Prompt("FT80x device path")
                .Default("/dev/ft800", when: static () => Symbols.LcdFt800.Value)
                .Default("/dev/ft801", when: static () => Symbols.LcdFt801.Value);

            ExamplesFt80xPrimitives = this.Config<bool>("EXAMPLES_FT80X_PRIMITIVES")
                .Prompt("Enable primitive examples")
                .Default(false)
                .Help("Enable some low level tests of GPU primitives.  Not very interesting\nfor the most part.");

            ExamplesFt80xExcludeBitmaps = this.Config<bool>("EXAMPLES_FT80X_EXCLUDE_BITMAPS")
                .Prompt("Exclude bitmaps")
                .Default(false)
                .Help("On some very minimal platforms, you might want to exclude bitmaps\nwhich will require 10's of kilobytes of memory (probably FLASH\nmemory, depending on the CPU and the linker script.)");

            ExamplesFt80xProgname = this.Config<string>("EXAMPLES_FT80X_PROGNAME")
                .Prompt("FT80x program name")
                .Default("ft80x")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesFt80xPriority = this.Config<int>("EXAMPLES_FT80X_PRIORITY")
                .Prompt("FT80x task priority")
                .Default(100);

            ExamplesFt80xStacksize = this.Config<int>("EXAMPLES_FT80X_STACKSIZE")
                .Prompt("FT80x stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
