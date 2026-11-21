using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Input;

internal sealed class InputMenu : Menu
{
    public Config<bool> GraphicsInputGenerator { get; private set; } = null!;
    public Config<Tristate> GraphicsInputMonkey { get; private set; } = null!;
    public Config<int> GraphicsInputMonkeyPriority { get; private set; } = null!;
    public Config<int> GraphicsInputMonkeyStacksize { get; private set; } = null!;
    public Config<string> GraphicsInputMonkeyRecDirPath { get; private set; } = null!;
    public Config<Tristate> GraphicsInputTool { get; private set; } = null!;
    public Config<int> GraphicsInputToolStacksize { get; private set; } = null!;
    public Config<int> GraphicsInputToolPriority { get; private set; } = null!;
    public Config<Tristate> GraphicsInputGetevent { get; private set; } = null!;
    public Config<int> GraphicsInputGeteventStacksize { get; private set; } = null!;
    public Config<int> GraphicsInputGeteventPriority { get; private set; } = null!;
    public Config<bool> GraphicsInputGeteventDetailInfo { get; private set; } = null!;

    internal InputMenu()
    {
        GraphicsInputGenerator = this.Config<bool>("GRAPHICS_INPUT_GENERATOR")
            .Default(false)
            .Help("This is a simple input generator library that can be used to\ngenerate input events for testing graphics applications.");

        GraphicsInputMonkey = this.Config<Tristate>("GRAPHICS_INPUT_MONKEY", isMenu: true)
            .Prompt("Monkey test")
            .Default(static () => false);
        if (Symbols.GraphicsInputMonkey.Raw)
        {
            Symbols.UinputTouch.Value = true;
            Symbols.UinputButtons.Value = true;
            Symbols.GraphicsInputGenerator.Value = true;
            Symbols.LibcPrintExtension.Value = true;
        }

        if (Symbols.GraphicsInputMonkey.Raw)
        {
            GraphicsInputMonkeyPriority = this.Config<int>("GRAPHICS_INPUT_MONKEY_PRIORITY")
                .Prompt("Task priority")
                .Default(110);

            GraphicsInputMonkeyStacksize = this.Config<int>("GRAPHICS_INPUT_MONKEY_STACKSIZE")
                .Prompt("Stack size")
                .Default(4096);

            GraphicsInputMonkeyRecDirPath = this.Config<string>("GRAPHICS_INPUT_MONKEY_REC_DIR_PATH")
                .Prompt("Recorder directory path")
                .Default("/data/monkey");
        }

        GraphicsInputTool = this.Config<Tristate>("GRAPHICS_INPUT_TOOL", isMenu: true)
            .Prompt("Enable input tool")
            .Default(static () => false)
            .Help("Enable support for a command line input tool.");
        if (Symbols.GraphicsInputTool.Raw)
        {
            Symbols.UinputTouch.Value = true;
            Symbols.UinputButtons.Value = true;
            Symbols.UinputMouse.Raw = "y";
            Symbols.GraphicsInputGenerator.Value = true;
        }

        if (Symbols.GraphicsInputTool.Raw)
        {
            GraphicsInputToolStacksize = this.Config<int>("GRAPHICS_INPUT_TOOL_STACKSIZE")
                .Prompt("input stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The size of stack allocated for the input task.");

            GraphicsInputToolPriority = this.Config<int>("GRAPHICS_INPUT_TOOL_PRIORITY")
                .Prompt("input priority")
                .Default(110)
                .Help("The priority of the input task.");
        }

        GraphicsInputGetevent = this.Config<Tristate>("GRAPHICS_INPUT_GETEVENT", isMenu: true)
            .Prompt("Enable getevent tool")
            .Default(static () => false)
            .Help("The getevent is a command-line input event monitor. It\ncaptures and displays real-time events from mouse,\ntouchscreen, and keyboard devices via the input subsystem.\n\nUse getevent to debug and verify input drivers, inspect\nraw event data during device bring-up, or diagnose\ninput issues on a running system. It supports automatic\ndevice detection in /dev as well as manual device path\nspecification.");

        if (Symbols.GraphicsInputGetevent.Raw)
        {
            GraphicsInputGeteventStacksize = this.Config<int>("GRAPHICS_INPUT_GETEVENT_STACKSIZE")
                .Prompt("getevent stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The size of stack allocated for the getevent task.");

            GraphicsInputGeteventPriority = this.Config<int>("GRAPHICS_INPUT_GETEVENT_PRIORITY")
                .Prompt("getevent priority")
                .Default(100)
                .Help("The priority of the getevent task.");

            GraphicsInputGeteventDetailInfo = this.Config<bool>("GRAPHICS_INPUT_GETEVENT_DETAIL_INFO")
                .Prompt("getevent detail info")
                .Default(false)
                .Help("Enable detailed information in getevent output.");
        }
    }
}
