using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Tools;

internal sealed class ToolsMenu : Menu
{
    public ToolsExtraToolsMenu ExtraTools { get; private set; } = null!;

    internal ToolsMenu()
    {
        ExtraTools = this.Add(new ToolsExtraToolsMenu());
    }
}

internal sealed class ToolsExtraToolsMenu : Menu
{
    public ToolsWasmBuildOptionsMenu WasmBuildOptions { get; private set; } = null!;

    internal ToolsExtraToolsMenu() : base("Extra Tools")
    {
        WasmBuildOptions = this.Add(new ToolsWasmBuildOptionsMenu());
    }
}

internal sealed class ToolsWasmBuildOptionsMenu : Menu
{
    public Config<bool> ToolsWasmBuild { get; private set; } = null!;

    internal ToolsWasmBuildOptionsMenu() : base("Wasm Build Options")
    {
        ToolsWasmBuild = this.Config<bool>("TOOLS_WASM_BUILD")
            .Prompt("Enable Wasm build support")
            .Default(false)
            .Help("If enabled, then then build system will trigger the Wasm build\nprocess. This will require the WASI-SDK to be installed on the\nhost system.");
    }
}
