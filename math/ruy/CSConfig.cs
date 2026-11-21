using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Math.Ruy;

internal sealed class RuyMenu : Menu
{
    public Config<bool> MathRuy { get; private set; } = null!;

    internal RuyMenu()
    {
        MathRuy = this.Config<bool>("MATH_RUY")
            .Prompt("Ruy")
            .Default(false)
            .Help("Enable ruy.");
    }
}
