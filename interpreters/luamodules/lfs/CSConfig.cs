using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Interpreters.Luamodules.Lfs;

internal sealed class LfsMenu : Menu
{
    public Config<bool> LuaLfsModule { get; private set; } = null!;
    public Config<string> LuaLfsVersion { get; private set; } = null!;

    internal LfsMenu()
    {
        if (Symbols.InterpretersLua.Value)
        {
            LuaLfsModule = this.Config<bool>("LUA_LFS_MODULE")
                .Prompt("Lua file system module")
                .Default(false)
                .Help("LUA file system module");
        }

        if (LuaLfsModule.Value)
        {
            LuaLfsVersion = this.Config<string>("LUA_LFS_VERSION")
                .Prompt("LFS version")
                .Default("1_8_0")
                .Help("Luv release version to fetch and build.");
        }
    }
}
