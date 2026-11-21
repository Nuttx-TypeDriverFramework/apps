using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Cu;

internal sealed class CuMenu : Menu
{
    public Config<Tristate> SystemCuterm { get; private set; } = null!;
    public Config<string> SystemCutermDefaultDevice { get; private set; } = null!;
    public Config<int> SystemCutermDefaultBaud { get; private set; } = null!;
    public Config<int> SystemCutermStacksize { get; private set; } = null!;
    public Config<int> SystemCutermPriority { get; private set; } = null!;
    public Config<bool> SystemCutermDisableErrorPrint { get; private set; } = null!;

    internal CuMenu()
    {
        SystemCuterm = this.Config<Tristate>("SYSTEM_CUTERM", isMenu: true)
            .Prompt("CU minimal serial terminal")
            .Default(static () => false)
            .Help("Enable the CU serial terminal.  This is a minimalistic\nimplementation of the 'cu' terminal program (part of Taylor UUCP for\nages). Using it, you can simply open a serial port and interact with\nit. Using '~.' you can leave the terminal program and drop back to nsh.\n\nThis terminal might come in handy for other people that have e.g. GS\nmodems, GPS receivers or other devices with text based serial\ncommunications attached to their NuttX systems.");

        if (Symbols.SystemCuterm.Raw)
        {
            SystemCutermDefaultDevice = this.Config<string>("SYSTEM_CUTERM_DEFAULT_DEVICE")
                .Prompt("Default serial device")
                .Default("/dev/ttyS0")
                .Help("Normally, the serial device to be used is provided on the command line.\nIf no device is provided then this is the default device that will be\\\nused.");

            SystemCutermDefaultBaud = this.Config<int>("SYSTEM_CUTERM_DEFAULT_BAUD")
                .Prompt("Default serial baud")
                .Default(115200)
                .Help("Normally, the BAUD to be used is provided on the command line.  If no\nBAUD is provided then this is the default device that will be used.");

            SystemCutermStacksize = this.Config<int>("SYSTEM_CUTERM_STACKSIZE")
                .Prompt("CU terminal stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("This is the stack size that will be used when starting the CU terminal.");

            SystemCutermPriority = this.Config<int>("SYSTEM_CUTERM_PRIORITY")
                .Prompt("CU terminal priority")
                .Default(100)
                .Help("This is the task priority that will be used when starting the CU terminal.");

            SystemCutermDisableErrorPrint = this.Config<bool>("SYSTEM_CUTERM_DISABLE_ERROR_PRINT")
                .Prompt("Disable CU terminal Error Printing")
                .Default(static () => Symbols.DefaultSmall.Value);
        }
    }
}
