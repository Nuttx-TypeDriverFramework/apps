using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Ftpd;

internal sealed class FtpdMenu : Menu
{
    public Config<bool> NetutilsFtpd { get; private set; } = null!;
    public Config<int> FtpdWorkerstacksize { get; private set; } = null!;
    public Config<bool> FtpdLoginPasswd { get; private set; } = null!;

    internal FtpdMenu()
    {
        if (Symbols.NetTcp.Value)
        {
            NetutilsFtpd = this.Config<bool>("NETUTILS_FTPD")
                .Prompt("FTP server")
                .Default(false)
                .Help("Enable support for the FTP server.");
        }

        if (NetutilsFtpd.Value)
        {
            FtpdWorkerstacksize = this.Config<int>("FTPD_WORKERSTACKSIZE")
                .Prompt("FTPD server thread stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            if (Symbols.FsutilsPasswd.Value)
            {
                FtpdLoginPasswd = this.Config<bool>("FTPD_LOGIN_PASSWD")
                    .Prompt("Verify FTPD server login with encrypted password file")
                    .Default(false)
                    .Help("Use the content of an encrypted password file to verify user\ncredentials.  This option requires that you have selected\nCONFIG_FSUTILS_PASSWD to enable the access methods of\napps/fsutils/passwd.");
            }
        }
    }
}
