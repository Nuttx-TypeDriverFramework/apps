using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Microros;

internal sealed class MicrorosMenu : Menu
{
    public enum TransportMethod { Udp, Serial }
    public Config<bool> SystemMicroros { get; private set; } = null!;
    public Config<string> MicrorosDistro { get; private set; } = null!;
    public Choice<TransportMethod> SelectedTransportMethod { get; private set; } = null!;
    public Config<string> MicrorosAgentIp { get; private set; } = null!;
    public Config<int> MicrorosAgentPort { get; private set; } = null!;
    public Config<string> MicrorosSerialDevice { get; private set; } = null!;
    public Config<int> MicrorosSerialBaud { get; private set; } = null!;
    public Config<int> MicrorosMaxNodes { get; private set; } = null!;
    public Config<int> MicrorosMaxPublishers { get; private set; } = null!;
    public Config<int> MicrorosMaxSubscriptions { get; private set; } = null!;
    public Config<int> MicrorosMaxServices { get; private set; } = null!;
    public Config<int> MicrorosMaxClients { get; private set; } = null!;

    internal MicrorosMenu()
    {
        if (Symbols.NetUdp.Value || Symbols.SerialTermios.Value)
        {
            SystemMicroros = this.Config<bool>("SYSTEM_MICROROS", isMenu: true)
                .Prompt("micro-ROS Integration")
                .Default(false)
                .Help("Enable micro-ROS integration for NuttX RTOS. Provides a ROS 2\nclient library for embedded and real-time systems.");
        }

        if (SystemMicroros.Value)
        {
            MicrorosDistro = this.Config<string>("MICROROS_DISTRO")
                .Prompt("ROS 2 Distribution")
                .Default("jazzy")
                .Help("Specifies the ROS 2 distribution branch (e.g., humble, jazzy, kilted).\nThis determines which versions of micro-ROS packages are fetched.");

            SelectedTransportMethod = this.Choice<TransportMethod>(choice =>
            {
                choice.Prompt("Transport Method");
                choice.Default(TransportMethod.Udp);

                choice.Option(TransportMethod.Udp, "MICROROS_TRANSPORT_UDP", "UDP Transport")
                    .Help("Use UDP socket for communication with micro-ROS agent.");

                if (Symbols.SerialTermios.Value)
                {
                    choice.Option(TransportMethod.Serial, "MICROROS_TRANSPORT_SERIAL", "Serial Transport")
                        .Help("Use serial (UART/USB-CDC) for communication with micro-ROS agent.");
                }
            });

            if (SelectedTransportMethod.Is(TransportMethod.Udp))
            {
                MicrorosAgentIp = this.Config<string>("MICROROS_AGENT_IP")
                    .Prompt("Agent IP Address")
                    .Default("10.42.0.214")
                    .Help("IP address of the micro-ROS agent.");

                MicrorosAgentPort = this.Config<int>("MICROROS_AGENT_PORT")
                    .Prompt("Agent Port")
                    .Default(8888)
                    .Help("UDP port of the micro-ROS agent.");
            }

            if (SelectedTransportMethod.Is(TransportMethod.Serial))
            {
                MicrorosSerialDevice = this.Config<string>("MICROROS_SERIAL_DEVICE")
                    .Prompt("Serial Device Path")
                    .Default("/dev/ttyS0")
                    .Help("Serial device to use for transport (e.g., /dev/ttyS0, /dev/ttyACM0).");

                MicrorosSerialBaud = this.Config<int>("MICROROS_SERIAL_BAUD")
                    .Prompt("Serial Baud Rate")
                    .Default(115200)
                    .Help("Baud rate for serial communication.");
            }

            MicrorosMaxNodes = this.Config<int>("MICROROS_MAX_NODES")
                .Prompt("Maximum Nodes")
                .Default(1)
                .Help("Maximum number of ROS nodes that can be created.");

            MicrorosMaxPublishers = this.Config<int>("MICROROS_MAX_PUBLISHERS")
                .Prompt("Maximum Publishers")
                .Default(5)
                .Help("Maximum number of publishers per node.");

            MicrorosMaxSubscriptions = this.Config<int>("MICROROS_MAX_SUBSCRIPTIONS")
                .Prompt("Maximum Subscriptions")
                .Default(5)
                .Help("Maximum number of subscriptions per node.");

            MicrorosMaxServices = this.Config<int>("MICROROS_MAX_SERVICES")
                .Prompt("Maximum Services")
                .Default(1)
                .Help("Maximum number of services per node.");

            MicrorosMaxClients = this.Config<int>("MICROROS_MAX_CLIENTS")
                .Prompt("Maximum Clients")
                .Default(1)
                .Help("Maximum number of service clients per node.");
        }
    }
}
