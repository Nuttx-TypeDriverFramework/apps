using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Boot.Mcuboot;

internal sealed class McubootMenu : Menu
{
    public enum CryptographicBackend { MbedTls, Tinycrypt }
    public enum UpgradeMode { Swap, OverwriteOnly, DirectXip, RamLoad }
    public enum SwapUpgradePolicy { Scratch, Move }
    public Config<bool> BootMcuboot { get; private set; } = null!;
    public Config<string> McubootRepository { get; private set; } = null!;
    public Config<string> McubootVersion { get; private set; } = null!;
    public Config<bool> McubootEnableLogging { get; private set; } = null!;
    public Choice<CryptographicBackend> SelectedCryptographicBackend { get; private set; } = null!;
    public Config<bool> McubootBootloader { get; private set; } = null!;
    public Config<bool> McubootBootstrap { get; private set; } = null!;
    public Choice<UpgradeMode> SelectedUpgradeMode { get; private set; } = null!;
    public Choice<SwapUpgradePolicy> SelectedSwapUpgradePolicy { get; private set; } = null!;
    public Config<bool> McubootOverwriteOnlyFast { get; private set; } = null!;
    public Config<bool> McubootDirectXipRevert { get; private set; } = null!;
    public Config<bool> McubootWatchdog { get; private set; } = null!;
    public Config<string> McubootWatchdogDevpath { get; private set; } = null!;
    public Config<string> McubootPrimarySlotPath { get; private set; } = null!;
    public Config<string> McubootSecondarySlotPath { get; private set; } = null!;
    public Config<string> McubootScratchPath { get; private set; } = null!;
    public Config<Hex> McubootDefaultFlashEraseState { get; private set; } = null!;

    internal McubootMenu()
    {
        BootMcuboot = this.Config<bool>("BOOT_MCUBOOT", isMenu: true)
            .Prompt("MCUboot")
            .Default(false)
            .Help("Enable support for the MCUboot bootloader.");
        if (Symbols.BootMcuboot.Value)
        {
            Symbols.Bch.Value = true;
        }

        if (BootMcuboot.Value)
        {
            McubootRepository = this.Config<string>("MCUBOOT_REPOSITORY")
                .Prompt("MCUboot GIT repository")
                .Default("github.com/mcu-tools/mcuboot")
                .Help("Specifies the location of MCUboot GIT repository . This\nis by default MCUboot main GIT repository, but it can be changed\nto user's fork if required.");

            McubootVersion = this.Config<string>("MCUBOOT_VERSION")
                .Prompt("MCUboot version")
                .Default("e36d3c8d6ca5e0ed1f510f2a7d110f405a7c396b")
                .Help("Defines MCUboot version to be downloaded. Either release tag\nor commit hash should be specified. Using newer MCUboot version\nmay cause compatibility issues.");

            McubootEnableLogging = this.Config<bool>("MCUBOOT_ENABLE_LOGGING")
                .Prompt("Enable MCUboot logging")
                .Default(false)
                .Help("Enable MCUboot's logging infrastructure.");

            SelectedCryptographicBackend = this.Choice<CryptographicBackend>(choice =>
            {
                choice.Prompt("Cryptographic backend");
                choice.Default(CryptographicBackend.Tinycrypt);

                if (Symbols.CryptoMbedtls.Value)
                {
                    choice.Option(CryptographicBackend.MbedTls, "MCUBOOT_USE_MBED_TLS", "Mbed TLS");
                }

                choice.Option(CryptographicBackend.Tinycrypt, "MCUBOOT_USE_TINYCRYPT", "TinyCrypt");
            });

            McubootBootloader = this.Config<bool>("MCUBOOT_BOOTLOADER")
                .Prompt("MCUboot bootloader application")
                .Default(false)
                .Help("MCUboot bootloader application.");
            if (Symbols.McubootBootloader.Value)
            {
                Symbols.Boardctl.Value = true;
                Symbols.BoardctlBootImage.Value = true;
            }

            if (McubootBootloader.Value)
            {
                McubootBootstrap = this.Config<bool>("MCUBOOT_BOOTSTRAP")
                    .Prompt("Bootstrap erased the primary slot from the secondary slot")
                    .Default(false)
                    .Help("Enable bootstrapping support. Bootstrapping allows an erased primary slot\nto be initialized from a valid image in the secondary slot.");
            }

            SelectedUpgradeMode = this.Choice<UpgradeMode>(choice =>
            {
                choice.Prompt("Upgrade mode");
                choice.Default(UpgradeMode.Swap);
                choice.Help("The default is to support A/B image swapping with rollback.  Other\nmodes with simpler code path, which only supports overwriting the\nexisting image with the update image or running the newest image\ndirectly from its flash partition, are also available.");

                choice.Option(UpgradeMode.Swap, "MCUBOOT_SWAP", "A/B image swapping with rollback");

                choice.Option(UpgradeMode.OverwriteOnly, "MCUBOOT_OVERWRITE_ONLY", "Overwrite the existing image with the update image");

                choice.Option(UpgradeMode.DirectXip, "MCUBOOT_DIRECT_XIP", "Run the newest image directly from its flash partition");

                choice.Option(UpgradeMode.RamLoad, "MCUBOOT_RAM_LOAD", "Loaded the image into RAM instead of run directly from flash");
            });

            if (SelectedUpgradeMode.Is(UpgradeMode.Swap))
            {
                SelectedSwapUpgradePolicy = this.Choice<SwapUpgradePolicy>(choice =>
                {
                    choice.Prompt("Swap upgrade policy");
                    choice.Default(SwapUpgradePolicy.Scratch);

                    choice.Option(SwapUpgradePolicy.Scratch, "MCUBOOT_SWAP_USING_SCRATCH", "Image swap using scratch area");

                    choice.Option(SwapUpgradePolicy.Move, "MCUBOOT_SWAP_USING_MOVE", "Image swap without using scratch area");
                });
            }

            if (SelectedUpgradeMode.Is(UpgradeMode.OverwriteOnly))
            {
                McubootOverwriteOnlyFast = this.Config<bool>("MCUBOOT_OVERWRITE_ONLY_FAST")
                    .Prompt("Enable faster copy for overwrite only upgrade")
                    .Default(false)
                    .Help("Only erase and overwrite those primary slot sectors needed\nto install the new image, rather than the entire image slot.");
            }

            if (SelectedUpgradeMode.Is(UpgradeMode.DirectXip))
            {
                McubootDirectXipRevert = this.Config<bool>("MCUBOOT_DIRECT_XIP_REVERT")
                    .Prompt("Enable the revert mechanism in direct-xip mode")
                    .Default(false);
            }

            if (Symbols.Watchdog.Value)
            {
                McubootWatchdog = this.Config<bool>("MCUBOOT_WATCHDOG")
                    .Prompt("Watchdog feeding support")
                    .Default(false)
                    .Help("This config must be selected in case the Watchdog is enabled while\nperforming a swap upgrade and the time it takes for a swapping is long\nenough to cause an unwanted reset.");
            }

            if (McubootWatchdog.Value)
            {
                McubootWatchdogDevpath = this.Config<string>("MCUBOOT_WATCHDOG_DEVPATH")
                    .Prompt("Watchdog device path")
                    .Default("/dev/watchdog0")
                    .Help("The path to the watchdog device.\nDefault: /dev/watchdog0");
            }

            McubootPrimarySlotPath = this.Config<string>("MCUBOOT_PRIMARY_SLOT_PATH")
                .Prompt("Application firmware image primary slot path")
                .Default("/dev/ota0")
                .Help("The path to the application firmware image primary slot character\ndevice driver.\nDefault: /dev/ota0");

            McubootSecondarySlotPath = this.Config<string>("MCUBOOT_SECONDARY_SLOT_PATH")
                .Prompt("Application firmware image secondary slot path")
                .Default("/dev/ota1")
                .Help("The path to the application firmware image secondary slot character\ndevice driver.\nDefault: /dev/ota1");

            McubootScratchPath = this.Config<string>("MCUBOOT_SCRATCH_PATH")
                .Prompt("Scratch partition path")
                .Default("/dev/otascratch")
                .Help("The path to the scratch partition character device driver.\nDefault: /dev/otascratch");

            McubootDefaultFlashEraseState = this.Config<Hex>("MCUBOOT_DEFAULT_FLASH_ERASE_STATE")
                .Prompt("Default flash erase state")
                .Default(static () => RuleValue.From("0xff"))
                .Help("MCUboot will attempt to retrieve this value from the underlying MTD\ndriver.\nIn case of failure, the value from this config will be used as a\nfallback.");
        }
    }
}
