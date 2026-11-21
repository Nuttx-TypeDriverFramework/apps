using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Videoutils.X264;

internal sealed class X264Menu : Menu
{
    public Config<bool> VideoutilsLibx264 { get; private set; } = null!;
    public Config<Tristate> UtilsX264 { get; private set; } = null!;
    public Config<int> UtilsX264Priority { get; private set; } = null!;
    public Config<int> UtilsX264Stacksize { get; private set; } = null!;

    internal X264Menu()
    {
        VideoutilsLibx264 = this.Config<bool>("VIDEOUTILS_LIBX264")
            .Prompt("x264 library")
            .Default(false);

        if (VideoutilsLibx264.Value)
        {
            UtilsX264 = this.Config<Tristate>("UTILS_X264")
                .Prompt("x264 cmd")
                .Default(static () => false);

            if (Symbols.UtilsX264.Raw)
            {
                UtilsX264Priority = this.Config<int>("UTILS_X264_PRIORITY")
                    .Prompt("task priority")
                    .Default(100);

                UtilsX264Stacksize = this.Config<int>("UTILS_X264_STACKSIZE")
                    .Prompt("stack size")
                    .Default(51200);
            }
        }
    }
}
