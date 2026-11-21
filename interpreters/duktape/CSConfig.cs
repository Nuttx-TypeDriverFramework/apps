using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Interpreters.Duktape;

internal sealed class DuktapeMenu : Menu
{
    public Config<Tristate> InterpretersDuktape { get; private set; } = null!;
    public Config<int> InterpretersDuktapePriority { get; private set; } = null!;
    public Config<int> InterpretersDuktapeStacksize { get; private set; } = null!;

    internal DuktapeMenu()
    {
        InterpretersDuktape = this.Config<Tristate>("INTERPRETERS_DUKTAPE")
            .Prompt("Duktape JavaScript interpreter")
            .Default(static () => false);

        if (Symbols.InterpretersDuktape.Raw)
        {
            InterpretersDuktapePriority = this.Config<int>("INTERPRETERS_DUKTAPE_PRIORITY")
                .Prompt("Duktape interpreter priority")
                .Default(100);

            InterpretersDuktapeStacksize = this.Config<int>("INTERPRETERS_DUKTAPE_STACKSIZE")
                .Prompt("Duktape interpreter stack size")
                .Default(8192);
        }
    }
}
