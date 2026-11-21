using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Stepper;

internal sealed class StepperMenu : Menu
{
    public Config<Tristate> ExamplesStepper { get; private set; } = null!;

    internal StepperMenu()
    {
        ExamplesStepper = this.Config<Tristate>("EXAMPLES_STEPPER")
            .Prompt("Stepper controller test")
            .Default(static () => false)
            .Help("Enable the stepper controller test");
    }
}
