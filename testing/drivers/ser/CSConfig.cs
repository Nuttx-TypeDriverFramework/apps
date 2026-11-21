using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Drivers.Ser;

internal sealed class SerMenu : Menu
{
    public Config<bool> TestingSerial { get; private set; } = null!;
    public Config<string> TestingSerialPort { get; private set; } = null!;
    public Config<string> TestingSerialProgname { get; private set; } = null!;
    public Config<int> TestingSerialPriority { get; private set; } = null!;
    public Config<int> TestingSerialStacksize { get; private set; } = null!;

    internal SerMenu()
    {
        if (Symbols.SerialTiocgicount.Value)
        {
            TestingSerial = this.Config<bool>("TESTING_SERIAL")
                .Prompt("Serial Error Report (ser)")
                .Default(false)
                .Help("Enable the serial error reporting test. This test\ncould report U[S]ART erros like frame, overrun, parity, etc");
        }

        if (TestingSerial.Value)
        {
            TestingSerialPort = this.Config<string>("TESTING_SERIAL_PORT")
                .Prompt("Serial Port to Use")
                .Default("/dev/ttyS1")
                .Help("This is the name of serial port to use. Please avoid using\nthe ttyS0 because it is used as console.");

            TestingSerialProgname = this.Config<string>("TESTING_SERIAL_PROGNAME")
                .Prompt("Program name")
                .Default("ser")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            TestingSerialPriority = this.Config<int>("TESTING_SERIAL_PRIORITY")
                .Prompt("ser utility task priority")
                .Default(100);

            TestingSerialStacksize = this.Config<int>("TESTING_SERIAL_STACKSIZE")
                .Prompt("ser utility stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
