using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Mcuboot.SlotConfirm;

internal sealed class SlotConfirmMenu : Menu
{
    public Config<Tristate> ExamplesMcubootSlotConfirm { get; private set; } = null!;

    internal SlotConfirmMenu()
    {
        ExamplesMcubootSlotConfirm = this.Config<Tristate>("EXAMPLES_MCUBOOT_SLOT_CONFIRM")
            .Prompt("MCUboot slot confirm example")
            .Default(static () => false)
            .Help("Example application for confirming a newly installed application\napplication firmware image using MCUboot public APIs.\nThis application should be used as the OTA update package of the\nEXAMPLES_MCUBOOT_UPDATE_AGENT example.");
        if (Symbols.ExamplesMcubootSlotConfirm.Raw)
        {
            Symbols.BootMcuboot.Value = true;
        }
    }
}
