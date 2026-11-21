using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Interpreters.Wasm3;

internal sealed class Wasm3Menu : Menu
{
    public Config<Tristate> InterpretersWasm3 { get; private set; } = null!;
    public Config<int> InterpretersWasm3Priority { get; private set; } = null!;
    public Config<int> InterpretersWasm3Stacksize { get; private set; } = null!;
    public Config<int> InterpretersWasm3Codepage { get; private set; } = null!;
    public Config<int> InterpretersWasm3Fixedheap { get; private set; } = null!;
    public Config<bool> InterpretersWasm3Log { get; private set; } = null!;
    public Config<bool> InterpretersWasm3LogVerbose { get; private set; } = null!;

    internal Wasm3Menu()
    {
        InterpretersWasm3 = this.Config<Tristate>("INTERPRETERS_WASM3")
            .Prompt("WASM3 Webassembly Runtime")
            .Default(static () => false);

        if (Symbols.InterpretersWasm3.Raw)
        {
            InterpretersWasm3Priority = this.Config<int>("INTERPRETERS_WASM3_PRIORITY")
                .Prompt("WASM3 Webassembly priority")
                .Default(100);

            InterpretersWasm3Stacksize = this.Config<int>("INTERPRETERS_WASM3_STACKSIZE")
                .Prompt("WASM3 Webassembly stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            InterpretersWasm3Codepage = this.Config<int>("INTERPRETERS_WASM3_CODEPAGE")
                .Prompt("WASM3 code page align size")
                .Default(512);

            InterpretersWasm3Fixedheap = this.Config<int>("INTERPRETERS_WASM3_FIXEDHEAP")
                .Prompt("WASM3 Fixed heap size")
                .Default(0)
                .Help("0 : Use malloc/free instead of internal heap");

            InterpretersWasm3Log = this.Config<bool>("INTERPRETERS_WASM3_LOG")
                .Prompt("WASM3 log")
                .Default(false);

            if (InterpretersWasm3Log.Value)
            {
                InterpretersWasm3LogVerbose = this.Config<bool>("INTERPRETERS_WASM3_LOG_VERBOSE")
                    .Prompt("WASM3 log verbose")
                    .Default(false);
            }
        }
    }
}
