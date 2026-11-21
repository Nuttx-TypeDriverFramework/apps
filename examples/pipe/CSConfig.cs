using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Pipe;

internal sealed class PipeMenu : Menu
{
    public Config<Tristate> ExamplesPipe { get; private set; } = null!;
    public Config<int> ExamplesPipeStacksize { get; private set; } = null!;

    internal PipeMenu()
    {
        if (Symbols.Pipes.Value)
        {
            ExamplesPipe = this.Config<Tristate>("EXAMPLES_PIPE")
                .Prompt("Pipe example")
                .Default(static () => false)
                .Help("Enable the pipe example");
        }

        if (Symbols.ExamplesPipe.Raw)
        {
            ExamplesPipeStacksize = this.Config<int>("EXAMPLES_PIPE_STACKSIZE")
                .Prompt("pipe stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
