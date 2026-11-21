using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Sotest.Main;

internal sealed class MainMenu : Menu
{
    public Config<Tristate> ExamplesSotest { get; private set; } = null!;
    public Config<bool> ExamplesSotestBuiltinfs { get; private set; } = null!;
    public Config<int> ExamplesSotestDevminorMax { get; private set; } = null!;
    public Config<string> ExamplesSotestBindir { get; private set; } = null!;
    public Config<bool> ExamplesSotestLibc { get; private set; } = null!;
    public Config<bool> ExamplesSotestLibgcc { get; private set; } = null!;

    internal MainMenu()
    {
        if (Symbols.LibcDlfcn.Value)
        {
            ExamplesSotest = this.Config<Tristate>("EXAMPLES_SOTEST")
                .Prompt("Shared Library Example")
                .Default(static () => false)
                .Help("Enable the shared library example");
        }

        if (Symbols.ExamplesSotest.Raw)
        {
            if (Symbols.FsRomfs.Value && Symbols.BuildFlat.Value && Symbols.BoardctlRomdisk.Value)
            {
                ExamplesSotestBuiltinfs = this.Config<bool>("EXAMPLES_SOTEST_BUILTINFS")
                    .Prompt("Built-in File System")
                    .Default(true)
                    .Help("This example supports a very, non-standard but also very convenient\nway of testing with example using CONFIG_EXAMPLES_SOTEST_BUILTINFS.\nIf this option is selected, the test shared libraries will be built,\ninstalled in the sotest/lib/fsroot, then converted to a built-in\nROMFS file system.\n\nWhen the test runs, it will automatically create the ROMFS block\ndevice and mount the test shared libraries for testing.\n\nIf this option is not selected, then the shared libraries will be\nleft in the fsroot/ directory.  You can then copy them to, say an SD\ncard, for testing on the target.\n\nNOTE: This option can only be used in the FLAT build mode because\nit makes an illegal OS call to romdisk_register().");
            }

            if (ExamplesSotestBuiltinfs.Value)
            {
                ExamplesSotestDevminorMax = this.Config<int>("EXAMPLES_SOTEST_DEVMINOR_MAX")
                    .Prompt("ROMFS Max Minor Device Number")
                    .Default(5)
                    .Help("The max minor device number of the ROMFS block will be tried.\nFor example, from /dev/ram0 to /dev/ramN.\nUsed for registering the RAM block driver that will hold the ROMFS file system\ncontaining the SOTEST executables to be tested.  Default: 5");
            }

            if (!ExamplesSotestBuiltinfs.Value)
            {
                ExamplesSotestBindir = this.Config<string>("EXAMPLES_SOTEST_BINDIR")
                    .Prompt("Path to Test Shared Libraries")
                    .Default("/mnt/sdcard")
                    .Help("The path to the directory on the mounted volume where the test shared\nlibraries can found at runtime.");
            }

            if (Symbols.Experimental.Value)
            {
                ExamplesSotestLibc = this.Config<bool>("EXAMPLES_SOTEST_LIBC")
                    .Prompt("Link with LIBC")
                    .Default(false)
                    .Help("Link with the C library (and also math library if it was built).\nBy default, all undefined symbols must be provided via a symbol\ntable.  But if this option is selected, then each SOTEST test program\nwill link with the SYSCALL library and will interface with the OS\nsystem calls.  You probably will NOT want this option, however,\nbecause it will substantially increase the size of code.  For\nexample, a separate copy of printf() would be linked with every\nprogram greatly increasing the total code size.  This option is\nprimarily intended only for testing.\n\nWARNING:  Libc will not be built with -mlong-calls and this may\nresult in runtime linking failures due to out-of-range functions\ncalls.");
            }

            if (Symbols.Experimental.Value)
            {
                ExamplesSotestLibgcc = this.Config<bool>("EXAMPLES_SOTEST_LIBGCC")
                    .Prompt("Link with LIBGCC")
                    .Default(false);
            }
        }
    }
}
