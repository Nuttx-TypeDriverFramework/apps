using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Bmi160;

internal sealed class Bmi160Menu : Menu
{
    public Config<bool> ExamplesSixaxis { get; private set; } = null!;
    public Config<bool> ExamplesSixaxisUorb { get; private set; } = null!;
    public Config<string> ExamplesSixaxisProgname { get; private set; } = null!;
    public Config<int> ExamplesSixaxisPriority { get; private set; } = null!;
    public Config<int> ExamplesSixaxisStacksize { get; private set; } = null!;

    internal Bmi160Menu()
    {
        if (Symbols.SensorsBmi160.Value)
        {
            ExamplesSixaxis = this.Config<bool>("EXAMPLES_SIXAXIS")
                .Prompt("BMI160 sensor example")
                .Default(false)
                .Help("Enable the 6 axis sensor example");
        }

        if (ExamplesSixaxis.Value)
        {
            if (Symbols.SensorsBmi160Uorb.Value)
            {
                ExamplesSixaxisUorb = this.Config<bool>("EXAMPLES_SIXAXIS_UORB")
                    .Prompt("BMI160 sensor uorb example")
                    .Default(false)
                    .Help("Enables Work with the UORB or Character Device interface.\nIf not set, the Character Device is used by default.");
            }

            ExamplesSixaxisProgname = this.Config<string>("EXAMPLES_SIXAXIS_PROGNAME")
                .Prompt("Program name")
                .Default("sixaxis")
                .Help("This is the name of the program that will be use when the NSH ELF\nprogram is installed.");

            ExamplesSixaxisPriority = this.Config<int>("EXAMPLES_SIXAXIS_PRIORITY")
                .Prompt("sixaxis task priority")
                .Default(100);

            ExamplesSixaxisStacksize = this.Config<int>("EXAMPLES_SIXAXIS_STACKSIZE")
                .Prompt("sixaxis stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
