using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Resmonitor;

internal sealed class ResmonitorMenu : Menu
{
    public Config<bool> SystemResmonitor { get; private set; } = null!;
    public Config<int> SystemResmonitorPriority { get; private set; } = null!;
    public Config<int> SystemResmonitorStacksize { get; private set; } = null!;
    public Config<bool> SystemResmonitorFill { get; private set; } = null!;

    internal ResmonitorMenu()
    {
        SystemResmonitor = this.Config<bool>("SYSTEM_RESMONITOR")
            .Prompt("enable resource monitor [showinfo]")
            .Default(false)
            .Help("Enable resource show with specific duration.\nShould not use with LOW_RESOURCE_TEST at the same time.");

        if (SystemResmonitor.Value)
        {
            SystemResmonitorPriority = this.Config<int>("SYSTEM_RESMONITOR_PRIORITY")
                .Prompt("Task priority")
                .Default(100);

            SystemResmonitorStacksize = this.Config<int>("SYSTEM_RESMONITOR_STACKSIZE")
                .Prompt("Stack size")
                .Default(4096);

            SystemResmonitorFill = this.Config<bool>("SYSTEM_RESMONITOR_FILL")
                .Prompt("[filldisk/fillcpu/fillmem]")
                .Default(false);
        }
    }
}
