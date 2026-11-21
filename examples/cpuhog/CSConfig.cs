using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Cpuhog;

internal sealed class CpuhogMenu : Menu
{
    public Config<Tristate> ExamplesCpuhog { get; private set; } = null!;
    public Config<int> ExamplesCpuhogStacksize { get; private set; } = null!;
    public Config<int> ExamplesCpuhogPriority { get; private set; } = null!;

    internal CpuhogMenu()
    {
        if (Symbols.Pipes.Value)
        {
            ExamplesCpuhog = this.Config<Tristate>("EXAMPLES_CPUHOG")
                .Prompt("CPU hog")
                .Default(static () => false)
                .Help("Enable the cpuhog example");
        }

        if (Symbols.ExamplesCpuhog.Raw)
        {
            ExamplesCpuhogStacksize = this.Config<int>("EXAMPLES_CPUHOG_STACKSIZE")
                .Prompt("CPU hog stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesCpuhogPriority = this.Config<int>("EXAMPLES_CPUHOG_PRIORITY")
                .Prompt("CPU hog task priority")
                .Default(50);
        }
    }
}
