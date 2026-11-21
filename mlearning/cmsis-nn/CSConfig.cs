using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Mlearning.CmsisNn;

internal sealed class CmsisNnMenu : Menu
{
    public Config<bool> MlearningCmsisNn { get; private set; } = null!;

    internal CmsisNnMenu()
    {
        MlearningCmsisNn = this.Config<bool>("MLEARNING_CMSIS_NN")
            .Prompt("CMSIS_NN Library")
            .Default(false)
            .Help("Enable CMSIS_NN.");
    }
}
