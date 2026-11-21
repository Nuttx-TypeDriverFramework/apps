using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Gps;

internal sealed class GpsMenu : Menu
{
    public Config<Tristate> ExamplesGps { get; private set; } = null!;
    public Config<string> ExamplesGpsProgname { get; private set; } = null!;
    public Config<int> ExamplesGpsPriority { get; private set; } = null!;
    public Config<int> ExamplesGpsStacksize { get; private set; } = null!;

    internal GpsMenu()
    {
        if (Symbols.GnssutilsMinmeaLib.Value)
        {
            ExamplesGps = this.Config<Tristate>("EXAMPLES_GPS")
                .Prompt("GPS example")
                .Default(static () => false)
                .Help("Enable the gps test example");
        }

        if (Symbols.ExamplesGps.Raw)
        {
            ExamplesGpsProgname = this.Config<string>("EXAMPLES_GPS_PROGNAME")
                .Prompt("Program name")
                .Default("gps")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesGpsPriority = this.Config<int>("EXAMPLES_GPS_PRIORITY")
                .Prompt("GPS task priority")
                .Default(100);

            ExamplesGpsStacksize = this.Config<int>("EXAMPLES_GPS_STACKSIZE")
                .Prompt("GPS stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
