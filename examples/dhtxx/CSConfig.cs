using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Dhtxx;

internal sealed class DhtxxMenu : Menu
{
    public Config<Tristate> ExamplesDhtxx { get; private set; } = null!;
    public Config<string> ExamplesDhtxxProgname { get; private set; } = null!;
    public Config<string> ExamplesDhtxxDevpath { get; private set; } = null!;
    public Config<int> ExamplesDhtxxPriority { get; private set; } = null!;
    public Config<int> ExamplesDhtxxStacksize { get; private set; } = null!;

    internal DhtxxMenu()
    {
        if (Symbols.SensorsDhtxx.Value)
        {
            ExamplesDhtxx = this.Config<Tristate>("EXAMPLES_DHTXX")
                .Prompt("Dhtxx sensor example")
                .Default(static () => false)
                .Help("Enable the dhtxx sensor example");
        }

        if (Symbols.ExamplesDhtxx.Raw)
        {
            ExamplesDhtxxProgname = this.Config<string>("EXAMPLES_DHTXX_PROGNAME")
                .Prompt("Program name")
                .Default("dhtxx")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesDhtxxDevpath = this.Config<string>("EXAMPLES_DHTXX_DEVPATH")
                .Prompt("Device path")
                .Default("/dev/hum0")
                .Help("The device path");

            ExamplesDhtxxPriority = this.Config<int>("EXAMPLES_DHTXX_PRIORITY")
                .Prompt("Dhtxx task priority")
                .Default(100);

            ExamplesDhtxxStacksize = this.Config<int>("EXAMPLES_DHTXX_STACKSIZE")
                .Prompt("Dhtxx stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
