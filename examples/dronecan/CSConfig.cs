using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Dronecan;

internal sealed class DronecanMenu : Menu
{
    public Config<Tristate> ExamplesDronecan { get; private set; } = null!;
    public Config<string> ExamplesDronecanDevpath { get; private set; } = null!;
    public Config<int> ExamplesDronecanNodeId { get; private set; } = null!;
    public Config<string> ExamplesDronecanAppNodeName { get; private set; } = null!;
    public Config<int> ExamplesDronecanNodeMemPoolSize { get; private set; } = null!;
    public Config<int> ExamplesDronecanDaemonPriority { get; private set; } = null!;
    public Config<int> ExamplesDronecanStacksize { get; private set; } = null!;

    internal DronecanMenu()
    {
        if (Symbols.CanutilsLibdronecan.Value)
        {
            ExamplesDronecan = this.Config<Tristate>("EXAMPLES_DRONECAN")
                .Prompt("DroneCAN example")
                .Default(static () => false)
                .Help("Enable the LIBDRONECAN example");
        }

        if (Symbols.ExamplesDronecan.Raw)
        {
            if (Symbols.Can.Value)
            {
                ExamplesDronecanDevpath = this.Config<string>("EXAMPLES_DRONECAN_DEVPATH")
                    .Prompt("Device Path")
                    .Default("/dev/can0")
                    .Help("The device path");
            }

            ExamplesDronecanNodeId = this.Config<int>("EXAMPLES_DRONECAN_NODE_ID")
                .Prompt("Node ID")
                .Default(1)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("127"))
                .Help("Specifies the node's ID");

            ExamplesDronecanAppNodeName = this.Config<string>("EXAMPLES_DRONECAN_APP_NODE_NAME")
                .Prompt("Node name")
                .Default("org.dronecan.nuttx.demo")
                .Help("app node name");

            ExamplesDronecanNodeMemPoolSize = this.Config<int>("EXAMPLES_DRONECAN_NODE_MEM_POOL_SIZE")
                .Prompt("Node Memory Pool Size")
                .Default(1024)
                .Help("Specifies the node's memory pool size");

            ExamplesDronecanDaemonPriority = this.Config<int>("EXAMPLES_DRONECAN_DAEMON_PRIORITY")
                .Prompt("daemon task priority")
                .Default(100);

            ExamplesDronecanStacksize = this.Config<int>("EXAMPLES_DRONECAN_STACKSIZE")
                .Prompt("canard stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
