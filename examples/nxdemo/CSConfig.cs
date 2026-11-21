using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Nxdemo;

internal sealed class NxdemoMenu : Menu
{
    public Config<Tristate> ExamplesNxdemo { get; private set; } = null!;
    public Config<int> ExamplesNxdemoVplane { get; private set; } = null!;
    public Config<int> ExamplesNxdemoDevno { get; private set; } = null!;
    public Config<int> ExamplesNxdemoBpp { get; private set; } = null!;
    public Config<bool> ExamplesNxdemoDefaultColors { get; private set; } = null!;
    public Config<Hex> ExamplesNxdemoBgcolor { get; private set; } = null!;
    public Config<bool> ExamplesNxdemoExterninit { get; private set; } = null!;

    internal NxdemoMenu()
    {
        ExamplesNxdemo = this.Config<Tristate>("EXAMPLES_NXDEMO")
            .Prompt("NX Demo \"Graphic test\" example")
            .Default(static () => false)
            .Help("Enable the NX graphics \\\"Demo Test\\\" example");

        if (Symbols.ExamplesNxdemo.Raw)
        {
            ExamplesNxdemoVplane = this.Config<int>("EXAMPLES_NXDEMO_VPLANE")
                .Prompt("Video Plane")
                .Default(0)
                .Help("The plane to select from the framebuffer driver for use in the test.\nDefault: 0");

            ExamplesNxdemoDevno = this.Config<int>("EXAMPLES_NXDEMO_DEVNO")
                .Prompt("Video Device Number")
                .Default(0)
                .Help("The LCD device to select from the LCD driver for use in the test:\nDefault: 0");

            ExamplesNxdemoBpp = this.Config<int>("EXAMPLES_NXDEMO_BPP")
                .Prompt("Bits-Per-Pixel")
                .Default(1)
                .Help("Pixels per pixel to use.  Valid options include 1, 2, 4, 8, 16, 24,\nand 32.  Default is 32.");

            this.Comment("Example Color Configuration");

            ExamplesNxdemoDefaultColors = this.Config<bool>("EXAMPLES_NXDEMO_DEFAULT_COLORS")
                .Prompt("Use Default Colors")
                .Default(true);

            if (!ExamplesNxdemoDefaultColors.Value)
            {
                ExamplesNxdemoBgcolor = this.Config<Hex>("EXAMPLES_NXDEMO_BGCOLOR")
                    .Prompt("Background color")
                    .Default(static () => RuleValue.From("0x0"))
                    .Help("The color of the background.  Default depends on config\nEXAMPLES_NXDEMO_BPP.");
            }

            if (Symbols.Boardctl.Value)
            {
                ExamplesNxdemoExterninit = this.Config<bool>("EXAMPLES_NXDEMO_EXTERNINIT")
                    .Prompt("External Device Initialization")
                    .Default(false)
                    .Help("The driver for the graphics device on this platform requires some\nunusual initialization.  This is the case, for example, for SPI LCD/OLED\ndevices.  If this configuration is selected, then the platform code\nmust provide an LCD initialization function with a prototype like:\n\n#ifdef CONFIG_NX_LCDDRIVER\nFAR struct lcd_dev_s *board_graphics_setup(unsigned int devno);\n#else\nFAR struct fb_vtable_s *board_graphics_setup(unsigned int devno);\n#endif\n\nand must also define: CONFIG_BOARDCTL=y and\nCONFIG_BOARDCTL_GRAPHICS=y so that the boardctl() interface\nwill be available in order to access this function.");
                if (Symbols.ExamplesNxdemoExterninit.Value)
                {
                    Symbols.BoardctlGraphics.Raw = "y";
                }
            }
        }
    }
}
