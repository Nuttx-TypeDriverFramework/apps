using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.NngTest;

internal sealed class NngTestMenu : Menu
{
    public Config<bool> ExamplesNngTest { get; private set; } = null!;
    public Config<int> ExamplesNngTestStacksize { get; private set; } = null!;
    public Config<int> ExamplesNngTestPriority { get; private set; } = null!;

    internal NngTestMenu()
    {
        ExamplesNngTest = this.Config<bool>("EXAMPLES_NNG_TEST")
            .Prompt("NNG pubsub program")
            .Default(false)
            .Help("Enable the NNG pubsub program");

        if (ExamplesNngTest.Value)
        {
            ExamplesNngTestStacksize = this.Config<int>("EXAMPLES_NNG_TEST_STACKSIZE")
                .Prompt("NNG pubsub stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesNngTestPriority = this.Config<int>("EXAMPLES_NNG_TEST_PRIORITY")
                .Prompt("NNG pubsub task priority")
                .Default(50);
        }
    }
}
