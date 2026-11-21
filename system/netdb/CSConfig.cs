using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Netdb;

internal sealed class NetdbMenu : Menu
{
    public Config<Tristate> SystemNetdb { get; private set; } = null!;
    public Config<int> SystemNetdbStacksize { get; private set; } = null!;
    public Config<int> SystemNetdbPriority { get; private set; } = null!;

    internal NetdbMenu()
    {
        if (Symbols.LibcNetdb.Value)
        {
            SystemNetdb = this.Config<Tristate>("SYSTEM_NETDB", isMenu: true)
                .Prompt("netdb interface")
                .Default(static () => false);
        }

        if (Symbols.SystemNetdb.Raw)
        {
            SystemNetdbStacksize = this.Config<int>("SYSTEM_NETDB_STACKSIZE")
                .Prompt("netdb task stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SystemNetdbPriority = this.Config<int>("SYSTEM_NETDB_PRIORITY")
                .Prompt("netdb task priority")
                .Default(100);
        }
    }
}
