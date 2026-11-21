using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Graphics.Libyuv;

internal sealed class LibyuvMenu : Menu
{
    public Config<bool> Libyuv { get; private set; } = null!;
    public Config<string> LibyuvBranch { get; private set; } = null!;

    internal LibyuvMenu()
    {
        Libyuv = this.Config<bool>("LIBYUV")
            .Prompt("libyuv")
            .Default(false)
            .Help("Enable libyuv.");

        if (Libyuv.Value)
        {
            LibyuvBranch = this.Config<string>("LIBYUV_BRANCH")
                .Prompt("libyuv branch (main/stable)")
                .Default("stable");
        }
    }
}
