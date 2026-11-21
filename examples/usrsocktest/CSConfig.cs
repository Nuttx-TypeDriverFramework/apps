using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Usrsocktest;

internal sealed class UsrsocktestMenu : Menu
{
    public Config<Tristate> ExamplesUsrsocktest { get; private set; } = null!;
    public Config<string> ExamplesUsrsocktestProgname { get; private set; } = null!;
    public Config<int> ExamplesUsrsocktestPriority { get; private set; } = null!;
    public Config<int> ExamplesUsrsocktestStacksize { get; private set; } = null!;

    internal UsrsocktestMenu()
    {
        if (Symbols.Net.Value && Symbols.NetUsrsock.Value)
        {
            ExamplesUsrsocktest = this.Config<Tristate>("EXAMPLES_USRSOCKTEST")
                .Prompt("USRSOCK test example")
                .Default(static () => false)
                .Help("Enable the User Socket test example. This example application runs\nunit-tests for /dev/usrsock.");
            if (Symbols.ExamplesUsrsocktest.Raw)
            {
                Symbols.NetUsrsockTcp.Value = true;
                Symbols.NetUsrsockUdp.Value = true;
                Symbols.NetSockopts.Value = true;
                Symbols.Pipes.Value = true;
            }
        }

        if (Symbols.ExamplesUsrsocktest.Raw)
        {
            ExamplesUsrsocktestProgname = this.Config<string>("EXAMPLES_USRSOCKTEST_PROGNAME")
                .Prompt("Program name")
                .Default("usrsocktest")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesUsrsocktestPriority = this.Config<int>("EXAMPLES_USRSOCKTEST_PRIORITY")
                .Prompt("usrsocktest task priority")
                .Default(100);

            ExamplesUsrsocktestStacksize = this.Config<int>("EXAMPLES_USRSOCKTEST_STACKSIZE")
                .Prompt("usrsocktest stack size")
                .Default(4096);
        }
    }
}
