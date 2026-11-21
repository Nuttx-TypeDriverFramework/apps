using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Hex2bin;

internal sealed class Hex2binMenu : Menu
{
    public Config<Tristate> SystemHex2bin { get; private set; } = null!;
    public Config<bool> SystemHex2binBuiltin { get; private set; } = null!;
    public Config<int> SystemHex2binStacksize { get; private set; } = null!;
    public Config<int> SystemHex2binPriority { get; private set; } = null!;
    public Config<Hex> SystemHex2binBaseaddr { get; private set; } = null!;
    public Config<Hex> SystemHex2binEndpaddr { get; private set; } = null!;
    public Config<int> SystemHex2binSwap { get; private set; } = null!;
    public Config<bool> SystemHex2binUsage { get; private set; } = null!;
    public Config<bool> SystemHex2memBuiltin { get; private set; } = null!;
    public Config<int> SystemHex2memStacksize { get; private set; } = null!;
    public Config<int> SystemHex2memPriority { get; private set; } = null!;
    public Config<Hex> SystemHex2memBaseaddr { get; private set; } = null!;
    public Config<Hex> SystemHex2memEndpaddr { get; private set; } = null!;
    public Config<int> SystemHex2memSwap { get; private set; } = null!;
    public Config<bool> SystemHex2memUsage { get; private set; } = null!;

    internal Hex2binMenu()
    {
        SystemHex2bin = this.Config<Tristate>("SYSTEM_HEX2BIN", isMenu: true)
            .Prompt("Intel HEX to binary conversion")
            .Default(static () => false)
            .Help("Enable support for a logic to convert Intel HEX format to binary.");
        if (Symbols.SystemHex2bin.Raw)
        {
            Symbols.LibcHex2bin.Value = true;
        }

        if (Symbols.SystemHex2bin.Raw)
        {
            SystemHex2binBuiltin = this.Config<bool>("SYSTEM_HEX2BIN_BUILTIN")
                .Prompt("NSH hex2bin Built-In")
                .Default(false)
                .Help("By default, a flexible hex2bin library function built.  An NSH\nbuiltin function can also be generated to convert Intel HEX file\nto binary files.");

            if (SystemHex2binBuiltin.Value)
            {
                SystemHex2binStacksize = this.Config<int>("SYSTEM_HEX2BIN_STACKSIZE")
                    .Prompt("hex2bin stack size")
                    .Default(1536)
                    .Help("The size of stack allocated for the hex2bin task.");

                SystemHex2binPriority = this.Config<int>("SYSTEM_HEX2BIN_PRIORITY")
                    .Prompt("hex2bin priority")
                    .Default(100)
                    .Help("The priority of the hex2bin task.");

                SystemHex2binBaseaddr = this.Config<Hex>("SYSTEM_HEX2BIN_BASEADDR")
                    .Prompt("Binary base address")
                    .Default(static () => RuleValue.From("0x00000000"))
                    .Help("The default value of the base address argument.  Saves typing.");

                SystemHex2binEndpaddr = this.Config<Hex>("SYSTEM_HEX2BIN_ENDPADDR")
                    .Prompt("Binary base address")
                    .Default(static () => RuleValue.From("0x00000000"))
                    .Help("The default value of the end (plus 1) address argument.  Saves typing.");

                SystemHex2binSwap = this.Config<int>("SYSTEM_HEX2BIN_SWAP")
                    .Prompt("Swap bytes")
                    .Default(0)
                    .Range(static () => RuleValue.From("0"), static () => RuleValue.From("2"))
                    .Help("The default value of the swap argument.  (0) No swap, (1) swap bytes\nin 16-bit values, or (2) swap bytes in 32-bit values.");

                SystemHex2binUsage = this.Config<bool>("SYSTEM_HEX2BIN_USAGE")
                    .Prompt("hex2bin usage")
                    .Default(true)
                    .Help("You can save a little FLASH memory by suppressing usage\ninstructions.");
            }

            SystemHex2memBuiltin = this.Config<bool>("SYSTEM_HEX2MEM_BUILTIN")
                .Prompt("NSH hex2mem Built-In")
                .Default(false)
                .Help("By default, a flexible hex2bin library function built.  An NSH\nbuiltin function can also be generated to copy Intel HEX files\nto memory.");

            if (SystemHex2memBuiltin.Value)
            {
                SystemHex2memStacksize = this.Config<int>("SYSTEM_HEX2MEM_STACKSIZE")
                    .Prompt("hex2mem stack size")
                    .Default(1536)
                    .Help("The size of stack allocated for the hex2bin task.");

                SystemHex2memPriority = this.Config<int>("SYSTEM_HEX2MEM_PRIORITY")
                    .Prompt("hex2mem priority")
                    .Default(100)
                    .Help("The priority of the hex2bin task.");

                SystemHex2memBaseaddr = this.Config<Hex>("SYSTEM_HEX2MEM_BASEADDR")
                    .Prompt("Binary base address")
                    .Default(static () => RuleValue.From("0x00000000"))
                    .Help("The default value of the base address argument.  Saves typing.");

                SystemHex2memEndpaddr = this.Config<Hex>("SYSTEM_HEX2MEM_ENDPADDR")
                    .Prompt("Binary base address")
                    .Default(static () => RuleValue.From("0x00000000"))
                    .Help("The default value of the end (plus 1) address argument.  Saves typing.");

                SystemHex2memSwap = this.Config<int>("SYSTEM_HEX2MEM_SWAP")
                    .Prompt("Binary base address")
                    .Default(0)
                    .Range(static () => RuleValue.From("0"), static () => RuleValue.From("2"))
                    .Help("The default value of the swap argument.  (0) No swap, (1) swap bytes\nin 16-bit values, or (2) swap tbytes in 32-bit values.");

                SystemHex2memUsage = this.Config<bool>("SYSTEM_HEX2MEM_USAGE")
                    .Prompt("hex2mem usage")
                    .Default(true)
                    .Help("You can save a little FLASH memory by suppressing usage\ninstructions.");
            }
        }
    }
}
