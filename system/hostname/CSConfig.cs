using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Hostname;

internal sealed class HostnameMenu : Menu
{
    public Config<Tristate> SystemHostname { get; private set; } = null!;

    internal HostnameMenu()
    {
        SystemHostname = this.Config<Tristate>("SYSTEM_HOSTNAME")
            .Prompt("'hostname' command")
            .Default(static () => false)
            .Help("Enable the hostname tool");

        if (Symbols.SystemHostname.Raw)
        {
        }
    }
}
