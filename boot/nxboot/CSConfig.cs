using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Boot.Nxboot;

internal sealed class NxbootMenu : Menu
{
    public enum ChoosePreferredProgressIndicationType { Dots, Percent }
    public Config<bool> BootNxboot { get; private set; } = null!;
    public Config<string> NxbootPrimarySlotPath { get; private set; } = null!;
    public Config<string> NxbootSecondarySlotPath { get; private set; } = null!;
    public Config<string> NxbootTertiarySlotPath { get; private set; } = null!;
    public Config<Hex> NxbootHeaderSize { get; private set; } = null!;
    public Config<Hex> NxbootPlatformIdentifier { get; private set; } = null!;
    public Config<bool> NxbootBootloader { get; private set; } = null!;
    public Config<bool> NxbootCopyToRam { get; private set; } = null!;
    public Config<Hex> NxbootRamstart { get; private set; } = null!;
    public Config<bool> NxbootSwresetOnly { get; private set; } = null!;
    public Config<bool> NxbootPreventDowngrade { get; private set; } = null!;
    public Config<bool> NxbootProgress { get; private set; } = null!;
    public Config<bool> NxbootPrintfProgress { get; private set; } = null!;
    public Choice<ChoosePreferredProgressIndicationType> SelectedChoosePreferredProgressIndicationType { get; private set; } = null!;

    internal NxbootMenu()
    {
        BootNxboot = this.Config<bool>("BOOT_NXBOOT", isMenu: true)
            .Prompt("NuttX bootloader")
            .Default(false)
            .Help("Enable support for the minimal NuttX based bootloader.");
        if (Symbols.BootNxboot.Value)
        {
            Symbols.Bch.Value = true;
        }

        if (BootNxboot.Value)
        {
            NxbootPrimarySlotPath = this.Config<string>("NXBOOT_PRIMARY_SLOT_PATH")
                .Prompt("Application firmware primary image slot path")
                .Default("/dev/ota0")
                .Help("The path to the application firmware image primary slot character\ndevice driver. The image runs from this location.\nDefault: /dev/ota0");

            NxbootSecondarySlotPath = this.Config<string>("NXBOOT_SECONDARY_SLOT_PATH")
                .Prompt("Application firmware secondary image slot path")
                .Default("/dev/ota1")
                .Help("The path to the application firmware image primary slot character\ndevice driver. This is either update or recovery slot.\nDefault: /dev/ota1");

            NxbootTertiarySlotPath = this.Config<string>("NXBOOT_TERTIARY_SLOT_PATH")
                .Prompt("Application firmware tertiary image slot path")
                .Default("/dev/ota2")
                .Help("The path to the application firmware image primary slot character\ndevice driver. This is either update or recovery slot.\nDefault: /dev/ota2");

            NxbootHeaderSize = this.Config<Hex>("NXBOOT_HEADER_SIZE")
                .Prompt("Application firmware image header size")
                .Default(static () => RuleValue.From("0x200"))
                .Help("The nxboot bootloader itself requires only a few bytes of header\ndata. Increase this value, if you need to store additional\napplication-specific meta data.\nNote that this size should be aligned with the program memory write\npage size!");

            NxbootPlatformIdentifier = this.Config<Hex>("NXBOOT_PLATFORM_IDENTIFIER")
                .Prompt("A unique platform identifier")
                .Default(static () => RuleValue.From("0x0"))
                .Help("This is a unique platform identifier used by the bootloader to\nverify whether the image should be run on a given platform. An update\n(or even a firmware uploaded via a programmer) is rejected if the\nvalue in image's header doesn't match this option.");

            NxbootBootloader = this.Config<bool>("NXBOOT_BOOTLOADER")
                .Prompt("Build nxboot bootloader application")
                .Default(false)
                .Help("This option builds and links a bootloader application. This application\n(\"nxboot_loader_main\") should be the entry function for NuttX.\nIt checks for a possible update/revert operation, performs it and boots\nthe correct image.");
            if (Symbols.NxbootBootloader.Value)
            {
                Symbols.Boardctl.Value = true;
                Symbols.BoardctlBootImage.Value = true;
            }

            if (NxbootBootloader.Value)
            {
                NxbootCopyToRam = this.Config<bool>("NXBOOT_COPY_TO_RAM")
                    .Prompt("Copy bootable image to RAM before calling board boot-image function")
                    .Default(false)
                    .Help("The is a board and/or arch specific option that may be used when running\ndirectly from flash, especially if external flash, even in XIP mode, is too\nslow.\nRunning from RAM usually results in faster execution but the board must, of\ncourse, have sufficient RAM available for the application image, stack\nand heap.");

                if (NxbootCopyToRam.Value)
                {
                    NxbootRamstart = this.Config<Hex>("NXBOOT_RAMSTART")
                        .Prompt("Start address in RAM that the application is to be loaded")
                        .Default(static () => RuleValue.From("0x0"))
                        .Help("This will be board specific. A check of the board's linker script\nmay be informative. For example the SAMA5D2-XULT eval board's uboot\nlinker script - boards/arm/sama5/sama5d2-xult/scripts/uboot.ld - has:\n\nsdram (W!RX) : ORIGIN = 0x20008000, LENGTH = 256M - 32K\n\nThis shows the load address to be 0x20008000 and would be the address\nto use here if the same linker script is to be be used for NXboot.\n\nTypically the address is the base address of the RAM to be used, plus the\nsize of the NXboot image itself. The example above has reserved\n32KiB (0x8000) for this from the 256MiB available on the board at\naddress 0x20000000.");
                }

                NxbootSwresetOnly = this.Config<bool>("NXBOOT_SWRESET_ONLY")
                    .Prompt("Perform update/revert only on SW reset")
                    .Default(false)
                    .Help("This option ensures the update/revert is performed only for following\nreset causes:\n        BOARDIOC_RESETCAUSE_CPU_SOFT: software reset\n        BOARDIOC_RESETCAUSE_CPU_RWDT: watchdog error\n        BOARDIOC_RESETCAUSE_PIN: reset button\n\nThis way the board can keep its image (even if not confirmed) during\nfor example power shutdown and perform update/revent only if expected\nbased on user/maintainer input.");
                if (Symbols.NxbootSwresetOnly.Value)
                {
                    Symbols.BoardctlResetCause.Value = true;
                }

                NxbootPreventDowngrade = this.Config<bool>("NXBOOT_PREVENT_DOWNGRADE")
                    .Prompt("Perform update only for newer version")
                    .Default(false)
                    .Help("NXboot uses Semantic Version 2.0.0 (without build metadata). By default\nthe update is performed for every version that doesn't match the\ncurrently running one. If NXBOOT_PREVENT_DOWNGRADE selected, update is\nperformed only for newer versions (according to Semantic Version\npreference rules).\n\nWARNING: NXboot currently implements preferences only for\nMAJOR.MINOR.PATCH and ignores prerelease.");

                NxbootProgress = this.Config<bool>("NXBOOT_PROGRESS")
                    .Default(false);

                NxbootPrintfProgress = this.Config<bool>("NXBOOT_PRINTF_PROGRESS")
                    .Prompt("Enable progress messages to be sent to STDOUT")
                    .Default(true)
                    .Help("This will display progress during typically lengthy operations:\n        - Calculating checksums\n        - copying images between slots\n\nNote: the NXboot binary will be approximately 2KiB larger with this enabled.");
                if (Symbols.NxbootPrintfProgress.Value)
                {
                    Symbols.NxbootProgress.Value = true;
                }

                if (NxbootPrintfProgress.Value)
                {
                    SelectedChoosePreferredProgressIndicationType = this.Choice<ChoosePreferredProgressIndicationType>(choice =>
                    {
                        choice.Prompt("Choose preferred progress indication type");
                        choice.Default(ChoosePreferredProgressIndicationType.Percent);

                        choice.Option(ChoosePreferredProgressIndicationType.Dots, "NXBOOT_PRINTF_PROGRESS_DOTS", "Display progress using sequential dots");

                        choice.Option(ChoosePreferredProgressIndicationType.Percent, "NXBOOT_PRINTF_PROGRESS_PERCENT", "Display progress using percentage remaining");
                    });
                }
            }
        }
    }
}
