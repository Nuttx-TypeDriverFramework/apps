using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Zmodem;

internal sealed class ZmodemMenu : Menu
{
    public Config<Tristate> SystemZmodem { get; private set; } = null!;
    public Config<int> SystemZmodemPriority { get; private set; } = null!;
    public Config<int> SystemZmodemStacksize { get; private set; } = null!;
    public Config<string> SystemZmodemDevname { get; private set; } = null!;
    public Config<int> SystemZmodemRcvbufsize { get; private set; } = null!;
    public Config<int> SystemZmodemPktbufsize { get; private set; } = null!;
    public Config<int> SystemZmodemSndbufsize { get; private set; } = null!;
    public Config<bool> SystemZmodemSndfilebuf { get; private set; } = null!;
    public Config<string> SystemZmodemMountpoint { get; private set; } = null!;
    public Config<bool> SystemZmodemFlowc { get; private set; } = null!;
    public Config<bool> SystemZmodemIflow { get; private set; } = null!;
    public Config<bool> SystemZmodemOflow { get; private set; } = null!;
    public Config<bool> SystemZmodemRcvsample { get; private set; } = null!;
    public Config<bool> SystemZmodemSendattn { get; private set; } = null!;
    public Config<bool> SystemZmodemAlwayssint { get; private set; } = null!;
    public Config<bool> SystemZmodemTimestamps { get; private set; } = null!;
    public Config<bool> SystemZmodemSendattn2 { get; private set; } = null!;
    public Config<bool> SystemZmodemSendbrak { get; private set; } = null!;
    public Config<int> SystemZmodemResptime { get; private set; } = null!;
    public Config<int> SystemZmodemConntime { get; private set; } = null!;
    public Config<int> SystemZmodemSerialno { get; private set; } = null!;
    public Config<int> SystemZmodemMaxerrors { get; private set; } = null!;
    public Config<int> SystemZmodemWritesize { get; private set; } = null!;
    public Config<bool> DebugZmodem { get; private set; } = null!;
    public Config<bool> SystemZmodemDumpbuffer { get; private set; } = null!;

    internal ZmodemMenu()
    {
        SystemZmodem = this.Config<Tristate>("SYSTEM_ZMODEM", isMenu: true)
            .Prompt("Zmodem Commands")
            .Default(static () => false)
            .Help("This selection enables the 'sz' and 'rz' NSH commands.\n\nNOTE:  Hardware flow control is required on the selected device in\norder to throttle the rates of data transfer to fit within the\nallocated buffers.  This cannot be checked here in the configuration\nbecause the device that you use may be selected at runtime.");

        if (Symbols.SystemZmodem.Raw)
        {
            SystemZmodemPriority = this.Config<int>("SYSTEM_ZMODEM_PRIORITY")
                .Prompt("rz/sz task priority")
                .Default(100);

            SystemZmodemStacksize = this.Config<int>("SYSTEM_ZMODEM_STACKSIZE")
                .Prompt("rz/ez stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SystemZmodemDevname = this.Config<string>("SYSTEM_ZMODEM_DEVNAME")
                .Prompt("Default Zmodem device")
                .Default("/dev/console")
                .Help("The default device used by the Zmodem commands if the -d option is\nnot provided on the sz or rz command line.  Default:  \"/dev/console\".\n\nNOTE:  This device *MUST* support Hardware flow control in order to\nthrottle the rates of data transfer to fit within the allocated buffers.");

            SystemZmodemRcvbufsize = this.Config<int>("SYSTEM_ZMODEM_RCVBUFSIZE")
                .Prompt("Receive buffer size")
                .Default(512)
                .Help("The size of one buffer used to read data from the remote peer.  The\ntotal buffering capability is SYSTEM_ZMODEM_RCVBUFSIZE plus the size\nof the RX buffer in the device driver.  If you are using a serial\ndriver with, say, USART0.  That that buffering capability includes\nUSART0_RXBUFFERSIZE.  This total buffering capability must be\nsignificantly larger than SYSTEM_ZMODEM_PKTBUFSIZE (larger due\nstreaming race conditions, data expansion due to escaping, and\npossible protocol overhead).");

            SystemZmodemPktbufsize = this.Config<int>("SYSTEM_ZMODEM_PKTBUFSIZE")
                .Prompt("Maximum packet size")
                .Default(512)
                .Help("Data may be received in gulps of varying size and alignment.\nReceived packets data is properly unescaped, aligned and packed\ninto a packet buffer of this size.");

            SystemZmodemSndbufsize = this.Config<int>("SYSTEM_ZMODEM_SNDBUFSIZE")
                .Prompt("Send buffer size")
                .Default(512)
                .Help("The size of one transmit buffer used for composing messages sent to\nthe remote peer.");

            SystemZmodemSndfilebuf = this.Config<bool>("SYSTEM_ZMODEM_SNDFILEBUF")
                .Prompt("Use cache buffer for file send")
                .Default(false)
                .Help("Read multiple bytes of file at once and store into a temporal buffer\nwhich size is the same as SYSTEM_ZMODEM_SNDBUFSIZE. This is option\nto improve the performance of file send, especially when the single\nread of file is very slow.");

            SystemZmodemMountpoint = this.Config<string>("SYSTEM_ZMODEM_MOUNTPOINT")
                .Prompt("Zmodem sandbox")
                .Default("/tmp")
                .Help("Absolute paths in received file names are not accepted.  This\nconfiguration value must be set to provide the path to the file\nstorage directory (such as a mountpoint directory).\n\nNames of file send by the sz command, on the other hand, must be\nabsolute paths beginning with '/'.");

            SystemZmodemFlowc = this.Config<bool>("SYSTEM_ZMODEM_FLOWC")
                .Default(false);

            if (Symbols.SerialTermios.Value)
            {
                SystemZmodemIflow = this.Config<bool>("SYSTEM_ZMODEM_IFLOW")
                    .Prompt("Rx flow control")
                    .Default(false)
                    .Help("Enable H/W CTS flow control.");
                if (Symbols.SystemZmodemIflow.Value)
                {
                    Symbols.SystemZmodemFlowc.Value = true;
                }
            }

            if (Symbols.SerialTermios.Value)
            {
                SystemZmodemOflow = this.Config<bool>("SYSTEM_ZMODEM_OFLOW")
                    .Prompt("Tx flow control")
                    .Default(false)
                    .Help("Enable H/W RTS flow control.");
                if (Symbols.SystemZmodemOflow.Value)
                {
                    Symbols.SystemZmodemFlowc.Value = true;
                }
            }

            SystemZmodemRcvsample = this.Config<bool>("SYSTEM_ZMODEM_RCVSAMPLE")
                .Prompt("Reverse channel")
                .Default(false)
                .Help("Local sender can sample reverse channel while sending.  This means\nin particular, that Zmodem can detect if data is received from the\nremote receiver while streaming a file to the remote receiver.\nSupport for such asynchronous incoming data notification is needed to\nsupport interruption of the file transfer by the remote receiver.\n\nThis capapability is not yet supported.  There are only incomplete\nhooks in the code now!  Enable only if you want to see the warning.");

            SystemZmodemSendattn = this.Config<bool>("SYSTEM_ZMODEM_SENDATTN")
                .Prompt("Attn interrupt")
                .Default(false)
                .Help("Local sender retains an attention string that will be sent to the remote receiver\n\nThis capapability is not yet supported.  There are only incomplete\nhooks in the code now!  Enable only if you want to see the warning.");

            SystemZmodemAlwayssint = this.Config<bool>("SYSTEM_ZMODEM_ALWAYSSINT")
                .Prompt("Send ZSINIT")
                .Default(true)
                .Help("Always send ZSINIT header");

            if (Symbols.Rtc.Value)
            {
                SystemZmodemTimestamps = this.Config<bool>("SYSTEM_ZMODEM_TIMESTAMPS")
                    .Prompt("File timestamps")
                    .Default(true)
                    .Help("File timestamps may be supported");
            }

            SystemZmodemSendattn2 = this.Config<bool>("SYSTEM_ZMODEM_SENDATTN")
                .Prompt("Send Attn string")
                .Default(false)
                .Help("Send attention string not yet supported");

            SystemZmodemSendbrak = this.Config<bool>("SYSTEM_ZMODEM_SENDBRAK")
                .Prompt("Can break")
                .Default(false)
                .Help("Can not yet send BREAK");

            SystemZmodemResptime = this.Config<int>("SYSTEM_ZMODEM_RESPTIME")
                .Prompt("Response time")
                .Default(10)
                .Help("Response time for remote peer to respond to requests.");

            SystemZmodemConntime = this.Config<int>("SYSTEM_ZMODEM_CONNTIME")
                .Prompt("Rz startup time")
                .Default(30)
                .Help("When rz starts, it must wait a for the remote end to start the file\ntransfer.  This may take longer than the normal response time.  This\nvalue may be set to tune that longer timeout value.");

            SystemZmodemSerialno = this.Config<int>("SYSTEM_ZMODEM_SERIALNO")
                .Prompt("Serial number")
                .Default(0)
                .Help("Receiver serial number");

            SystemZmodemMaxerrors = this.Config<int>("SYSTEM_ZMODEM_MAXERRORS")
                .Prompt("Max error")
                .Default(20)
                .Help("Max receive errors before canceling the transfer.");

            SystemZmodemWritesize = this.Config<int>("SYSTEM_ZMODEM_WRITESIZE")
                .Prompt("Write size limit")
                .Default(0)
                .Help("Some MMC/SD drivers may fail if large transfers are attempted.\nAs a bug workaround, you can set the maximum write size with\nthis configuration.  The default value of 0 means no write limit.");

            DebugZmodem = this.Config<bool>("DEBUG_ZMODEM")
                .Prompt("Zmodem debug")
                .Default(false)
                .Help("Enable Zmodem debug output.  This debug is unrelated to the internal\nNuttX debug option; it does not use the SYSLOG channel but, instead,\noutputs debug information on stderr.  Obviously, enabling this\noption will likely cause you all kinds of problems if you intend to\nuse /dev/console to transfer files!");

            if (DebugZmodem.Value)
            {
                SystemZmodemDumpbuffer = this.Config<bool>("SYSTEM_ZMODEM_DUMPBUFFER")
                    .Prompt("Dump buffers")
                    .Default(false)
                    .Help("Dump the contents of all incoming and outgoing buffers that are\nexchanged with the remote peer.");
            }
        }
    }
}
