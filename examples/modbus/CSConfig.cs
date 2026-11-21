using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Modbus;

internal sealed class ModbusMenu : Menu
{
    public Config<Tristate> ExamplesModbus { get; private set; } = null!;
    public Config<int> ExamplesModbusPort { get; private set; } = null!;
    public Config<int> ExamplesModbusBaud { get; private set; } = null!;
    public Config<int> ExamplesModbusParity { get; private set; } = null!;
    public Config<int> ExamplesModbusRegInputStart { get; private set; } = null!;
    public Config<int> ExamplesModbusRegInputNregs { get; private set; } = null!;
    public Config<int> ExamplesModbusRegHoldingStart { get; private set; } = null!;
    public Config<int> ExamplesModbusRegHoldingNregs { get; private set; } = null!;
    public Config<int> ExamplesModbusRegCoilsStart { get; private set; } = null!;
    public Config<int> ExamplesModbusRegCoilsNregs { get; private set; } = null!;
    public Config<bool> ExamplesModbusRegCoilsUserleds { get; private set; } = null!;

    internal ModbusMenu()
    {
        ExamplesModbus = this.Config<Tristate>("EXAMPLES_MODBUS")
            .Prompt("FreeModBus example")
            .Default(static () => false)
            .Help("Enable the FreeModBus example");

        if (Symbols.ExamplesModbus.Raw)
        {
            ExamplesModbusPort = this.Config<int>("EXAMPLES_MODBUS_PORT")
                .Prompt("Port used for MODBUS transmissions")
                .Default(0)
                .Help("Port used for MODBUS transmissions, default = 0 (i.e., /dev/ttyS0)");

            ExamplesModbusBaud = this.Config<int>("EXAMPLES_MODBUS_BAUD")
                .Prompt("MODBUS baudrate")
                .Default(38400)
                .Range(static () => RuleValue.From("50"), static () => RuleValue.From("3000000"))
                .Help("MODBUS baudrate, allowed values {50, 75, 110, 134, 150, 200, 300, 600,\n1200, 1800, 2400, 4800, 9600, 19200, 38400, 57600, 115200, 128000,\n230400, 256000, 460800, 500000, 576000, 921600, 1000000, 1152000,\n1500000, 2000000, 2500000, 3000000}");

            ExamplesModbusParity = this.Config<int>("EXAMPLES_MODBUS_PARITY")
                .Prompt("MODBUS parity")
                .Default(2)
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("2"))
                .Help("MODBUS parity, 0 - none, 1 - odd, 2 - even");

            ExamplesModbusRegInputStart = this.Config<int>("EXAMPLES_MODBUS_REG_INPUT_START")
                .Prompt("Input registers start address")
                .Default(1000);

            ExamplesModbusRegInputNregs = this.Config<int>("EXAMPLES_MODBUS_REG_INPUT_NREGS")
                .Prompt("Number of input registers")
                .Default(4);

            ExamplesModbusRegHoldingStart = this.Config<int>("EXAMPLES_MODBUS_REG_HOLDING_START")
                .Prompt("Holding registers start address")
                .Default(2000);

            ExamplesModbusRegHoldingNregs = this.Config<int>("EXAMPLES_MODBUS_REG_HOLDING_NREGS")
                .Prompt("Number of holding registers")
                .Default(130);

            ExamplesModbusRegCoilsStart = this.Config<int>("EXAMPLES_MODBUS_REG_COILS_START")
                .Prompt("Coils registers start address")
                .Default(3000);

            ExamplesModbusRegCoilsNregs = this.Config<int>("EXAMPLES_MODBUS_REG_COILS_NREGS")
                .Prompt("Number of coils registers")
                .Default(32);

            if (Symbols.Userled.Value)
            {
                ExamplesModbusRegCoilsUserleds = this.Config<bool>("EXAMPLES_MODBUS_REG_COILS_USERLEDS")
                    .Prompt("Enable Reg Coils to control USERLEDs");
            }
        }
    }
}
