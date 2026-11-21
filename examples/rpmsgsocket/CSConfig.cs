using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Rpmsgsocket;

internal sealed class RpmsgsocketMenu : Menu
{
    public Config<Tristate> ExamplesRpmsgsocket { get; private set; } = null!;

    internal RpmsgsocketMenu()
    {
        if (Symbols.NetRpmsg.Value)
        {
            ExamplesRpmsgsocket = this.Config<Tristate>("EXAMPLES_RPMSGSOCKET")
                .Prompt("Rpmsg socket example")
                .Default(static () => false)
                .Help("Enable the rpmsg socket test example");
        }
    }
}
