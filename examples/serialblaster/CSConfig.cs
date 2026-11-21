using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Serialblaster;

internal sealed class SerialblasterMenu : Menu
{
    public Config<Tristate> ExamplesSerialblaster { get; private set; } = null!;
    public Config<int> ExamplesSerialblasterStacksize { get; private set; } = null!;
    public Config<int> ExamplesSerialblasterPriority { get; private set; } = null!;
    public Config<string> ExamplesSerialblasterDevpath { get; private set; } = null!;

    internal SerialblasterMenu()
    {
        ExamplesSerialblaster = this.Config<Tristate>("EXAMPLES_SERIALBLASTER")
            .Prompt("Serial Blaster example")
            .Default(static () => false)
            .Help("Enable the serial blaster example");

        if (Symbols.ExamplesSerialblaster.Raw)
        {
            ExamplesSerialblasterStacksize = this.Config<int>("EXAMPLES_SERIALBLASTER_STACKSIZE")
                .Prompt("CPU hog stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesSerialblasterPriority = this.Config<int>("EXAMPLES_SERIALBLASTER_PRIORITY")
                .Prompt("CPU hog task priority")
                .Default(50);

            ExamplesSerialblasterDevpath = this.Config<string>("EXAMPLES_SERIALBLASTER_DEVPATH")
                .Prompt("Serial device path")
                .Default("/dev/ttyS2")
                .Help("The default path to the serial device");
        }
    }
}
