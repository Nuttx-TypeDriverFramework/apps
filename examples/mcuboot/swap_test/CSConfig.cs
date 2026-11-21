using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Mcuboot.SwapTest;

internal sealed class SwapTestMenu : Menu
{
    public Config<Tristate> ExamplesMcubootSwapTest { get; private set; } = null!;

    internal SwapTestMenu()
    {
        ExamplesMcubootSwapTest = this.Config<Tristate>("EXAMPLES_MCUBOOT_SWAP_TEST")
            .Prompt("MCUboot SWAP Test image example")
            .Default(static () => false)
            .Help("Example application to demonstrate the firmware image swap\nand the image rollback processes of MCUboot using the boot\nswap and test method.");
        if (Symbols.ExamplesMcubootSwapTest.Raw)
        {
            Symbols.BootMcuboot.Value = true;
        }
    }
}
