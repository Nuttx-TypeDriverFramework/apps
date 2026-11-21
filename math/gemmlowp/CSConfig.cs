using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Math.Gemmlowp;

internal sealed class GemmlowpMenu : Menu
{
    public Config<bool> MathGemmlowp { get; private set; } = null!;

    internal GemmlowpMenu()
    {
        MathGemmlowp = this.Config<bool>("MATH_GEMMLOWP")
            .Prompt("Gemmlowp")
            .Default(false)
            .Help("Enable gemmlowp.");
    }
}
