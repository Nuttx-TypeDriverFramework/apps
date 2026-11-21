using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Canutils.Libopencyphal;

internal sealed class LibopencyphalMenu : Menu
{
    public Config<bool> CanutilsLibopencyphal { get; private set; } = null!;
    public Config<string> LibopencyphalUrl { get; private set; } = null!;
    public Config<string> LibopencyphalVersion { get; private set; } = null!;
    public Config<string> O1heapUrl { get; private set; } = null!;
    public Config<string> O1heapVersion { get; private set; } = null!;

    internal LibopencyphalMenu()
    {
        if (Symbols.NetCan.Value && Symbols.AllowMitComponents.Value)
        {
            CanutilsLibopencyphal = this.Config<bool>("CANUTILS_LIBOPENCYPHAL")
                .Prompt("libcanard OpenCyphal Cyphal/CAN Library")
                .Default(false)
                .Help("Enable the OpenCyphal Cyphal/CAN library.");
        }

        if (CanutilsLibopencyphal.Value)
        {
            LibopencyphalUrl = this.Config<string>("LIBOPENCYPHAL_URL")
                .Prompt("libcanard URL")
                .Default("https://github.com/OpenCyphal/libcanard/archive")
                .Help("libcanard URL.");

            LibopencyphalVersion = this.Config<string>("LIBOPENCYPHAL_VERSION")
                .Prompt("libcanard Version")
                .Default("cde670347425023480a1417fcd603b27c8eb06c1")
                .Help("libcanard version.");

            O1heapUrl = this.Config<string>("O1HEAP_URL")
                .Prompt("O(1) heap URL")
                .Default("https://github.com/pavel-kirienko/o1heap/archive")
                .Help("O(1) heap allocator URL.");

            O1heapVersion = this.Config<string>("O1HEAP_VERSION")
                .Prompt("O(1) heap Version")
                .Default("b21b069e4b971d3016dd232784faca6f7d9fd724")
                .Help("O(1) heap allocator version.");
        }
    }
}
