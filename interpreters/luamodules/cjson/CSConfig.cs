using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Interpreters.Luamodules.Cjson;

internal sealed class CjsonMenu : Menu
{
    public Config<bool> LuaCjsonModule { get; private set; } = null!;
    public Config<string> LuaCjsonVersion { get; private set; } = null!;

    internal CjsonMenu()
    {
        if (Symbols.InterpretersLua.Value)
        {
            LuaCjsonModule = this.Config<bool>("LUA_CJSON_MODULE")
                .Prompt("Lua cjson module")
                .Default(false)
                .Help("LUA cjson module");
        }

        if (LuaCjsonModule.Value)
        {
            LuaCjsonVersion = this.Config<string>("LUA_CJSON_VERSION")
                .Prompt("lua csjon version")
                .Default("2.1.0.9")
                .Help("Lua cjson module from luarocks.");
        }
    }
}
