using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Interpreters.Luamodules.Luv;

internal sealed class LuvMenu : Menu
{
    public Config<bool> LuaLuvModule { get; private set; } = null!;
    public Config<string> LuaLuvVersion { get; private set; } = null!;

    internal LuvMenu()
    {
        if (Symbols.InterpretersLua.Value && Symbols.Libuv.Value)
        {
            if (Symbols.LibcExecfuncs.Value)
            {
                if (Symbols.LibcNetdb.Value)
                {
                    if (Symbols.Net.Value)
                    {
                        if (Symbols.NetdevIfindex.Value)
                        {
                            if (Symbols.NetSockopts.Value)
                            {
                                if (Symbols.NetTcp.Value)
                                {
                                    if (Symbols.NetUdp.Value)
                                    {
                                        if (Symbols.PseudofsSoftlinks.Value)
                                        {
                                            if (Symbols.SchedHaveParent.Value)
                                            {
                                                LuaLuvModule = this.Config<bool>("LUA_LUV_MODULE")
                                                    .Prompt("Lua Luv module")
                                                    .Default(false)
                                                    .Help("Bare libuv bindings for Lua");
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        if (LuaLuvModule.Value)
        {
            LuaLuvVersion = this.Config<string>("LUA_LUV_VERSION")
                .Prompt("Luv version")
                .Default("1.44.2-1")
                .Help("Luv release version to fetch and build.");
        }
    }
}
