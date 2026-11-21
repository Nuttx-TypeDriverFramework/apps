using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Platform;

internal sealed class PlatformMenu : Menu
{
    public PlatformSpecificSupportMenu SpecificSupport { get; private set; } = null!;

    internal PlatformMenu()
    {
        SpecificSupport = this.Add(new PlatformSpecificSupportMenu());
    }
}

internal sealed class PlatformSpecificSupportMenu : Menu
{
    public Config<bool> PlatformConfigdata { get; private set; } = null!;

    internal PlatformSpecificSupportMenu() : base("Platform-specific Support")
    {
        PlatformConfigdata = this.Config<bool>("PLATFORM_CONFIGDATA")
            .Prompt("Platform configuration data")
            .Default(false)
            .Help("Set this option if the platform retention of configuration data.\nThis storage mechanism is platform dependent and must be implemented\nin the platform specific directory under apps/platform/.  The\nstorage mechanism is not visible to applications so underlying non-\nvolatile storage can be used:  A file, EEPROM, hardcoded values in\nFLASH, etc.");

        this.Mount(ConfigMount.BoardApplications);
    }
}
