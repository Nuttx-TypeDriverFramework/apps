using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Nsh;

internal sealed class NshMenu : Menu
{
    public Config<Tristate> SystemNsh { get; private set; } = null!;
    public Config<int> SystemNshPriority { get; private set; } = null!;
    public Config<int> SystemNshStacksize { get; private set; } = null!;
    public Config<string> SystemNshProgname { get; private set; } = null!;

    internal NshMenu()
    {
        SystemNsh = this.Config<Tristate>("SYSTEM_NSH")
            .Prompt("NuttShell (NSH) example")
            .Default(static () => false)
            .Help("Enable the NuttShell (NSH) example");
        if (Symbols.SystemNsh.Raw)
        {
            Symbols.NshLibrary.Value = true;
            Symbols.SystemReadline.Value = true;
        }

        if (Symbols.SystemNsh.Raw)
        {
            SystemNshPriority = this.Config<int>("SYSTEM_NSH_PRIORITY")
                .Prompt("NuttX shell thread priority")
                .Default(100);

            SystemNshStacksize = this.Config<int>("SYSTEM_NSH_STACKSIZE")
                .Prompt("NuttX shell stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SystemNshProgname = this.Config<string>("SYSTEM_NSH_PROGNAME")
                .Prompt("Program name")
                .Default("nsh")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");
        }
    }
}
