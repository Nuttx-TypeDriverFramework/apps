using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Module.Main;

internal sealed class MainMenu : Menu
{
    public enum BuiltInFileSystemType { Romfs, Cromfs }
    public Config<Tristate> ExamplesModule { get; private set; } = null!;
    public Config<bool> ExamplesModuleBuiltinfs { get; private set; } = null!;
    public Choice<BuiltInFileSystemType> SelectedBuiltInFileSystemType { get; private set; } = null!;
    public Config<int> ExamplesModuleDevminor { get; private set; } = null!;
    public Config<bool> ExamplesModuleFsmount { get; private set; } = null!;
    public Config<bool> ExamplesModuleFsremoveable { get; private set; } = null!;
    public Config<string> ExamplesModuleFstype { get; private set; } = null!;
    public Config<string> ExamplesModuleDevpath { get; private set; } = null!;
    public Config<string> ExamplesModuleBindir { get; private set; } = null!;
    public Config<string> ExamplesModuleFsdata { get; private set; } = null!;
    public Config<bool> ExamplesModuleLibc { get; private set; } = null!;
    public Config<bool> ExamplesModuleLibgcc { get; private set; } = null!;

    internal MainMenu()
    {
        if (Symbols.Module.Value && Symbols.Boardctl.Value)
        {
            ExamplesModule = this.Config<Tristate>("EXAMPLES_MODULE")
                .Prompt("Module Example")
                .Default(static () => false)
                .Help("Enable the module example");
            if (Symbols.ExamplesModule.Raw)
            {
                Symbols.BoardctlOsSymtab.Value = true;
                Symbols.Modules.Value = true;
            }
        }

        if (Symbols.ExamplesModule.Raw)
        {
            if ((Symbols.FsRomfs.Value || Symbols.FsCromfs.Value) && Symbols.BuildFlat.Value)
            {
                ExamplesModuleBuiltinfs = this.Config<bool>("EXAMPLES_MODULE_BUILTINFS")
                    .Prompt("Built-in File System")
                    .Default(true)
                    .Help("This example supports a very, non-standard but also very convenient\nway of testing with example using CONFIG_EXAMPLES_MODULE_BUILTINFS.\nIf this option is selected, the test modules will be built,\ninstalled in the module/lib/fsroot, then converted to a built-in\nROMFS file system.\n\nWhen the test runs, it will automatically create the ROMFS block\ndevice and mount the test modules for testing.\n\nIf this option is not selected, then the modules will be left in\nthe fsroot/ directory.  You can then copy them to, say an SD card,\nfor testing on the target.  That file system will need to be mounted\nsuch that CONFIG_EXAMPLES_MODULE_BINDIR refers to the directory\ncontaining the module binaries (unless the file system is auto-\nmounted)\n\nNOTE: This option can only be used in the FLAT build mode because\nit makes an illegal OS call to ramdisk_register().");
            }

            if (ExamplesModuleBuiltinfs.Value)
            {
                SelectedBuiltInFileSystemType = this.Choice<BuiltInFileSystemType>(choice =>
                {
                    choice.Prompt("Built-in file system type");
                    choice.Default(BuiltInFileSystemType.Romfs, when: static () => Symbols.FsRomfs.Value);
                    choice.Default(BuiltInFileSystemType.Cromfs, when: static () => !Symbols.FsRomfs.Value && Symbols.FsCromfs.Value);

                    if (Symbols.FsRomfs.Value && Symbols.BuildFlat.Value)
                    {
                        choice.Option(BuiltInFileSystemType.Romfs, "EXAMPLES_MODULE_ROMFS", "ROMFS")
                            .Help("Automatically generates and mounts an internal ROMFS file\nsystem");
                    }

                    if (Symbols.FsCromfs.Value && Symbols.BuildFlat.Value)
                    {
                        choice.Option(BuiltInFileSystemType.Cromfs, "EXAMPLES_MODULE_CROMFS", "CROMFS")
                            .Help("Automatically generates and mounts an internal CROMFS file\nsystem");
                    }
                });
            }

            if (SelectedBuiltInFileSystemType.Is(BuiltInFileSystemType.Romfs))
            {
                ExamplesModuleDevminor = this.Config<int>("EXAMPLES_MODULE_DEVMINOR")
                    .Prompt("ROMFS Minor Device Number")
                    .Default(0)
                    .Help("The minor device number of the ROMFS block. For example, the N in /dev/ramN.\nUsed for registering the RAM block driver that will hold the ROMFS file system\ncontaining the MODULE executables to be tested.  Default: 0");
            }

            if (!ExamplesModuleBuiltinfs.Value)
            {
                ExamplesModuleFsmount = this.Config<bool>("EXAMPLES_MODULE_FSMOUNT")
                    .Prompt("Mount external file system")
                    .Default(true)
                    .Help("Automatically mount the external file system using the block\ndevice provided by CONFIG_EXAMPLES_MODULE_DEVPATH and the file\nsystem type specified by CONFIG_EXAMPLES_MODULE_FSTYPE.");
            }

            if (ExamplesModuleFsmount.Value)
            {
                ExamplesModuleFsremoveable = this.Config<bool>("EXAMPLES_MODULE_FSREMOVEABLE")
                    .Prompt("Removable file system")
                    .Default(false)
                    .Help("If the external file system is on removable media such as an\nSD card or a USB FLASH driver, then this option may be selected\nto build in logic to wait for the media to be installed and\ninitialized before trying to mount it.");
            }

            if (ExamplesModuleFsmount.Value)
            {
                ExamplesModuleFstype = this.Config<string>("EXAMPLES_MODULE_FSTYPE")
                    .Prompt("External file system type")
                    .Default("vfat")
                    .Help("The type of the external file system as will be used in the mount()\ncommand.  Default: \"vfat\"");
            }

            if (SelectedBuiltInFileSystemType.Is(BuiltInFileSystemType.Romfs) || ExamplesModuleFsmount.Value)
            {
                ExamplesModuleDevpath = this.Config<string>("EXAMPLES_MODULE_DEVPATH")
                    .Prompt("Block driver device path")
                    .Default("/dev/ram0", when: () => SelectedBuiltInFileSystemType.Is(BuiltInFileSystemType.Romfs))
                    .Default("/dev/mmcsd0", when: () => ExamplesModuleFsmount.Value)
                    .Help("The path to the ROMFS/External block driver device.  This must match\nEXAMPLES_MODULE_DEVMINOR for the case of ROMFS.  Used for mounting the\nfile system containing the ELF executables to be tested.  Default:\n\"/dev/ram0\" for ROMFS, \"/dev/mmcsd0\" for the external file system.");
            }

            if (!ExamplesModuleBuiltinfs.Value && !ExamplesModuleFsmount.Value)
            {
                ExamplesModuleBindir = this.Config<string>("EXAMPLES_MODULE_BINDIR")
                    .Prompt("Path to binaries")
                    .Default("/mnt/moddata")
                    .Help("The full, absolute path to the location for the binaries can be\nlocated in a pre-mounted external file system.");
            }

            if (ExamplesModuleFsmount.Value)
            {
                ExamplesModuleFsdata = this.Config<string>("EXAMPLES_MODULE_FSDATA")
                    .Prompt("Additional data passed to mount")
                    .Default("")
                    .Help("Additional data needed by mount. For example, when hostfs\nis used, this can be \"fs=../apps/bin\"");
            }

            if (Symbols.Experimental.Value)
            {
                ExamplesModuleLibc = this.Config<bool>("EXAMPLES_MODULE_LIBC")
                    .Prompt("Link with LIBC")
                    .Default(false)
                    .Help("Link with the C library (and also math library if it was built).\nBy default, all undefined symbols must be provided via a symbol\ntable.  But if this option is selected, then each MODULE test program\nwill link with the C library and will not require symbol table\nentries.  You probably will NOT want this option, however,\nbecause it will substantially increase the size of code.  For\nexample, a separate copy of printf() would be linked with every\nprogram greatly increasing the total code size.  This option is\nprimarily intended only for testing.\n\nWARNING:  Libc will not be built with -mlong-calls and this may\nresult in runtime linking failures due to out-of-range functions\ncalls.");
            }

            if (Symbols.Experimental.Value)
            {
                ExamplesModuleLibgcc = this.Config<bool>("EXAMPLES_MODULE_LIBGCC")
                    .Prompt("Link with LIBGCC")
                    .Default(false);
            }
        }
    }
}
