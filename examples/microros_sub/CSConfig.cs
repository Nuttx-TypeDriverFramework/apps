using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.MicrorosSub;

internal sealed class MicrorosSubMenu : Menu
{
    public Config<Tristate> ExamplesMicrorosSub { get; private set; } = null!;
    public Config<string> ExamplesMicrorosSubProgname { get; private set; } = null!;
    public Config<int> ExamplesMicrorosSubPriority { get; private set; } = null!;
    public Config<int> ExamplesMicrorosSubStacksize { get; private set; } = null!;

    internal MicrorosSubMenu()
    {
        if (Symbols.SystemMicroros.Value)
        {
            ExamplesMicrorosSub = this.Config<Tristate>("EXAMPLES_MICROROS_SUB")
                .Prompt("micro-ROS int32 subscriber example")
                .Default(static () => false)
                .Help("Minimal micro-ROS subscriber that creates a node, subscribes to\nthe topic /nuttx_sub with std_msgs/Int32, and prints each\nreceived value.  Drives an rclc_executor spin loop and is used\ntogether with microros_pub (or any external publisher) to\nvalidate the NuttX-native transport in the receive direction.");
        }

        if (Symbols.ExamplesMicrorosSub.Raw)
        {
            ExamplesMicrorosSubProgname = this.Config<string>("EXAMPLES_MICROROS_SUB_PROGNAME")
                .Prompt("Program name")
                .Default("microros_sub");

            ExamplesMicrorosSubPriority = this.Config<int>("EXAMPLES_MICROROS_SUB_PRIORITY")
                .Prompt("micro-ROS sub task priority")
                .Default(100);

            ExamplesMicrorosSubStacksize = this.Config<int>("EXAMPLES_MICROROS_SUB_STACKSIZE")
                .Prompt("micro-ROS sub stack size")
                .Default(8192);
        }
    }
}
