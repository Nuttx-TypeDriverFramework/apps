using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Elf.Main;

internal sealed class MainMenu : Menu
{
    public enum ElfFileSystem { Romfs, Cromfs, Extern }
    public Config<Tristate> ExamplesElf { get; private set; } = null!;
    public Choice<ElfFileSystem> SelectedElfFileSystem { get; private set; } = null!;
    public Config<bool> ExamplesElfFsmount { get; private set; } = null!;
    public Config<bool> ExamplesElfFsremoveable { get; private set; } = null!;
    public Config<int> ExamplesElfDevminor { get; private set; } = null!;
    public Config<string> ExamplesElfFstype { get; private set; } = null!;
    public Config<string> ExamplesElfDevpath { get; private set; } = null!;
    public Config<bool> ExamplesElfSyscall { get; private set; } = null!;
    public Config<bool> ExamplesElfLibc { get; private set; } = null!;
    public Config<bool> ExamplesElfCxx { get; private set; } = null!;

    internal MainMenu()
    {
        if (Symbols.Elf.Value)
        {
            ExamplesElf = this.Config<Tristate>("EXAMPLES_ELF")
                .Prompt("ELF Loader Example")
                .Default(static () => false)
                .Help("Enable the ELF loader example");
            if (Symbols.ExamplesElf.Raw)
            {
                Symbols.LibcExecfuncs.Value = true;
            }
        }

        if (Symbols.ExamplesElf.Raw)
        {
            SelectedElfFileSystem = this.Choice<ElfFileSystem>(choice =>
            {
                choice.Prompt("ELF File System");
                choice.Default(ElfFileSystem.Romfs, when: static () => Symbols.FsRomfs.Value && Symbols.BuildFlat.Value);
                choice.Default(ElfFileSystem.Cromfs, when: static () => !Symbols.FsRomfs.Value && Symbols.FsCromfs.Value && Symbols.BuildFlat.Value);
                choice.Default(ElfFileSystem.Extern, when: static () => !Symbols.FsRomfs.Value && !Symbols.FsCromfs.Value || !Symbols.BuildFlat.Value);

                if (Symbols.FsRomfs.Value && Symbols.BuildFlat.Value)
                {
                    choice.Option(ElfFileSystem.Romfs, "EXAMPLES_ELF_ROMFS", "ROMFS")
                        .Help("Automatically generates and mounts an internal ROMFS file\nsystem");
                }

                if (Symbols.FsCromfs.Value && Symbols.BuildFlat.Value)
                {
                    choice.Option(ElfFileSystem.Cromfs, "EXAMPLES_ELF_CROMFS", "CROMFS")
                        .Help("Automatically generates and mounts an internal CROMFS file\nsystem");
                }

                choice.Option(ElfFileSystem.Extern, "EXAMPLES_ELF_EXTERN", "External File system")
                    .Help("The file system is assumed to reside on some external media\nsuch as an SD card or a USB FLASH drive.  In this case, that\nexternal file system must be created manually by copying the\nfiles in apps/examples/elf/tests/extfs to the volume.\n\nThe external volume can optionally be mounted by the test if\nthe CONFIG_EXAMPLES_FSMOUNT option is also selected.");
            });

            if (SelectedElfFileSystem.Is(ElfFileSystem.Extern))
            {
                ExamplesElfFsmount = this.Config<bool>("EXAMPLES_ELF_FSMOUNT")
                    .Prompt("Mount external file system")
                    .Default(true)
                    .Help("Automatically mount the external file system using the block\ndevice provided by CONFIG_EXAMPLES_ELF_DEVPATH and the file\nsystem type specified by CONFIG_EXAMPLES_ELF_FSTYPE.");
            }

            if (ExamplesElfFsmount.Value)
            {
                ExamplesElfFsremoveable = this.Config<bool>("EXAMPLES_ELF_FSREMOVEABLE")
                    .Prompt("Removable file system")
                    .Default(false)
                    .Help("If the external file system is on removable media such as an\nSD card or a USB FLASH driver, then this option may be selected\nto build in logic to wait for the media to be installed and\ninitialized before trying to mount it.");
            }

            if (SelectedElfFileSystem.Is(ElfFileSystem.Romfs))
            {
                ExamplesElfDevminor = this.Config<int>("EXAMPLES_ELF_DEVMINOR")
                    .Prompt("ROMFS Minor Device Number")
                    .Default(0)
                    .Help("The minor device number of the ROMFS block. For example, the N in\n/dev/ramN.  Used for registering the RAM block driver that will hold\nthe ROMFS file system containing the ELF executables to be tested.\nDefault: 0");
            }

            if (ExamplesElfFsmount.Value)
            {
                ExamplesElfFstype = this.Config<string>("EXAMPLES_ELF_FSTYPE")
                    .Prompt("External file system type")
                    .Default("vfat")
                    .Help("The type of the external file system as will be used in the mount()\ncommand.  Default: \"vfat\".\nIf the type of the external file system is set to \"romfs\" a romfs.img\nis created in apps/examples/elf/tests/ this can be copied to an\ninternal block device.");
            }

            if (SelectedElfFileSystem.Is(ElfFileSystem.Romfs) || ExamplesElfFsmount.Value)
            {
                ExamplesElfDevpath = this.Config<string>("EXAMPLES_ELF_DEVPATH")
                    .Prompt("Block driver device path")
                    .Default("/dev/ram0", when: () => SelectedElfFileSystem.Is(ElfFileSystem.Romfs))
                    .Default("/dev/mmcsd0", when: () => ExamplesElfFsmount.Value)
                    .Help("The path to the ROMFS/External block driver device.  This must match\nEXAMPLES_ELF_DEVMINOR for the case of ROMFS.  Used for mounting the\nfile system containing the ELF executables to be tested.  Default:\n\"/dev/ram0\" for ROMFS, \"/dev/mmcsd0\" for the external file system.");
            }

            if (Symbols.LibSyscall.Value)
            {
                ExamplesElfSyscall = this.Config<bool>("EXAMPLES_ELF_SYSCALL")
                    .Prompt("Link with SYSCALL library")
                    .Default(false)
                    .Help("Link with the SYSCALL library.  By default, all undefined symbols\nmust be provided via a symbol table.  But if this option is\nselected, then each ELF test program will link with the SYSCALL\nlibrary and will interface with the OS system calls.  In this case,\nthose symbols will not be undefined.  If the SYSCALL library is\navailable then you probably will want to select this option.");
            }

            ExamplesElfLibc = this.Config<bool>("EXAMPLES_ELF_LIBC")
                .Prompt("Link with LIBC")
                .Default(false)
                .Help("Link with the C library (and also math library if it was built).\nBy default, all undefined symbols must be provided via a symbol\ntable.  But if this option is selected, then each ELF test program\nwill link with the C library and will not require symbol table\nentries.  You probably will NOT want this option, however,\nbecause it will substantially increase the size of code.  For\nexample, a separate copy of printf() would be linked with every\nprogram greatly increasing the total code size.  This option is\nprimarily intended only for testing.");

            if (Symbols.Uclibcxx.Value || Symbols.Libcxx.Value)
            {
                ExamplesElfCxx = this.Config<bool>("EXAMPLES_ELF_CXX")
                    .Prompt("uClibc++/libcxx is installed")
                    .Default(false)
                    .Help("By default, uClibc++/libcxx is not installed and configured. If the\nuser installs and configures the C++ standard library, this\nexample will compile the demos using it.");
            }
        }
    }
}
