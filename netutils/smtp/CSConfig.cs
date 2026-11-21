using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Smtp;

internal sealed class SmtpMenu : Menu
{
    public Config<bool> NetutilsSmtp { get; private set; } = null!;

    internal SmtpMenu()
    {
        if (Symbols.NetIpv4.Value)
        {
            if (Symbols.NetTcp.Value)
            {
                NetutilsSmtp = this.Config<bool>("NETUTILS_SMTP")
                    .Prompt("SMTP")
                    .Default(false)
                    .Help("Enable support for SMTP.");
            }
        }

        if (NetutilsSmtp.Value)
        {
        }
    }
}
