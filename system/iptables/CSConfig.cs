using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Iptables;

internal sealed class IptablesMenu : Menu
{
    public Config<Tristate> SystemIptables { get; private set; } = null!;
    public Config<Tristate> SystemIp6tables { get; private set; } = null!;
    public Config<int> SystemIptablesPriority { get; private set; } = null!;
    public Config<int> SystemIptablesStacksize { get; private set; } = null!;
    public Config<string> SystemIptablesLockFilePath { get; private set; } = null!;

    internal IptablesMenu()
    {
        if (Symbols.NetIptables.Value && Symbols.NetIpv4.Value)
        {
            SystemIptables = this.Config<Tristate>("SYSTEM_IPTABLES")
                .Prompt("'iptables' command")
                .Default(static () => false)
                .Help("Enable support for the 'iptables' command.");
            if (Symbols.SystemIptables.Raw)
            {
                Symbols.NetutilsNetlib.Value = true;
            }
        }

        if (Symbols.NetIptables.Value && Symbols.NetIpv6.Value)
        {
            SystemIp6tables = this.Config<Tristate>("SYSTEM_IP6TABLES")
                .Prompt("'ip6tables' command")
                .Default(static () => false)
                .Help("Enable support for the 'ip6tables' command.");
            if (Symbols.SystemIp6tables.Raw)
            {
                Symbols.NetutilsNetlib.Value = true;
            }
        }

        if (Symbols.SystemIptables.Raw | Symbols.SystemIp6tables.Raw)
        {
            SystemIptablesPriority = this.Config<int>("SYSTEM_IPTABLES_PRIORITY")
                .Prompt("iptables & ip6tables task priority")
                .Default(100);

            SystemIptablesStacksize = this.Config<int>("SYSTEM_IPTABLES_STACKSIZE")
                .Prompt("iptables & ip6tables stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            if (Symbols.FsLockBucketSize.Raw > RuleValue.From("0"))
            {
                SystemIptablesLockFilePath = this.Config<string>("SYSTEM_IPTABLES_LOCK_FILE_PATH")
                    .Prompt("File lock path to prevent concurrent overwrite")
                    .Default("/tmp/iptables.lock");
            }
        }
    }
}
