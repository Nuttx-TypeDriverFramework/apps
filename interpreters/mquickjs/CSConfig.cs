using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Interpreters.Mquickjs;

internal sealed class MquickjsMenu : Menu
{
    public Config<Tristate> InterpretersMqjs { get; private set; } = null!;
    public Config<int> InterpretersMqjsPriority { get; private set; } = null!;
    public Config<int> InterpretersMqjsStacksize { get; private set; } = null!;

    internal MquickjsMenu()
    {
        InterpretersMqjs = this.Config<Tristate>("INTERPRETERS_MQJS")
            .Prompt("MicroQuickJS JavaScript interpreter")
            .Default(static () => false);

        if (Symbols.InterpretersMqjs.Raw)
        {
            InterpretersMqjsPriority = this.Config<int>("INTERPRETERS_MQJS_PRIORITY")
                .Prompt("MicroQuickJS interpreter priority")
                .Default(100)
                .Help("Task priority of the MicroQuickJS interpreter.");

            InterpretersMqjsStacksize = this.Config<int>("INTERPRETERS_MQJS_STACKSIZE")
                .Prompt("MicroQuickJS interpreter stack size")
                .Default(8192)
                .Help("Size of the stack allocated for MicroQuickJS interpreter.");
        }
    }
}
