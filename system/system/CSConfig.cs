using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.System;

internal sealed class SystemMenu : Menu
{
    public Config<bool> SystemSystem { get; private set; } = null!;
    public Config<string> SystemSystemShpath { get; private set; } = null!;
    public Config<int> SystemSystemStacksize { get; private set; } = null!;
    public Config<int> SystemSystemPriority { get; private set; } = null!;
    public Config<bool> SystemSystemDumpinfo { get; private set; } = null!;

    internal SystemMenu()
    {
        if (Symbols.NshLibrary.Value)
        {
            SystemSystem = this.Config<bool>("SYSTEM_SYSTEM")
                .Prompt("System Command")
                .Default(false)
                .Help("Enable support for the system() interface.  This will support\nexecution of NSH commands from C code.");
            if (Symbols.SystemSystem.Value)
            {
                Symbols.SchedWaitpid.Value = true;
            }
        }

        if (SystemSystem.Value)
        {
            if (Symbols.SystemNsh.Raw == RuleValue.From("m"))
            {
                SystemSystemShpath = this.Config<string>("SYSTEM_SYSTEM_SHPATH")
                    .Prompt("Path to shell command")
                    .Default("/bin/sh")
                    .Help("This is the full path to the program in a mounted file system that\nimplements the system() command.  That is, a program that starts the\nNSH shell, executes one command (in argv[1]), then exits.");
            }

            SystemSystemStacksize = this.Config<int>("SYSTEM_SYSTEM_STACKSIZE")
                .Prompt("system stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The size of stack allocated for the shell.\n\nNOTE: I needed to set the stack size quite large to get this example\nworking on the simulated target (perhaps because of the 64-bit\nstack?  Or perhaps that is a sneak call into the host libc that I\nhave not caught).  I assume that a smaller stack would be okay on\nreal hardware, but I have not yet verified that.");

            SystemSystemPriority = this.Config<int>("SYSTEM_SYSTEM_PRIORITY")
                .Prompt("system priority")
                .Default(100)
                .Help("The priority of the shell.");

            SystemSystemDumpinfo = this.Config<bool>("SYSTEM_SYSTEM_DUMPINFO")
                .Prompt("dump the system information")
                .Default(false)
                .Help("Dump the system information when the system() command is executed.");
        }
    }
}
