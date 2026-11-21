using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Tlpi;

internal sealed class TlpiMenu : Menu
{
    public Config<Tristate> ExamplesTlpi { get; private set; } = null!;
    public Config<int> ExamplesTlpiPriority { get; private set; } = null!;
    public Config<int> ExamplesTlpiStacksize { get; private set; } = null!;

    internal TlpiMenu()
    {
        if (Symbols.AllowGplComponents.Value)
        {
            ExamplesTlpi = this.Config<Tristate>("EXAMPLES_TLPI")
                .Prompt("The Linux Programming Interface Example")
                .Default(static () => false)
                .Help("Enable the tlpi");
        }

        if (Symbols.ExamplesTlpi.Raw)
        {
            ExamplesTlpiPriority = this.Config<int>("EXAMPLES_TLPI_PRIORITY")
                .Prompt("Task priority")
                .Default(100);

            ExamplesTlpiStacksize = this.Config<int>("EXAMPLES_TLPI_STACKSIZE")
                .Prompt("Stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
