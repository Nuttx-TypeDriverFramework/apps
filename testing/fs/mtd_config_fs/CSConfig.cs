using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Fs.MtdConfigFs;

internal sealed class MtdConfigFsMenu : Menu
{
    public Config<Tristate> TestingMtdConfigNvs { get; private set; } = null!;
    public Config<string> TestingMtdConfigProgname { get; private set; } = null!;
    public Config<string> TestingMtdConfigMountptName { get; private set; } = null!;
    public Config<int> TestingMtdConfigMountptMaxname { get; private set; } = null!;
    public Config<int> TestingMtdConfigFlashSectionSize { get; private set; } = null!;
    public Config<int> TestingMtdConfigFlashSectionCount { get; private set; } = null!;
    public Config<int> TestingMtdConfigPriority { get; private set; } = null!;
    public Config<int> TestingMtdConfigStacksize { get; private set; } = null!;
    public Config<bool> TestingMtdConfigVerbose { get; private set; } = null!;

    internal MtdConfigFsMenu()
    {
        if (Symbols.MtdConfigNvs.Value)
        {
            TestingMtdConfigNvs = this.Config<Tristate>("TESTING_MTD_CONFIG_NVS")
                .Prompt("MTD Config fail-safe storage test")
                .Default(static () => false)
                .Help("Enable the fail-safe storage test");
            if (Symbols.TestingMtdConfigNvs.Raw)
            {
                Symbols.MtdConfigNamed.Value = true;
            }
        }

        if (Symbols.TestingMtdConfigNvs.Raw)
        {
            TestingMtdConfigProgname = this.Config<string>("TESTING_MTD_CONFIG_PROGNAME")
                .Prompt("Program name")
                .Default("mtdconfig_fs_test")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            TestingMtdConfigMountptName = this.Config<string>("TESTING_MTD_CONFIG_MOUNTPT_NAME")
                .Prompt("MTD driver mount pt")
                .Default("/dev/mtdnvs_flash");

            TestingMtdConfigMountptMaxname = this.Config<int>("TESTING_MTD_CONFIG_MOUNTPT_MAXNAME")
                .Prompt("MTD driver mount pt path len")
                .Default(64);

            TestingMtdConfigFlashSectionSize = this.Config<int>("TESTING_MTD_CONFIG_FLASH_SECTION_SIZE")
                .Prompt("MTD flash section size")
                .Default(4096);

            TestingMtdConfigFlashSectionCount = this.Config<int>("TESTING_MTD_CONFIG_FLASH_SECTION_COUNT")
                .Prompt("MTD flash section count")
                .Default(3);

            TestingMtdConfigPriority = this.Config<int>("TESTING_MTD_CONFIG_PRIORITY")
                .Prompt("MTD nvs test task priority")
                .Default(100);

            TestingMtdConfigStacksize = this.Config<int>("TESTING_MTD_CONFIG_STACKSIZE")
                .Prompt("MTD nvs test stack size")
                .Default(4096);

            TestingMtdConfigVerbose = this.Config<bool>("TESTING_MTD_CONFIG_VERBOSE")
                .Prompt("Verbose output")
                .Default(false);
        }
    }
}
