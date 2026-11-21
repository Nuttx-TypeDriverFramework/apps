using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Mm.Kasantest;

internal sealed class KasantestMenu : Menu
{
    public Config<Tristate> TestingKasan { get; private set; } = null!;
    public Config<int> TestingKasanPriority { get; private set; } = null!;
    public Config<int> TestingKasanStacksize { get; private set; } = null!;
    public Config<int> TestingKasanPerfHeapSize { get; private set; } = null!;
    public Config<int> TestingKasanPerfCycles { get; private set; } = null!;

    internal KasantestMenu()
    {
        if (Symbols.MmKasan.Value)
        {
            TestingKasan = this.Config<Tristate>("TESTING_KASAN")
                .Prompt("KASan validity test")
                .Default(static () => false)
                .Help("Enable the KASan validity test");
        }

        if (Symbols.TestingKasan.Raw)
        {
            TestingKasanPriority = this.Config<int>("TESTING_KASAN_PRIORITY")
                .Prompt("KASan test priority")
                .Default(101);

            TestingKasanStacksize = this.Config<int>("TESTING_KASAN_STACKSIZE")
                .Prompt("KASan test stack size")
                .Default(8192);

            TestingKasanPerfHeapSize = this.Config<int>("TESTING_KASAN_PERF_HEAP_SIZE")
                .Prompt("KASan test heap size")
                .Default(1024000);

            TestingKasanPerfCycles = this.Config<int>("TESTING_KASAN_PERF_CYCLES")
                .Prompt("KASan test performance cycles")
                .Default(4096);
        }
    }
}
