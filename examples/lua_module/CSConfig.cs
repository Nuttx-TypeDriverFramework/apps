using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.LuaModule;

internal sealed class LuaModuleMenu : Menu
{
    public Config<Tristate> ExamplesLuaModule { get; private set; } = null!;

    internal LuaModuleMenu()
    {
        ExamplesLuaModule = this.Config<Tristate>("EXAMPLES_LUA_MODULE")
            .Prompt("Lua module example")
            .Default(static () => false)
            .Help("Enable the Lua module example");
    }
}
