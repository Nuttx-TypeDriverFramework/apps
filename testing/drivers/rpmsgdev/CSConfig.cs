using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Drivers.Rpmsgdev;

internal sealed class RpmsgdevMenu : Menu
{
    public Config<bool> RpmsgdevTest { get; private set; } = null!;

    internal RpmsgdevMenu()
    {
        RpmsgdevTest = this.Config<bool>("RPMSGDEV_TEST")
            .Prompt("Enable rpmsgdev test")
            .Default(false);
    }
}
