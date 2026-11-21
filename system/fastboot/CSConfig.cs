using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Fastboot;

internal sealed class FastbootMenu : Menu
{
    public Config<bool> SystemFastbootd { get; private set; } = null!;
    public Config<int> SystemFastbootdPriority { get; private set; } = null!;
    public Config<int> SystemFastbootdStacksize { get; private set; } = null!;
    public Config<int> SystemFastbootdDownloadMax { get; private set; } = null!;
    public Config<bool> SystemFastbootdUsbBoardctl { get; private set; } = null!;
    public Config<bool> SystemFastbootdShell { get; private set; } = null!;
    public Config<bool> SystemFastbootdNetInit { get; private set; } = null!;

    internal FastbootMenu()
    {
        if (Symbols.Usbfastboot.Value || Symbols.NetTcp.Value && Symbols.NetTcpbacklog.Value)
        {
            SystemFastbootd = this.Config<bool>("SYSTEM_FASTBOOTD", isMenu: true)
                .Prompt("fastbootd")
                .Default(false)
                .Help("Enable Fastboot daemon.\nThe USB transport depends on USBFASTBOOT.\nThe TCP network transport depends on NET_TCP and NET_TCPBACKLOG.");
        }

        if (SystemFastbootd.Value)
        {
            SystemFastbootdPriority = this.Config<int>("SYSTEM_FASTBOOTD_PRIORITY")
                .Prompt("USB-fastboot task priority")
                .Default(100);

            SystemFastbootdStacksize = this.Config<int>("SYSTEM_FASTBOOTD_STACKSIZE")
                .Prompt("USB-fastboot stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SystemFastbootdDownloadMax = this.Config<int>("SYSTEM_FASTBOOTD_DOWNLOAD_MAX")
                .Prompt("USB-fastboot download buffer size")
                .Default(40960);

            if (Symbols.Boardctl.Value)
            {
                if (Symbols.BoardctlUsbdevctrl.Value)
                {
                    if (Symbols.Usbfastboot.Value)
                    {
                        SystemFastbootdUsbBoardctl = this.Config<bool>("SYSTEM_FASTBOOTD_USB_BOARDCTL")
                            .Prompt("USB Board Control")
                            .Default(false)
                            .Help("Connect usbdev before running fastboot daemon.");
                    }
                }
            }

            if (Symbols.SchedChildStatus.Value)
            {
                if (Symbols.SystemPopen.Value)
                {
                    SystemFastbootdShell = this.Config<bool>("SYSTEM_FASTBOOTD_SHELL")
                        .Prompt("Execute custom commands")
                        .Default(false)
                        .Help("Enable to support executing custom commands.\ne.g. fastboot oem shell ps\ne.g. fastboot oem shell \"mkrd -m 10 -s 512 640\"");
                }
            }

            SystemFastbootdNetInit = this.Config<bool>("SYSTEM_FASTBOOTD_NET_INIT")
                .Prompt("Network initialization")
                .Default(false)
                .Help("This option enables/disables all network initialization in fastboot server.");
            if (Symbols.SystemFastbootdNetInit.Value)
            {
                Symbols.NetutilsNetinit.Value = true;
            }
        }
    }
}
