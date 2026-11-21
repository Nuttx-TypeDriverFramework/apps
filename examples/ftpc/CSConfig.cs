using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Ftpc;

internal sealed class FtpcMenu : Menu
{
    public Config<Tristate> ExamplesFtpc { get; private set; } = null!;
    public Config<int> ExamplesFtpcStacksize { get; private set; } = null!;

    internal FtpcMenu()
    {
        ExamplesFtpc = this.Config<Tristate>("EXAMPLES_FTPC")
            .Prompt("FTP client example")
            .Default(static () => false)
            .Help("Enable the FTP client example");

        if (Symbols.ExamplesFtpc.Raw)
        {
            ExamplesFtpcStacksize = this.Config<int>("EXAMPLES_FTPC_STACKSIZE")
                .Prompt("FTPC stack size")
                .Default(4096);
        }
    }
}
