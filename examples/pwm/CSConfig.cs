using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Pwm;

internal sealed class PwmMenu : Menu
{
    public Config<Tristate> ExamplesPwm { get; private set; } = null!;
    public Config<string> ExamplesPwmDevpath { get; private set; } = null!;
    public Config<int> ExamplesPwmFrequency { get; private set; } = null!;
    public Config<int> ExamplesPwmDuration { get; private set; } = null!;
    public Config<int> ExamplesPwmDutypct1 { get; private set; } = null!;
    public Config<int> ExamplesPwmChannel1 { get; private set; } = null!;
    public Config<int> ExamplesPwmDutypct2 { get; private set; } = null!;
    public Config<int> ExamplesPwmChannel2 { get; private set; } = null!;
    public Config<int> ExamplesPwmDutypct3 { get; private set; } = null!;
    public Config<int> ExamplesPwmChannel3 { get; private set; } = null!;
    public Config<int> ExamplesPwmDutypct4 { get; private set; } = null!;
    public Config<int> ExamplesPwmChannel4 { get; private set; } = null!;
    public Config<int> ExamplesPwmDutypct5 { get; private set; } = null!;
    public Config<int> ExamplesPwmChannel5 { get; private set; } = null!;
    public Config<int> ExamplesPwmDutypct6 { get; private set; } = null!;
    public Config<int> ExamplesPwmChannel6 { get; private set; } = null!;

    internal PwmMenu()
    {
        if (Symbols.Pwm.Value)
        {
            ExamplesPwm = this.Config<Tristate>("EXAMPLES_PWM")
                .Prompt("Pulse width modulation (PWM) example")
                .Default(static () => false)
                .Help("Enable the Pulse width modulation (PWM) example");
        }

        if (Symbols.ExamplesPwm.Raw)
        {
            ExamplesPwmDevpath = this.Config<string>("EXAMPLES_PWM_DEVPATH")
                .Prompt("PWM device path")
                .Default("/dev/pwm0")
                .Help("The path to the PWM device.  Default: /dev/pwm0");

            ExamplesPwmFrequency = this.Config<int>("EXAMPLES_PWM_FREQUENCY")
                .Prompt("Default PWM frequency")
                .Default(100)
                .Help("The default PWM frequency.  Default: 100 Hz");

            ExamplesPwmDuration = this.Config<int>("EXAMPLES_PWM_DURATION")
                .Prompt("Default PWM duration")
                .Default(5)
                .Help("The default PWM pulse train duration in seconds.  Default: 5 seconds");

            ExamplesPwmDutypct1 = this.Config<int>("EXAMPLES_PWM_DUTYPCT1")
                .Prompt("First PWM duty percentage")
                .Default(50)
                .Range(static () => RuleValue.From("1"), static () => RuleValue.From("99"))
                .Help("The first PWM duty as a percentage.  Default: 50%");

            ExamplesPwmChannel1 = this.Config<int>("EXAMPLES_PWM_CHANNEL1")
                .Prompt("First PWM channel number")
                .Default(1)
                .Range(static () => RuleValue.From("-1"), static () => RuleValue.From("6"))
                .Help("The first PWM channel number.  Default: 1");

            if (Symbols.PwmNchannels.Raw == RuleValue.From("2") | Symbols.PwmNchannels.Raw == RuleValue.From("3") | Symbols.PwmNchannels.Raw == RuleValue.From("4") | Symbols.PwmNchannels.Raw == RuleValue.From("5") | Symbols.PwmNchannels.Raw == RuleValue.From("6"))
            {
                ExamplesPwmDutypct2 = this.Config<int>("EXAMPLES_PWM_DUTYPCT2")
                    .Prompt("Second PWM duty percentage")
                    .Default(50)
                    .Range(static () => RuleValue.From("1"), static () => RuleValue.From("99"))
                    .Help("The second PWM duty as a percentage.  Default: 50%");

                ExamplesPwmChannel2 = this.Config<int>("EXAMPLES_PWM_CHANNEL2")
                    .Prompt("Second PWM channel number")
                    .Default(2)
                    .Range(static () => RuleValue.From("-1"), static () => RuleValue.From("6"))
                    .Help("The second PWM channel number.  Default: 2");
            }

            if (Symbols.PwmNchannels.Raw == RuleValue.From("3") | Symbols.PwmNchannels.Raw == RuleValue.From("4") | Symbols.PwmNchannels.Raw == RuleValue.From("5") | Symbols.PwmNchannels.Raw == RuleValue.From("6"))
            {
                ExamplesPwmDutypct3 = this.Config<int>("EXAMPLES_PWM_DUTYPCT3")
                    .Prompt("Third PWM duty percentage")
                    .Default(50)
                    .Range(static () => RuleValue.From("1"), static () => RuleValue.From("99"))
                    .Help("The third PWM duty as a percentage.  Default: 50%");

                ExamplesPwmChannel3 = this.Config<int>("EXAMPLES_PWM_CHANNEL3")
                    .Prompt("Third PWM channel number")
                    .Default(3)
                    .Range(static () => RuleValue.From("-1"), static () => RuleValue.From("6"))
                    .Help("The third PWM channel number.  Default: 3");
            }

            if (Symbols.PwmNchannels.Raw == RuleValue.From("4") | Symbols.PwmNchannels.Raw == RuleValue.From("5") | Symbols.PwmNchannels.Raw == RuleValue.From("6"))
            {
                ExamplesPwmDutypct4 = this.Config<int>("EXAMPLES_PWM_DUTYPCT4")
                    .Prompt("Fourth PWM duty percentage")
                    .Default(50)
                    .Range(static () => RuleValue.From("1"), static () => RuleValue.From("99"))
                    .Help("The fourth PWM duty as a percentage.  Default: 50%");

                ExamplesPwmChannel4 = this.Config<int>("EXAMPLES_PWM_CHANNEL4")
                    .Prompt("Fourth PWM channel number")
                    .Default(4)
                    .Range(static () => RuleValue.From("-1"), static () => RuleValue.From("6"))
                    .Help("The fourth PWM channel number.  Default: 4");
            }

            if (Symbols.PwmNchannels.Raw == RuleValue.From("5") | Symbols.PwmNchannels.Raw == RuleValue.From("6"))
            {
                ExamplesPwmDutypct5 = this.Config<int>("EXAMPLES_PWM_DUTYPCT5")
                    .Prompt("Fifth PWM duty percentage")
                    .Default(50)
                    .Range(static () => RuleValue.From("1"), static () => RuleValue.From("99"))
                    .Help("The fifth PWM duty as a percentage.  Default: 50%");

                ExamplesPwmChannel5 = this.Config<int>("EXAMPLES_PWM_CHANNEL5")
                    .Prompt("Fifth PWM channel number")
                    .Default(5)
                    .Range(static () => RuleValue.From("-1"), static () => RuleValue.From("6"))
                    .Help("The fifth PWM channel number.  Default: 5");
            }

            if (Symbols.PwmNchannels.Raw == RuleValue.From("6"))
            {
                ExamplesPwmDutypct6 = this.Config<int>("EXAMPLES_PWM_DUTYPCT6")
                    .Prompt("Sixth PWM duty percentage")
                    .Default(50)
                    .Range(static () => RuleValue.From("1"), static () => RuleValue.From("99"))
                    .Help("The sixth PWM duty as a percentage.  Default: 50%");

                ExamplesPwmChannel6 = this.Config<int>("EXAMPLES_PWM_CHANNEL6")
                    .Prompt("Sixth PWM channel number")
                    .Default(6)
                    .Range(static () => RuleValue.From("-1"), static () => RuleValue.From("6"))
                    .Help("The sixth PWM channel number.  Default: 6");
            }
        }
    }
}
