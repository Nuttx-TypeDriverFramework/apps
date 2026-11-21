using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Ubloxmodem;

internal sealed class UbloxmodemMenu : Menu
{
    public Config<Tristate> SystemUbloxmodem { get; private set; } = null!;
    public Config<string> SystemUbloxmodemTtyDevnode { get; private set; } = null!;
    public Config<string> SystemUbloxmodemDevnode { get; private set; } = null!;

    internal UbloxmodemMenu()
    {
        SystemUbloxmodem = this.Config<Tristate>("SYSTEM_UBLOXMODEM", isMenu: true)
            .Prompt("u-blox modem configuration tool")
            .Default(static () => false)
            .Help("Enable the u-blox modem configuration tool.\n\nThis app provides a command-line interface to GPIO power controls of\nu-blox modem. The actual behaviour should be implemented in the lower-\nhalf modem driver. Additionally the app can send test AT commands to\nthe modem via the TTY device node settable in the defconfig:\n\n        CONFIG_SYSTEM_UBLOXMODEM_TTY_DEVNODE=\"/dev/ttyS1\"");

        if (Symbols.SystemUbloxmodem.Raw)
        {
            SystemUbloxmodemTtyDevnode = this.Config<string>("SYSTEM_UBLOXMODEM_TTY_DEVNODE")
                .Prompt("u-blox modem TTY device node")
                .Default("/dev/ttyS1")
                .Help("TTY device node associated to the u-blox modem UART.");

            SystemUbloxmodemDevnode = this.Config<string>("SYSTEM_UBLOXMODEM_DEVNODE")
                .Prompt("u-blox modem device node")
                .Default("/dev/ubxmdm")
                .Help("Device node created by the u-blox modem driver.");
        }
    }
}
