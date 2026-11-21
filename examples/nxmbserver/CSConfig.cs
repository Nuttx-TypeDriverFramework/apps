using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Nxmbserver;

internal sealed class NxmbserverMenu : Menu
{
    public Config<Tristate> ExamplesNxmbserver { get; private set; } = null!;
    public Config<string> ExamplesNxmbserverProgname { get; private set; } = null!;
    public Config<int> ExamplesNxmbserverPriority { get; private set; } = null!;
    public Config<int> ExamplesNxmbserverStacksize { get; private set; } = null!;

    internal NxmbserverMenu()
    {
        if (Symbols.NxmodbusServer.Value)
        {
            ExamplesNxmbserver = this.Config<Tristate>("EXAMPLES_NXMBSERVER")
                .Prompt("NxModbus Server Example")
                .Default(static () => false)
                .Help("Enable the NxModbus server example. This example demonstrates\nhow to create a Modbus server (slave) that responds to client\nrequests. Supports RTU, ASCII, and TCP transports with simulated\nregister data.");
        }

        if (Symbols.ExamplesNxmbserver.Raw)
        {
            ExamplesNxmbserverProgname = this.Config<string>("EXAMPLES_NXMBSERVER_PROGNAME")
                .Prompt("Program name")
                .Default("nxmbserver")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesNxmbserverPriority = this.Config<int>("EXAMPLES_NXMBSERVER_PRIORITY")
                .Prompt("NxModbus server task priority")
                .Default(100);

            ExamplesNxmbserverStacksize = this.Config<int>("EXAMPLES_NXMBSERVER_STACKSIZE")
                .Prompt("NxModbus server stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
