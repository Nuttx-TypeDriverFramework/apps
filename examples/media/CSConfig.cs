using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Media;

internal sealed class MediaMenu : Menu
{
    public Config<Tristate> ExamplesMedia { get; private set; } = null!;
    public Config<string> ExamplesMediaDevpath { get; private set; } = null!;
    public Config<int> ExamplesMediaBlocksize { get; private set; } = null!;
    public Config<string> ExamplesMediaProgname { get; private set; } = null!;

    internal MediaMenu()
    {
        ExamplesMedia = this.Config<Tristate>("EXAMPLES_MEDIA")
            .Prompt("Media test")
            .Default(static () => false)
            .Help("Enable the media test.  This test simply writes values onto the\nmedia hidden behind a character driver and verifies that the media\ncan be successfully written and read.  This low level test is\nuseful in the early phases of the bringup of a new block or mtd\ndriver because it avoids the complexity of a file system.\n\nThis test uses a character driver and cannot directly access block\nor mtd drivers.  This test is suitable for use EEPROM character\ndrivers (see nuttx/drivers/eeprom), or with block drivers wrapped\nas character drivers (see nuttx/drivers/bch)\n\n        int ret = bchdev_register(<path-to-block-driver>,\n                                  <path-to-character-driver>, false);\n\nMTD drivers need an additional wrapper layer, the FTL wrapper must\nfirst be used to convert the MTD driver to a block device:\n\n        int ret = ftl_initialize(<N>, mtd);\n        ret = bchdev_register(/dev/mtdblock<N>, <path-to-character-driver>,\n                              false);");

        if (Symbols.ExamplesMedia.Raw)
        {
            ExamplesMediaDevpath = this.Config<string>("EXAMPLES_MEDIA_DEVPATH")
                .Prompt("Character driver path")
                .Default("/dev/mtd0")
                .Help("This is the full path to the character driver that is used to\naccess the media.  This test is suitable for use EEPROM character\ndrivers (see nuttx/drivers/eeprom), or with block drivers wrapped as\ncharacter drivers (see nuttx/drivers/bch)\n\n        int ret = bchdev_register(<path-to-block-driver>,\n                                  <path-to-character-driver>, false);\n\nMTD drivers need an additional wrapper layer, the FTL wrapper must\nfirst be used to convert the MTD driver to a block device:\n\n        int ret = ftl_initialize(<N>, mtd);\n        ret = bchdev_register(/dev/mtdblock<N>, <path-to-character-driver>,\n                              false);\n\nNOTE: This driver path can be overridden when the application is\nexecuted by providing a differ device path on the 'media' command line.");

            ExamplesMediaBlocksize = this.Config<int>("EXAMPLES_MEDIA_BLOCKSIZE")
                .Prompt("Block size")
                .Default(512)
                .Help("This test will attempt to determine the block size of the underlying\nblock or MTD driver using ioctl calls.  This default value will only\nbe used in the event that the test logic is unable to determine the\nunderlying block size of the media.  This value should match the\nblock/MTD device's (erase) block size.");

            ExamplesMediaProgname = this.Config<string>("EXAMPLES_MEDIA_PROGNAME")
                .Prompt("Program name")
                .Default("media")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");
        }
    }
}
