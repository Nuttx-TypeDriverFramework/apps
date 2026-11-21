using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Ntpc;

internal sealed class NtpcMenu : Menu
{
    public Config<Tristate> SystemNtpc { get; private set; } = null!;
    public Config<int> SystemNtpcPriority { get; private set; } = null!;
    public Config<int> SystemNtpcStacksize { get; private set; } = null!;

    internal NtpcMenu()
    {
        if (Symbols.NetUdp.Value)
        {
            SystemNtpc = this.Config<Tristate>("SYSTEM_NTPC")
                .Prompt("NTP Daemon Commands")
                .Default(static () => false)
                .Help("Enable the NTP client example. This example provides a command-line\ninterface to manage the NTP client for time synchronization.");
            if (Symbols.SystemNtpc.Raw)
            {
                Symbols.NetutilsNtpclient.Value = true;
            }
        }

        if (Symbols.SystemNtpc.Raw)
        {
            SystemNtpcPriority = this.Config<int>("SYSTEM_NTPC_PRIORITY")
                .Prompt("NTPC task priority")
                .Default(100);

            SystemNtpcStacksize = this.Config<int>("SYSTEM_NTPC_STACKSIZE")
                .Prompt("NTPC stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
