using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Batterydump;

internal sealed class BatterydumpMenu : Menu
{
    public Config<Tristate> SystemBatterydump { get; private set; } = null!;
    public Config<string> SystemBatterydumpProgname { get; private set; } = null!;
    public Config<int> SystemBatterydumpPriority { get; private set; } = null!;
    public Config<int> SystemBatterydumpStacksize { get; private set; } = null!;

    internal BatterydumpMenu()
    {
        SystemBatterydump = this.Config<Tristate>("SYSTEM_BATTERYDUMP")
            .Prompt("Battery dump system tool")
            .Default(static () => false)
            .Help("Enable the battery dump");

        if (Symbols.SystemBatterydump.Raw)
        {
            SystemBatterydumpProgname = this.Config<string>("SYSTEM_BATTERYDUMP_PROGNAME")
                .Prompt("Program name")
                .Default("batterydump")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SystemBatterydumpPriority = this.Config<int>("SYSTEM_BATTERYDUMP_PRIORITY")
                .Prompt("Battery dump task priority")
                .Default(100);

            SystemBatterydumpStacksize = this.Config<int>("SYSTEM_BATTERYDUMP_STACKSIZE")
                .Prompt("Battery dump stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
