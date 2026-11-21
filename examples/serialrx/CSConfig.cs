using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Serialrx;

internal sealed class SerialrxMenu : Menu
{
    public enum OutputMethod { Printhyphen, Printhex, Printstr }
    public Config<Tristate> ExamplesSerialrx { get; private set; } = null!;
    public Config<int> ExamplesSerialrxStacksize { get; private set; } = null!;
    public Config<int> ExamplesSerialrxPriority { get; private set; } = null!;
    public Config<bool> ExamplesSerialrxBuffered { get; private set; } = null!;
    public Config<int> ExamplesSerialrxBufsize { get; private set; } = null!;
    public Config<string> ExamplesSerialrxDevpath { get; private set; } = null!;
    public Choice<OutputMethod> SelectedOutputMethod { get; private set; } = null!;

    internal SerialrxMenu()
    {
        ExamplesSerialrx = this.Config<Tristate>("EXAMPLES_SERIALRX")
            .Prompt("Serial RX example")
            .Default(static () => false)
            .Help("Enable the serial RX example");

        if (Symbols.ExamplesSerialrx.Raw)
        {
            ExamplesSerialrxStacksize = this.Config<int>("EXAMPLES_SERIALRX_STACKSIZE")
                .Prompt("Serial RX stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesSerialrxPriority = this.Config<int>("EXAMPLES_SERIALRX_PRIORITY")
                .Prompt("Serial RX task priority")
                .Default(50);

            ExamplesSerialrxBuffered = this.Config<bool>("EXAMPLES_SERIALRX_BUFFERED")
                .Prompt("Buffered I/O")
                .Default(false)
                .Help("Use buffered I/O");

            ExamplesSerialrxBufsize = this.Config<int>("EXAMPLES_SERIALRX_BUFSIZE")
                .Prompt("Buffer size")
                .Default(11520)
                .Help("Specifies the default buffer size");

            ExamplesSerialrxDevpath = this.Config<string>("EXAMPLES_SERIALRX_DEVPATH")
                .Prompt("Serial device path")
                .Default("/dev/ttyS0")
                .Help("The default path to the serial device");

            SelectedOutputMethod = this.Choice<OutputMethod>(choice =>
            {
                choice.Prompt("Output method");
                choice.Default(OutputMethod.Printhyphen);

                choice.Option(OutputMethod.Printhyphen, "EXAMPLES_SERIALRX_PRINTHYPHEN", "Hyphen")
                    .Help("Print a hyphen after receiving a full buffer");

                choice.Option(OutputMethod.Printhex, "EXAMPLES_SERIALRX_PRINTHEX", "Hexadecimal")
                    .Help("Print the bytes received in hexadecimal");

                choice.Option(OutputMethod.Printstr, "EXAMPLES_SERIALRX_PRINTSTR", "String")
                    .Help("Print the bytes received as a string");
            });
        }
    }
}
