using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedEthTest;

internal sealed class TypedEthTestMenu : Menu
{
    public Config<bool> TestingTypedEthTest { get; private set; } = null!;
    public Config<string> TestingTypedEthTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedEthTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedEthTestStacksize { get; private set; } = null!;

    internal TypedEthTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedEthTest = this.Config<bool>("TESTING_TYPED_ETH_TEST")
                .Prompt("Typed Ethernet (OS_FAMILY_ETH) verification test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for OS_FAMILY_ETH:\ninterface info/state and D2_SRAM heap inspection, MDIO PHY register\nreadout (BMCR/BMSR/PHYID1/PHYID2/PHYSTS), and os_eth_listener link\nhotplug watcher.");

            if (TestingTypedEthTest.Value)
            {
                TestingTypedEthTestProgname = this.Config<string>("TESTING_TYPED_ETH_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("typed_eth_test");

                TestingTypedEthTestPriority = this.Config<int>("TESTING_TYPED_ETH_TEST_PRIORITY")
                    .Prompt("Typed ETH test task priority")
                    .Default(100);

                TestingTypedEthTestStacksize = this.Config<int>("TESTING_TYPED_ETH_TEST_STACKSIZE")
                    .Prompt("Typed ETH test stack size")
                    .Default(4096);
            }
        }
    }
}
