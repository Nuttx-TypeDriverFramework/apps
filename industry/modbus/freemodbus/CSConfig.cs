using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Industry.Modbus.Freemodbus;

internal sealed class FreemodbusMenu : Menu
{
    public FreemodbusFreeModBusMenu FreeModBus { get; private set; } = null!;

    internal FreemodbusMenu()
    {
        FreeModBus = this.Add(new FreemodbusFreeModBusMenu());
    }
}

internal sealed class FreemodbusFreeModBusMenu : Menu
{
    public Config<bool> IndustryModbus { get; private set; } = null!;
    public Config<int> MbFuncHandlersMax { get; private set; } = null!;
    public Config<bool> IndustryModbusSlave { get; private set; } = null!;
    public Config<bool> MbAsciiEnabled { get; private set; } = null!;
    public Config<bool> MbRtuEnabled { get; private set; } = null!;
    public Config<bool> MbTcpEnabled { get; private set; } = null!;
    public Config<bool> MbHaveClose { get; private set; } = null!;
    public Config<int> MbAsciiTimeoutSec { get; private set; } = null!;
    public Config<int> MbAsciiTimeoutWaitBeforeSendMs { get; private set; } = null!;
    public Config<int> MbFuncOtherRepSlaveidBuf { get; private set; } = null!;
    public Config<bool> MbFuncOtherRepSlaveidEnabled { get; private set; } = null!;
    public Config<bool> MbFuncReadInputEnabled { get; private set; } = null!;
    public Config<bool> MbFuncReadHoldingEnabled { get; private set; } = null!;
    public Config<bool> MbFuncWriteHoldingEnabled { get; private set; } = null!;
    public Config<bool> MbFuncWriteMultipleHoldingEnabled { get; private set; } = null!;
    public Config<bool> MbFuncReadCoilsEnabled { get; private set; } = null!;
    public Config<bool> MbFuncWriteCoilEnabled { get; private set; } = null!;
    public Config<bool> MbFuncWriteMultipleCoilsEnabled { get; private set; } = null!;
    public Config<bool> MbFuncReadDiscreteInputsEnabled { get; private set; } = null!;
    public Config<bool> MbFuncReadwriteHoldingEnabled { get; private set; } = null!;
    public Config<bool> IndustryModbusMaster { get; private set; } = null!;
    public Config<bool> MbAsciiMaster { get; private set; } = null!;
    public Config<bool> MbRtuMaster { get; private set; } = null!;
    public Config<bool> MbPortHasClose { get; private set; } = null!;
    public Config<int> MbMasterTotalSlaveNum { get; private set; } = null!;
    public Config<int> MbMasterDelayMsConvert { get; private set; } = null!;
    public Config<int> MbMasterTimeoutMsRespond { get; private set; } = null!;
    public Config<bool> MbMasterFuncReadInputEnabled { get; private set; } = null!;
    public Config<bool> MbMasterFuncReadHoldingEnabled { get; private set; } = null!;
    public Config<bool> MbMasterFuncWriteHoldingEnabled { get; private set; } = null!;
    public Config<bool> MbMasterFuncWriteMultipleHoldingEnabled { get; private set; } = null!;
    public Config<bool> MbMasterFuncReadCoilsEnabled { get; private set; } = null!;
    public Config<bool> MbMasterFuncWriteCoilEnabled { get; private set; } = null!;
    public Config<bool> MbMasterFuncWriteMultipleCoilsEnabled { get; private set; } = null!;
    public Config<bool> MbMasterFuncReadDiscreteInputsEnabled { get; private set; } = null!;
    public Config<bool> MbMasterFuncReadwriteHoldingEnabled { get; private set; } = null!;
    public Config<bool> IndustryModbusDisableLog { get; private set; } = null!;

    internal FreemodbusFreeModBusMenu() : base("FreeModBus")
    {
        IndustryModbus = this.Config<bool>("INDUSTRY_MODBUS")
            .Prompt("Modbus support using FreeModbus")
            .Default(false);

        if (IndustryModbus.Value)
        {
            MbFuncHandlersMax = this.Config<int>("MB_FUNC_HANDLERS_MAX")
                .Prompt("Maximum number of Modbus functions")
                .Default(16)
                .Help("Maximum number of Modbus functions codes the protocol stack should support.\n\nThe maximum number of supported Modbus functions must be greater than\nthe sum of all enabled functions in this file and custom function\nhandlers. If set to small adding more functions will fail.");

            IndustryModbusSlave = this.Config<bool>("INDUSTRY_MODBUS_SLAVE")
                .Prompt("Modbus slave support via FreeModBus")
                .Default(false);

            if (IndustryModbusSlave.Value)
            {
                MbAsciiEnabled = this.Config<bool>("MB_ASCII_ENABLED")
                    .Prompt("Modbus ASCII support")
                    .Default(true);

                MbRtuEnabled = this.Config<bool>("MB_RTU_ENABLED")
                    .Prompt("Modbus RTU support")
                    .Default(true);

                MbTcpEnabled = this.Config<bool>("MB_TCP_ENABLED")
                    .Prompt("Modbus TCP support")
                    .Default(true);

                if (MbTcpEnabled.Value)
                {
                    MbHaveClose = this.Config<bool>("MB_HAVE_CLOSE")
                        .Prompt("Platform close callbacks")
                        .Default(false)
                        .Help("A port which wants to get an callback must select\nCONFIG_MB_HAVE_CLOSE and provide vMBPortClose() as\nas vMBTCPPortClose() (if CONFIG_MB_TCP_ENABLED)");
                }

                if (MbAsciiEnabled.Value)
                {
                    MbAsciiTimeoutSec = this.Config<int>("MB_ASCII_TIMEOUT_SEC")
                        .Prompt("Character timeout")
                        .Default(1)
                        .Help("Character timeout value for Modbus ASCII\n\nThe character timeout value is not fixed for Modbus ASCII and is therefore\na configuration option. It should be set to the maximum expected delay\ntime of the network.");
                }

                if (MbAsciiEnabled.Value)
                {
                    MbAsciiTimeoutWaitBeforeSendMs = this.Config<int>("MB_ASCII_TIMEOUT_WAIT_BEFORE_SEND_MS")
                        .Prompt("Timeout to wait before sending")
                        .Default(0)
                        .Help("Timeout to wait in ASCII prior to enabling transmitter\n\nIf defined the function calls vMBPortSerialDelay with the argument\nMB_ASCII_TIMEOUT_WAIT_BEFORE_SEND_MS to allow for a delay before\nthe serial transmitter is enabled. This is required because some\ntargets are so fast that there is no time between receiving and\ntransmitting the frame. If the master is to slow with enabling its\nreceiver then he will not receive the response correctly.");
                }

                if (Symbols.MbFuncOtherRepSlaveidEnabled.Value)
                {
                    MbFuncOtherRepSlaveidBuf = this.Config<int>("MB_FUNC_OTHER_REP_SLAVEID_BUF")
                        .Prompt("Size of Slave ID report buffer")
                        .Default(32)
                        .Help("Number of bytes which should be allocated for the Report Slave ID command.\n\nThis number limits the maximum size of the additional segment in the\nreport slave id function. See eMBSetSlaveID() for more information on\nhow to set this value. It is only used if MB_FUNC_OTHER_REP_SLAVEID_ENABLED\nis set to 1.");
                }

                MbFuncOtherRepSlaveidEnabled = this.Config<bool>("MB_FUNC_OTHER_REP_SLAVEID_ENABLED")
                    .Prompt("Report Slave ID function")
                    .Default(true)
                    .Help("If the Report Slave ID function should be enabled.");

                MbFuncReadInputEnabled = this.Config<bool>("MB_FUNC_READ_INPUT_ENABLED")
                    .Prompt("Read Input Registers function")
                    .Default(true)
                    .Help("If the Read Input Registers function should be enabled.");

                MbFuncReadHoldingEnabled = this.Config<bool>("MB_FUNC_READ_HOLDING_ENABLED")
                    .Prompt("Read Holding Registers function")
                    .Default(true)
                    .Help("If the Read Holding Registers function should be enabled.");

                MbFuncWriteHoldingEnabled = this.Config<bool>("MB_FUNC_WRITE_HOLDING_ENABLED")
                    .Prompt("Write Single Register function")
                    .Default(true)
                    .Help("If the Write Single Register function should be enabled.");

                MbFuncWriteMultipleHoldingEnabled = this.Config<bool>("MB_FUNC_WRITE_MULTIPLE_HOLDING_ENABLED")
                    .Prompt("Write Multiple registers function")
                    .Default(true)
                    .Help("If the Write Multiple registers function should be enabled.");

                MbFuncReadCoilsEnabled = this.Config<bool>("MB_FUNC_READ_COILS_ENABLED")
                    .Prompt("Read Coils function")
                    .Default(true)
                    .Help("If the Read Coils function should be enabled.");

                MbFuncWriteCoilEnabled = this.Config<bool>("MB_FUNC_WRITE_COIL_ENABLED")
                    .Prompt("Write Coils function")
                    .Default(true)
                    .Help("If the Write Coils function should be enabled.");

                MbFuncWriteMultipleCoilsEnabled = this.Config<bool>("MB_FUNC_WRITE_MULTIPLE_COILS_ENABLED")
                    .Prompt("Write Multiple Coils function")
                    .Default(true)
                    .Help("If the Write Multiple Coils function should be enabled.");

                MbFuncReadDiscreteInputsEnabled = this.Config<bool>("MB_FUNC_READ_DISCRETE_INPUTS_ENABLED")
                    .Prompt("Read Discrete Inputs function")
                    .Default(true)
                    .Help("If the Read Discrete Inputs function should be enabled.");

                MbFuncReadwriteHoldingEnabled = this.Config<bool>("MB_FUNC_READWRITE_HOLDING_ENABLED")
                    .Prompt("Read/Write Multiple Registers function")
                    .Default(true)
                    .Help("If the Read/Write Multiple Registers function should be enabled.");
            }

            IndustryModbusMaster = this.Config<bool>("INDUSTRY_MODBUS_MASTER")
                .Prompt("Modbus Master support via FreeModBus")
                .Default(false);

            if (IndustryModbusMaster.Value)
            {
                MbAsciiMaster = this.Config<bool>("MB_ASCII_MASTER")
                    .Prompt("Modbus ASCII master")
                    .Default(false);
            }

            if (IndustryModbusMaster.Value)
            {
                MbRtuMaster = this.Config<bool>("MB_RTU_MASTER")
                    .Prompt("Modbus RTU master")
                    .Default(false);
            }

            if (IndustryModbusMaster.Value)
            {
                MbPortHasClose = this.Config<bool>("MB_PORT_HAS_CLOSE")
                    .Prompt("Platform close callbacks")
                    .Default(false)
                    .Help("A port which wants to get an callback must select\nCONFIG_MB_HAS_CLOSE and provide vMBMasterPortClose() as\nas pvMBMasterFrameCloseCur() (if CONFIG_MB_RTU_MASTER)");
            }

            if (MbAsciiMaster.Value || MbRtuMaster.Value)
            {
                MbMasterTotalSlaveNum = this.Config<int>("MB_MASTER_TOTAL_SLAVE_NUM")
                    .Prompt("Total number slaves")
                    .Default(16)
                    .Help("The total slaves in Modbus Master system. Default 16.\nNOTE: The slave ID must be continuous from 1.");

                MbMasterDelayMsConvert = this.Config<int>("MB_MASTER_DELAY_MS_CONVERT")
                    .Prompt("Convert Delay value")
                    .Default(200)
                    .Help("When master sends a broadcast frame, it should allow slaves to process\ncurrent frame before sending new frame. New frame will be send only\nafter Convert Delay time duration.");

                MbMasterTimeoutMsRespond = this.Config<int>("MB_MASTER_TIMEOUT_MS_RESPOND")
                    .Prompt("Respond timeout value")
                    .Default(1000)
                    .Help("When master sends frame, which is not broadcast, it should wait for\ngiven time duration for slave response. If slave doesn't respond\nduring give time period, the master will process timeout\nerror and only then it will be able to send new frame.");

                MbMasterFuncReadInputEnabled = this.Config<bool>("MB_MASTER_FUNC_READ_INPUT_ENABLED")
                    .Prompt("Read Input Registers function")
                    .Default(true)
                    .Help("If the Read Input Registers function should be enabled.");

                MbMasterFuncReadHoldingEnabled = this.Config<bool>("MB_MASTER_FUNC_READ_HOLDING_ENABLED")
                    .Prompt("Read Holding Registers function")
                    .Default(true)
                    .Help("If the Read Holding Registers function should be enabled.");

                MbMasterFuncWriteHoldingEnabled = this.Config<bool>("MB_MASTER_FUNC_WRITE_HOLDING_ENABLED")
                    .Prompt("Write Single Register function")
                    .Default(true)
                    .Help("If the Write Single Register function should be enabled.");

                MbMasterFuncWriteMultipleHoldingEnabled = this.Config<bool>("MB_MASTER_FUNC_WRITE_MULTIPLE_HOLDING_ENABLED")
                    .Prompt("Write Multiple registers function")
                    .Default(true)
                    .Help("If the Write Multiple registers function should be enabled.");

                MbMasterFuncReadCoilsEnabled = this.Config<bool>("MB_MASTER_FUNC_READ_COILS_ENABLED")
                    .Prompt("Read Coils function")
                    .Default(true)
                    .Help("If the Read Coils function should be enabled.");

                MbMasterFuncWriteCoilEnabled = this.Config<bool>("MB_MASTER_FUNC_WRITE_COIL_ENABLED")
                    .Prompt("Write Coils function")
                    .Default(true)
                    .Help("If the Write Coils function should be enabled.");

                MbMasterFuncWriteMultipleCoilsEnabled = this.Config<bool>("MB_MASTER_FUNC_WRITE_MULTIPLE_COILS_ENABLED")
                    .Prompt("Write Multiple Coils function")
                    .Default(true)
                    .Help("If the Write Multiple Coils function should be enabled.");

                MbMasterFuncReadDiscreteInputsEnabled = this.Config<bool>("MB_MASTER_FUNC_READ_DISCRETE_INPUTS_ENABLED")
                    .Prompt("Read Discrete Inputs function")
                    .Default(true)
                    .Help("If the Read Discrete Inputs function should be enabled.");

                MbMasterFuncReadwriteHoldingEnabled = this.Config<bool>("MB_MASTER_FUNC_READWRITE_HOLDING_ENABLED")
                    .Prompt("Read/Write Multiple Registers function")
                    .Default(true)
                    .Help("If the Read/Write Multiple Registers function should be enabled.");
            }
        }

        IndustryModbusDisableLog = this.Config<bool>("INDUSTRY_MODBUS_DISABLE_LOG")
            .Prompt("Disable logging for FreeModBus")
            .Default(static () => !Symbols.FileStream.Value)
            .Help("Disable all logging features for FreeModBus which can be useful\nfor small optimized systems without console or log file support.\nThis also must be enabled when fputs() is not supported.");
    }
}
