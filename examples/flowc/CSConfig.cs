using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Flowc;

internal sealed class FlowcMenu : Menu
{
    public Config<Tristate> ExamplesFlowc { get; private set; } = null!;
    public Config<bool> ExamplesFlowcInput { get; private set; } = null!;
    public Config<bool> ExamplesFlowcOutput { get; private set; } = null!;
    public Config<bool> ExamplesFlowcSender1 { get; private set; } = null!;
    public Config<string> ExamplesFlowcProgname1 { get; private set; } = null!;
    public Config<int> ExamplesFlowcPriority1 { get; private set; } = null!;
    public Config<int> ExamplesFlowcStacksize1 { get; private set; } = null!;
    public Config<bool> ExamplesFlowcTarget2 { get; private set; } = null!;
    public Config<string> ExamplesFlowcProgname2 { get; private set; } = null!;
    public Config<int> ExamplesFlowcPriority2 { get; private set; } = null!;
    public Config<int> ExamplesFlowcStacksize2 { get; private set; } = null!;
    public Config<int> ExamplesFlowcReceiverBufsize { get; private set; } = null!;
    public Config<int> ExamplesFlowcReceiverDelay { get; private set; } = null!;
    public Config<string> ExamplesFlowcReceverDevname { get; private set; } = null!;
    public Config<string> ExamplesFlowcSenderDevname { get; private set; } = null!;

    internal FlowcMenu()
    {
        if (Symbols.SerialTermios.Value)
        {
            ExamplesFlowc = this.Config<Tristate>("EXAMPLES_FLOWC")
                .Prompt("Serial flow control example")
                .Default(static () => false)
                .Help("Enable the serial hardware flow control test.\n\nSerial termios support must be enabled.\n\n        CONFIG_SERIAL_TERMIOS=y\n\nIn addition, you will need these related serial driver settings (the\nactual values of the watermark setting may be tuned to suit your\npreferences)\n\n        CONFIG_SERIAL_IFLOWCONTROL=y\n        CONFIG_SERIAL_IFLOWCONTROL_WATERMARKS=y\n        CONFIG_SERIAL_IFLOWCONTROL_LOWER_WATERMARK=25\n        CONFIG_SERIAL_IFLOWCONTROL_UPPER_WATERMARK=75\n\nAnd for the CDC/ACM driver in particular:\n\n        CONFIG_CDCACM_IFLOWCONTROL=y\n\nThere are hooks in place for output flow control but these have not\nbeen exercised.");
        }

        if (Symbols.ExamplesFlowc.Raw)
        {
            ExamplesFlowcInput = this.Config<bool>("EXAMPLES_FLOWC_INPUT")
                .Prompt("Verify input flow control")
                .Default(true);

            ExamplesFlowcOutput = this.Config<bool>("EXAMPLES_FLOWC_OUTPUT")
                .Prompt("Verify output flow control")
                .Default(true);

            ExamplesFlowcSender1 = this.Config<bool>("EXAMPLES_FLOWC_SENDER1")
                .Prompt("Target1 is the sender")
                .Default(false)
                .Help("By default Target1 is the receiver and the host PC (or Target2) is\nthe sender.  That is the configuration you would to test RX flow\ncontrol on the target.");

            ExamplesFlowcProgname1 = this.Config<string>("EXAMPLES_FLOWC_PROGNAME1")
                .Prompt("Target1 program name")
                .Default("flowc", when: static () => !Symbols.ExamplesFlowcTarget2.Value)
                .Default("flowc1", when: static () => Symbols.ExamplesFlowcTarget2.Value)
                .Help("This is the name of the Target1 program that will be used when the\nNSH ELF program is installed.");

            ExamplesFlowcPriority1 = this.Config<int>("EXAMPLES_FLOWC_PRIORITY1")
                .Prompt("Target1 task priority")
                .Default(100);

            ExamplesFlowcStacksize1 = this.Config<int>("EXAMPLES_FLOWC_STACKSIZE1")
                .Prompt("Target1 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesFlowcTarget2 = this.Config<bool>("EXAMPLES_FLOWC_TARGET2")
                .Prompt("Second endpoint is a target")
                .Default(false)
                .Help("By default, the host PC is configured as the second endpoint of the\nFLOWC test.  If this option is selected, then the second endpoint\nwill be built into the FLASH image as well.  This means that you\ncan use two target boards to run the test with no host PC\ninvolvement.");

            if (ExamplesFlowcTarget2.Value)
            {
                ExamplesFlowcProgname2 = this.Config<string>("EXAMPLES_FLOWC_PROGNAME2")
                    .Prompt("Target2 program name")
                    .Default("flowc2")
                    .Help("This is the name of the Target2 program that will be used when the\nNSH ELF program is installed.");

                ExamplesFlowcPriority2 = this.Config<int>("EXAMPLES_FLOWC_PRIORITY2")
                    .Prompt("Target2 task priority")
                    .Default(100);

                ExamplesFlowcStacksize2 = this.Config<int>("EXAMPLES_FLOWC_STACKSIZE2")
                    .Prompt("Target2 stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);
            }

            ExamplesFlowcReceiverBufsize = this.Config<int>("EXAMPLES_FLOWC_RECEIVER_BUFSIZE")
                .Prompt("Receiver buffer size")
                .Default(64);

            ExamplesFlowcReceiverDelay = this.Config<int>("EXAMPLES_FLOWC_RECEIVER_DELAY")
                .Prompt("Receiver read delay (msec)")
                .Default(100);

            ExamplesFlowcReceverDevname = this.Config<string>("EXAMPLES_FLOWC_RECEVER_DEVNAME")
                .Prompt("Default TTY device for receiver")
                .Default("/dev/ttyACM0");

            ExamplesFlowcSenderDevname = this.Config<string>("EXAMPLES_FLOWC_SENDER_DEVNAME")
                .Prompt("Default TTY device for sender")
                .Default("/dev/ttyACM0");
        }
    }
}
