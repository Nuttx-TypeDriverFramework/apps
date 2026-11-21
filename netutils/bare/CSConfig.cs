using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Bare;

internal sealed class BareMenu : Menu
{
    public Config<bool> NetutilsBare { get; private set; } = null!;
    public Config<bool> NetutilsBareTest { get; private set; } = null!;

    internal BareMenu()
    {
        if (Symbols.AllowMitComponents.Value)
        {
            NetutilsBare = this.Config<bool>("NETUTILS_BARE")
                .Prompt("Binary Application Record Encoding (BARE)")
                .Default(false)
                .Help("BARE is a simple binary representation for structured\napplication data.\n\nSee https://baremessages.org/\n\ncbare is an MIT-licensed I/O agnostic C implementation of the\nBARE message encoding that is used when this option is enabled.");
        }

        if (NetutilsBare.Value)
        {
            NetutilsBareTest = this.Config<bool>("NETUTILS_BARE_TEST")
                .Prompt("Enable baretest")
                .Default(false)
                .Help("Enable baretest -- BARE test application.");
        }
    }
}
