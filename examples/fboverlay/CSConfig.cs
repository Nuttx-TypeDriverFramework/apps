using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Fboverlay;

internal sealed class FboverlayMenu : Menu
{
    public Config<Tristate> ExamplesFboverlay { get; private set; } = null!;
    public Config<string> ExamplesFboverlayProgname { get; private set; } = null!;
    public Config<int> ExamplesFboverlayPriority { get; private set; } = null!;
    public Config<int> ExamplesFboverlayStacksize { get; private set; } = null!;

    internal FboverlayMenu()
    {
        if (Symbols.FbOverlay.Value)
        {
            ExamplesFboverlay = this.Config<Tristate>("EXAMPLES_FBOVERLAY")
                .Prompt("Framebuffer overlay test tool")
                .Default(static () => false)
                .Help("Enable framebuffer overlay test.");
        }

        if (Symbols.ExamplesFboverlay.Raw)
        {
            ExamplesFboverlayProgname = this.Config<string>("EXAMPLES_FBOVERLAY_PROGNAME")
                .Prompt("Program name")
                .Default("fboverlay")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesFboverlayPriority = this.Config<int>("EXAMPLES_FBOVERLAY_PRIORITY")
                .Prompt("Task priority")
                .Default(100);

            ExamplesFboverlayStacksize = this.Config<int>("EXAMPLES_FBOVERLAY_STACKSIZE")
                .Prompt("Stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
