using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Lsan;

internal sealed class LsanMenu : Menu
{
    public Config<bool> SystemLsan { get; private set; } = null!;
    public Config<string> SystemLsanProgname { get; private set; } = null!;
    public Config<int> SystemLsanPriority { get; private set; } = null!;
    public Config<int> SystemLsanStacksize { get; private set; } = null!;

    internal LsanMenu()
    {
        if (Symbols.SimAsan.Value)
        {
            SystemLsan = this.Config<bool>("SYSTEM_LSAN")
                .Prompt("lsan memory leak detection")
                .Default(true)
                .Help("Alsans support for the LeakSanitizer (lsan) memory leak detection tool.");
        }

        if (SystemLsan.Value)
        {
            SystemLsanProgname = this.Config<string>("SYSTEM_LSAN_PROGNAME")
                .Prompt("lsan program name")
                .Default("lsan")
                .Help("This is the name of the program that will be used when the lsan\nprogram is installed.");

            SystemLsanPriority = this.Config<int>("SYSTEM_LSAN_PRIORITY")
                .Prompt("lsan task priority")
                .Default(100);

            SystemLsanStacksize = this.Config<int>("SYSTEM_LSAN_STACKSIZE")
                .Prompt("lsan stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
