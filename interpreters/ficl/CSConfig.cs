using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Interpreters.Ficl;

internal sealed class FiclMenu : Menu
{
    public Config<bool> InterpretersFicl { get; private set; } = null!;

    internal FiclMenu()
    {
        InterpretersFicl = this.Config<bool>("INTERPRETERS_FICL")
            .Prompt("Ficl Forth interpreter")
            .Default(false)
            .Help("Enable support for the Ficl interpreter interpreter.  See README.txt file in the\napps/interpreters/ficl directory.  Use of this configuration assumes\nthat you have performed the required installation of the Ficl run-time code.");

        if (InterpretersFicl.Value)
        {
        }
    }
}
