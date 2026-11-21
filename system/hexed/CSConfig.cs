using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Hexed;

internal sealed class HexedMenu : Menu
{
    public Config<Tristate> SystemHexed { get; private set; } = null!;
    public Config<int> SystemHexedStacksize { get; private set; } = null!;
    public Config<int> SystemHexedPriority { get; private set; } = null!;

    internal HexedMenu()
    {
        SystemHexed = this.Config<Tristate>("SYSTEM_HEXED", isMenu: true)
            .Prompt("Hex editor")
            .Default(static () => false)
            .Help("Enable support for the hexed command line hexadecial file editor");

        if (Symbols.SystemHexed.Raw)
        {
            SystemHexedStacksize = this.Config<int>("SYSTEM_HEXED_STACKSIZE")
                .Prompt("hexed stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The size of stack allocated for the hexed task.");

            SystemHexedPriority = this.Config<int>("SYSTEM_HEXED_PRIORITY")
                .Prompt("hexed priority")
                .Default(100)
                .Help("The priority of the hexed task.");
        }
    }
}
