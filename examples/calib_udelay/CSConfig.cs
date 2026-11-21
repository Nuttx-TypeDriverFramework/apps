using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.CalibUdelay;

internal sealed class CalibUdelayMenu : Menu
{
    public Config<Tristate> ExamplesCalibUdelay { get; private set; } = null!;
    public Config<int> ExamplesCalibUdelayNumMeasurements { get; private set; } = null!;
    public Config<int> ExamplesCalibUdelayNumResults { get; private set; } = null!;
    public Config<int> ExamplesCalibUdelayDelayTestIterations { get; private set; } = null!;

    internal CalibUdelayMenu()
    {
        ExamplesCalibUdelay = this.Config<Tristate>("EXAMPLES_CALIB_UDELAY")
            .Prompt("Calibration tool for udelay")
            .Default(static () => false)
            .Help("Note that libm support is also required by this tool.  You\nmay select CONFIG_LIBM to use the NuttX libm if you are not\nusing an external libm.");
        if (Symbols.ExamplesCalibUdelay.Raw)
        {
            Symbols.LibcFloatingpoint.Value = true;
        }

        if (Symbols.ExamplesCalibUdelay.Raw)
        {
            ExamplesCalibUdelayNumMeasurements = this.Config<int>("EXAMPLES_CALIB_UDELAY_NUM_MEASUREMENTS")
                .Prompt("Number of measurements to take for each loop iteration count")
                .Default(3);

            ExamplesCalibUdelayNumResults = this.Config<int>("EXAMPLES_CALIB_UDELAY_NUM_RESULTS")
                .Prompt("Number of results to generate for calibration slope")
                .Default(20);

            ExamplesCalibUdelayDelayTestIterations = this.Config<int>("EXAMPLES_CALIB_UDELAY_DELAY_TEST_ITERATIONS")
                .Prompt("Delay loop interrations per test.")
                .Default(100000)
                .Help("Lower numbers decrease the time taken for the test to complete,\nbut may reduce the accuracy of the results.");
        }
    }
}
