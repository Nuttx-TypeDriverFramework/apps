using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.I2c;

internal sealed class I2cMenu : Menu
{
    public Config<Tristate> SystemI2ctool { get; private set; } = null!;
    public Config<int> I2ctoolMinbus { get; private set; } = null!;
    public Config<int> I2ctoolMaxbus { get; private set; } = null!;
    public Config<Hex> I2ctoolMinaddr { get; private set; } = null!;
    public Config<Hex> I2ctoolMaxaddr { get; private set; } = null!;
    public Config<Hex> I2ctoolMaxregaddr { get; private set; } = null!;
    public Config<int> I2ctoolDeffreq { get; private set; } = null!;

    internal I2cMenu()
    {
        if (Symbols.I2c.Value)
        {
            SystemI2ctool = this.Config<Tristate>("SYSTEM_I2CTOOL", isMenu: true)
                .Prompt("I2C tool")
                .Default(static () => false)
                .Help("Enable support for the I2C tool.");
            if (Symbols.SystemI2ctool.Raw)
            {
                Symbols.I2cDriver.Value = true;
            }
        }

        if (Symbols.SystemI2ctool.Raw)
        {
            I2ctoolMinbus = this.Config<int>("I2CTOOL_MINBUS")
                .Prompt("Minimum bus number")
                .Default(0)
                .Help("Smallest bus index supported by the hardware (default 0).");

            I2ctoolMaxbus = this.Config<int>("I2CTOOL_MAXBUS")
                .Prompt("Maximum bus number")
                .Default(3)
                .Help("Largest bus index supported by the hardware (default 3)");

            I2ctoolMinaddr = this.Config<Hex>("I2CTOOL_MINADDR")
                .Prompt("Minimum I2C address")
                .Default(static () => RuleValue.From("0x03"))
                .Help("Minimum 7-bit device address (default: 0x03)");

            I2ctoolMaxaddr = this.Config<Hex>("I2CTOOL_MAXADDR")
                .Prompt("Maximum I2C address")
                .Default(static () => RuleValue.From("0x77"))
                .Help("Largest 7-bit device address (default: 0x77)");

            I2ctoolMaxregaddr = this.Config<Hex>("I2CTOOL_MAXREGADDR")
                .Prompt("Maximum I2C register address")
                .Default(static () => RuleValue.From("0xff"))
                .Help("Largest I2C register address (default: 0xff)");

            I2ctoolDeffreq = this.Config<int>("I2CTOOL_DEFFREQ")
                .Prompt("Default I2C frequency")
                .Default(400000)
                .Help("Default I2C frequency (default: 400000)");
        }
    }
}
