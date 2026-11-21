using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.RfidReaduid;

internal sealed class RfidReaduidMenu : Menu
{
    public Config<Tristate> ExamplesRfidReaduid { get; private set; } = null!;
    public Config<string> ExamplesRfidReaduidProgname { get; private set; } = null!;
    public Config<int> ExamplesRfidReaduidPriority { get; private set; } = null!;
    public Config<int> ExamplesRfidReaduidStacksize { get; private set; } = null!;

    internal RfidReaduidMenu()
    {
        if (Symbols.ClMfrc522.Value)
        {
            ExamplesRfidReaduid = this.Config<Tristate>("EXAMPLES_RFID_READUID")
                .Prompt("RFID Read UID example")
                .Default(static () => false)
                .Help("Enable the RFID READUID example");
        }

        if (Symbols.ExamplesRfidReaduid.Raw)
        {
            ExamplesRfidReaduidProgname = this.Config<string>("EXAMPLES_RFID_READUID_PROGNAME")
                .Prompt("Program name")
                .Default("rfid_readuid")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesRfidReaduidPriority = this.Config<int>("EXAMPLES_RFID_READUID_PRIORITY")
                .Prompt("RFID Read UID task priority")
                .Default(100);

            ExamplesRfidReaduidStacksize = this.Config<int>("EXAMPLES_RFID_READUID_STACKSIZE")
                .Prompt("RFID Read UID stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
