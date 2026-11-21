using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Cdcacm;

internal sealed class CdcacmMenu : Menu
{
    public Config<Tristate> SystemCdcacm { get; private set; } = null!;
    public Config<int> SystemCdcacmDevminor { get; private set; } = null!;
    public Config<bool> SystemCdcacmTraceinit { get; private set; } = null!;
    public Config<bool> SystemCdcacmTraceclass { get; private set; } = null!;
    public Config<bool> SystemCdcacmTracetransfers { get; private set; } = null!;
    public Config<bool> SystemCdcacmTracecontroller { get; private set; } = null!;
    public Config<bool> SystemCdcacmTraceinterrupts { get; private set; } = null!;

    internal CdcacmMenu()
    {
        if (Symbols.Boardctl.Value && Symbols.Cdcacm.Value)
        {
            SystemCdcacm = this.Config<Tristate>("SYSTEM_CDCACM", isMenu: true)
                .Prompt("USB CDC/ACM Device Commands")
                .Default(static () => false)
                .Help("Enable the USB CDC/ACM class controls.  These controls include:\n\nsercon:  Connect the mass storage device to the host\nserdis:  Disconnect the mass storage device to the host");
            if (Symbols.SystemCdcacm.Raw)
            {
                Symbols.BoardctlUsbdevctrl.Value = true;
            }
        }

        if (Symbols.SystemCdcacm.Raw)
        {
            SystemCdcacmDevminor = this.Config<int>("SYSTEM_CDCACM_DEVMINOR")
                .Prompt("CDC/ACM Minor Device Number")
                .Default(0)
                .Help("The minor device number of the serial driver for the CDC/ACM device.\nFor example, N in /dev/ttyACMN.  Used for registering the serial\ndriver. Default is zero.");

            if (Symbols.UsbdevTrace.Value || Symbols.DebugUsb.Value)
            {
                SystemCdcacmTraceinit = this.Config<bool>("SYSTEM_CDCACM_TRACEINIT")
                    .Prompt("USB Trace Initialization")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the add-on code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB initialization events");
            }

            if (Symbols.UsbdevTrace.Value || Symbols.DebugUsb.Value)
            {
                SystemCdcacmTraceclass = this.Config<bool>("SYSTEM_CDCACM_TRACECLASS")
                    .Prompt("USB Trace Class")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the add-on code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB class driver events");
            }

            if (Symbols.UsbdevTrace.Value || Symbols.DebugUsb.Value)
            {
                SystemCdcacmTracetransfers = this.Config<bool>("SYSTEM_CDCACM_TRACETRANSFERS")
                    .Prompt("USB Trace Transfers")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the add-on code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB data transfer events");
            }

            if (Symbols.UsbdevTrace.Value || Symbols.DebugUsb.Value)
            {
                SystemCdcacmTracecontroller = this.Config<bool>("SYSTEM_CDCACM_TRACECONTROLLER")
                    .Prompt("USB Trace Device Controller Events")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the add-on code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB device controller events");
            }

            if (Symbols.UsbdevTrace.Value || Symbols.DebugUsb.Value)
            {
                SystemCdcacmTraceinterrupts = this.Config<bool>("SYSTEM_CDCACM_TRACEINTERRUPTS")
                    .Prompt("USB Trace Device Controller Interrupt Events")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the add-on code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB device controller interrupt-related events.");
            }
        }
    }
}
