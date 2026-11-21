using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Adb;

internal sealed class AdbMenu : Menu
{
    public enum CheckUsbHotplug { Bytimer, Bynotify }
    public Config<Tristate> SystemAdbd { get; private set; } = null!;
    public Config<string> AdbdProgname { get; private set; } = null!;
    public Config<int> AdbdStacksize { get; private set; } = null!;
    public Config<int> AdbdPriority { get; private set; } = null!;
    public Config<bool> AdbdAuthentication { get; private set; } = null!;
    public Config<bool> AdbdAuthPubkey { get; private set; } = null!;
    public Config<int> AdbdTokenSize { get; private set; } = null!;
    public Config<string> AdbdDeviceId { get; private set; } = null!;
    public Config<string> AdbdProductName { get; private set; } = null!;
    public Config<string> AdbdProductModel { get; private set; } = null!;
    public Config<string> AdbdProductDevice { get; private set; } = null!;
    public Config<string> AdbdFeatures { get; private set; } = null!;
    public Config<int> AdbdPayloadSize { get; private set; } = null!;
    public Config<int> AdbdCnxnPayloadSize { get; private set; } = null!;
    public Config<int> AdbdFrameMax { get; private set; } = null!;
    public Config<bool> AdbdTcpServer { get; private set; } = null!;
    public Config<int> AdbdTcpServerPort { get; private set; } = null!;
    public Config<bool> AdbdUsbServer { get; private set; } = null!;
    public Choice<CheckUsbHotplug> SelectedCheckUsbHotplug { get; private set; } = null!;
    public Config<bool> AdbdQemuServer { get; private set; } = null!;
    public Config<int> AdbdQemuServerPort { get; private set; } = null!;
    public Config<bool> AdbdLogcatService { get; private set; } = null!;
    public Config<bool> AdbdFileService { get; private set; } = null!;
    public Config<bool> AdbdFileSymlink { get; private set; } = null!;
    public Config<bool> AdbdShellService { get; private set; } = null!;
    public Config<string> AdbdShellServiceCmd { get; private set; } = null!;
    public Config<string> AdbdShellServicePath { get; private set; } = null!;
    public Config<bool> AdbdSocketService { get; private set; } = null!;
    public Config<bool> AdbdUsbBoardctl { get; private set; } = null!;
    public Config<bool> AdbdNetInit { get; private set; } = null!;

    internal AdbMenu()
    {
        if (Symbols.Libuv.Value)
        {
            SystemAdbd = this.Config<Tristate>("SYSTEM_ADBD", isMenu: true)
                .Prompt("ADB daemon application")
                .Default(static () => false)
                .Help("Enable support for adb daemon.");
            if (Symbols.SystemAdbd.Raw)
            {
                Symbols.LibcPrintExtension.Value = true;
            }
        }

        if (Symbols.SystemAdbd.Raw)
        {
            AdbdProgname = this.Config<string>("ADBD_PROGNAME")
                .Prompt("Program name")
                .Default("adbd")
                .Help("This is the name of the program that will be used.");

            AdbdStacksize = this.Config<int>("ADBD_STACKSIZE")
                .Prompt("Stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The size of stack allocated for the adb daemon task.");

            AdbdPriority = this.Config<int>("ADBD_PRIORITY")
                .Prompt("Task priority")
                .Default(100)
                .Help("The priority of the adb daemon task.");

            AdbdAuthentication = this.Config<bool>("ADBD_AUTHENTICATION")
                .Prompt("Authentication support")
                .Default(false)
                .Help("Enable authentication for adb daemon.");

            if (AdbdAuthentication.Value)
            {
                AdbdAuthPubkey = this.Config<bool>("ADBD_AUTH_PUBKEY")
                    .Prompt("Public key authentication")
                    .Default(false)
                    .Help("Enable hook to accept new public keys.");

                AdbdTokenSize = this.Config<int>("ADBD_TOKEN_SIZE")
                    .Prompt("Authentication token size")
                    .Default(20);
            }

            if (!Symbols.BoardctlUniqueid.Value)
            {
                AdbdDeviceId = this.Config<string>("ADBD_DEVICE_ID")
                    .Prompt("Default adb device id")
                    .Default("");
            }

            AdbdProductName = this.Config<string>("ADBD_PRODUCT_NAME")
                .Prompt("Default adb product name")
                .Default("adb dev");

            AdbdProductModel = this.Config<string>("ADBD_PRODUCT_MODEL")
                .Prompt("Default adb product model")
                .Default("adb board");

            AdbdProductDevice = this.Config<string>("ADBD_PRODUCT_DEVICE")
                .Prompt("Default adb product device")
                .Default("NuttX device");

            AdbdFeatures = this.Config<string>("ADBD_FEATURES")
                .Prompt("Default adb server features list")
                .Default("cmd");

            AdbdPayloadSize = this.Config<int>("ADBD_PAYLOAD_SIZE")
                .Prompt("Normal ADB frame size")
                .Default(1024)
                .Help("Normal frame size in bytes.");

            AdbdCnxnPayloadSize = this.Config<int>("ADBD_CNXN_PAYLOAD_SIZE")
                .Prompt("Connection frame size")
                .Default(1024)
                .Help("Connection frame is bigger than others.\nCan be between 128 to 256 bytes in most of the cases.\nIf authentication is enabled, frame size must bigger\nto receive public key from host (around 1024 bytes).");

            AdbdFrameMax = this.Config<int>("ADBD_FRAME_MAX")
                .Prompt("Frame pool size")
                .Default(1)
                .Help("ADB frame pool size.");

            if (Symbols.NetTcpNoStack.Value || Symbols.NetTcpbacklog.Value)
            {
                AdbdTcpServer = this.Config<bool>("ADBD_TCP_SERVER")
                    .Prompt("Network socket transport support")
                    .Default(false)
                    .Help("Run adb daemon on network socket.");
            }

            if (AdbdTcpServer.Value)
            {
                AdbdTcpServerPort = this.Config<int>("ADBD_TCP_SERVER_PORT")
                    .Prompt("Network socket transport port")
                    .Default(5555)
                    .Help("Port used by adb daemon socket server");
            }

            if (Symbols.Usbadb.Value)
            {
                AdbdUsbServer = this.Config<bool>("ADBD_USB_SERVER")
                    .Prompt("USB transport support")
                    .Default(false)
                    .Help("Run adb daemon on USB bus");
            }

            SelectedCheckUsbHotplug = this.Choice<CheckUsbHotplug>(choice =>
            {
                choice.Prompt("Check usb hotplug");
                choice.Default(CheckUsbHotplug.Bytimer);

                if (AdbdUsbServer.Value)
                {
                    choice.Option(CheckUsbHotplug.Bytimer, "ADBD_USB_HOTPLUG_BYTIMER", "Using 1s timer to check usb hotplug")
                        .Help("Using 1s timer to check usb hotplug");
                }

                if (AdbdUsbServer.Value)
                {
                    if (Symbols.FsNotify.Value)
                    {
                        choice.Option(CheckUsbHotplug.Bynotify, "ADBD_USB_HOTPLUG_BYNOTIFY", "Using fs notify to check usb hotplug")
                            .Help("Using fs notify to monitor usb hotplug");
                    }
                }
            });

            if (Symbols.GoldfishPipe.Value)
            {
                AdbdQemuServer = this.Config<bool>("ADBD_QEMU_SERVER")
                    .Prompt("QEMU pipe transport support")
                    .Default(false)
                    .Help("Run adb daemon on qemu pipe");
            }

            if (AdbdQemuServer.Value)
            {
                AdbdQemuServerPort = this.Config<int>("ADBD_QEMU_SERVER_PORT")
                    .Prompt("QEMU pipe transport port")
                    .Default(5555)
                    .Help("Port used by adb daemon qemu pipe server");
            }

            if (Symbols.RamlogSyslog.Value)
            {
                AdbdLogcatService = this.Config<bool>("ADBD_LOGCAT_SERVICE")
                    .Prompt("ADB logcat support")
                    .Default(false)
                    .Help("Enable \"adb logcat\" feature.");
                if (Symbols.AdbdLogcatService.Value)
                {
                    Symbols.LibcPrintExtension.Value = true;
                }
            }

            AdbdFileService = this.Config<bool>("ADBD_FILE_SERVICE")
                .Prompt("ADB file sync support")
                .Default(false)
                .Help("Enable \"adb ls/push/pull\" feature.");

            if (AdbdFileService.Value)
            {
                if (Symbols.PseudofsSoftlinks.Value)
                {
                    AdbdFileSymlink = this.Config<bool>("ADBD_FILE_SYMLINK")
                        .Prompt("File service symlink support")
                        .Default(static () => Symbols.PseudofsSoftlinks.Value)
                        .Help("Enable fs symlink support.");
                }
            }

            if (Symbols.SystemNsh.Raw)
            {
                if (Symbols.LibcExecfuncs.Value)
                {
                    if (Symbols.Pseudoterm.Value)
                    {
                        if (Symbols.SchedChildStatus.Value)
                        {
                            AdbdShellService = this.Config<bool>("ADBD_SHELL_SERVICE")
                                .Prompt("ADB shell support")
                                .Default(false)
                                .Help("Enable \"adb shell\" feature.");
                        }
                    }
                }
            }

            if (AdbdShellService.Value)
            {
                AdbdShellServiceCmd = this.Config<string>("ADBD_SHELL_SERVICE_CMD")
                    .Prompt("ADB shell command")
                    .Default("sh")
                    .Help("The shell command name.");
            }

            if (AdbdShellService.Value)
            {
                AdbdShellServicePath = this.Config<string>("ADBD_SHELL_SERVICE_PATH")
                    .Prompt("ADB shell path")
                    .Default("/bin/sh")
                    .Help("The path to the shell executable.");
            }

            if (Symbols.Net.Value)
            {
                AdbdSocketService = this.Config<bool>("ADBD_SOCKET_SERVICE")
                    .Prompt("ADB socket service")
                    .Default(false)
                    .Help("Enable \"adb forward|reverse\" feature.");
            }

            if (Symbols.Boardctl.Value)
            {
                if (AdbdUsbServer.Value)
                {
                    AdbdUsbBoardctl = this.Config<bool>("ADBD_USB_BOARDCTL")
                        .Prompt("USB Board Control")
                        .Default(true)
                        .Help("Connect usbdev before running adb daemon.");
                    if (Symbols.AdbdUsbBoardctl.Value)
                    {
                        Symbols.BoardctlUsbdevctrl.Value = true;
                    }
                }
            }

            if (Symbols.Net.Value)
            {
                AdbdNetInit = this.Config<bool>("ADBD_NET_INIT")
                    .Prompt("Network initialization")
                    .Default(false)
                    .Help("This option enables/disables all network initialization in ADB server.");
                if (Symbols.AdbdNetInit.Value)
                {
                    Symbols.NetutilsNetinit.Value = true;
                }
            }
        }
    }
}
