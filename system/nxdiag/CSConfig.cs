using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Nxdiag;

internal sealed class NxdiagMenu : Menu
{
    public Config<bool> SystemNxdiag { get; private set; } = null!;
    public Config<int> SystemNxdiagPriority { get; private set; } = null!;
    public Config<int> SystemNxdiagStacksize { get; private set; } = null!;
    public Config<bool> SystemNxdiagConf { get; private set; } = null!;
    public Config<bool> SystemNxdiagCompFlags { get; private set; } = null!;
    public Config<bool> SystemNxdiagHostPath { get; private set; } = null!;
    public Config<bool> SystemNxdiagHostPackages { get; private set; } = null!;
    public Config<bool> SystemNxdiagHostModules { get; private set; } = null!;
    public Config<bool> SystemNxdiagVerbose { get; private set; } = null!;
    public Config<bool> SystemNxdiagEspressif { get; private set; } = null!;
    public Config<bool> SystemNxdiagEspressifChip { get; private set; } = null!;
    public Config<bool> SystemNxdiagEspressifChipWoTool { get; private set; } = null!;

    internal NxdiagMenu()
    {
        SystemNxdiag = this.Config<bool>("SYSTEM_NXDIAG", isMenu: true)
            .Prompt("System information and diagnostic (nxdiag)")
            .Default(false)
            .Help("Enable the nxdiag application to gather and display host\nand target system information. It can also perform some\ndiagnostic checks on the host and target systems.");

        if (SystemNxdiag.Value)
        {
            SystemNxdiagPriority = this.Config<int>("SYSTEM_NXDIAG_PRIORITY")
                .Prompt("Nxdiag task priority")
                .Default(100);

            SystemNxdiagStacksize = this.Config<int>("SYSTEM_NXDIAG_STACKSIZE")
                .Prompt("Nxdiag stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            this.Comment("NuttX system information");

            SystemNxdiagConf = this.Config<bool>("SYSTEM_NXDIAG_CONF")
                .Prompt("Get NuttX configuration")
                .Default(false)
                .Help("Enable the nxdiag application to list the configuration options\nused to compile NuttX. This is useful for debugging the host and\ntarget systems. Enables the \"-c\" and \"--nuttx-config\" options.");

            SystemNxdiagCompFlags = this.Config<bool>("SYSTEM_NXDIAG_COMP_FLAGS")
                .Prompt("Get NuttX compilation flags")
                .Default(false)
                .Help("Enable the nxdiag application to list the NuttX compilation\nflags. This is useful for debugging the host and target\nsystems. Enables the \"-f\" and \"--nuttx-flags\" options.");

            this.Comment("Host system infromation");

            SystemNxdiagHostPath = this.Config<bool>("SYSTEM_NXDIAG_HOST_PATH")
                .Prompt("Get host system PATH")
                .Default(false)
                .Help("Enable the nxdiag application to list the host system PATH\nvariable. This is useful for debugging the host system.\nEnables the \"-p\" and \"--host-path\" options.");

            SystemNxdiagHostPackages = this.Config<bool>("SYSTEM_NXDIAG_HOST_PACKAGES")
                .Prompt("Get host system packages")
                .Default(false)
                .Help("Enable the nxdiag application to list the installed packages\non the host system. This is useful for debugging the host\nsystem. Enables the \"-k\" and \"--host-packages\" options.");

            SystemNxdiagHostModules = this.Config<bool>("SYSTEM_NXDIAG_HOST_MODULES")
                .Prompt("Get host system python modules")
                .Default(false)
                .Help("Enable the nxdiag application to list the installed Python\nmodules on the host system. This is useful for debugging the\nhost system. Enables the \"-m\" and \"--host-modules\" options.");

            SystemNxdiagVerbose = this.Config<bool>("SYSTEM_NXDIAG_VERBOSE")
                .Prompt("Verbose")
                .Default(false)
                .Help("Enable printing nxdiag application information during build.");

            this.Comment("Vendor specific information");

            if (Symbols.ArchChipEsp32.Value || Symbols.ArchChipEsp32s2.Value || Symbols.ArchChipEsp32s3.Value || Symbols.ArchChipEsp32c3.Value || Symbols.ArchChipEsp32c6.Value || Symbols.ArchChipEsp32h2.Value)
            {
                SystemNxdiagEspressif = this.Config<bool>("SYSTEM_NXDIAG_ESPRESSIF")
                    .Prompt("Espressif")
                    .Default(false)
                    .Help("Enable Espressif-specific information and checks.");
            }

            if (Symbols.ArchChipEsp32.Value || Symbols.ArchChipEsp32s2.Value || Symbols.ArchChipEsp32s3.Value || Symbols.ArchChipEsp32c3.Value || Symbols.ArchChipEsp32c6.Value || Symbols.ArchChipEsp32h2.Value)
            {
                SystemNxdiagEspressifChip = this.Config<bool>("SYSTEM_NXDIAG_ESPRESSIF_CHIP")
                    .Prompt("Espressif Chip")
                    .Default(false)
                    .Help("Enable Espressif-specific information about chip. Chip must be connected during build process.");
            }

            if (SystemNxdiagEspressifChip.Value)
            {
                SystemNxdiagEspressifChipWoTool = this.Config<bool>("SYSTEM_NXDIAG_ESPRESSIF_CHIP_WO_TOOL")
                    .Prompt("Espressif Chip info without esptool")
                    .Default(false)
                    .Help("Enable Espressif-specific information about chip without using esptool.");
            }
        }
    }
}
