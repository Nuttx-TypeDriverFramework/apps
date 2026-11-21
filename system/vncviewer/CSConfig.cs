using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Vncviewer;

internal sealed class VncviewerMenu : Menu
{
    public Config<Tristate> SystemVncviewer { get; private set; } = null!;
    public Config<string> SystemVncviewerProgname { get; private set; } = null!;
    public Config<int> SystemVncviewerPriority { get; private set; } = null!;
    public Config<int> SystemVncviewerStacksize { get; private set; } = null!;

    internal VncviewerMenu()
    {
        if (Symbols.NetTcp.Value && Symbols.Lcd.Value)
        {
            SystemVncviewer = this.Config<Tristate>("SYSTEM_VNCVIEWER")
                .Prompt("VNC Viewer")
                .Default(static () => false)
                .Help("Enable the VNC Viewer example application.\nConnects to a VNC server and displays the remote\nframebuffer on a local LCD.");
        }

        if (Symbols.SystemVncviewer.Raw)
        {
            SystemVncviewerProgname = this.Config<string>("SYSTEM_VNCVIEWER_PROGNAME")
                .Prompt("Program name")
                .Default("vncviewer")
                .Help("This is the name of the program that will be used when the\nNSH ELF program is installed.");

            SystemVncviewerPriority = this.Config<int>("SYSTEM_VNCVIEWER_PRIORITY")
                .Prompt("VNC Viewer task priority")
                .Default(100);

            SystemVncviewerStacksize = this.Config<int>("SYSTEM_VNCVIEWER_STACKSIZE")
                .Prompt("VNC Viewer stack size")
                .Default(4096);
        }
    }
}
