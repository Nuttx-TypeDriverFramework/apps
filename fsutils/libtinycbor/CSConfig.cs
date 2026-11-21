using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Fsutils.Libtinycbor;

internal sealed class LibtinycborMenu : Menu
{
    public Config<bool> FsutilsTinycborLib { get; private set; } = null!;

    internal LibtinycborMenu()
    {
        if (Symbols.AllowMitComponents.Value)
        {
            FsutilsTinycborLib = this.Config<bool>("FSUTILS_TINYCBOR_LIB")
                .Prompt("TinyCBOR Library (RFC 8949)")
                .Default(false)
                .Help("Enable support for the TinyCBOR library. This is an\nimplementation of RFC-8949 (Concise Binary Object\nRepresentation).\nMore info: https://lupyuen.github.io/articles/cbor2");
        }

        if (FsutilsTinycborLib.Value)
        {
        }
    }
}
