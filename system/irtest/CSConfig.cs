using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Irtest;

internal sealed class IrtestMenu : Menu
{
    public Config<Tristate> SystemIrtest { get; private set; } = null!;
    public Config<string> SystemIrtestProgname { get; private set; } = null!;
    public Config<int> SystemIrtestPriority { get; private set; } = null!;
    public Config<int> SystemIrtestStacksize { get; private set; } = null!;
    public Config<int> SystemIrtestMaxNirdev { get; private set; } = null!;
    public Config<int> SystemIrtestMaxSirdata { get; private set; } = null!;

    internal IrtestMenu()
    {
        if (Symbols.DriversRc.Value)
        {
            SystemIrtest = this.Config<Tristate>("SYSTEM_IRTEST")
                .Prompt("IR driver test")
                .Default(static () => false)
                .Help("Enable the IR driver test");
        }

        if (Symbols.SystemIrtest.Raw)
        {
            SystemIrtestProgname = this.Config<string>("SYSTEM_IRTEST_PROGNAME")
                .Prompt("Program name")
                .Default("irtest")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SystemIrtestPriority = this.Config<int>("SYSTEM_IRTEST_PRIORITY")
                .Prompt("IR driver test task priority")
                .Default(100);

            SystemIrtestStacksize = this.Config<int>("SYSTEM_IRTEST_STACKSIZE")
                .Prompt("IR driver test stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SystemIrtestMaxNirdev = this.Config<int>("SYSTEM_IRTEST_MAX_NIRDEV")
                .Prompt("The Maximum number of IR devices supported")
                .Default(2);

            SystemIrtestMaxSirdata = this.Config<int>("SYSTEM_IRTEST_MAX_SIRDATA")
                .Prompt("The Maximum size of sending data in nwords (4 bytes)")
                .Default(64);
        }
    }
}
