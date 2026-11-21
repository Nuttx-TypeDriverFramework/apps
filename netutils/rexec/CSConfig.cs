using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Rexec;

internal sealed class RexecMenu : Menu
{
    public Config<Tristate> NetutilsRexec { get; private set; } = null!;
    public Config<int> NetutilsRexecPriority { get; private set; } = null!;
    public Config<int> NetutilsRexecStacksize { get; private set; } = null!;

    internal RexecMenu()
    {
        NetutilsRexec = this.Config<Tristate>("NETUTILS_REXEC")
            .Prompt("Remote execution client")
            .Default(static () => false)
            .Help("Enable support for the remote execution client.\nWarning: rexec transmits passwords in cleartext, unencrypted.");

        if (Symbols.NetutilsRexec.Raw)
        {
            NetutilsRexecPriority = this.Config<int>("NETUTILS_REXEC_PRIORITY")
                .Prompt("Remote execution client task priority")
                .Default(100);

            NetutilsRexecStacksize = this.Config<int>("NETUTILS_REXEC_STACKSIZE")
                .Prompt("Remote execution client stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
