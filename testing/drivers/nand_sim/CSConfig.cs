using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Drivers.NandSim;

internal sealed class NandSimMenu : Menu
{
    public Config<bool> TestingNandSim { get; private set; } = null!;
    public Config<int> TestingNandSimSize { get; private set; } = null!;
    public Config<int> TestingNandSimDebug { get; private set; } = null!;
    public Config<int> TestingNandSimStack { get; private set; } = null!;

    internal NandSimMenu()
    {
        if (Symbols.MtdNandRam.Value && Symbols.EnableAllSignals.Value)
        {
            TestingNandSim = this.Config<bool>("TESTING_NAND_SIM")
                .Prompt("NAND Flash Simulator")
                .Default(false)
                .Help("Enable the NAND Flash Simulator device.");
        }

        if (TestingNandSim.Value)
        {
            TestingNandSimSize = this.Config<int>("TESTING_NAND_SIM_SIZE")
                .Prompt("Size of NAND Flash in MB")
                .Default(2)
                .Help("Size of NAND Flash in Megabytes.");

            TestingNandSimDebug = this.Config<int>("TESTING_NAND_SIM_DEBUG")
                .Prompt("Debugging mode")
                .Default(1)
                .Range(static () => RuleValue.From("0"), static () => RuleValue.From("2"))
                .Help("0 - Disable debugging mode\n1 - Enable debugging mode to standard I/O\n2 - Enable debugging mode to a special file");

            TestingNandSimStack = this.Config<int>("TESTING_NAND_SIM_STACK")
                .Prompt("Builtin task stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("Size of the task to configure when started nand from NSH");
        }
    }
}
