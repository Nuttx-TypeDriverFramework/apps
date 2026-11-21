using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.SensorFusion;

internal sealed class SensorFusionMenu : Menu
{
    public Config<bool> ExamplesSensorFusion { get; private set; } = null!;
    public Config<int> ExamplesSensorFusionSamples { get; private set; } = null!;
    public Config<int> ExamplesSensorFusionSampleRate { get; private set; } = null!;
    public Config<string> ExamplesSensorFusionProgname { get; private set; } = null!;
    public Config<int> ExamplesSensorFusionPriority { get; private set; } = null!;
    public Config<int> ExamplesSensorFusionStacksize { get; private set; } = null!;

    internal SensorFusionMenu()
    {
        ExamplesSensorFusion = this.Config<bool>("EXAMPLES_SENSOR_FUSION")
            .Prompt("Sensor Fusion Example")
            .Default(false)
            .Help("Sensor fusion example that combines gyro and accelerometer data\nusing the Madgwick algorithm to provide yaw, pitch and roll angles.");

        if (ExamplesSensorFusion.Value)
        {
            ExamplesSensorFusionSamples = this.Config<int>("EXAMPLES_SENSOR_FUSION_SAMPLES")
                .Prompt("Number of samples to acquire")
                .Default(100);

            ExamplesSensorFusionSampleRate = this.Config<int>("EXAMPLES_SENSOR_FUSION_SAMPLE_RATE")
                .Prompt("Sample rate in ms")
                .Default(100);

            ExamplesSensorFusionProgname = this.Config<string>("EXAMPLES_SENSOR_FUSION_PROGNAME")
                .Prompt("Program name")
                .Default("sensor_fusion")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesSensorFusionPriority = this.Config<int>("EXAMPLES_SENSOR_FUSION_PRIORITY")
                .Prompt("Sensor Fusion task priority")
                .Default(100);

            ExamplesSensorFusionStacksize = this.Config<int>("EXAMPLES_SENSOR_FUSION_STACKSIZE")
                .Prompt("Sensor Fusion stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
