using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Interpreters.Lua;

internal sealed class LuaMenu : Menu
{
    public Config<bool> InterpretersLua { get; private set; } = null!;
    public Config<string> InterpretersLuaVersion { get; private set; } = null!;
    public Config<bool> InterpretersLuaCorelibs { get; private set; } = null!;
    public Config<string> InterpretersLuaPath { get; private set; } = null!;
    public Config<string> InterpretersLuaCpath { get; private set; } = null!;
    public Config<bool> InterpretersLua32bit { get; private set; } = null!;
    public Config<int> InterpretersLuaPriority { get; private set; } = null!;
    public Config<int> InterpretersLuaStacksize { get; private set; } = null!;
    public Config<int> InterpretersLuaIobufsize { get; private set; } = null!;

    internal LuaMenu()
    {
        InterpretersLua = this.Config<bool>("INTERPRETERS_LUA", isMenu: true)
            .Prompt("Lua interpreter support")
            .Default(false)
            .Help("Embed Lua language interpreter.\nSelect the Lua version with the INTERPRETERS_LUA_VERSION config.\nA math library is required. Use the LIBM config or a toolchain library.\nIt's suggested to enable the SYSTEM_READLINE and LIBC_FLOATINGPOINT configs.");
        if (Symbols.InterpretersLua.Value)
        {
            Symbols.ArchSetjmpH.Value = true;
            Symbols.LibcLocale.Value = true;
        }

        if (InterpretersLua.Value)
        {
            InterpretersLuaVersion = this.Config<string>("INTERPRETERS_LUA_VERSION")
                .Prompt("Lua interpreter version")
                .Default("5.4.0")
                .Help("Lua release version to fetch and build.\nVersions 5.2.0 and up are supported.");

            InterpretersLuaCorelibs = this.Config<bool>("INTERPRETERS_LUA_CORELIBS")
                .Prompt("Load core Lua modules")
                .Default(true)
                .Help("Load core Lua modules like \"os\", \"string\", and \"table\".");
            if (Symbols.InterpretersLuaCorelibs.Value)
            {
                Symbols.SystemSystem.Value = true;
            }

            InterpretersLuaPath = this.Config<string>("INTERPRETERS_LUA_PATH")
                .Prompt("Lua modules search path")
                .Help("Override default package.path search path for Lua modules.");

            InterpretersLuaCpath = this.Config<string>("INTERPRETERS_LUA_CPATH")
                .Prompt("Lua C modules search path")
                .Help("Override default package.cpath search path for C modules.");

            InterpretersLua32bit = this.Config<bool>("INTERPRETERS_LUA_32BIT")
                .Prompt("Use 32-bit integers and floats")
                .Default(true)
                .Help("\"Use int and float instead of long and double for Lua numbers.\"");

            InterpretersLuaPriority = this.Config<int>("INTERPRETERS_LUA_PRIORITY")
                .Prompt("Lua interpreter priority")
                .Default(100)
                .Help("Task priority of the Lua interpreter main task.");

            InterpretersLuaStacksize = this.Config<int>("INTERPRETERS_LUA_STACKSIZE")
                .Prompt("Lua interpreter stack size")
                .Default(32768)
                .Help("Size of the stack allocated for the Lua interpreter main task.");

            InterpretersLuaIobufsize = this.Config<int>("INTERPRETERS_LUA_IOBUFSIZE")
                .Prompt("I/O buffer size")
                .Default(1024)
                .Help("Size of the statically allocated I/O buffer.");
        }
    }
}
