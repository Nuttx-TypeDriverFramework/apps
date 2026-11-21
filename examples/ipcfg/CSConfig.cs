using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Ipcfg;

internal sealed class IpcfgMenu : Menu
{
    public Config<Tristate> ExamplesIpcfg { get; private set; } = null!;
    public Config<string> ExamplesIpcfgProgname { get; private set; } = null!;
    public Config<int> ExamplesIpcfgPriority { get; private set; } = null!;
    public Config<int> ExamplesIpcfgStacksize { get; private set; } = null!;

    internal IpcfgMenu()
    {
        if (Symbols.FsutilsIpcfg.Value)
        {
            ExamplesIpcfg = this.Config<Tristate>("EXAMPLES_IPCFG")
                .Prompt("IP Configuration file example")
                .Default(static () => false)
                .Help("Enable the IP Configuration file example");
            if (Symbols.ExamplesIpcfg.Raw)
            {
                Symbols.FsTmpfs.Value = true;
            }
        }

        if (Symbols.ExamplesIpcfg.Raw)
        {
            ExamplesIpcfgProgname = this.Config<string>("EXAMPLES_IPCFG_PROGNAME")
                .Prompt("IPCFG Program name")
                .Default("ipcfg")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            ExamplesIpcfgPriority = this.Config<int>("EXAMPLES_IPCFG_PRIORITY")
                .Prompt("IPCFG task priority")
                .Default(100);

            ExamplesIpcfgStacksize = this.Config<int>("EXAMPLES_IPCFG_STACKSIZE")
                .Prompt("IPCFG stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
