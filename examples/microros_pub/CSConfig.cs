using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.MicrorosPub;

internal sealed class MicrorosPubMenu : Menu
{
    public Config<Tristate> ExamplesMicrorosPub { get; private set; } = null!;
    public Config<string> ExamplesMicrorosPubProgname { get; private set; } = null!;
    public Config<int> ExamplesMicrorosPubPriority { get; private set; } = null!;
    public Config<int> ExamplesMicrorosPubStacksize { get; private set; } = null!;

    internal MicrorosPubMenu()
    {
        if (Symbols.SystemMicroros.Value)
        {
            ExamplesMicrorosPub = this.Config<Tristate>("EXAMPLES_MICROROS_PUB")
                .Prompt("micro-ROS int32 publisher example")
                .Default(static () => false)
                .Help("Minimal micro-ROS publisher that creates a node and publishes\nan std_msgs/Int32 every second on the topic /nuttx_pub.  Used\nto validate the NuttX-native transport layer end-to-end with\na micro-ROS agent.");
        }

        if (Symbols.ExamplesMicrorosPub.Raw)
        {
            ExamplesMicrorosPubProgname = this.Config<string>("EXAMPLES_MICROROS_PUB_PROGNAME")
                .Prompt("Program name")
                .Default("microros_pub");

            ExamplesMicrorosPubPriority = this.Config<int>("EXAMPLES_MICROROS_PUB_PRIORITY")
                .Prompt("micro-ROS pub task priority")
                .Default(100);

            ExamplesMicrorosPubStacksize = this.Config<int>("EXAMPLES_MICROROS_PUB_STACKSIZE")
                .Prompt("micro-ROS pub stack size")
                .Default(8192);
        }
    }
}
