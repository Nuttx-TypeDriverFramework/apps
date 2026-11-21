using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Twm4nx;

internal sealed class Twm4nxMenu : Menu
{
    public enum PositionDevice { Mouse, Touchscreen }
    public enum Twm4NxTheme { Classic, Contemporary }
    public Config<Tristate> GraphicsTwm4nx { get; private set; } = null!;
    public Config<string> Twm4nxProgname { get; private set; } = null!;
    public Config<int> Twm4nxPriority { get; private set; } = null!;
    public Config<int> Twm4nxStacksize { get; private set; } = null!;
    public Config<string> Twm4nxRevmajor { get; private set; } = null!;
    public Config<string> Twm4nxRevminor { get; private set; } = null!;
    public Config<bool> Twm4nxNetinit { get; private set; } = null!;
    public Config<bool> Twm4nxVncserver { get; private set; } = null!;
    public Config<bool> Twm4nxNokeyboard { get; private set; } = null!;
    public Config<bool> Twm4nxNomouse { get; private set; } = null!;
    public Choice<PositionDevice> SelectedPositionDevice { get; private set; } = null!;
    public Config<string> Twm4nxMouseDevpath { get; private set; } = null!;
    public Config<string> Twm4nxKeyboardDevpath { get; private set; } = null!;
    public Choice<Twm4NxTheme> SelectedTwm4NxTheme { get; private set; } = null!;
    public Config<int> Twm4nxIconmgrNcolumns { get; private set; } = null!;
    public Config<bool> Twm4nxDebug { get; private set; } = null!;

    internal Twm4nxMenu()
    {
        if (Symbols.Nx.Value && Symbols.HaveCxx.Value)
        {
            GraphicsTwm4nx = this.Config<Tristate>("GRAPHICS_TWM4NX", isMenu: true)
                .Prompt("Minimal Tom's Window Manager (TWM) for NuttX (Twm4Nx)")
                .Default(static () => false)
                .Help("Enable Tom's Window Manager (TWM) for NuttX (Twm4Nx).\n\nUse of this window manager requires keyboard and mouse input.\nOutput is through the NX server.");
            if (Symbols.GraphicsTwm4nx.Raw)
            {
                Symbols.NxRambacked.Value = true;
                Symbols.Nxwidgets.Value = true;
            }
        }

        if (Symbols.GraphicsTwm4nx.Raw)
        {
            this.Comment("Twm4Nx Core Configuration");

            Twm4nxProgname = this.Config<string>("TWM4NX_PROGNAME")
                .Prompt("Twm4Nx program name")
                .Default("twm4nx")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            Twm4nxPriority = this.Config<int>("TWM4NX_PRIORITY")
                .Prompt("Twm4Nx task priority")
                .Default(100);

            Twm4nxStacksize = this.Config<int>("TWM4NX_STACKSIZE")
                .Prompt("Twm4Nx stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            Twm4nxRevmajor = this.Config<string>("TWM4NX_REVMAJOR")
                .Prompt("Twm4Nx major version number")
                .Default("0");

            Twm4nxRevminor = this.Config<string>("TWM4NX_REVMINOR")
                .Prompt("Twm4Nx minor version number")
                .Default("0");

            if (Symbols.Net.Value)
            {
                if (!Symbols.NshNetinit.Value)
                {
                    Twm4nxNetinit = this.Config<bool>("TWM4NX_NETINIT")
                        .Prompt("Network initialization")
                        .Default(true)
                        .Help("This option enables/disables all network initialization in Twm4Nx.");
                    if (Symbols.Twm4nxNetinit.Value)
                    {
                        Symbols.NetutilsNetinit.Value = true;
                    }
                }
            }

            if (Symbols.Vncserver.Value)
            {
                Twm4nxVncserver = this.Config<bool>("TWM4NX_VNCSERVER")
                    .Prompt("Use VNC Server")
                    .Default(true)
                    .Help("If selected, then keyboard and positional input will come from the\nVNC server.  In this case all other input settings are ignored.");
                if (Symbols.Twm4nxVncserver.Value)
                {
                    Symbols.Twm4nxNokeyboard.Value = true;
                    Symbols.Twm4nxNomouse.Value = true;
                }
            }

            Twm4nxNokeyboard = this.Config<bool>("TWM4NX_NOKEYBOARD")
                .Prompt("Disable keyboard")
                .Default(false)
                .Help("Normally you would never disable keyboard input.  That would make\nusing many Twm4Nx applications impossible.  However, this setting\nis sometimes useful for debugging Twm4Nx bringup in a simpler\nenvironment (it is also used if VNC is selected)");

            Twm4nxNomouse = this.Config<bool>("TWM4NX_NOMOUSE")
                .Prompt("Disable mouse/touchscreen")
                .Default(false)
                .Help("Normally you would never disable mouse input.  That would make using\nTwm4Nx impossible.  However, this setting is sometimes useful for\ndebugging Twm4Nx bring-up in a simpler environment (it is also used\nif VNC is selected)");

            if (!Twm4nxNomouse.Value)
            {
                SelectedPositionDevice = this.Choice<PositionDevice>(choice =>
                {
                    choice.Prompt("Position device");
                    choice.Default(PositionDevice.Mouse);

                    if (Symbols.NxSwcursor.Value)
                    {
                        choice.Option(PositionDevice.Mouse, "TWM4NX_MOUSE", "Mouse");
                    }

                    choice.Option(PositionDevice.Touchscreen, "TWM4NX_TOUCHSCREEN", "Touchscreen");
                });
            }

            Twm4nxMouseDevpath = this.Config<string>("TWM4NX_MOUSE_DEVPATH")
                .Prompt("Path to input device")
                .Default("/dev/mouse0", when: () => SelectedPositionDevice.Is(PositionDevice.Mouse))
                .Default("/dev/input0", when: () => SelectedPositionDevice.Is(PositionDevice.Touchscreen));

            if (!Twm4nxNokeyboard.Value)
            {
                Twm4nxKeyboardDevpath = this.Config<string>("TWM4NX_KEYBOARD_DEVPATH")
                    .Prompt("Patch to keyboard input device")
                    .Default("/dev/kbd0");
            }

            SelectedTwm4NxTheme = this.Choice<Twm4NxTheme>(choice =>
            {
                choice.Prompt("Twm4Nx Theme");
                choice.Default(Twm4NxTheme.Classic);

                choice.Option(Twm4NxTheme.Classic, "TWM4NX_CLASSIC", "Classic")
                    .Help("Strong bordered windows with dark primary colors.  Reminiscent of\nWindows 98.");

                choice.Option(Twm4NxTheme.Contemporary, "TWM4NX_CONTEMPORARY", "Contemporary")
                    .Help("Border-less windows in pastel shades for a more contemporary look.");
            });

            Twm4nxIconmgrNcolumns = this.Config<int>("TWM4NX_ICONMGR_NCOLUMNS")
                .Prompt("Icon Manager columns")
                .Default(4)
                .Help("The number of buttons in one row of the Icon Manager.");

            if (Symbols.DebugFeatures.Value)
            {
                Twm4nxDebug = this.Config<bool>("TWM4NX_DEBUG")
                    .Prompt("Force debug output")
                    .Default(false)
                    .Help("This option will force graphics debug output for Twm4Nx even if\ngraphics debug output is not enabled.  This is useful for very low\nlevel debug of the Twm4Nx logic without interfering output from\nother graphics components.\n\nNOTE: The level of this Twm4Nx debug is still controlled by the\nbasic debug output settings CONFIG_DEBUG_INFO, CONFIG_DEBUG_WARN,\nand CONFIG_DEBUG_ERROR (but not the corresponding\nCONFIG_DEBUG_GRAPHICS_* settings)");
            }

            this.Include<global::Nuttx.ConfigDescriptions.Apps.Graphics.Twm4nx.Apps.AppsMenu>();
        }
    }
}
