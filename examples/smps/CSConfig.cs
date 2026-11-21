using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Smps;

internal sealed class SmpsMenu : Menu
{
    public Config<Tristate> ExamplesSmps { get; private set; } = null!;
    public Config<string> ExamplesSmpsDevpath { get; private set; } = null!;
    public Config<int> ExamplesSmpsTimeDefault { get; private set; } = null!;
    public Config<int> ExamplesSmpsOutVoltageDefault { get; private set; } = null!;
    public Config<int> ExamplesSmpsOutCurrentDefault { get; private set; } = null!;
    public Config<int> ExamplesSmpsOutPowerDefault { get; private set; } = null!;
    public Config<int> ExamplesSmpsInCurrentLimit { get; private set; } = null!;
    public Config<int> ExamplesSmpsOutCurrentLimit { get; private set; } = null!;
    public Config<int> ExamplesSmpsInVoltageLimit { get; private set; } = null!;
    public Config<int> ExamplesSmpsOutVoltageLimit { get; private set; } = null!;
    public Config<int> ExamplesSmpsInPowerLimit { get; private set; } = null!;
    public Config<int> ExamplesSmpsOutPowerLimit { get; private set; } = null!;

    internal SmpsMenu()
    {
        if (Symbols.DriversSmps.Value)
        {
            if (Symbols.LibcFloatingpoint.Value)
            {
                ExamplesSmps = this.Config<Tristate>("EXAMPLES_SMPS")
                    .Prompt("Smps example");
            }
        }

        if (Symbols.ExamplesSmps.Raw)
        {
            ExamplesSmpsDevpath = this.Config<string>("EXAMPLES_SMPS_DEVPATH")
                .Prompt("Smps device path")
                .Default("dev/smps0")
                .Help("The default path to the Smps device. Default: /dev/smps0");

            ExamplesSmpsTimeDefault = this.Config<int>("EXAMPLES_SMPS_TIME_DEFAULT")
                .Prompt("SMPS example run time default (sec)")
                .Default(0);

            ExamplesSmpsOutVoltageDefault = this.Config<int>("EXAMPLES_SMPS_OUT_VOLTAGE_DEFAULT")
                .Prompt("SMPS Output voltage default (mV)")
                .Default(0);

            ExamplesSmpsOutCurrentDefault = this.Config<int>("EXAMPLES_SMPS_OUT_CURRENT_DEFAULT")
                .Prompt("SMPS Output current default (mA)")
                .Default(0);

            ExamplesSmpsOutPowerDefault = this.Config<int>("EXAMPLES_SMPS_OUT_POWER_DEFAULT")
                .Prompt("SMPS Output power default (mW)")
                .Default(0);

            ExamplesSmpsInCurrentLimit = this.Config<int>("EXAMPLES_SMPS_IN_CURRENT_LIMIT")
                .Prompt("SMPS Input Current limit (mA)")
                .Default(0)
                .Help("Input current limit for the SMPS driver in mA. Not used if 0");

            ExamplesSmpsOutCurrentLimit = this.Config<int>("EXAMPLES_SMPS_OUT_CURRENT_LIMIT")
                .Prompt("SMPS Output Current limit (mA)")
                .Default(0)
                .Help("Output current limit for the SMPS driver in mA. Not used if 0");

            ExamplesSmpsInVoltageLimit = this.Config<int>("EXAMPLES_SMPS_IN_VOLTAGE_LIMIT")
                .Prompt("SMPS Input Voltage limit (mV)")
                .Default(0)
                .Help("Input voltage limit for the SMPS driver in mV. Not used if 0");

            ExamplesSmpsOutVoltageLimit = this.Config<int>("EXAMPLES_SMPS_OUT_VOLTAGE_LIMIT")
                .Prompt("SMPS Output Voltage limit (mV)")
                .Default(0)
                .Help("Output voltage limit for the SMPS driver in mV. Not used if 0");

            ExamplesSmpsInPowerLimit = this.Config<int>("EXAMPLES_SMPS_IN_POWER_LIMIT")
                .Prompt("SMPS Input Power limit (mW)")
                .Default(0)
                .Help("Input power limit for the SMPS driver in mW. Not used if 0");

            ExamplesSmpsOutPowerLimit = this.Config<int>("EXAMPLES_SMPS_OUT_POWER_LIMIT")
                .Prompt("SMPS Output Power limit (mW)")
                .Default(0)
                .Help("Output power limit for the SMPS driver in mW. Not used if 0");
        }
    }
}
