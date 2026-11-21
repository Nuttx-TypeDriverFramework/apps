using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.FlashTest;

internal sealed class FlashTestMenu : Menu
{
    public Config<Tristate> ExamplesFlashTest { get; private set; } = null!;

    internal FlashTestMenu()
    {
        if (Symbols.BuildFlat.Value && Symbols.MtdSmart.Value)
        {
            ExamplesFlashTest = this.Config<Tristate>("EXAMPLES_FLASH_TEST")
                .Prompt("SMART FLASH block device test")
                .Default(static () => false)
                .Help("This logic performs a SMART flash block device test.  This test\nperforms a sector allocate, read, write, free and garbage collection\ntest on a SMART MTD block device.\n\nNOTE:  This test uses internal OS interfaces and so is not available\nin the NUTTX kernel build");
        }

        if (Symbols.ExamplesFlashTest.Raw)
        {
        }
    }
}
