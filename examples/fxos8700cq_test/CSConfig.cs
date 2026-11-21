using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Fxos8700cqTest;

internal sealed class Fxos8700cqTestMenu : Menu
{
    public Config<bool> ExamplesFxos8700cq { get; private set; } = null!;
    public Config<string> ExamplesFxos8700cqProgname { get; private set; } = null!;
    public Config<int> ExamplesFxos8700cqPriority { get; private set; } = null!;
    public Config<int> ExamplesFxos8700cqStacksize { get; private set; } = null!;

    internal Fxos8700cqTestMenu()
    {
        ExamplesFxos8700cq = this.Config<bool>("EXAMPLES_FXOS8700CQ")
            .Prompt("FXOS8700CQ motion sensor example")
            .Default(false)
            .Help("Enable the motion sensor example");
        if (Symbols.ExamplesFxos8700cq.Value)
        {
            Symbols.Sensors.Value = true;
            Symbols.SensorsFxos8700cq.Value = true;
        }

        if (ExamplesFxos8700cq.Value)
        {
            ExamplesFxos8700cqProgname = this.Config<string>("EXAMPLES_FXOS8700CQ_PROGNAME")
                .Prompt("Program name")
                .Default("fxos8700cq")
                .Help("This is the name of the program that will be use when the NSH ELF\nprogram is installed.");

            ExamplesFxos8700cqPriority = this.Config<int>("EXAMPLES_FXOS8700CQ_PRIORITY")
                .Prompt("fxos8700cq task priority")
                .Default(100);

            ExamplesFxos8700cqStacksize = this.Config<int>("EXAMPLES_FXOS8700CQ_STACKSIZE")
                .Prompt("fxos8700cq stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
