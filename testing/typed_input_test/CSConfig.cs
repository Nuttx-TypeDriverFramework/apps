using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedInputTest;

internal sealed class TypedInputTestMenu : Menu
{
    public Config<bool> TestingTypedInputTest { get; private set; } = null!;
    public Config<string> TestingTypedInputTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedInputTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedInputTestStacksize { get; private set; } = null!;

    internal TypedInputTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedInputTest = this.Config<bool>("TESTING_TYPED_INPUT_TEST")
                .Prompt("Typed input and touch verification test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for OS_FAMILY_INPUT\n(e.g. FocalTech FT5446U capacitive touch): inspect controller identity,\ncapabilities, and runtime counters, monitor live multi-touch event\nstreams, verify atomic touch snapshots, and run a 60 FPS 5-finger\ninteractive drawing canvas on OS_FAMILY_DISPLAY + OS_FAMILY_GFX2D\n(with direct os_surface CPU fallback when GFX2D is absent).");

            if (TestingTypedInputTest.Value)
            {
                TestingTypedInputTestProgname = this.Config<string>("TESTING_TYPED_INPUT_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("input_test");

                TestingTypedInputTestPriority = this.Config<int>("TESTING_TYPED_INPUT_TEST_PRIORITY")
                    .Prompt("Typed input test task priority")
                    .Default(100);

                TestingTypedInputTestStacksize = this.Config<int>("TESTING_TYPED_INPUT_TEST_STACKSIZE")
                    .Prompt("Typed input test stack size")
                    .Default(4096);
            }
        }
    }
}
