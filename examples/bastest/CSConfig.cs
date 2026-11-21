using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Bastest;

internal sealed class BastestMenu : Menu
{
    public Config<Tristate> ExamplesBastest { get; private set; } = null!;
    public Config<int> ExamplesBastestDevminor { get; private set; } = null!;
    public Config<string> ExamplesBastestDevpath { get; private set; } = null!;

    internal BastestMenu()
    {
        if (Symbols.FsRomfs.Raw & Symbols.InterpretersBas.Raw)
        {
            ExamplesBastest = this.Config<Tristate>("EXAMPLES_BASTEST")
                .Prompt("Setup Test Files for BAS")
                .Default(static () => false)
                .Help("Mount the ROMFS file system containing the BAS test files at\n/mnt/romfs.  This selection depends both on INTERPRETER_BAS to provide\nthe BASIC interpreter and and upon FS_ROMFS to provide support for the\nROMFS file system.\n\nThe logic in certain tests (test33.bas and test36.bas will also fail\nif there is no writable file system mount at /tmp.");
        }

        if (Symbols.ExamplesBastest.Raw)
        {
            ExamplesBastestDevminor = this.Config<int>("EXAMPLES_BASTEST_DEVMINOR")
                .Prompt("ROMFS Minor Device Number")
                .Default(0)
                .Help("The minor device number of the ROMFS block. For example, the N in\n/dev/ramN. Used for registering the RAM block driver that will hold\nthe ROMFS file system containing the BASIC files to be tested.\nDefault: 0");

            ExamplesBastestDevpath = this.Config<string>("EXAMPLES_BASTEST_DEVPATH")
                .Prompt("ROMFS Device Path")
                .Default("/dev/ram0")
                .Help("The path to the ROMFS block driver device.  This must match\nEXAMPLES_BASTEST_DEVMINOR. Used for registering the RAM block driver\nthat will hold the ROMFS file system containing the BASIC files to\nbe tested.  Default: \"/dev/ram0\"");
        }
    }
}
