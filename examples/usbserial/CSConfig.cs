using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Usbserial;

internal sealed class UsbserialMenu : Menu
{
    public enum UsbSerialTransfer { Inandout, Inonly, Outonly }
    public enum UsbSerialMessage { Smallandbig, Onlysmall, Onlybig }
    public Config<Tristate> ExamplesUsbserial { get; private set; } = null!;
    public Config<int> ExamplesUsbserialBufsize { get; private set; } = null!;
    public Choice<UsbSerialTransfer> SelectedUsbSerialTransfer { get; private set; } = null!;
    public Config<bool> ExamplesUsbserialConfigWait { get; private set; } = null!;
    public Config<int> ExamplesUsbserialInWaitingTime { get; private set; } = null!;
    public Config<int> ExamplesUsbserialOutWaitingTime { get; private set; } = null!;
    public Choice<UsbSerialMessage> SelectedUsbSerialMessage { get; private set; } = null!;
    public Config<bool> ExamplesUsbserialTraceinit { get; private set; } = null!;
    public Config<bool> ExamplesUsbserialTraceclass { get; private set; } = null!;
    public Config<bool> ExamplesUsbserialTracetransfers { get; private set; } = null!;
    public Config<bool> ExamplesUsbserialTracecontroller { get; private set; } = null!;
    public Config<bool> ExamplesUsbserialTraceinterrupts { get; private set; } = null!;

    internal UsbserialMenu()
    {
        if (Symbols.Boardctl.Value)
        {
            ExamplesUsbserial = this.Config<Tristate>("EXAMPLES_USBSERIAL")
                .Prompt("USB serial test example")
                .Default(static () => false)
                .Help("Enable the USB serial test example");
            if (Symbols.ExamplesUsbserial.Raw)
            {
                Symbols.BoardctlUsbdevctrl.Value = true;
            }
        }

        if (Symbols.ExamplesUsbserial.Raw)
        {
            ExamplesUsbserialBufsize = this.Config<int>("EXAMPLES_USBSERIAL_BUFSIZE")
                .Prompt("Target I/O Buffer Size")
                .Default(512)
                .Help("The size of the array that is used as an I/O buffer for USB serial\ndata transfers.");

            SelectedUsbSerialTransfer = this.Choice<UsbSerialTransfer>(choice =>
            {
                choice.Prompt("USB serial transfer");
                choice.Default(UsbSerialTransfer.Inandout);
                choice.Help("Select usb serial transfer in or out");

                choice.Option(UsbSerialTransfer.Inandout, "EXAMPLES_USBSERIAL_INANDOUT", "in and out");

                choice.Option(UsbSerialTransfer.Inonly, "EXAMPLES_USBSERIAL_INONLY", "in only");

                choice.Option(UsbSerialTransfer.Outonly, "EXAMPLES_USBSERIAL_OUTONLY", "out only");
            });

            ExamplesUsbserialConfigWait = this.Config<bool>("EXAMPLES_USBSERIAL_CONFIG_WAIT")
                .Prompt("Config waiting time")
                .Default(false)
                .Help("Config waiting time after transfer");

            if (ExamplesUsbserialConfigWait.Value)
            {
                ExamplesUsbserialInWaitingTime = this.Config<int>("EXAMPLES_USBSERIAL_IN_WAITING_TIME")
                    .Prompt("In waiting time (ms)")
                    .Default(100);

                ExamplesUsbserialOutWaitingTime = this.Config<int>("EXAMPLES_USBSERIAL_OUT_WAITING_TIME")
                    .Prompt("Out waiting time (ms)")
                    .Default(100);
            }

            SelectedUsbSerialMessage = this.Choice<UsbSerialMessage>(choice =>
            {
                choice.Prompt("USB serial message");
                choice.Default(UsbSerialMessage.Smallandbig);
                choice.Help("Select usb serial small or big message");

                choice.Option(UsbSerialMessage.Smallandbig, "EXAMPLES_USBSERIAL_SMALLANDBIG", "small and big");

                choice.Option(UsbSerialMessage.Onlysmall, "EXAMPLES_USBSERIAL_ONLYSMALL", "only small");

                choice.Option(UsbSerialMessage.Onlybig, "EXAMPLES_USBSERIAL_ONLYBIG", "only big");
            });

            if (Symbols.UsbdevTrace.Value || Symbols.DebugUsb.Value)
            {
                ExamplesUsbserialTraceinit = this.Config<bool>("EXAMPLES_USBSERIAL_TRACEINIT")
                    .Prompt("USB Trace Initialization")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the example code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB initialization events");
            }

            if (Symbols.UsbdevTrace.Value || Symbols.DebugUsb.Value)
            {
                ExamplesUsbserialTraceclass = this.Config<bool>("EXAMPLES_USBSERIAL_TRACECLASS")
                    .Prompt("USB Trace Class")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the example code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB class driver events");
            }

            if (Symbols.UsbdevTrace.Value || Symbols.DebugUsb.Value)
            {
                ExamplesUsbserialTracetransfers = this.Config<bool>("EXAMPLES_USBSERIAL_TRACETRANSFERS")
                    .Prompt("USB Trace Transfers")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the example code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB data transfer events");
            }

            if (Symbols.UsbdevTrace.Value || Symbols.DebugUsb.Value)
            {
                ExamplesUsbserialTracecontroller = this.Config<bool>("EXAMPLES_USBSERIAL_TRACECONTROLLER")
                    .Prompt("USB Trace Device Controller Events")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the example code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB device controller events");
            }

            if (Symbols.UsbdevTrace.Value || Symbols.DebugUsb.Value)
            {
                ExamplesUsbserialTraceinterrupts = this.Config<bool>("EXAMPLES_USBSERIAL_TRACEINTERRUPTS")
                    .Prompt("USB Trace Device Controller Interrupt Events")
                    .Default(false)
                    .Help("If USBDEV_TRACE is enabled (or CONFIG_DEBUG_FEATURES and CONFIG_DEBUG_USB),\nthen the example code will also manage the USB trace output.  The\namount of trace output can be controlled this configuration value:\nThis setting will show USB device controller interrupt-related events.");
            }
        }
    }
}
