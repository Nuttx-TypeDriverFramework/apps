using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Tmp112;

internal sealed class Tmp112Menu : Menu
{
    public Config<Tristate> ExamplesTmp112 { get; private set; } = null!;
    public Config<string> ExamplesTmp112Progname { get; private set; } = null!;
    public Config<int> ExamplesTmp112Priority { get; private set; } = null!;
    public Config<int> ExamplesTmp112Stacksize { get; private set; } = null!;
    public Config<string> ExamplesTmp112Devpath { get; private set; } = null!;

    internal Tmp112Menu()
    {
        if (Symbols.SensorsTmp112.Value)
        {
            ExamplesTmp112 = this.Config<Tristate>("EXAMPLES_TMP112")
                .Prompt("TMP112 temperature sensor example")
                .Default(static () => false)
                .Help("Enable the TMP112 example");
        }

        if (Symbols.ExamplesTmp112.Raw)
        {
            ExamplesTmp112Progname = this.Config<string>("EXAMPLES_TMP112_PROGNAME")
                .Prompt("Program name")
                .Default("tmp112")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesTmp112Priority = this.Config<int>("EXAMPLES_TMP112_PRIORITY")
                .Prompt("TMP112 task priority")
                .Default(100);

            ExamplesTmp112Stacksize = this.Config<int>("EXAMPLES_TMP112_STACKSIZE")
                .Prompt("TMP112 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesTmp112Devpath = this.Config<string>("EXAMPLES_TMP112_DEVPATH")
                .Prompt("TMP112 device path")
                .Default("/dev/temp0")
                .Help("The default path to the TMP112 temperature sensor device");
        }
    }
}
