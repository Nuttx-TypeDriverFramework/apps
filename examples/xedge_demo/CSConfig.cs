using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.XedgeDemo;

internal sealed class XedgeDemoMenu : Menu
{
    public Config<Tristate> ExamplesXedgeDemo { get; private set; } = null!;
    public Config<string> ExamplesXedgeDemoProgname { get; private set; } = null!;
    public Config<int> ExamplesXedgeDemoPriority { get; private set; } = null!;
    public Config<int> ExamplesXedgeDemoStacksize { get; private set; } = null!;

    internal XedgeDemoMenu()
    {
        if (Symbols.NetutilsXedge.Raw & Symbols.AllowGplComponents.Raw & Symbols.EnableAllSignals.Raw)
        {
            ExamplesXedgeDemo = this.Config<Tristate>("EXAMPLES_XEDGE_DEMO")
                .Prompt("Xedge IoT Toolkit Demo")
                .Default(static () => false)
                .Help("Simple demonstration of the Xedge IoT Toolkit library.\n\nThis example shows how to integrate and use the Xedge library\nin your NuttX application. Xedge provides a high-level development\nenvironment for creating IoT and industrial device applications\nusing Lua scripting with access to HTTP(S), WebSockets, MQTT,\nfile system, and device I/O.\n\nNote: This example requires the NETUTILS_XEDGE library to be enabled.");
        }

        if (Symbols.ExamplesXedgeDemo.Raw)
        {
            ExamplesXedgeDemoProgname = this.Config<string>("EXAMPLES_XEDGE_DEMO_PROGNAME")
                .Prompt("Program name")
                .Default("xedge_demo")
                .Help("This is the name of the ELF executable for the Xedge demo application in NSH.");

            ExamplesXedgeDemoPriority = this.Config<int>("EXAMPLES_XEDGE_DEMO_PRIORITY")
                .Prompt("Xedge demo task priority")
                .Default(100)
                .Help("Set the task priority for the Xedge demo application.");

            ExamplesXedgeDemoStacksize = this.Config<int>("EXAMPLES_XEDGE_DEMO_STACKSIZE")
                .Prompt("Xedge demo stack size")
                .Default(20000)
                .Help("Set the stack size for the Xedge demo application.");
        }
    }
}
