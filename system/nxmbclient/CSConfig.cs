using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Nxmbclient;

internal sealed class NxmbclientMenu : Menu
{
    public Config<Tristate> SystemNxmbclient { get; private set; } = null!;
    public Config<string> NxmbclientProgname { get; private set; } = null!;
    public Config<int> NxmbclientPriority { get; private set; } = null!;
    public Config<int> NxmbclientStacksize { get; private set; } = null!;

    internal NxmbclientMenu()
    {
        if (Symbols.NxmodbusClient.Value)
        {
            SystemNxmbclient = this.Config<Tristate>("SYSTEM_NXMBCLIENT")
                .Prompt("NxModbus Client Tool")
                .Default(static () => false)
                .Help("Enable the NxModbus client command-line tool. This utility allows\nyou to perform Modbus client operations from the command line,\nsupporting RTU, ASCII, and TCP transports.");
        }

        if (Symbols.SystemNxmbclient.Raw)
        {
            NxmbclientProgname = this.Config<string>("NXMBCLIENT_PROGNAME")
                .Prompt("Program name")
                .Default("nxmbclient")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            NxmbclientPriority = this.Config<int>("NXMBCLIENT_PRIORITY")
                .Prompt("NxModbus client task priority")
                .Default(100);

            NxmbclientStacksize = this.Config<int>("NXMBCLIENT_STACKSIZE")
                .Prompt("NxModbus client stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
