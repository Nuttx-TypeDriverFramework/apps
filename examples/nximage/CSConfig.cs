using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Nximage;

internal sealed class NximageMenu : Menu
{
    public Config<Tristate> ExamplesNximage { get; private set; } = null!;
    public Config<string> ExamplesNximageProgname { get; private set; } = null!;
    public Config<int> ExamplesNximagePriority { get; private set; } = null!;
    public Config<int> ExamplesNximageStacksize { get; private set; } = null!;
    public Config<int> ExamplesNximageBpp { get; private set; } = null!;
    public Config<bool> ExamplesNximageGreyscale { get; private set; } = null!;
    public Config<bool> ExamplesNximageXSCALEp5 { get; private set; } = null!;
    public Config<bool> ExamplesNximageXSCALE1p0 { get; private set; } = null!;
    public Config<bool> ExamplesNximageXSCALE1p5 { get; private set; } = null!;
    public Config<bool> ExamplesNximageXSCALE2p0 { get; private set; } = null!;
    public Config<bool> ExamplesNximageYSCALEp5 { get; private set; } = null!;
    public Config<bool> ExamplesNximageYSCALE1p0 { get; private set; } = null!;
    public Config<bool> ExamplesNximageYSCALE1p5 { get; private set; } = null!;
    public Config<bool> ExamplesNximageYSCALE2p0 { get; private set; } = null!;
    public Config<int> ExamplesNximageListenerStacksize { get; private set; } = null!;
    public Config<int> ExamplesNximageClientprio { get; private set; } = null!;
    public Config<int> ExamplesNximageServerprio { get; private set; } = null!;
    public Config<int> ExamplesNximageListenerprio { get; private set; } = null!;

    internal NximageMenu()
    {
        if (Symbols.Nx.Value)
        {
            ExamplesNximage = this.Config<Tristate>("EXAMPLES_NXIMAGE")
                .Prompt("NX graphics image example")
                .Default(static () => false)
                .Help("Enable the X graphics image example");
            if (Symbols.ExamplesNximage.Raw)
            {
                Symbols.Boardctl.Value = true;
            }
        }

        if (Symbols.ExamplesNximage.Raw)
        {
            ExamplesNximageProgname = this.Config<string>("EXAMPLES_NXIMAGE_PROGNAME")
                .Prompt("NX Image Program name")
                .Default("nximage")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesNximagePriority = this.Config<int>("EXAMPLES_NXIMAGE_PRIORITY")
                .Prompt("NX Image task priority")
                .Default(100);

            ExamplesNximageStacksize = this.Config<int>("EXAMPLES_NXIMAGE_STACKSIZE")
                .Prompt("NX Image stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesNximageBpp = this.Config<int>("EXAMPLES_NXIMAGE_BPP")
                .Prompt("Bits-Per-Pixel")
                .Default(32)
                .Help("Pixels per pixel to use.  Valid options include 1, 2, 4, 8, 16, 24,\nand 32.  Default is 32.");

            ExamplesNximageGreyscale = this.Config<bool>("EXAMPLES_NXIMAGE_GREYSCALE")
                .Prompt("Greyscale (vs RGB)")
                .Default(false)
                .Help("Select to use a greyscale vs RGB color image.  This option is ignored if\nCONFIG_EXAMPLES_NXIMAGE_BPP > 8");

            ExamplesNximageXSCALEp5 = this.Config<bool>("EXAMPLES_NXIMAGE_XSCALEp5")
                .Prompt("Scale X by 50%")
                .Default(false)
                .Help("Reduce image scale by 50% of its original size.");

            ExamplesNximageXSCALE1p0 = this.Config<bool>("EXAMPLES_NXIMAGE_XSCALE1p0")
                .Prompt("Don't scale image.")
                .Default(true)
                .Help("Keep original image size.");

            ExamplesNximageXSCALE1p5 = this.Config<bool>("EXAMPLES_NXIMAGE_XSCALE1p5")
                .Prompt("Scale X by 150%")
                .Default(false)
                .Help("Increase image scale by 50% of its original size.");

            ExamplesNximageXSCALE2p0 = this.Config<bool>("EXAMPLES_NXIMAGE_XSCALE2p0")
                .Prompt("Scale X by 200%")
                .Default(false)
                .Help("Increase image scale by 200% of its original size.");

            ExamplesNximageYSCALEp5 = this.Config<bool>("EXAMPLES_NXIMAGE_YSCALEp5")
                .Prompt("Scale Y by 50%")
                .Default(false)
                .Help("Reduce image scale by 50% of its original size.");

            ExamplesNximageYSCALE1p0 = this.Config<bool>("EXAMPLES_NXIMAGE_YSCALE1p0")
                .Prompt("Don't scale image.")
                .Default(true)
                .Help("Keep original image size.");

            ExamplesNximageYSCALE1p5 = this.Config<bool>("EXAMPLES_NXIMAGE_YSCALE1p5")
                .Prompt("Scale Y by 150%")
                .Default(false)
                .Help("Increase image scale by 50% of its original size.");

            ExamplesNximageYSCALE2p0 = this.Config<bool>("EXAMPLES_NXIMAGE_YSCALE2p0")
                .Prompt("Scale Y by 200%")
                .Default(false)
                .Help("Increase image scale by 200% of its original size.");

            this.Comment("NX Server Options");

            ExamplesNximageListenerStacksize = this.Config<int>("EXAMPLES_NXIMAGE_LISTENER_STACKSIZE")
                .Prompt("NX Server/Listener Stack Size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The stacksize to use when creating the NX server.  Default 2048");

            ExamplesNximageClientprio = this.Config<int>("EXAMPLES_NXIMAGE_CLIENTPRIO")
                .Prompt("Client Priority")
                .Default(100)
                .Help("The client priority.  Default: 100");

            ExamplesNximageServerprio = this.Config<int>("EXAMPLES_NXIMAGE_SERVERPRIO")
                .Prompt("Server Priority")
                .Default(120)
                .Help("The server priority.  Default: 120");

            ExamplesNximageListenerprio = this.Config<int>("EXAMPLES_NXIMAGE_LISTENERPRIO")
                .Prompt("Listener Priority")
                .Default(80)
                .Help("The priority of the event listener thread. Default 80.");
        }
    }
}
