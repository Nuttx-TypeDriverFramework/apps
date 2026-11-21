using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Fdt;

internal sealed class FdtMenu : Menu
{
    public Config<bool> SystemFdt { get; private set; } = null!;
    public Config<bool> SystemFdtdump { get; private set; } = null!;
    public Config<int> SystemFdtdumpStacksize { get; private set; } = null!;
    public Config<int> SystemFdtdumpPriority { get; private set; } = null!;
    public Config<bool> SystemFdtget { get; private set; } = null!;
    public Config<int> SystemFdtgetStacksize { get; private set; } = null!;
    public Config<int> SystemFdtgetPriority { get; private set; } = null!;
    public Config<bool> SystemFdtput { get; private set; } = null!;
    public Config<int> SystemFdtputStacksize { get; private set; } = null!;
    public Config<int> SystemFdtputPriority { get; private set; } = null!;
    public Config<bool> SystemFdtoverlay { get; private set; } = null!;
    public Config<int> SystemFdtoverlayStacksize { get; private set; } = null!;
    public Config<int> SystemFdtoverlayPriority { get; private set; } = null!;

    internal FdtMenu()
    {
        SystemFdt = this.Config<bool>("SYSTEM_FDT")
            .Default(false)
            .Help("Enable support for fdt utility tools.");

        if (Symbols.LibcFdt.Value)
        {
            SystemFdtdump = this.Config<bool>("SYSTEM_FDTDUMP")
                .Prompt("system fdtdump command")
                .Default(false)
                .Help("Enable fdtdump cmd.");
            if (Symbols.SystemFdtdump.Value)
            {
                Symbols.SystemFdt.Value = true;
            }

            if (SystemFdtdump.Value)
            {
                SystemFdtdumpStacksize = this.Config<int>("SYSTEM_FDTDUMP_STACKSIZE")
                    .Prompt("fdtdump stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                    .Help("The size of stack allocated for the fdtdump task.");

                SystemFdtdumpPriority = this.Config<int>("SYSTEM_FDTDUMP_PRIORITY")
                    .Prompt("fdtdump priority")
                    .Default(100)
                    .Help("The priority of the fdtdump task.");
            }

            SystemFdtget = this.Config<bool>("SYSTEM_FDTGET")
                .Prompt("system fdtget command")
                .Default(false)
                .Help("Enable fdtget cmd.");
            if (Symbols.SystemFdtget.Value)
            {
                Symbols.SystemFdt.Value = true;
            }

            if (SystemFdtget.Value)
            {
                SystemFdtgetStacksize = this.Config<int>("SYSTEM_FDTGET_STACKSIZE")
                    .Prompt("fdtget stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                    .Help("The size of stack allocated for the fdtget task.");

                SystemFdtgetPriority = this.Config<int>("SYSTEM_FDTGET_PRIORITY")
                    .Prompt("fdtget priority")
                    .Default(100)
                    .Help("The priority of the fdtget task.");
            }

            SystemFdtput = this.Config<bool>("SYSTEM_FDTPUT")
                .Prompt("system fdtput command")
                .Default(false)
                .Help("Enable fdtput cmd.");
            if (Symbols.SystemFdtput.Value)
            {
                Symbols.SystemFdt.Value = true;
            }

            if (SystemFdtput.Value)
            {
                SystemFdtputStacksize = this.Config<int>("SYSTEM_FDTPUT_STACKSIZE")
                    .Prompt("fdtput stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                    .Help("The size of stack allocated for the fdtput task.");

                SystemFdtputPriority = this.Config<int>("SYSTEM_FDTPUT_PRIORITY")
                    .Prompt("fdtput priority")
                    .Default(100)
                    .Help("The priority of the fdtput task.");
            }

            SystemFdtoverlay = this.Config<bool>("SYSTEM_FDTOVERLAY")
                .Prompt("system fdtoverlay command")
                .Default(false)
                .Help("Enable fdtoverlay cmd.");
            if (Symbols.SystemFdtoverlay.Value)
            {
                Symbols.SystemFdt.Value = true;
            }

            if (SystemFdtoverlay.Value)
            {
                SystemFdtoverlayStacksize = this.Config<int>("SYSTEM_FDTOVERLAY_STACKSIZE")
                    .Prompt("fdtoverlay stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                    .Help("The size of stack allocated for the fdtoverlay task.");

                SystemFdtoverlayPriority = this.Config<int>("SYSTEM_FDTOVERLAY_PRIORITY")
                    .Prompt("fdtoverlay priority")
                    .Default(100)
                    .Help("The priority of the fdtoverlay task.");
            }
        }
    }
}
