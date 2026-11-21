using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Industry.Nxmodbus;

internal sealed class NxmodbusMenu : Menu
{
    public Config<bool> IndustryNxmodbus { get; private set; } = null!;
    public Config<bool> NxmodbusServer { get; private set; } = null!;
    public Config<bool> NxmodbusClient { get; private set; } = null!;
    public Config<bool> NxmodbusRtu { get; private set; } = null!;
    public Config<bool> NxmodbusAscii { get; private set; } = null!;
    public Config<bool> NxmodbusTcp { get; private set; } = null!;
    public Config<bool> NxmodbusRawAdu { get; private set; } = null!;
    public Config<int> NxmodbusMaxInstances { get; private set; } = null!;
    public Config<int> NxmodbusAduDataMax { get; private set; } = null!;
    public Config<int> NxmodbusRepServerIdBuf { get; private set; } = null!;
    public Config<int> NxmodbusAsciiTimeoutSec { get; private set; } = null!;
    public Config<int> NxmodbusClientTimeoutMs { get; private set; } = null!;
    public Config<int> NxmodbusTcpMaxClients { get; private set; } = null!;
    public Config<int> NxmodbusTcpTimeoutSec { get; private set; } = null!;
    public Config<int> NxmodbusRtuIdleTimeoutMs { get; private set; } = null!;
    public NxmodbusFunctionCodeSelectionMenu FunctionCodeSelection { get; private set; } = null!;
    public Config<bool> NxmodbusCustomFc { get; private set; } = null!;

    internal NxmodbusMenu()
    {
        IndustryNxmodbus = this.Config<bool>("INDUSTRY_NXMODBUS", isMenu: true)
            .Prompt("NxModbus - New Modbus Stack")
            .Default(false)
            .Help("NxModbus is a modern Modbus stack for NuttX with multi-instance\nsupport, per-instance register callbacks, and pluggable transport\nbackends (RTU, ASCII, TCP, Raw ADU).\n\nThis implementation follows NuttX coding standards and is\ndesigned for upstream contribution to nuttx-apps.");

        if (IndustryNxmodbus.Value)
        {
            NxmodbusServer = this.Config<bool>("NXMODBUS_SERVER")
                .Prompt("Server (slave) support")
                .Default(true)
                .Help("Enable Modbus server (slave) support. The server processes\nincoming Modbus requests and calls registered register\ncallbacks.");

            NxmodbusClient = this.Config<bool>("NXMODBUS_CLIENT")
                .Prompt("Client (master) support")
                .Default(false)
                .Help("Enable Modbus client (master) support. The client sends\nModbus requests to a server and receives responses.");

            NxmodbusRtu = this.Config<bool>("NXMODBUS_RTU")
                .Prompt("Modbus RTU mode")
                .Default(true)
                .Help("Enable Modbus RTU (Remote Terminal Unit) serial transmission\nmode. Uses binary encoding with CRC16 error checking.");

            NxmodbusAscii = this.Config<bool>("NXMODBUS_ASCII")
                .Prompt("Modbus ASCII mode")
                .Default(false)
                .Help("Enable Modbus ASCII serial transmission mode. Uses\nhex-encoded text with LRC error checking. Slower but\nmore human-readable than RTU.");

            if (Symbols.NetTcp.Value)
            {
                NxmodbusTcp = this.Config<bool>("NXMODBUS_TCP")
                    .Prompt("Modbus TCP mode")
                    .Default(false)
                    .Help("Enable Modbus TCP support. Modbus frames are encapsulated\nin TCP/IP using the MBAP header format. Requires network\nstack with TCP support.");
            }

            NxmodbusRawAdu = this.Config<bool>("NXMODBUS_RAW_ADU")
                .Prompt("Raw ADU transport support")
                .Default(false)
                .Help("Enable raw ADU (Application Data Unit) transport mode.\nThe application provides callbacks for transmitting and\nreceiving raw Modbus frames. This enables custom transports\nsuch as TLS, CAN, BLE, or MQTT.");

            NxmodbusMaxInstances = this.Config<int>("NXMODBUS_MAX_INSTANCES")
                .Prompt("Maximum number of NxModbus instances")
                .Default(1)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("16"))
                .Help("Maximum number of simultaneous NxModbus instances. Each\ninstance can use a different transport (RTU, TCP, etc.)\nand configuration. Instances are allocated from a static\npool at compile time.");

            NxmodbusAduDataMax = this.Config<int>("NXMODBUS_ADU_DATA_MAX")
                .Prompt("ADU data buffer size in bytes")
                .Default(252)
                .Range(static () => RuleValue.From("4"), static () => RuleValue.From("252"))
                .Help("Size of the data[] payload in struct nxmb_adu_s, in bytes.\nThis is the PDU body after the function code. The Modbus\nspecification allows up to 252 data bytes (1 fc + 252 data =\n253-byte PDU max). Reduce this value to save RAM on\nresource-constrained systems.");

            NxmodbusRepServerIdBuf = this.Config<int>("NXMODBUS_REP_SERVER_ID_BUF")
                .Prompt("Report Server ID buffer size")
                .Default(32)
                .Range(static () => RuleValue.From("4"), static () => RuleValue.From("253"))
                .Help("Size of the buffer used by FC17 (Report Server ID).\nThis buffer holds the server ID byte, run indicator, and\noptional additional data configured via nxmb_set_server_id().");

            if (NxmodbusAscii.Value)
            {
                NxmodbusAsciiTimeoutSec = this.Config<int>("NXMODBUS_ASCII_TIMEOUT_SEC")
                    .Prompt("ASCII character timeout (seconds)")
                    .Default(1)
                    .Range(static () => RuleValue.From("1"), static () => RuleValue.From("60"))
                    .Help("Character timeout for Modbus ASCII mode in seconds. If no\ncharacter is received within this period, the current frame\nis discarded. Default is 1 second per the Modbus specification.");
            }

            if (NxmodbusClient.Value)
            {
                NxmodbusClientTimeoutMs = this.Config<int>("NXMODBUS_CLIENT_TIMEOUT_MS")
                    .Prompt("Client default response timeout (ms)")
                    .Default(1000)
                    .Range(static () => RuleValue.From("100"), static () => RuleValue.From("60000"))
                    .Help("Default response timeout for client (master) mode in\nmilliseconds. If no response is received from the server\nwithin this period, the request fails with ETIMEDOUT.\nCan be overridden at runtime via nxmb_set_timeout().");
            }

            if (NxmodbusTcp.Value)
            {
                NxmodbusTcpMaxClients = this.Config<int>("NXMODBUS_TCP_MAX_CLIENTS")
                    .Prompt("Maximum simultaneous TCP client connections")
                    .Default(1)
                    .Range(static () => RuleValue.From("1"), static () => RuleValue.From("8"))
                    .Help("Maximum number of simultaneous TCP client connections\naccepted by a Modbus TCP server instance. Each connection\nuses one file descriptor. Set to 1 for minimal resource\nusage.");
            }

            if (NxmodbusTcp.Value)
            {
                NxmodbusTcpTimeoutSec = this.Config<int>("NXMODBUS_TCP_TIMEOUT_SEC")
                    .Prompt("TCP idle connection timeout (seconds)")
                    .Default(60)
                    .Range(static () => RuleValue.From("1"), static () => RuleValue.From("3600"))
                    .Help("Idle timeout for TCP connections in seconds. If no data is\nreceived on a client connection within this period, the\nconnection is closed. Set to a higher value for slow networks.");
            }

            if (NxmodbusRtu.Value)
            {
                NxmodbusRtuIdleTimeoutMs = this.Config<int>("NXMODBUS_RTU_IDLE_TIMEOUT_MS")
                    .Prompt("RTU inter-frame idle timeout (ms)")
                    .Default(50)
                    .Range(static () => RuleValue.From("1"), static () => RuleValue.From("1000"))
                    .Help("Fallback idle timeout in milliseconds used by the RTU\ntransport when waiting for a new frame via select(). This\nis the maximum time to block waiting for data when no\nframe is in progress. The T3.5 character timing is still\nused for frame delimiting within an active reception.");
            }

            FunctionCodeSelection = this.Add(new NxmodbusFunctionCodeSelectionMenu());

            if (Symbols.Nxmodbus.Raw)
            {
                NxmodbusCustomFc = this.Config<bool>("NXMODBUS_CUSTOM_FC")
                    .Prompt("Custom function code extension support")
                    .Default(true)
                    .Help("Enable support for registering custom Modbus function\ncode handlers. Applications can extend the Modbus\nfunction code set via nxmb_register_custom_fc().");
            }
        }
    }
}

internal sealed class NxmodbusFunctionCodeSelectionMenu : Menu
{
    public Config<bool> NxmodbusFuncReadCoils { get; private set; } = null!;
    public Config<bool> NxmodbusFuncReadDiscrete { get; private set; } = null!;
    public Config<bool> NxmodbusFuncReadHolding { get; private set; } = null!;
    public Config<bool> NxmodbusFuncReadInput { get; private set; } = null!;
    public Config<bool> NxmodbusFuncWriteCoil { get; private set; } = null!;
    public Config<bool> NxmodbusFuncWriteHolding { get; private set; } = null!;
    public Config<bool> NxmodbusFuncDiagnostics { get; private set; } = null!;
    public Config<bool> NxmodbusFuncWriteCoils { get; private set; } = null!;
    public Config<bool> NxmodbusFuncWriteHoldings { get; private set; } = null!;
    public Config<bool> NxmodbusFuncReportServerId { get; private set; } = null!;
    public Config<bool> NxmodbusFuncReadwriteHoldings { get; private set; } = null!;

    internal NxmodbusFunctionCodeSelectionMenu() : base("Function Code Selection")
    {
        if (Symbols.NxmodbusServer.Value)
        {
            NxmodbusFuncReadCoils = this.Config<bool>("NXMODBUS_FUNC_READ_COILS")
                .Prompt("FC01 Read Coils")
                .Default(true)
                .Help("Enable FC01 Read Coils function code handler.");
        }

        if (Symbols.NxmodbusServer.Value)
        {
            NxmodbusFuncReadDiscrete = this.Config<bool>("NXMODBUS_FUNC_READ_DISCRETE")
                .Prompt("FC02 Read Discrete Inputs")
                .Default(true)
                .Help("Enable FC02 Read Discrete Inputs function code handler.");
        }

        if (Symbols.NxmodbusServer.Value)
        {
            NxmodbusFuncReadHolding = this.Config<bool>("NXMODBUS_FUNC_READ_HOLDING")
                .Prompt("FC03 Read Holding Registers")
                .Default(true)
                .Help("Enable FC03 Read Holding Registers function code handler.");
        }

        if (Symbols.NxmodbusServer.Value)
        {
            NxmodbusFuncReadInput = this.Config<bool>("NXMODBUS_FUNC_READ_INPUT")
                .Prompt("FC04 Read Input Registers")
                .Default(true)
                .Help("Enable FC04 Read Input Registers function code handler.");
        }

        if (Symbols.NxmodbusServer.Value)
        {
            NxmodbusFuncWriteCoil = this.Config<bool>("NXMODBUS_FUNC_WRITE_COIL")
                .Prompt("FC05 Write Single Coil")
                .Default(true)
                .Help("Enable FC05 Write Single Coil function code handler.");
        }

        if (Symbols.NxmodbusServer.Value)
        {
            NxmodbusFuncWriteHolding = this.Config<bool>("NXMODBUS_FUNC_WRITE_HOLDING")
                .Prompt("FC06 Write Single Holding Register")
                .Default(true)
                .Help("Enable FC06 Write Single Holding Register function\ncode handler.");
        }

        if (Symbols.NxmodbusServer.Value)
        {
            NxmodbusFuncDiagnostics = this.Config<bool>("NXMODBUS_FUNC_DIAGNOSTICS")
                .Prompt("FC08 Diagnostics")
                .Default(true)
                .Help("Enable FC08 Diagnostics function code handler.\nOnly sub-function 0x0000 (Return Query Data) is supported.");
        }

        if (Symbols.NxmodbusServer.Value)
        {
            NxmodbusFuncWriteCoils = this.Config<bool>("NXMODBUS_FUNC_WRITE_COILS")
                .Prompt("FC15 Write Multiple Coils")
                .Default(true)
                .Help("Enable FC15 Write Multiple Coils function code handler.");
        }

        if (Symbols.NxmodbusServer.Value)
        {
            NxmodbusFuncWriteHoldings = this.Config<bool>("NXMODBUS_FUNC_WRITE_HOLDINGS")
                .Prompt("FC16 Write Multiple Holding Registers")
                .Default(true)
                .Help("Enable FC16 Write Multiple Holding Registers function\ncode handler.");
        }

        if (Symbols.NxmodbusServer.Value)
        {
            NxmodbusFuncReportServerId = this.Config<bool>("NXMODBUS_FUNC_REPORT_SERVER_ID")
                .Prompt("FC17 Report Server ID")
                .Default(true)
                .Help("Enable FC17 Report Server ID function code handler.");
        }

        if (Symbols.NxmodbusServer.Value)
        {
            NxmodbusFuncReadwriteHoldings = this.Config<bool>("NXMODBUS_FUNC_READWRITE_HOLDINGS")
                .Prompt("FC23 Read/Write Multiple Holding Registers")
                .Default(true)
                .Help("Enable FC23 Read/Write Multiple Holding Registers\nfunction code handler.");
        }
    }
}
