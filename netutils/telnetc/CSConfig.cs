using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Telnetc;

internal sealed class TelnetcMenu : Menu
{
    public Config<bool> NetutilsTelnetc { get; private set; } = null!;

    internal TelnetcMenu()
    {
        if (Symbols.Net.Value && Symbols.NetTcp.Value)
        {
            NetutilsTelnetc = this.Config<bool>("NETUTILS_TELNETC")
                .Prompt("Telnet client library")
                .Default(false)
                .Help("Enable support for the libtelnet.  This is a public domain\nTelnet client library available from https://github.com/seanmiddleditch/libtelnet\nmodified for use with NuttX.  Original Authors:\n\n        Sean Middleditch <sean@sourcemud.org>\n        Jack Kelly <endgame.dos@gmail.com>\n        Katherine Flavel <kate@elide.org>");
        }

        if (NetutilsTelnetc.Value)
        {
        }
    }
}
