using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.PfIeee802154;

internal sealed class PfIeee802154Menu : Menu
{
    public Config<Tristate> ExamplesPfieee802154 { get; private set; } = null!;
    public Config<string> ExamplesPfieee802154Progname1 { get; private set; } = null!;
    public Config<int> ExamplesPfieee802154Priority1 { get; private set; } = null!;
    public Config<int> ExamplesPfieee802154Stacksize1 { get; private set; } = null!;
    public Config<string> ExamplesPfieee802154Progname2 { get; private set; } = null!;
    public Config<int> ExamplesPfieee802154Priority2 { get; private set; } = null!;
    public Config<int> ExamplesPfieee802154Stacksize2 { get; private set; } = null!;

    internal PfIeee802154Menu()
    {
        if (Symbols.NetIeee802154.Value)
        {
            ExamplesPfieee802154 = this.Config<Tristate>("EXAMPLES_PFIEEE802154")
                .Prompt("PF_IEEE802154 example")
                .Default(static () => false)
                .Help("Enable the PF_IEEE802154 socket example");
        }

        if (Symbols.ExamplesPfieee802154.Raw)
        {
            ExamplesPfieee802154Progname1 = this.Config<string>("EXAMPLES_PFIEEE802154_PROGNAME1")
                .Prompt("Target1 program name")
                .Default("pfserver")
                .Help("This is the name of the Target1 program that will be used when the\nNSH ELF program is installed.");

            ExamplesPfieee802154Priority1 = this.Config<int>("EXAMPLES_PFIEEE802154_PRIORITY1")
                .Prompt("Target1 task priority")
                .Default(100);

            ExamplesPfieee802154Stacksize1 = this.Config<int>("EXAMPLES_PFIEEE802154_STACKSIZE1")
                .Prompt("Target1 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesPfieee802154Progname2 = this.Config<string>("EXAMPLES_PFIEEE802154_PROGNAME2")
                .Prompt("Target2 program name")
                .Default("pfclient")
                .Help("This is the name of the Target2 program that will be used when the\nNSH ELF program is installed.");

            ExamplesPfieee802154Priority2 = this.Config<int>("EXAMPLES_PFIEEE802154_PRIORITY2")
                .Prompt("Target2 task priority")
                .Default(100);

            ExamplesPfieee802154Stacksize2 = this.Config<int>("EXAMPLES_PFIEEE802154_STACKSIZE2")
                .Prompt("Target2 stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
