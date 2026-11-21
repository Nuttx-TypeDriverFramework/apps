using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Flatbuffers;

internal sealed class FlatbuffersMenu : Menu
{
    public Config<bool> SystemFlatbuffers { get; private set; } = null!;

    internal FlatbuffersMenu()
    {
        SystemFlatbuffers = this.Config<bool>("SYSTEM_FLATBUFFERS")
            .Prompt("flatbuffers")
            .Default(false)
            .Help("Enable flatbuffers.");
    }
}
