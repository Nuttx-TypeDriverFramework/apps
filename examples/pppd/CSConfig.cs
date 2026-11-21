using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Pppd;

internal sealed class PppdMenu : Menu
{
    public Config<Tristate> ExamplesPppd { get; private set; } = null!;
    public Config<int> ExamplesPppdStacksize { get; private set; } = null!;

    internal PppdMenu()
    {
        ExamplesPppd = this.Config<Tristate>("EXAMPLES_PPPD")
            .Prompt("pppd client example")
            .Default(static () => false)
            .Help("Enable the pppd client example");
        if (Symbols.ExamplesPppd.Raw)
        {
            Symbols.NetutilsPppd.Value = true;
        }

        if (Symbols.ExamplesPppd.Raw)
        {
            ExamplesPppdStacksize = this.Config<int>("EXAMPLES_PPPD_STACKSIZE")
                .Prompt("pppd example stack stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
