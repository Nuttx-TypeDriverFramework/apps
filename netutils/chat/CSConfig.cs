using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Chat;

internal sealed class ChatMenu : Menu
{
    public Config<bool> NetutilsChat { get; private set; } = null!;

    internal ChatMenu()
    {
        NetutilsChat = this.Config<bool>("NETUTILS_CHAT")
            .Prompt("Chat tool")
            .Default(false)
            .Help("Enable the chat tool.");

        if (NetutilsChat.Value)
        {
        }
    }
}
