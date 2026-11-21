using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Connectedhomeip;

internal sealed class ConnectedhomeipMenu : Menu
{
    public Config<bool> Matter { get; private set; } = null!;
    public Config<bool> MatterLog { get; private set; } = null!;

    internal ConnectedhomeipMenu()
    {
        Matter = this.Config<bool>("MATTER")
            .Prompt("Connected Home over IP (CHIP)")
            .Default(false)
            .Help("Enable the Connected Home over IP (CHIP)");

        if (Matter.Value)
        {
            MatterLog = this.Config<bool>("MATTER_LOG")
                .Prompt("Build matter with logs")
                .Default(false)
                .Help("To reduce flash size, logs are not opened by default");
        }
    }
}
