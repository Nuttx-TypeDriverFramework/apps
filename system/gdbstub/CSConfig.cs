using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Gdbstub;

internal sealed class GdbstubMenu : Menu
{
    public Config<Tristate> SystemGdbstub { get; private set; } = null!;
    public Config<int> SystemGdbstubStacksize { get; private set; } = null!;
    public Config<int> SystemGdbstubPriority { get; private set; } = null!;

    internal GdbstubMenu()
    {
        if (Symbols.LibGdbstub.Raw)
        {
            SystemGdbstub = this.Config<Tristate>("SYSTEM_GDBSTUB")
                .Prompt("GDBSTUB")
                .Help("Enable support for gdbstub.");
        }

        if (Symbols.SystemGdbstub.Raw)
        {
            SystemGdbstubStacksize = this.Config<int>("SYSTEM_GDBSTUB_STACKSIZE")
                .Prompt("gdbstub stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The size of stack allocated for the gdbstub task.");

            SystemGdbstubPriority = this.Config<int>("SYSTEM_GDBSTUB_PRIORITY")
                .Prompt("gdbstub priority")
                .Default(100)
                .Help("The priority of the gdbstub task.");
        }
    }
}
