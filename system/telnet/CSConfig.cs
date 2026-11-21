using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Telnet;

internal sealed class TelnetMenu : Menu
{
    public Config<Tristate> SystemTelnetChatd { get; private set; } = null!;
    public Config<string> SystemTelnetChatdProgname { get; private set; } = null!;
    public Config<int> SystemTelnetChatdStacksize { get; private set; } = null!;
    public Config<int> SystemTelnetChatdPriority { get; private set; } = null!;
    public Config<Tristate> SystemTelnetClient { get; private set; } = null!;
    public Config<string> SystemTelnetClientProgname { get; private set; } = null!;
    public Config<int> SystemTelnetClientStacksize { get; private set; } = null!;
    public Config<int> SystemTelnetClientPriority { get; private set; } = null!;

    internal TelnetMenu()
    {
        if (Symbols.Net.Value && Symbols.NetTcp.Value)
        {
            SystemTelnetChatd = this.Config<Tristate>("SYSTEM_TELNET_CHATD", isMenu: true)
                .Prompt("Telnet chat daemon")
                .Default(static () => false)
                .Help("Enable the Telnet Chat daemon.");
            if (Symbols.SystemTelnetChatd.Raw)
            {
                Symbols.NetutilsTelnetc.Value = true;
            }
        }

        if (Symbols.SystemTelnetChatd.Raw)
        {
            SystemTelnetChatdProgname = this.Config<string>("SYSTEM_TELNET_CHATD_PROGNAME")
                .Prompt("Chat daemon program name")
                .Default("chatd");

            SystemTelnetChatdStacksize = this.Config<int>("SYSTEM_TELNET_CHATD_STACKSIZE")
                .Prompt("Chat daemon stacksize")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SystemTelnetChatdPriority = this.Config<int>("SYSTEM_TELNET_CHATD_PRIORITY")
                .Prompt("Chat daemon priority")
                .Default(100);
        }

        if (Symbols.Net.Value && Symbols.NetTcp.Value)
        {
            SystemTelnetClient = this.Config<Tristate>("SYSTEM_TELNET_CLIENT", isMenu: true)
                .Prompt("Telnet client")
                .Default(static () => false)
                .Help("Enable the Telnet client program.");
            if (Symbols.SystemTelnetClient.Raw)
            {
                Symbols.NetutilsTelnetc.Value = true;
                Symbols.SystemReadline.Value = true;
            }
        }

        if (Symbols.SystemTelnetClient.Raw)
        {
            SystemTelnetClientProgname = this.Config<string>("SYSTEM_TELNET_CLIENT_PROGNAME")
                .Prompt("Telnet client program name")
                .Default("telnet");

            SystemTelnetClientStacksize = this.Config<int>("SYSTEM_TELNET_CLIENT_STACKSIZE")
                .Prompt("Telnet client stacksize")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SystemTelnetClientPriority = this.Config<int>("SYSTEM_TELNET_CLIENT_PRIORITY")
                .Prompt("Telnet client priority")
                .Default(100);
        }
    }
}
