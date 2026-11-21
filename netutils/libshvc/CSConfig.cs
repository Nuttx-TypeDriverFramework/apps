using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Libshvc;

internal sealed class LibshvcMenu : Menu
{
    public Config<bool> NetutilsLibshvc { get; private set; } = null!;

    internal LibshvcMenu()
    {
        if (Symbols.NetutilsLibulut.Value)
        {
            NetutilsLibshvc = this.Config<bool>("NETUTILS_LIBSHVC")
                .Prompt("Silicon Heaven Protocol (lightweight C implementation)")
                .Default(false)
                .Help("Enable the SHV API to be used in NuttX applications.");
        }
    }
}
