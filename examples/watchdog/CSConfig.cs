using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Watchdog;

internal sealed class WatchdogMenu : Menu
{
    public Config<Tristate> ExamplesWatchdog { get; private set; } = null!;
    public Config<string> ExamplesWatchdogDevpath { get; private set; } = null!;
    public Config<int> ExamplesWatchdogPingtime { get; private set; } = null!;
    public Config<int> ExamplesWatchdogPingdelay { get; private set; } = null!;
    public Config<int> ExamplesWatchdogTimeout { get; private set; } = null!;

    internal WatchdogMenu()
    {
        if (Symbols.Watchdog.Value)
        {
            ExamplesWatchdog = this.Config<Tristate>("EXAMPLES_WATCHDOG")
                .Prompt("Watchdog Timer example")
                .Default(static () => false)
                .Help("Enable the watchdog timer example\n\nIn order to use this example, board specific logic must register the\nwatchdog timer driver.  That would be in the board bring-up logic\nin the boards/<arch/<chip>/<board>/src directory for the board.\n\nThe way that this is done depends on the underlying MCU architecture.\nFor STM32, this would be done like:\n\n        #include \"stm32_wdg.h\"\n\n        #if defined(CONFIG_STM32_WWDG)\n          stm32_wwdginitialize(CONFIG_STM32_WDG_DEVPATH);\n        #elif defined(CONFIG_STM32_IWDG)\n          stm32_iwdginitialize(CONFIG_STM32_WDG_DEVPATH, CONFIG_STM32_LSIFREQ);\n        #endif\n\nFor some Atmel SAM configurations, the board-specific initialization\nsequence would be like:\n\n        #include \"sam_wdt.h\"\n\n        sam_wdt_initialize();");
        }

        if (Symbols.ExamplesWatchdog.Raw)
        {
            ExamplesWatchdogDevpath = this.Config<string>("EXAMPLES_WATCHDOG_DEVPATH")
                .Prompt("Watchdog device path")
                .Default("/dev/watchdog0")
                .Help("The path to the watchdog device. Default: /dev/watchdog0");

            ExamplesWatchdogPingtime = this.Config<int>("EXAMPLES_WATCHDOG_PINGTIME")
                .Prompt("Watchdog ping time")
                .Default(5000)
                .Help("Time in milliseconds that the example will ping the watchdog before letting the\nwatchdog expire. Default: 5000 milliseconds.");

            ExamplesWatchdogPingdelay = this.Config<int>("EXAMPLES_WATCHDOG_PINGDELAY")
                .Prompt("Watchdog ping delay")
                .Default(500)
                .Help("Time delay between pings in milliseconds. Default: 500 milliseconds.");

            ExamplesWatchdogTimeout = this.Config<int>("EXAMPLES_WATCHDOG_TIMEOUT")
                .Prompt("Watchdog timeout")
                .Default(2000)
                .Help("The watchdog timeout value in milliseconds before the watchdog timer\nexpires.  Default:  2000 milliseconds.");
        }
    }
}
