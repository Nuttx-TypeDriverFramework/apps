using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Alarm;

internal sealed class AlarmMenu : Menu
{
    public Config<Tristate> ExamplesAlarm { get; private set; } = null!;
    public Config<string> ExamplesAlarmProgname { get; private set; } = null!;
    public Config<int> ExamplesAlarmPriority { get; private set; } = null!;
    public Config<int> ExamplesAlarmStacksize { get; private set; } = null!;
    public Config<string> ExamplesAlarmDevpath { get; private set; } = null!;
    public Config<int> ExamplesAlarmSigno { get; private set; } = null!;

    internal AlarmMenu()
    {
        if (Symbols.RtcDriver.Value && Symbols.RtcAlarm.Value)
        {
            ExamplesAlarm = this.Config<Tristate>("EXAMPLES_ALARM")
                .Prompt("RTC alarm driver example")
                .Default(static () => false)
                .Help("Enable the RTC driver alarm test");
        }

        if (Symbols.ExamplesAlarm.Raw)
        {
            ExamplesAlarmProgname = this.Config<string>("EXAMPLES_ALARM_PROGNAME")
                .Prompt("Program name")
                .Default("alarm")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesAlarmPriority = this.Config<int>("EXAMPLES_ALARM_PRIORITY")
                .Prompt("Alarm task priority")
                .Default(100);

            ExamplesAlarmStacksize = this.Config<int>("EXAMPLES_ALARM_STACKSIZE")
                .Prompt("Alarm stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            ExamplesAlarmDevpath = this.Config<string>("EXAMPLES_ALARM_DEVPATH")
                .Prompt("RTC device path")
                .Default("/dev/rtc0");

            ExamplesAlarmSigno = this.Config<int>("EXAMPLES_ALARM_SIGNO")
                .Prompt("Alarm signal")
                .Default(32);
        }
    }
}
