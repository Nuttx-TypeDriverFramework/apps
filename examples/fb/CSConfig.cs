using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Fb;

internal sealed class FbMenu : Menu
{
    public Config<Tristate> ExamplesFb { get; private set; } = null!;
    public Config<string> ExamplesFbDefaultfb { get; private set; } = null!;
    public Config<string> ExamplesFbProgname { get; private set; } = null!;
    public Config<int> ExamplesFbPriority { get; private set; } = null!;
    public Config<int> ExamplesFbStacksize { get; private set; } = null!;

    internal FbMenu()
    {
        if (Symbols.VideoFb.Value)
        {
            ExamplesFb = this.Config<Tristate>("EXAMPLES_FB")
                .Prompt("Framebuffer driver example")
                .Default(static () => false)
                .Help("Enable the Framebuffer driver example.\n\nThis example currently supports only framebuffer devices with 1, 8,\n16, or 24/32 pixel depth with only Mono, RGB323, RGB565, and RGB888\ncolor formats, respectively.  The example would have be extended to\nsupport other bits-per-pixels or other color formats.");
            if (Symbols.ExamplesFb.Raw)
            {
                if (Symbols.Lcd.Value)
                {
                    Symbols.LcdPackedmsfirst.Value = true;
                }
            }
        }

        if (Symbols.ExamplesFb.Raw)
        {
            ExamplesFbDefaultfb = this.Config<string>("EXAMPLES_FB_DEFAULTFB")
                .Prompt("Default framebuffer driver")
                .Default("/dev/fb0")
                .Help("Default framebuffer drivers.  This selection can be overridden from\nthe command line.");

            ExamplesFbProgname = this.Config<string>("EXAMPLES_FB_PROGNAME")
                .Prompt("Program name")
                .Default("fb")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesFbPriority = this.Config<int>("EXAMPLES_FB_PRIORITY")
                .Prompt("Task priority")
                .Default(100);

            ExamplesFbStacksize = this.Config<int>("EXAMPLES_FB_STACKSIZE")
                .Prompt("Stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
