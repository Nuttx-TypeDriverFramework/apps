using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Interpreters.Luamodules.Luasyslog;

internal sealed class LuasyslogMenu : Menu
{
    public Config<bool> LuaLsyslogModule { get; private set; } = null!;
    public Config<string> LuaLsyslogVersion { get; private set; } = null!;

    internal LuasyslogMenu()
    {
        if (Symbols.InterpretersLua.Value)
        {
            LuaLsyslogModule = this.Config<bool>("LUA_LSYSLOG_MODULE")
                .Prompt("Lua syslog module")
                .Default(false)
                .Help("LUA syslog module");
        }

        if (LuaLsyslogModule.Value)
        {
            LuaLsyslogVersion = this.Config<string>("LUA_LSYSLOG_VERSION")
                .Prompt("lsyslog version")
                .Default("2.0.1")
                .Help("Lua lsyslog module release version to fetch and build.");
        }
    }
}
