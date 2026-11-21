using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Composite;

internal sealed class CompositeMenu : Menu
{
    public Config<Tristate> SystemComposite { get; private set; } = null!;
    public Config<int> SystemCompositeDefconfig { get; private set; } = null!;
    public Config<bool> SystemCompositeTraceinit { get; private set; } = null!;
    public Config<bool> SystemCompositeTraceclass { get; private set; } = null!;
    public Config<bool> SystemCompositeTracetransfers { get; private set; } = null!;
    public Config<bool> SystemCompositeTracecontroller { get; private set; } = null!;
    public Config<bool> SystemCompositeTraceinterrupts { get; private set; } = null!;
    public Config<bool> SystemCompositeDebugmm { get; private set; } = null!;

    internal CompositeMenu()
    {
        if (Symbols.Boardctl.Value && Symbols.UsbdevComposite.Value && Symbols.BuildFlat.Value)
        {
            SystemComposite = this.Config<Tristate>("SYSTEM_COMPOSITE", isMenu: true)
                .Prompt("USB Composite Device Commands")
                .Default(static () => false)
                .Help("Enable the USB composite class controls.  These controls include:\n\nconn:  Connect the mass storage device to the host\ndisconn:  Disconnect the mass storage device to the host");
            if (Symbols.SystemComposite.Raw)
            {
                Symbols.BoardctlUsbdevctrl.Value = true;
            }
        }

        if (Symbols.SystemComposite.Raw)
        {
            SystemCompositeDefconfig = this.Config<int>("SYSTEM_COMPOSITE_DEFCONFIG")
                .Prompt("Default composite configuration")
                .Default(0)
                .Help("Boards may support multiple composite configurations.  If so, then\nthis is the default configuration that the conn command will use if\nno configuration ID is provided on the command line.");

            if (Symbols.UsbdevTrace.Value || Symbols.DebugUsb.Value)
            {
                SystemCompositeTraceinit = this.Config<bool>("SYSTEM_COMPOSITE_TRACEINIT")
                    .Prompt("USB Trace Initialization")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the add-on code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB initialization events");

                SystemCompositeTraceclass = this.Config<bool>("SYSTEM_COMPOSITE_TRACECLASS")
                    .Prompt("USB Trace Class")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the add-on code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB class driver events");

                SystemCompositeTracetransfers = this.Config<bool>("SYSTEM_COMPOSITE_TRACETRANSFERS")
                    .Prompt("USB Trace Transfers")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the add-on code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB data transfer events");

                SystemCompositeTracecontroller = this.Config<bool>("SYSTEM_COMPOSITE_TRACECONTROLLER")
                    .Prompt("USB Trace Device Controller Events")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the add-on code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB device controller events");

                SystemCompositeTraceinterrupts = this.Config<bool>("SYSTEM_COMPOSITE_TRACEINTERRUPTS")
                    .Prompt("USB Trace Device Controller Interrupt Events")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the add-on code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB device controller interrupt-related events.");
            }

            SystemCompositeDebugmm = this.Config<bool>("SYSTEM_COMPOSITE_DEBUGMM")
                .Prompt("Memory usage debug")
                .Default(false)
                .Help("Enables some debug tests to check for memory usage and memory leaks.");
        }
    }
}
