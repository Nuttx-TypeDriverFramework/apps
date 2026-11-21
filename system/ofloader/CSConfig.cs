using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Ofloader;

internal sealed class OfloaderMenu : Menu
{
    public Config<Tristate> SystemOfloader { get; private set; } = null!;
    public Config<string> SystemOfloaderProgname { get; private set; } = null!;
    public Config<int> SystemOfloaderPriority { get; private set; } = null!;
    public Config<int> SystemOfloaderStacksize { get; private set; } = null!;
    public Config<int> SystemOfloaderBuffersize { get; private set; } = null!;
    public Config<bool> SystemOfloaderDebug { get; private set; } = null!;
    public Config<string> SystemOfloaderTable { get; private set; } = null!;

    internal OfloaderMenu()
    {
        SystemOfloader = this.Config<Tristate>("SYSTEM_OFLOADER")
            .Prompt("Open flash loader")
            .Default(static () => false)
            .Help("Enable support for flashloader.");
        if (Symbols.SystemOfloader.Raw)
        {
            Symbols.DisableIdleLoop.Value = true;
        }

        if (Symbols.SystemOfloader.Raw)
        {
            SystemOfloaderProgname = this.Config<string>("SYSTEM_OFLOADER_PROGNAME")
                .Prompt("Program name")
                .Default("ofloader")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            SystemOfloaderPriority = this.Config<int>("SYSTEM_OFLOADER_PRIORITY")
                .Prompt("ofloader task priority")
                .Default(100);

            SystemOfloaderStacksize = this.Config<int>("SYSTEM_OFLOADER_STACKSIZE")
                .Prompt("ofloader stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SystemOfloaderBuffersize = this.Config<int>("SYSTEM_OFLOADER_BUFFERSIZE")
                .Prompt("ofloader transfer buffer size")
                .Default(32768);

            SystemOfloaderDebug = this.Config<bool>("SYSTEM_OFLOADER_DEBUG")
                .Prompt("Open flashloader debug option")
                .Default(false);

            SystemOfloaderTable = this.Config<string>("SYSTEM_OFLOADER_TABLE")
                .Prompt("open flashloder table")
                .Help("devname[,addr[,size]][;devname2[,addr[,size]]]\ncan enter multiple device nodes separated by semicolon");
        }
    }
}
