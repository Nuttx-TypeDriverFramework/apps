using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Drivers.Pcitest;

internal sealed class PcitestMenu : Menu
{
    public Config<Tristate> TestingPcitest { get; private set; } = null!;
    public Config<int> TestingPcitestPriority { get; private set; } = null!;
    public Config<int> TestingPcitestStacksize { get; private set; } = null!;

    internal PcitestMenu()
    {
        if (Symbols.PciEpTest.Value)
        {
            TestingPcitest = this.Config<Tristate>("TESTING_PCITEST")
                .Prompt("\"pcitest tools\"")
                .Default(static () => false)
                .Help("Enable the \\\"pcitest tools\\\"");
        }

        if (Symbols.TestingPcitest.Raw)
        {
            TestingPcitestPriority = this.Config<int>("TESTING_PCITEST_PRIORITY")
                .Prompt("pcitest task priority")
                .Default(100);

            TestingPcitestStacksize = this.Config<int>("TESTING_PCITEST_STACKSIZE")
                .Prompt("pcitest stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
