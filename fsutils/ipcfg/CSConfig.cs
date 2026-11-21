using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Fsutils.Ipcfg;

internal sealed class IpcfgMenu : Menu
{
    public Config<bool> FsutilsIpcfg { get; private set; } = null!;
    public Config<bool> IpcfgWritable { get; private set; } = null!;
    public Config<bool> IpcfgBinary { get; private set; } = null!;
    public Config<string> IpcfgPath { get; private set; } = null!;
    public Config<bool> IpcfgChardev { get; private set; } = null!;
    public Config<int> IpcfgOffset { get; private set; } = null!;

    internal IpcfgMenu()
    {
        if (Symbols.NetIpv4.Value || Symbols.NetIpv6.Value)
        {
            FsutilsIpcfg = this.Config<bool>("FSUTILS_IPCFG")
                .Prompt("IP Configuration File Support")
                .Default(false)
                .Help("Enables support for an IP configuration file that holds IP\naddress and/or DHCP configuration information for a\nspecific network device");
        }

        if (FsutilsIpcfg.Value)
        {
            IpcfgWritable = this.Config<bool>("IPCFG_WRITABLE")
                .Prompt("Writable IP Configuration")
                .Default(true)
                .Help("Can be used to disable writing to the IP Configuration file.  This\nwould be necessary if, for example, the IP Configuration file were\nprovided on a read-only file system.");

            IpcfgBinary = this.Config<bool>("IPCFG_BINARY")
                .Prompt("Binary IP Configuration File")
                .Default(false)
                .Help("By default, the IP configuration file is an ASCII human readable\nfile with <varialble>=<value> pairs.  A Binary interface may be used\nfor more constrained media such as EEPROM.");

            IpcfgPath = this.Config<string>("IPCFG_PATH")
                .Prompt("IP Configuration File Directory")
                .Default("/etc/sysconfig/network-scripts")
                .Help("Specifies the full path to the directory or mountpoint that holds\nthe IP Configuration files.  Each individual configuration file\nwithin this directory will have names like ipcfg-eth0.\n\nIf CONFIG_IPCFG_CHARDEV is select, this setting is interpreted\ndifferently.  In this case, CONFIG_IPCFG_PATH is the full path\nto the character driver.");

            if (IpcfgBinary.Value)
            {
                IpcfgChardev = this.Config<bool>("IPCFG_CHARDEV")
                    .Prompt("Character Driver")
                    .Default(false)
                    .Help("In some use cases, where there is only a single network device and\nonly a single network device, a character driver on, perhaps, EEPROM\nmay be used.  In this case there is not file system and the\nCONFIG_IPCFG_PATH will refer to that character driver.\n\nNOTE that this configuration is only support with CONFIG_IPCFG_BINARY.");
            }

            if (IpcfgChardev.Value)
            {
                IpcfgOffset = this.Config<int>("IPCFG_OFFSET")
                    .Prompt("Data offset")
                    .Default(0)
                    .Help("Seek to this offset before reading or writing the IP Configuration.\nThis is only support for the character driver device.  This permits\nsome formatting of, say, EEPROM, so that multiple, different\nconfigurations can be maintained at different offsets into the IP\nConfiguration File.");
            }
        }
    }
}
