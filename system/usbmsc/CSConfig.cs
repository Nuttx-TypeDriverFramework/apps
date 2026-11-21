using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Usbmsc;

internal sealed class UsbmscMenu : Menu
{
    public Config<Tristate> SystemUsbmsc { get; private set; } = null!;
    public Config<int> SystemUsbmscNluns { get; private set; } = null!;
    public Config<int> SystemUsbmscDevminor1 { get; private set; } = null!;
    public Config<string> SystemUsbmscDevpath1 { get; private set; } = null!;
    public Config<bool> SystemUsbmscWriteprotect1 { get; private set; } = null!;
    public Config<int> SystemUsbmscDevminor2 { get; private set; } = null!;
    public Config<string> SystemUsbmscDevpath2 { get; private set; } = null!;
    public Config<bool> SystemUsbmscWriteprotect2 { get; private set; } = null!;
    public Config<int> SystemUsbmscDevminor3 { get; private set; } = null!;
    public Config<string> SystemUsbmscDevpath3 { get; private set; } = null!;
    public Config<bool> SystemUsbmscWriteprotect3 { get; private set; } = null!;
    public Config<bool> SystemUsbmscDebugmm { get; private set; } = null!;
    public Config<bool> SystemUsbmscTrace { get; private set; } = null!;
    public Config<bool> SystemUsbmscTraceinit { get; private set; } = null!;
    public Config<bool> SystemUsbmscTraceclass { get; private set; } = null!;
    public Config<bool> SystemUsbmscTracetransfers { get; private set; } = null!;
    public Config<bool> SystemUsbmscTracecontroller { get; private set; } = null!;
    public Config<bool> SystemUsbmscTraceinterrupts { get; private set; } = null!;
    public Config<int> SystemUsbmscCmdStacksize { get; private set; } = null!;
    public Config<int> SystemUsbmscCmdPriority { get; private set; } = null!;

    internal UsbmscMenu()
    {
        if (Symbols.Boardctl.Value && Symbols.Usbmsc.Value && Symbols.BuildFlat.Value)
        {
            SystemUsbmsc = this.Config<Tristate>("SYSTEM_USBMSC", isMenu: true)
                .Prompt("USB Mass Storage Device Commands")
                .Default(static () => false)
                .Help("Enable the USB mass storage class controls.  These controls include:\n\nmsconn:  Connect the mass storage device to the host\nmsdis :  Disconnect the mass storage device to the host");
            if (Symbols.SystemUsbmsc.Raw)
            {
                Symbols.BoardctlUsbdevctrl.Value = true;
            }
        }

        if (Symbols.SystemUsbmsc.Raw)
        {
            SystemUsbmscNluns = this.Config<int>("SYSTEM_USBMSC_NLUNS")
                .Prompt("Number of LUNs")
                .Default(8)
                .Help("Defines the max number of logical units (LUNs) exported by the USB\nstorage driver.  Each LUN corresponds to one exported block driver\n(or partition of a block driver).  May be 1, 2, or 3.");

            SystemUsbmscDevminor1 = this.Config<int>("SYSTEM_USBMSC_DEVMINOR1")
                .Prompt("LUN1 Minor Device Number")
                .Default(-1)
                .Help("The minor device number of the block driver for the first LUN. For\nexample, N in /dev/mmcsdN.  Used for registering the block driver.\nDefault -1 means the LUN is disabled.");

            if (Symbols.SystemUsbmscDevminor1.Raw > RuleValue.From("-1"))
            {
                SystemUsbmscDevpath1 = this.Config<string>("SYSTEM_USBMSC_DEVPATH1")
                    .Prompt("LUN1 Device Path")
                    .Default("/dev/mmcsd0")
                    .Help("The full path to the registered block driver.  Default is\n\"/dev/mmcsd0\"");

                SystemUsbmscWriteprotect1 = this.Config<bool>("SYSTEM_USBMSC_WRITEPROTECT1")
                    .Prompt("LUN1 Write-protected")
                    .Default(false)
                    .Help("Enable this if you want to write-protect the first LUN. Default is\noff.");
            }

            SystemUsbmscDevminor2 = this.Config<int>("SYSTEM_USBMSC_DEVMINOR2")
                .Prompt("LUN2 Minor Device Number")
                .Default(-1)
                .Help("The minor device number of the block driver for the second LUN. For\nexample, N in /dev/mmcsdN.  Used for registering the block driver.\nDefault -1 means the LUN is disabled.");

            if (Symbols.SystemUsbmscDevminor2.Raw > RuleValue.From("-1"))
            {
                SystemUsbmscDevpath2 = this.Config<string>("SYSTEM_USBMSC_DEVPATH2")
                    .Prompt("LUN2 Device Path")
                    .Default("/dev/mmcsd1")
                    .Help("The full path to the registered block driver.  Ignored if\nSYSTEM_USBMSC_NLUNS < 2. Default is \"/dev/mmcsd1\"");

                SystemUsbmscWriteprotect2 = this.Config<bool>("SYSTEM_USBMSC_WRITEPROTECT2")
                    .Prompt("LUN2 Write-protected")
                    .Default(false)
                    .Help("Enable this if you want to write-protect the second LUN. Ignored if\nSYSTEM_USBMSC_NLUNS < 2. Default is off.");
            }

            SystemUsbmscDevminor3 = this.Config<int>("SYSTEM_USBMSC_DEVMINOR3")
                .Prompt("LUN3 Minor Device Number")
                .Default(-1)
                .Help("The minor device number of the block driver for the third LUN. For\nexample, N in /dev/mmcsdN.  Used for registering the block driver.\nDefault -1 means the LUN is disabled.");

            if (Symbols.SystemUsbmscDevminor3.Raw > RuleValue.From("-1"))
            {
                SystemUsbmscDevpath3 = this.Config<string>("SYSTEM_USBMSC_DEVPATH3")
                    .Prompt("LUN3 Device Path")
                    .Default("/dev/mmcsd2")
                    .Help("The full path to the registered block driver.  Ignored if\nSYSTEM_USBMSC_NLUNS < 3. Default is \"/dev/mmcsd2\"");

                SystemUsbmscWriteprotect3 = this.Config<bool>("SYSTEM_USBMSC_WRITEPROTECT3")
                    .Prompt("LUN3 Write-protected")
                    .Default(false)
                    .Help("Enable this if you want to write-protect the third LUN. Ignored if\nSYSTEM_USBMSC_NLUNS < 3. Default is off.");
            }

            SystemUsbmscDebugmm = this.Config<bool>("SYSTEM_USBMSC_DEBUGMM")
                .Prompt("USB MSC MM Debug")
                .Default(false)
                .Help("Enables some debug tests to check for memory usage and memory leaks.");

            if (Symbols.UsbdevTrace.Value || Symbols.DebugUsb.Value)
            {
                SystemUsbmscTrace = this.Config<bool>("SYSTEM_USBMSC_TRACE")
                    .Prompt("Trace USB activity")
                    .Default(false)
                    .Help("If this add-on is built as a standalone task and if USB device tracing is\nenabled, then this add-on can be configured to unobtrusively monitor\nUSB activity by selecting this option.");
            }

            if (SystemUsbmscTrace.Value)
            {
                SystemUsbmscTraceinit = this.Config<bool>("SYSTEM_USBMSC_TRACEINIT")
                    .Prompt("USB Trace Initialization")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the add-on code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB initialization events");

                SystemUsbmscTraceclass = this.Config<bool>("SYSTEM_USBMSC_TRACECLASS")
                    .Prompt("USB Trace Class")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the add-on code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB class driver events");

                SystemUsbmscTracetransfers = this.Config<bool>("SYSTEM_USBMSC_TRACETRANSFERS")
                    .Prompt("USB Trace Transfers")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the add-on code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB data transfer events");

                SystemUsbmscTracecontroller = this.Config<bool>("SYSTEM_USBMSC_TRACECONTROLLER")
                    .Prompt("USB Trace Device Controller Events")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the add-on code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB device controller events");

                SystemUsbmscTraceinterrupts = this.Config<bool>("SYSTEM_USBMSC_TRACEINTERRUPTS")
                    .Prompt("USB Trace Device Controller Interrupt Events")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the add-on code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB device controller interrupt-related events.");
            }

            SystemUsbmscCmdStacksize = this.Config<int>("SYSTEM_USBMSC_CMD_STACKSIZE")
                .Prompt("Stacksize of msconn and msdis commands")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("Size of the stack used by the small 'msconn' and 'msdis' command\napplications.  Warning, just because the applications are small,\nthe stack usage could still be deep!");

            SystemUsbmscCmdPriority = this.Config<int>("SYSTEM_USBMSC_CMD_PRIORITY")
                .Prompt("Priority of the msconn and msdis commands")
                .Default(100)
                .Help("Priority of the small 'msconn' and 'msdis' command applications.");
        }
    }
}
