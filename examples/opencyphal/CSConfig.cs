using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Opencyphal;

internal sealed class OpencyphalMenu : Menu
{
    public Config<Tristate> ExamplesLibopencyphal { get; private set; } = null!;
    public Config<string> ExamplesLibopencyphalDev { get; private set; } = null!;
    public Config<int> ExamplesLibopencyphalNodeId { get; private set; } = null!;
    public Config<string> ExamplesLibopencyphalAppNodeName { get; private set; } = null!;
    public Config<int> ExamplesLibopencyphalNodeMemPoolSize { get; private set; } = null!;
    public Config<int> ExamplesLibopencyphalDaemonPriority { get; private set; } = null!;
    public Config<int> ExamplesLibopencyphalDaemonStackSize { get; private set; } = null!;

    internal OpencyphalMenu()
    {
        if (Symbols.CanutilsLibopencyphal.Value)
        {
            ExamplesLibopencyphal = this.Config<Tristate>("EXAMPLES_LIBOPENCYPHAL")
                .Prompt("OpenCyphal Cyphal/CAN example")
                .Default(static () => false)
                .Help("Enable the LIBOPENCYPHAL example");
        }

        if (Symbols.ExamplesLibopencyphal.Raw)
        {
            ExamplesLibopencyphalDev = this.Config<string>("EXAMPLES_LIBOPENCYPHAL_DEV")
                .Prompt("Device")
                .Default("can0")
                .Help("The device");

            ExamplesLibopencyphalNodeId = this.Config<int>("EXAMPLES_LIBOPENCYPHAL_NODE_ID")
                .Prompt("Node ID")
                .Default(1)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("127"))
                .Help("Specifies the node's ID");

            ExamplesLibopencyphalAppNodeName = this.Config<string>("EXAMPLES_LIBOPENCYPHAL_APP_NODE_NAME")
                .Prompt("Node name")
                .Default("org.apache.nuttx.demo")
                .Help("app node name");

            ExamplesLibopencyphalNodeMemPoolSize = this.Config<int>("EXAMPLES_LIBOPENCYPHAL_NODE_MEM_POOL_SIZE")
                .Prompt("Node Memory Pool Size")
                .Default(1024)
                .Help("Specifies the node's memory pool size");

            ExamplesLibopencyphalDaemonPriority = this.Config<int>("EXAMPLES_LIBOPENCYPHAL_DAEMON_PRIORITY")
                .Prompt("daemon task priority")
                .Default(100);

            ExamplesLibopencyphalDaemonStackSize = this.Config<int>("EXAMPLES_LIBOPENCYPHAL_DAEMON_STACK_SIZE")
                .Prompt("canard stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
