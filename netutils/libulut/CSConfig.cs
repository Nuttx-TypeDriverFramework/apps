using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Libulut;

internal sealed class LibulutMenu : Menu
{
    public Config<bool> NetutilsLibulut { get; private set; } = null!;

    internal LibulutMenu()
    {
        if (!Symbols.NetutilsLibulut.Value && !Symbols.NetutilsLibshvc.Value)
        {
            this.Comment("uLan Utilities Library required to support the Silicon Heaven protocol");
        }

        NetutilsLibulut = this.Config<bool>("NETUTILS_LIBULUT")
            .Prompt("uLan Utilities Library (ULUT)")
            .Default(false)
            .Help("Enable the ULUT library to be used in NuttX applications.");
    }
}
