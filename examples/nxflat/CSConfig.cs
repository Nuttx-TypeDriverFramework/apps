using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Nxflat;

internal sealed class NxflatMenu : Menu
{
    public Config<Tristate> ExamplesNxflat { get; private set; } = null!;

    internal NxflatMenu()
    {
        if (Symbols.Nxflat.Value)
        {
            ExamplesNxflat = this.Config<Tristate>("EXAMPLES_NXFLAT")
                .Prompt("NXFLAT example")
                .Default(static () => false)
                .Help("Enable the NXFLAT example");
            if (Symbols.ExamplesNxflat.Raw)
            {
                Symbols.LibcExecfuncs.Value = true;
            }
        }

        if (Symbols.ExamplesNxflat.Raw)
        {
        }
    }
}
