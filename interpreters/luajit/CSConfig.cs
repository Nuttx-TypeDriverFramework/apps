using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Interpreters.Luajit;

internal sealed class LuajitMenu : Menu
{
    public Config<Tristate> InterpretersLuajit { get; private set; } = null!;
    public Config<string> LuajitVersion { get; private set; } = null!;
    public Config<int> LuajitPriority { get; private set; } = null!;
    public Config<int> LuajitStacksize { get; private set; } = null!;
    public Config<string> LuajitAllocSectionName { get; private set; } = null!;
    public Config<Hex> LuajitAllocSize { get; private set; } = null!;
    public Config<string> LuajitMcodeSectionName { get; private set; } = null!;
    public Config<Hex> LuajitMcodeSize { get; private set; } = null!;

    internal LuajitMenu()
    {
        InterpretersLuajit = this.Config<Tristate>("INTERPRETERS_LUAJIT")
            .Prompt("LuaJIT")
            .Default(static () => false);

        if (Symbols.InterpretersLuajit.Raw)
        {
            LuajitVersion = this.Config<string>("LUAJIT_VERSION")
                .Prompt("LuaJIT version")
                .Default("03080b795aa3496ed62d4a0697c9f4767e7ca7e5");

            LuajitPriority = this.Config<int>("LUAJIT_PRIORITY")
                .Prompt("LuaJIT REPL priority")
                .Default(100);

            LuajitStacksize = this.Config<int>("LUAJIT_STACKSIZE")
                .Prompt("LuaJIT REPL stack size")
                .Default(16384);

            LuajitAllocSectionName = this.Config<string>("LUAJIT_ALLOC_SECTION_NAME")
                .Prompt("Section name for Alloc heap")
                .Default(".luajitalloc")
                .Help("Allocation heap address for Lua objects.");

            LuajitAllocSize = this.Config<Hex>("LUAJIT_ALLOC_SIZE")
                .Prompt("Alloc heap size")
                .Default(static () => RuleValue.From("0x80000"))
                .Help("Allocation heap size for Lua objects.");

            LuajitMcodeSectionName = this.Config<string>("LUAJIT_MCODE_SECTION_NAME")
                .Prompt("Section name for MCode heap")
                .Default(".luajitmcode")
                .Help("Allocation heap address for JIT MCode traces.");

            LuajitMcodeSize = this.Config<Hex>("LUAJIT_MCODE_SIZE")
                .Prompt("MCode heap size")
                .Default(static () => RuleValue.From("0x1e000"))
                .Help("Allocation heap size for JIT MCode traces.");
        }
    }
}
