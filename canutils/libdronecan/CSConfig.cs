using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Canutils.Libdronecan;

internal sealed class LibdronecanMenu : Menu
{
    public Config<bool> CanutilsLibdronecan { get; private set; } = null!;
    public Config<string> LibdronecanUrl { get; private set; } = null!;
    public Config<string> LibdronecanVersion { get; private set; } = null!;
    public Config<bool> LibdronecanCanfd { get; private set; } = null!;

    internal LibdronecanMenu()
    {
        if (Symbols.Can.Value && Symbols.CanExtid.Value || Symbols.NetCan.Value)
        {
            CanutilsLibdronecan = this.Config<bool>("CANUTILS_LIBDRONECAN")
                .Prompt("libcanard DroneCAN Library")
                .Default(false)
                .Help("Enable the libcanard DroneCAN library.");
        }

        if (CanutilsLibdronecan.Value)
        {
            LibdronecanUrl = this.Config<string>("LIBDRONECAN_URL")
                .Prompt("libcanard URL")
                .Default("https://github.com/dronecan/libcanard/archive")
                .Help("libcanard URL.");

            LibdronecanVersion = this.Config<string>("LIBDRONECAN_VERSION")
                .Prompt("libcanard Version")
                .Default("21f2a73df86886101e254d02cfc2277cd2a15717")
                .Help("libcanard version.");

            if (Symbols.NetCanCanfd.Value && Symbols.Experimental.Value)
            {
                LibdronecanCanfd = this.Config<bool>("LIBDRONECAN_CANFD")
                    .Prompt("(Experimental) libcanard CAN FD Support")
                    .Default(false)
                    .Help("libcanard CAN FD support.\nAdds support for CAN FD, this is still experimental\nsince libcanard doesn't support runtime switching\nbetween CAN2.0B and CAN FD that well");
            }
        }
    }
}
