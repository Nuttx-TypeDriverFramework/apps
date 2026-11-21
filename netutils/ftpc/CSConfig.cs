using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Ftpc;

internal sealed class FtpcMenu : Menu
{
    public Config<bool> NetutilsFtpc { get; private set; } = null!;
    public Config<bool> DebugFtpc { get; private set; } = null!;
    public Config<string> FtpTmpdir { get; private set; } = null!;
    public Config<bool> FtpSizeCmdModeBinary { get; private set; } = null!;
    public Config<bool> FtpcDisableEprt { get; private set; } = null!;
    public Config<bool> FtpcDisableEpsv { get; private set; } = null!;
    public Config<bool> FtpcOverSendfile { get; private set; } = null!;

    internal FtpcMenu()
    {
        NetutilsFtpc = this.Config<bool>("NETUTILS_FTPC")
            .Prompt("FTP client")
            .Default(false)
            .Help("Enable support for the FTP client.");

        if (NetutilsFtpc.Value)
        {
            if (Symbols.DebugFeatures.Value)
            {
                DebugFtpc = this.Config<bool>("DEBUG_FTPC")
                    .Prompt("Debug FTP client")
                    .Default(false)
                    .Help("Enable debug support for the FTP client.  This option simple forces\nCONFIG_DEBUG_NET to be on, but only for the files within this directory.");
            }

            FtpTmpdir = this.Config<string>("FTP_TMPDIR")
                .Prompt("TMP directory path for FTP")
                .Default("/tmp")
                .Help("The path to use for storing temporary files used in the transfer process\nby the FTP client.");

            FtpSizeCmdModeBinary = this.Config<bool>("FTP_SIZE_CMD_MODE_BINARY")
                .Prompt("Use binary mode for size command")
                .Default(false)
                .Help("Use binary transfer mode for FTP size command.");

            FtpcDisableEprt = this.Config<bool>("FTPC_DISABLE_EPRT")
                .Prompt("Disable EPRT and use PORT instead")
                .Default(false)
                .Help("FTP uses PORT and EPRT when in active mode. EPRT replaced PORT to allow\nfor IPv6 support. EPRT is supported in most FTP implementations now. However,\nif you need to use PORT instead, use this option to disable EPRT and\nfallback to using PORT.");

            FtpcDisableEpsv = this.Config<bool>("FTPC_DISABLE_EPSV")
                .Prompt("Disable EPSV and use PASV instead")
                .Default(false)
                .Help("FTP uses EPSV or PASV when in passive mode. EPSV replaced PASV to allow\nfor IPv6 support. EPSV is supported in most FTP implementations now. However,\nif you need to use PASV instead, use this option to disable EPSV and\nfallback to using PASV.");

            if (Symbols.NetSendfile.Value)
            {
                FtpcOverSendfile = this.Config<bool>("FTPC_OVER_SENDFILE")
                    .Prompt("Use sendfile() in ftpc binary transfer mode of PUT operation")
                    .Default(true)
                    .Help("This option enables using sendfile() in ftpc binary transfer mode of PUT\noperation. If the option is enabled but ASCII transfer mode is activated,\nftpc falls back to the combination of read() and write().\nUsing sendfile() provides a higher performance compared\nto the combination of read() and write().");
            }
        }
    }
}
