using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Rexecd;

internal sealed class RexecdMenu : Menu
{
    public Config<Tristate> NetutilsRexecd { get; private set; } = null!;
    public Config<int> NetutilsRexecdPriority { get; private set; } = null!;
    public Config<int> NetutilsRexecdStacksize { get; private set; } = null!;

    internal RexecdMenu()
    {
        NetutilsRexecd = this.Config<Tristate>("NETUTILS_REXECD")
            .Prompt("Remote Execution Server")
            .Default(static () => false)
            .Help("Enable support for the Remote Execution server.\nWarning: rexec transmits passwords in cleartext, unencrypted.");

        if (Symbols.NetutilsRexecd.Raw)
        {
            NetutilsRexecdPriority = this.Config<int>("NETUTILS_REXECD_PRIORITY")
                .Prompt("Remote execution server task priority")
                .Default(100);

            NetutilsRexecdStacksize = this.Config<int>("NETUTILS_REXECD_STACKSIZE")
                .Prompt("Remote execution server task stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
