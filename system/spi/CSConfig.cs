using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Spi;

internal sealed class SpiMenu : Menu
{
    public Config<Tristate> SystemSpitool { get; private set; } = null!;
    public Config<string> SpitoolProgname { get; private set; } = null!;
    public Config<int> SpitoolPriority { get; private set; } = null!;
    public Config<int> SpitoolStacksize { get; private set; } = null!;
    public Config<int> SpitoolMinbus { get; private set; } = null!;
    public Config<int> SpitoolMaxbus { get; private set; } = null!;
    public Config<int> SpitoolDeffreq { get; private set; } = null!;
    public Config<int> SpitoolDefcmd { get; private set; } = null!;
    public Config<int> SpitoolDefmode { get; private set; } = null!;
    public Config<int> SpitoolDefwidth { get; private set; } = null!;
    public Config<int> SpitoolDefwords { get; private set; } = null!;
    public Config<int> SpitoolDeftrans { get; private set; } = null!;

    internal SpiMenu()
    {
        if (Symbols.Spi.Value)
        {
            SystemSpitool = this.Config<Tristate>("SYSTEM_SPITOOL", isMenu: true)
                .Prompt("SPI tool")
                .Default(static () => false)
                .Help("Enable support for the SPI tool.");
            if (Symbols.SystemSpitool.Raw)
            {
                Symbols.SpiDriver.Value = true;
            }
        }

        if (Symbols.SystemSpitool.Raw)
        {
            SpitoolProgname = this.Config<string>("SPITOOL_PROGNAME")
                .Prompt("Program name")
                .Default("spi")
                .Help("This is the name of the program that will be used when the ELF\nprogram is installed.");

            SpitoolPriority = this.Config<int>("SPITOOL_PRIORITY")
                .Prompt("Task priority")
                .Default(100);

            SpitoolStacksize = this.Config<int>("SPITOOL_STACKSIZE")
                .Prompt("Stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SpitoolMinbus = this.Config<int>("SPITOOL_MINBUS")
                .Prompt("Minimum bus number")
                .Default(0)
                .Help("Smallest bus index supported by the hardware (default 0).");

            SpitoolMaxbus = this.Config<int>("SPITOOL_MAXBUS")
                .Prompt("Maximum bus number")
                .Default(3)
                .Help("Largest bus index supported by the hardware (default 3)");

            SpitoolDeffreq = this.Config<int>("SPITOOL_DEFFREQ")
                .Prompt("SPI frequency")
                .Default(4000000)
                .Help("Default SPI frequency (default: 4000000)");

            if (Symbols.SpiCmddata.Value)
            {
                SpitoolDefcmd = this.Config<int>("SPITOOL_DEFCMD")
                    .Prompt("CMD/DATA select")
                    .Default(0)
                    .Range(static () => RuleValue.From("0"), static () => RuleValue.From("1"))
                    .Help("Send in command or data mode\n0 = Data mode\n1 = Command mode");
            }

            SpitoolDefmode = this.Config<int>("SPITOOL_DEFMODE")
                .Prompt("SPI mode")
                .Default(0)
                .Help("Default SPI mode, where;\n0 = CPOL=0, CPHA=0\n1 = CPOL=0, CPHA=1\n2 = CPOL=1, CPHA=0\n3 = CPOL=1, CPHA=1");

            SpitoolDefwidth = this.Config<int>("SPITOOL_DEFWIDTH")
                .Prompt("SPI Bit width")
                .Default(8)
                .Help("Number of bits per SPI transfer (default 8)");

            SpitoolDefwords = this.Config<int>("SPITOOL_DEFWORDS")
                .Prompt("Number of words to transfer")
                .Default(1)
                .Help("Number of words to be transferred (default 1)");

            SpitoolDeftrans = this.Config<int>("SPITOOL_DEFTRANS")
                .Prompt("Number of transfer")
                .Default(1)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("255"))
                .Help("Number of transfer to be transferred (default 1)");
        }
    }
}
