using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Cbortest;

internal sealed class CbortestMenu : Menu
{
    public Config<Tristate> ExamplesTinycborTest { get; private set; } = null!;
    public Config<string> ExamplesTinycborTestProgname { get; private set; } = null!;
    public Config<int> ExamplesTinycborTestPriority { get; private set; } = null!;
    public Config<int> ExamplesTinycborTestStacksize { get; private set; } = null!;

    internal CbortestMenu()
    {
        if (Symbols.FsutilsTinycborLib.Value)
        {
            ExamplesTinycborTest = this.Config<Tristate>("EXAMPLES_TINYCBOR_TEST")
                .Prompt("TinyCBOR Test Example")
                .Default(static () => false)
                .Help("Enable the TinyCBOR test example");
        }

        if (Symbols.ExamplesTinycborTest.Raw)
        {
            ExamplesTinycborTestProgname = this.Config<string>("EXAMPLES_TINYCBOR_TEST_PROGNAME")
                .Prompt("Program name")
                .Default("cbor")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesTinycborTestPriority = this.Config<int>("EXAMPLES_TINYCBOR_TEST_PRIORITY")
                .Prompt("TINYCBOR_TEST task priority")
                .Default(100);

            ExamplesTinycborTestStacksize = this.Config<int>("EXAMPLES_TINYCBOR_TEST_STACKSIZE")
                .Prompt("TINYCBOR_TEST stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
