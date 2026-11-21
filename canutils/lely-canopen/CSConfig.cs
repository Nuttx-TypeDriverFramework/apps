using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Canutils.LelyCanopen;

internal sealed class LelyCanopenMenu : Menu
{
    public Config<bool> CanutilsLelycanopen { get; private set; } = null!;
    public Config<string> CanutilsLelycanopenUrl { get; private set; } = null!;
    public Config<string> CanutilsLelycanopenVersion { get; private set; } = null!;
    public LelyCanopenLelyCANopenConfigurationMenu LelyCANopenConfiguration { get; private set; } = null!;
    public LelyCanopenLelyCANopenToolsMenu LelyCANopenTools { get; private set; } = null!;

    internal LelyCanopenMenu()
    {
        CanutilsLelycanopen = this.Config<bool>("CANUTILS_LELYCANOPEN", isMenu: true)
            .Prompt("Lely CANopen support")
            .Default(false)
            .Help("Enable the Lely CANopen build");

        if (CanutilsLelycanopen.Value)
        {
            CanutilsLelycanopenUrl = this.Config<string>("CANUTILS_LELYCANOPEN_URL")
                .Prompt("URL where Lely CANopen can be downloaded")
                .Default("https://gitlab.com/lely_industries/lely-core/-/archive/master/");

            CanutilsLelycanopenVersion = this.Config<string>("CANUTILS_LELYCANOPEN_VERSION")
                .Prompt("Version number")
                .Default("637de61625c9e8af2b9598109d6fb0e3a2829ce6");

            LelyCANopenConfiguration = this.Add(new LelyCanopenLelyCANopenConfigurationMenu());

            LelyCANopenTools = this.Add(new LelyCanopenLelyCANopenToolsMenu());
        }
    }
}

internal sealed class LelyCanopenLelyCANopenConfigurationMenu : Menu
{
    public Config<bool> CanutilsLelycanopenCanfd { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenDiag { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenDcf { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenObjdefault { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenObjfile { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenObjlimits { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenObjname { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenObjupload { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenSdev { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenCsdo { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenRpdo { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenTpdo { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenMpdo { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenSync { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenTime { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenEmcy { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenLss { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenWtm { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenMaster { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenNg { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenNmtboot { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenNmtcfg { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenGw { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenGwTxt { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenCoappMaster { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenCoappSlave { get; private set; } = null!;
    public Config<bool> CanutilsLelycanopenIolib { get; private set; } = null!;

    internal LelyCanopenLelyCANopenConfigurationMenu() : base("Lely CANopen configuration")
    {
        CanutilsLelycanopenCanfd = this.Config<bool>("CANUTILS_LELYCANOPEN_CANFD")
            .Prompt("Lely CANopen enable CAN FD support")
            .Default(false);

        CanutilsLelycanopenDiag = this.Config<bool>("CANUTILS_LELYCANOPEN_DIAG")
            .Prompt("Lely CANopen enable diagnostic functions")
            .Default(false);

        CanutilsLelycanopenDcf = this.Config<bool>("CANUTILS_LELYCANOPEN_DCF")
            .Prompt("Lely CANopen enable EDS/DCF support")
            .Default(false);

        CanutilsLelycanopenObjdefault = this.Config<bool>("CANUTILS_LELYCANOPEN_OBJDEFAULT")
            .Prompt("Lely CANopen enable default values in the object dictionary")
            .Default(false);

        CanutilsLelycanopenObjfile = this.Config<bool>("CANUTILS_LELYCANOPEN_OBJFILE")
            .Prompt("Lely CANopen enable file support in the object dictionary")
            .Default(false);

        CanutilsLelycanopenObjlimits = this.Config<bool>("CANUTILS_LELYCANOPEN_OBJLIMITS")
            .Prompt("Lely CANopen enable limit values in the object dictionary")
            .Default(false);

        CanutilsLelycanopenObjname = this.Config<bool>("CANUTILS_LELYCANOPEN_OBJNAME")
            .Prompt("Lely CANopen enable names in the object dictionary")
            .Default(false);

        CanutilsLelycanopenObjupload = this.Config<bool>("CANUTILS_LELYCANOPEN_OBJUPLOAD")
            .Prompt("Lely CANopen enable upload indication functions in the object dictionary")
            .Default(false);

        CanutilsLelycanopenSdev = this.Config<bool>("CANUTILS_LELYCANOPEN_SDEV")
            .Prompt("Lely CANopen enable static device description support")
            .Default(false);

        CanutilsLelycanopenCsdo = this.Config<bool>("CANUTILS_LELYCANOPEN_CSDO")
            .Prompt("Lely CANopen enable Client-SDO support")
            .Default(false);

        CanutilsLelycanopenRpdo = this.Config<bool>("CANUTILS_LELYCANOPEN_RPDO")
            .Prompt("Lely CANopen enable Receive-PDO support")
            .Default(false);

        CanutilsLelycanopenTpdo = this.Config<bool>("CANUTILS_LELYCANOPEN_TPDO")
            .Prompt("Lely CANopen enable Transmit-PDO support")
            .Default(false);

        CanutilsLelycanopenMpdo = this.Config<bool>("CANUTILS_LELYCANOPEN_MPDO")
            .Prompt("Lely CANopen enable Multiplex PDO support")
            .Default(false);

        CanutilsLelycanopenSync = this.Config<bool>("CANUTILS_LELYCANOPEN_SYNC")
            .Prompt("Lely CANopen enable SYNC support")
            .Default(false);

        CanutilsLelycanopenTime = this.Config<bool>("CANUTILS_LELYCANOPEN_TIME")
            .Prompt("Lely CANopen enable TIME support")
            .Default(false);

        CanutilsLelycanopenEmcy = this.Config<bool>("CANUTILS_LELYCANOPEN_EMCY")
            .Prompt("Lely CANopen enable EMCY support")
            .Default(false);

        CanutilsLelycanopenLss = this.Config<bool>("CANUTILS_LELYCANOPEN_LSS")
            .Prompt("Lely CANopen enable LSS support")
            .Default(false);

        CanutilsLelycanopenWtm = this.Config<bool>("CANUTILS_LELYCANOPEN_WTM")
            .Prompt("Lely CANopen enable WTM support")
            .Default(false);

        CanutilsLelycanopenMaster = this.Config<bool>("CANUTILS_LELYCANOPEN_MASTER")
            .Prompt("Lely CANopen enable MASTER support")
            .Default(false);

        CanutilsLelycanopenNg = this.Config<bool>("CANUTILS_LELYCANOPEN_NG")
            .Prompt("Lely CANopen enable node guardian support")
            .Default(false);

        CanutilsLelycanopenNmtboot = this.Config<bool>("CANUTILS_LELYCANOPEN_NMTBOOT")
            .Prompt("Lely CANopen enable NMT boot slave support")
            .Default(false);

        CanutilsLelycanopenNmtcfg = this.Config<bool>("CANUTILS_LELYCANOPEN_NMTCFG")
            .Prompt("Lely CANopen enable NMT configuration request support")
            .Default(false);

        CanutilsLelycanopenGw = this.Config<bool>("CANUTILS_LELYCANOPEN_GW")
            .Prompt("Lely CANopen enable gateway support")
            .Default(false);

        CanutilsLelycanopenGwTxt = this.Config<bool>("CANUTILS_LELYCANOPEN_GW_TXT")
            .Prompt("Lely CANopen enable ASCII gateway support")
            .Default(false);

        if (Symbols.HaveCxx.Value)
        {
            CanutilsLelycanopenCoappMaster = this.Config<bool>("CANUTILS_LELYCANOPEN_COAPP_MASTER")
                .Prompt("Lely CANopen C++ CANopen application master support")
                .Default(false);

            CanutilsLelycanopenCoappSlave = this.Config<bool>("CANUTILS_LELYCANOPEN_COAPP_SLAVE")
                .Prompt("Lely CANopen C++ CANopen application slave support")
                .Default(false);
        }

        if (Symbols.NetCan.Value)
        {
            CanutilsLelycanopenIolib = this.Config<bool>("CANUTILS_LELYCANOPEN_IOLIB")
                .Prompt("Lely CANopen IO lib")
                .Default(false);
            if (Symbols.CanutilsLelycanopenIolib.Value)
            {
                Symbols.NetdevIfindex.Value = true;
                Symbols.NetCanSockOpts.Value = true;
                Symbols.Pipes.Value = true;
            }
        }
    }
}

internal sealed class LelyCanopenLelyCANopenToolsMenu : Menu
{
    public Config<bool> CanutilsLelycanopenToolsCoctl { get; private set; } = null!;
    public Config<int> CanutilsLelycanopenToolsCoctlPriority { get; private set; } = null!;
    public Config<int> CanutilsLelycanopenToolsCoctlStacksize { get; private set; } = null!;

    internal LelyCanopenLelyCANopenToolsMenu() : base("Lely CANopen tools")
    {
        if (Symbols.SerialTermios.Value)
        {
            if (Symbols.SystemReadline.Value)
            {
                CanutilsLelycanopenToolsCoctl = this.Config<bool>("CANUTILS_LELYCANOPEN_TOOLS_COCTL")
                    .Prompt("coctl")
                    .Default(false);
                if (Symbols.CanutilsLelycanopenToolsCoctl.Value)
                {
                    Symbols.CanutilsLelycanopenIolib.Value = true;
                    Symbols.CanutilsLelycanopenDiag.Value = true;
                    Symbols.CanutilsLelycanopenGw.Value = true;
                    Symbols.CanutilsLelycanopenDcf.Value = true;
                    Symbols.CanutilsLelycanopenObjname.Value = true;
                    Symbols.CanutilsLelycanopenGwTxt.Value = true;
                    Symbols.CanutilsLelycanopenEmcy.Value = true;
                    Symbols.CanutilsLelycanopenRpdo.Value = true;
                    Symbols.CanutilsLelycanopenTpdo.Value = true;
                    Symbols.CanutilsLelycanopenSync.Value = true;
                    Symbols.CanutilsLelycanopenCsdo.Value = true;
                }
            }
        }

        if (CanutilsLelycanopenToolsCoctl.Value)
        {
            CanutilsLelycanopenToolsCoctlPriority = this.Config<int>("CANUTILS_LELYCANOPEN_TOOLS_COCTL_PRIORITY")
                .Prompt("coctl task priority")
                .Default(100);

            CanutilsLelycanopenToolsCoctlStacksize = this.Config<int>("CANUTILS_LELYCANOPEN_TOOLS_COCTL_STACKSIZE")
                .Prompt("coctl stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
