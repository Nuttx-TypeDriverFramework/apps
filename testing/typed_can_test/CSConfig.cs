using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedCanTest;

internal sealed class TypedCanTestMenu : Menu
{
    public Config<bool> TestingTypedCanTest { get; private set; } = null!;
    public Config<string> TestingTypedCanTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedCanTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedCanTestStacksize { get; private set; } = null!;

    internal TypedCanTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedCanTest = this.Config<bool>("TESTING_TYPED_CAN_TEST")
                .Prompt("Typed CAN / CAN-FD bus verification test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for OS_FAMILY_CAN:\nbus info/state inspection, internal loopback & HW filter test,\nClassic/FD+BRS frame TX/RX, dual-bus pairtest, and Bus-Off recovery.");

            if (TestingTypedCanTest.Value)
            {
                TestingTypedCanTestProgname = this.Config<string>("TESTING_TYPED_CAN_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("typed_can_test");

                TestingTypedCanTestPriority = this.Config<int>("TESTING_TYPED_CAN_TEST_PRIORITY")
                    .Prompt("Typed CAN test task priority")
                    .Default(100);

                TestingTypedCanTestStacksize = this.Config<int>("TESTING_TYPED_CAN_TEST_STACKSIZE")
                    .Prompt("Typed CAN test stack size")
                    .Default(4096);
            }
        }
    }
}
