using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Ymodem;

internal sealed class YmodemMenu : Menu
{
    public Config<Tristate> SystemYmodem { get; private set; } = null!;
    public Config<int> SystemYmodemStacksize { get; private set; } = null!;
    public Config<int> SystemYmodemPriority { get; private set; } = null!;
    public Config<bool> SystemYmodemDebug { get; private set; } = null!;
    public Config<string> SystemYmodemDebugFilepath { get; private set; } = null!;

    internal YmodemMenu()
    {
        SystemYmodem = this.Config<Tristate>("SYSTEM_YMODEM")
            .Prompt("YMODEM")
            .Help("Enable support for ymodem.");

        if (Symbols.SystemYmodem.Raw)
        {
            SystemYmodemStacksize = this.Config<int>("SYSTEM_YMODEM_STACKSIZE")
                .Prompt("ymodem stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The size of stack allocated for the ymodem task.");

            SystemYmodemPriority = this.Config<int>("SYSTEM_YMODEM_PRIORITY")
                .Prompt("ymodem priority")
                .Default(100)
                .Help("The priority of the ymodem task.");

            SystemYmodemDebug = this.Config<bool>("SYSTEM_YMODEM_DEBUG")
                .Prompt("ymodem debug")
                .Default(false);

            if (SystemYmodemDebug.Value)
            {
                SystemYmodemDebugFilepath = this.Config<string>("SYSTEM_YMODEM_DEBUG_FILEPATH")
                    .Prompt("save ymodem debug log path")
                    .Default("/tmp/ymodem");
            }
        }
    }
}
