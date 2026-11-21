using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Interpreters.Toywasm;

internal sealed class ToywasmMenu : Menu
{
    public Config<Tristate> InterpretersToywasm { get; private set; } = null!;
    public Config<int> InterpretersToywasmPriority { get; private set; } = null!;
    public Config<int> InterpretersToywasmStacksize { get; private set; } = null!;

    internal ToywasmMenu()
    {
        if (!Symbols.DisablePthread.Value)
        {
            InterpretersToywasm = this.Config<Tristate>("INTERPRETERS_TOYWASM")
                .Prompt("Toywasm Webassembly Runtime")
                .Default(static () => false);
        }

        if (Symbols.InterpretersToywasm.Raw)
        {
            InterpretersToywasmPriority = this.Config<int>("INTERPRETERS_TOYWASM_PRIORITY")
                .Prompt("Toywasm cli priority")
                .Default(100);

            InterpretersToywasmStacksize = this.Config<int>("INTERPRETERS_TOYWASM_STACKSIZE")
                .Prompt("Toywasm cil stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
