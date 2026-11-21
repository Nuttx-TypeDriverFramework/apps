using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Nanopb;

internal sealed class NanopbMenu : Menu
{
    public Config<Tristate> NetutilsNanopb { get; private set; } = null!;
    public Config<string> NetutilsNanopbVersion { get; private set; } = null!;
    public Config<Tristate> NetutilsNanopbExample { get; private set; } = null!;
    public Config<int> NetutilsNanopbExamplePriority { get; private set; } = null!;
    public Config<int> NetutilsNanopbExampleStacksize { get; private set; } = null!;

    internal NanopbMenu()
    {
        NetutilsNanopb = this.Config<Tristate>("NETUTILS_NANOPB")
            .Prompt("Nanopb Protocol Buffers")
            .Default(static () => false)
            .Help("Nanopb is a small code-size Protocol Buffers implementation in ansi C.\nIt is especially suitable for use in microcontrollers, but fits any\nmemory restricted system.");

        if (Symbols.NetutilsNanopb.Raw)
        {
            NetutilsNanopbVersion = this.Config<string>("NETUTILS_NANOPB_VERSION")
                .Prompt("Nanopb Version")
                .Default("0.4.8");

            NetutilsNanopbExample = this.Config<Tristate>("NETUTILS_NANOPB_EXAMPLE")
                .Prompt("Enable Nanopb example")
                .Default(static () => false)
                .Help("Enable Nanopb simple example");

            if (Symbols.NetutilsNanopbExample.Raw)
            {
                NetutilsNanopbExamplePriority = this.Config<int>("NETUTILS_NANOPB_EXAMPLE_PRIORITY")
                    .Prompt("Task Priority")
                    .Default(100);

                NetutilsNanopbExampleStacksize = this.Config<int>("NETUTILS_NANOPB_EXAMPLE_STACKSIZE")
                    .Prompt("Task stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);
            }
        }
    }
}
