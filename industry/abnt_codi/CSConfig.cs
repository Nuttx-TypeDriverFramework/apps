using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Industry.AbntCodi;

internal sealed class AbntCodiMenu : Menu
{
    public Config<bool> IndustryAbntCodiLib { get; private set; } = null!;

    internal AbntCodiMenu()
    {
        IndustryAbntCodiLib = this.Config<bool>("INDUSTRY_ABNT_CODI_LIB")
            .Prompt("ABNT CODI Library")
            .Default(false)
            .Help("Enable or disable the ABNT CODI Library");
    }
}
