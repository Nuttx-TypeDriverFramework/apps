using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Modbusmaster;

internal sealed class ModbusmasterMenu : Menu
{
    public Config<Tristate> ExamplesModbusmaster { get; private set; } = null!;
    public Config<string> ExamplesModbusmasterProgname { get; private set; } = null!;
    public Config<int> ExamplesModbusmasterPriority { get; private set; } = null!;
    public Config<int> ExamplesModbusmasterStacksize { get; private set; } = null!;
    public Config<int> ExamplesModbusmasterPort { get; private set; } = null!;
    public Config<int> ExamplesModbusmasterBaudrate { get; private set; } = null!;
    public Config<int> ExamplesModbusmasterParity { get; private set; } = null!;
    public Config<int> ExamplesModbusmasterSlaveaddr { get; private set; } = null!;
    public Config<int> ExamplesModbusmasterSlavereg { get; private set; } = null!;
    public Config<int> ExamplesModbusmasterTestcount { get; private set; } = null!;

    internal ModbusmasterMenu()
    {
        ExamplesModbusmaster = this.Config<Tristate>("EXAMPLES_MODBUSMASTER")
            .Prompt("Modbus Master example")
            .Default(static () => false)
            .Help("Enable the Modbus Master example");

        if (Symbols.ExamplesModbusmaster.Raw)
        {
            ExamplesModbusmasterProgname = this.Config<string>("EXAMPLES_MODBUSMASTER_PROGNAME")
                .Prompt("Program name")
                .Default("modbusmaster")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesModbusmasterPriority = this.Config<int>("EXAMPLES_MODBUSMASTER_PRIORITY")
                .Prompt("Modbus Master task priority")
                .Default(100);

            ExamplesModbusmasterStacksize = this.Config<int>("EXAMPLES_MODBUSMASTER_STACKSIZE")
                .Prompt("Modbus Master stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesModbusmasterPort = this.Config<int>("EXAMPLES_MODBUSMASTER_PORT")
                .Prompt("Modbus Master port (1 for /dev/ttyS1)")
                .Default(1)
                .Help("Choose Modbus master communications port. 0 corresponds\n/dev/ttyS0, 1 -- /dev/ttyS1, etc.");

            ExamplesModbusmasterBaudrate = this.Config<int>("EXAMPLES_MODBUSMASTER_BAUDRATE")
                .Prompt("Modbus Master port Baudrate")
                .Default(38400)
                .Help("Choose modbus master serial port baudrate.");

            ExamplesModbusmasterParity = this.Config<int>("EXAMPLES_MODBUSMASTER_PARITY")
                .Prompt("Modbus Master port Parity")
                .Default(2)
                .Help("Choose Modbus master serial port parity.\n0 = NONE ; 1 = ODD; 2 = EVEN");

            ExamplesModbusmasterSlaveaddr = this.Config<int>("EXAMPLES_MODBUSMASTER_SLAVEADDR")
                .Prompt("Modbus Slave Address (master will query this slave)")
                .Default(1);

            ExamplesModbusmasterSlavereg = this.Config<int>("EXAMPLES_MODBUSMASTER_SLAVEREG")
                .Prompt("Modbus Slave Holding Register address to query")
                .Default(1);

            ExamplesModbusmasterTestcount = this.Config<int>("EXAMPLES_MODBUSMASTER_TESTCOUNT")
                .Prompt("Reads count to perform")
                .Default(100);
        }
    }
}
