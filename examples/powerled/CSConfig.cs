using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Powerled;

internal sealed class PowerledMenu : Menu
{
    public Config<Tristate> ExamplesPowerled { get; private set; } = null!;
    public Config<string> ExamplesPowerledDevpath { get; private set; } = null!;
    public Config<int> ExamplesPowerledCurrentLimit { get; private set; } = null!;

    internal PowerledMenu()
    {
        if (Symbols.DriversPowerled.Value)
        {
            if (Symbols.LibcFloatingpoint.Value)
            {
                ExamplesPowerled = this.Config<Tristate>("EXAMPLES_POWERLED")
                    .Prompt("Powerled example")
                    .Default(static () => false)
                    .Help("Enable the powerled driver example");
            }
        }

        if (Symbols.ExamplesPowerled.Raw)
        {
            ExamplesPowerledDevpath = this.Config<string>("EXAMPLES_POWERLED_DEVPATH")
                .Prompt("Powerled device path")
                .Default("dev/powerled0")
                .Help("The default path to the Powerled device. Default: /dev/powerled0");

            ExamplesPowerledCurrentLimit = this.Config<int>("EXAMPLES_POWERLED_CURRENT_LIMIT")
                .Prompt("LED current limit (mA)")
                .Default(50)
                .Help("Current limit for LED driver in mA. This current value is used to achieve maximum LED brightness.\nMake sure it does not exceed LED maximum forward current!");
        }
    }
}
