using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Popen;

internal sealed class PopenMenu : Menu
{
    public Config<bool> SystemPopen { get; private set; } = null!;
    public Config<string> SystemPopenShpath { get; private set; } = null!;
    public Config<int> SystemPopenStacksize { get; private set; } = null!;
    public Config<int> SystemPopenPriority { get; private set; } = null!;
    public Config<int> SystemPopenMaxarguments { get; private set; } = null!;

    internal PopenMenu()
    {
        if (Symbols.Pipes.Value)
        {
            SystemPopen = this.Config<bool>("SYSTEM_POPEN")
                .Prompt("popen()/pclose()/dpopen()/dpclose() Functions")
                .Default(false)
                .Help("Enable support for the popen(), pclose(), dpopen(), and\ndpclose() interfaces.\n\ndpopen()/dpclose() are the descriptor-based counterparts\nof popen()/pclose(), analogous to how dprintf() relates\nto fprintf().  They return a raw file descriptor instead\nof a FILE stream, avoiding the stdio.h dependency.\n\npopen()/pclose() are thin wrappers around dpopen()/dpclose()\nthat additionally wrap the fd in a FILE stream.\n\nWhen NSH is available (NSH_LIBRARY), commands are executed\nthrough the shell (sh -c command), supporting full shell\nsyntax including pipes, redirects, and globbing.\n\nWhen NSH is not available, commands are executed directly\nvia posix_spawnp(). The command string must be a simple\n\"program arg1 arg2\" form without shell syntax.");
            if (Symbols.SystemPopen.Value)
            {
                Symbols.SchedWaitpid.Value = true;
            }
        }

        if (SystemPopen.Value)
        {
            if ((Symbols.SystemNsh.Raw == RuleValue.From("m") | Symbols.BuildKernel.Raw) & Symbols.NshLibrary.Raw)
            {
                SystemPopenShpath = this.Config<string>("SYSTEM_POPEN_SHPATH")
                    .Prompt("Path to shell command")
                    .Default("/bin/sh")
                    .Help("This is the full path to the program in a mounted file system that\nimplements the system() command.  That is, a program that starts the\nNSH shell, executes one command (in argv[1]), then exits.");
            }

            SystemPopenStacksize = this.Config<int>("SYSTEM_POPEN_STACKSIZE")
                .Prompt("Shell stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw)
                .Help("The size of stack allocated for the shell.\n\nNOTE: I needed to set the stack size quite large to get this example\nworking on the simulated target (perhaps because of the 64-bit\nstack?  Or perhaps that is a sneak call into the host libc that I\nhave not caught).  I assume that a smaller stack would be okay on\nreal hardware, but I have not yet verified that.");

            SystemPopenPriority = this.Config<int>("SYSTEM_POPEN_PRIORITY")
                .Prompt("Shell priority")
                .Default(100)
                .Help("The priority of the shell.");

            if (!Symbols.NshLibrary.Value)
            {
                SystemPopenMaxarguments = this.Config<int>("SYSTEM_POPEN_MAXARGUMENTS")
                    .Prompt("Maximum number of command arguments (no-shell mode)")
                    .Default(7)
                    .Help("When NSH is not available, dpopen()/popen() splits the command\nstring by whitespace into an argv array.  This sets the maximum\nnumber of arguments (excluding the program name and the\nterminating NULL).\n\nThis is analogous to CONFIG_NSH_MAXARGUMENTS but applies\nonly to the no-shell path.");
            }
        }
    }
}
