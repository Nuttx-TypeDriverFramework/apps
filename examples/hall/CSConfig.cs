using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Hall;

internal sealed class HallMenu : Menu
{
    public enum HallEffectSensorType { Value120deg, Value60deg }
    public Config<Tristate> ExamplesHall { get; private set; } = null!;
    public Config<string> ExamplesHallDevpath { get; private set; } = null!;
    public Config<int> ExamplesHallNsamples { get; private set; } = null!;
    public Config<int> ExamplesHallDelay { get; private set; } = null!;
    public Choice<HallEffectSensorType> SelectedHallEffectSensorType { get; private set; } = null!;

    internal HallMenu()
    {
        if (Symbols.SensorsHall3phase.Value)
        {
            ExamplesHall = this.Config<Tristate>("EXAMPLES_HALL")
                .Prompt("Hall effect sensor example")
                .Default(static () => false)
                .Help("Enable the Hall effect sensor example");
        }

        if (Symbols.ExamplesHall.Raw)
        {
            ExamplesHallDevpath = this.Config<string>("EXAMPLES_HALL_DEVPATH")
                .Prompt("Hall effect sensor device path")
                .Default("/dev/hall0")
                .Help("The default path to the Hall effect sensor device");

            ExamplesHallNsamples = this.Config<int>("EXAMPLES_HALL_NSAMPLES")
                .Prompt("Number of samples")
                .Default(0)
                .Help("This number of samples is collected and the program\nterminates. If the value is 0, samples are collected indefinitely.");

            ExamplesHallDelay = this.Config<int>("EXAMPLES_HALL_DELAY")
                .Prompt("Delay between samples")
                .Default(100)
                .Help("This value provides the delay (in milliseconds) between each sample.\nIf CONFIG_NSH_BUILTIN_APPS is defined, then this value is the default\ndelay if no other delay is provided on the command line.");

            SelectedHallEffectSensorType = this.Choice<HallEffectSensorType>(choice =>
            {
                choice.Prompt("Hall effect sensor type");
                choice.Default(HallEffectSensorType.Value120deg);

                choice.Option(HallEffectSensorType.Value120deg, "EXAMPLES_HALL_SENSOR_120DEG", "120 deg Hall effect sensor");

                choice.Option(HallEffectSensorType.Value60deg, "EXAMPLES_HALL_SENSOR_60DEG", "60 deg Hall effect sensor");
            });
        }
    }
}
