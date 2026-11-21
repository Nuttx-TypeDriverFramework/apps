using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Math.Kissfft;

internal sealed class KissfftMenu : Menu
{
    public Config<bool> MathKissfft { get; private set; } = null!;

    internal KissfftMenu()
    {
        MathKissfft = this.Config<bool>("MATH_KISSFFT")
            .Prompt("kissfft")
            .Default(false)
            .Help("Enable kissfft.");
    }
}
