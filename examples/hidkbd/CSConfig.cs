using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Hidkbd;

internal sealed class HidkbdMenu : Menu
{
    public Config<Tristate> ExamplesHidkbd { get; private set; } = null!;
    public Config<string> ExamplesHidkbdProgname { get; private set; } = null!;
    public Config<int> ExamplesHidkbdStacksize { get; private set; } = null!;
    public Config<int> ExamplesHidkbdDefprio { get; private set; } = null!;
    public Config<string> ExamplesHidkbdDevname { get; private set; } = null!;
    public Config<bool> ExamplesHidkbdEncoded { get; private set; } = null!;

    internal HidkbdMenu()
    {
        if (Symbols.UsbhostHidkbd.Value)
        {
            ExamplesHidkbd = this.Config<Tristate>("EXAMPLES_HIDKBD")
                .Prompt("USB HID keyboard example")
                .Default(static () => false)
                .Help("Enable the USB HID keyboard example");
        }

        if (Symbols.ExamplesHidkbd.Raw)
        {
            ExamplesHidkbdProgname = this.Config<string>("EXAMPLES_HIDKBD_PROGNAME")
                .Prompt("Program name")
                .Default("hidkbd")
                .Help("This is the name of the program that will be used when the Nettest\nprogram is installed.");

            ExamplesHidkbdStacksize = this.Config<int>("EXAMPLES_HIDKBD_STACKSIZE")
                .Prompt("Task stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesHidkbdDefprio = this.Config<int>("EXAMPLES_HIDKBD_DEFPRIO")
                .Prompt("Task priority")
                .Default(100);

            ExamplesHidkbdDevname = this.Config<string>("EXAMPLES_HIDKBD_DEVNAME")
                .Prompt("Keyboard Device Name")
                .Default("/dev/kbda")
                .Help("Name of keyboard device to be used. Default: \"/dev/kbda\"");

            if (Symbols.HidkbdEncoded.Value && Symbols.LibcKbdcodec.Value)
            {
                ExamplesHidkbdEncoded = this.Config<bool>("EXAMPLES_HIDKBD_ENCODED")
                    .Prompt("Encode Special Keys")
                    .Default(true)
                    .Help("Decode special key press events in the user buffer.  In this case,\nthe example coded will use the interfaces defined in\ninclude/nuttx/input/kbd_codec.h to decode the returned keyboard\ndata.  These special keys include such things as up/down arrows,\nhome and end keys, etc.  If this not defined, only 7-bit print-able\nand control ASCII characters will be provided to the user.");
            }
        }
    }
}
