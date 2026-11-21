using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Videoutils.Openh264;

internal sealed class Openh264Menu : Menu
{
    public Config<bool> VideoutilsOpenh264 { get; private set; } = null!;

    internal Openh264Menu()
    {
        VideoutilsOpenh264 = this.Config<bool>("VIDEOUTILS_OPENH264")
            .Prompt("Enable openh264")
            .Default(false);
    }
}
