using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Ina219;

internal sealed class Ina219Menu : Menu
{
    public Config<Tristate> ExamplesIna219 { get; private set; } = null!;
    public Config<string> ExamplesIna219Progname { get; private set; } = null!;
    public Config<int> ExamplesIna219Priority { get; private set; } = null!;
    public Config<int> ExamplesIna219Stacksize { get; private set; } = null!;

    internal Ina219Menu()
    {
        if (Symbols.SensorsIna219.Value)
        {
            ExamplesIna219 = this.Config<Tristate>("EXAMPLES_INA219")
                .Prompt("INA219 example")
                .Default(static () => false)
                .Help("Enable the INA219 example");
        }

        if (Symbols.ExamplesIna219.Raw)
        {
            ExamplesIna219Progname = this.Config<string>("EXAMPLES_INA219_PROGNAME")
                .Prompt("Program name")
                .Default("ina219")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesIna219Priority = this.Config<int>("EXAMPLES_INA219_PRIORITY")
                .Prompt("INA219 task priority")
                .Default(100);

            ExamplesIna219Stacksize = this.Config<int>("EXAMPLES_INA219_STACKSIZE")
                .Prompt("INA219 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
