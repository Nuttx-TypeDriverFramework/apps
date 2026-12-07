using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedDtbTool;

internal sealed class TypedDtbToolMenu : Menu
{
    public Config<bool> TestingTypedDtbTool { get; private set; } = null!;
    public Config<string> TestingTypedDtbToolProgname { get; private set; } = null!;
    public Config<int> TestingTypedDtbToolPriority { get; private set; } = null!;
    public Config<int> TestingTypedDtbToolStacksize { get; private set; } = null!;

    internal TypedDtbToolMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedDtbTool = this.Config<bool>("TESTING_TYPED_DTB_TOOL")
                .Prompt("Typed controller-agnostic DTB flash tool (dtb_tool)")
                .Default(false)
                .Help("Build the controller-agnostic NSH utility for inspecting, verifying,\n" +
                      "erasing, restoring, and Commit-Word-Last burning standard FDT (.dtb)\n" +
                      "images onto any OS_FAMILY_MTD partition (/dev/typed/dtb by default).");

            if (TestingTypedDtbTool.Value)
            {
                TestingTypedDtbToolProgname = this.Config<string>("TESTING_TYPED_DTB_TOOL_PROGNAME")
                    .Prompt("Program name")
                    .Default("dtb_tool");

                TestingTypedDtbToolPriority = this.Config<int>("TESTING_TYPED_DTB_TOOL_PRIORITY")
                    .Prompt("Typed DTB tool task priority")
                    .Default(100);

                TestingTypedDtbToolStacksize = this.Config<int>("TESTING_TYPED_DTB_TOOL_STACKSIZE")
                    .Prompt("Typed DTB tool stack size")
                    .Default(4096);
            }
        }
    }
}
