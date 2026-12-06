using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Lsdev;

internal sealed class LsdevMenu : Menu
{
    public Config<bool> SystemLsdev { get; private set; } = null!;
    public Config<string> SystemLsdevProgname { get; private set; } = null!;
    public Config<int> SystemLsdevPriority { get; private set; } = null!;
    public Config<int> SystemLsdevStacksize { get; private set; } = null!;

    internal LsdevMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            SystemLsdev = this.Config<bool>("SYSTEM_LSDEV")
                .Prompt("'lsdev' typed device inspector")
                .Default(false)
                .Help("Enable the NSH 'lsdev' command for inspecting runtime /dev/typed\ndevices, topology tree, aliases, POSIX bridges, boot metadata,\nand memory windows.");

            if (SystemLsdev.Value)
            {
                SystemLsdevProgname = this.Config<string>("SYSTEM_LSDEV_PROGNAME")
                    .Prompt("Program name")
                    .Default("lsdev");

                SystemLsdevPriority = this.Config<int>("SYSTEM_LSDEV_PRIORITY")
                    .Prompt("lsdev task priority")
                    .Default(100);

                SystemLsdevStacksize = this.Config<int>("SYSTEM_LSDEV_STACKSIZE")
                    .Prompt("lsdev stack size")
                    .Default(static () => Symbols.DefaultTaskStacksize.Raw);
            }
        }
    }
}
