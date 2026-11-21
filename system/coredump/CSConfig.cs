using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Coredump;

internal sealed class CoredumpMenu : Menu
{
    public Config<Tristate> SystemCoredump { get; private set; } = null!;
    public Config<int> SystemCoredumpStacksize { get; private set; } = null!;
    public Config<int> SystemCoredumpPriority { get; private set; } = null!;
    public Config<int> SystemCoredumpSwapbufferSize { get; private set; } = null!;
    public Config<bool> SystemCoredumpRestore { get; private set; } = null!;
    public Config<string> SystemCoredumpDevpath { get; private set; } = null!;

    internal CoredumpMenu()
    {
        if (Symbols.Coredump.Value)
        {
            SystemCoredump = this.Config<Tristate>("SYSTEM_COREDUMP", isMenu: true)
                .Prompt("Coredump tool capture system status")
                .Default(static () => false);
        }

        if (Symbols.SystemCoredump.Raw)
        {
            SystemCoredumpStacksize = this.Config<int>("SYSTEM_COREDUMP_STACKSIZE")
                .Prompt("coredump stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("This is the stack size that will be used when starting the coredump.");

            SystemCoredumpPriority = this.Config<int>("SYSTEM_COREDUMP_PRIORITY")
                .Prompt("coredump priority")
                .Default(254)
                .Help("This is the task priority that will be used when starting the coredump.");

            SystemCoredumpSwapbufferSize = this.Config<int>("SYSTEM_COREDUMP_SWAPBUFFER_SIZE")
                .Prompt("coredump read/write swap buffer size")
                .Default(16384)
                .Help("The coredump read/write swap buffer size in bytes.");

            SystemCoredumpRestore = this.Config<bool>("SYSTEM_COREDUMP_RESTORE")
                .Prompt("coredump restore from block/mtd device to filesystem")
                .Default(static () => Symbols.BoardCoredumpBlkdev.Value || Symbols.BoardCoredumpMtddev.Value)
                .Help("Userspace restore from block/mtd device to specific filesystem path.");

            if (SystemCoredumpRestore.Value)
            {
                SystemCoredumpDevpath = this.Config<string>("SYSTEM_COREDUMP_DEVPATH")
                    .Prompt("coredump block device path to restore")
                    .Default(static () => Symbols.BoardCoredumpDevpath.Raw, when: static () => Symbols.BoardCoredumpBlkdev.Value || Symbols.BoardCoredumpMtddev.Value)
                    .Help("This is the block device path to restore.");
            }
        }
    }
}
