using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Nxinit;

internal sealed class NxinitMenu : Menu
{
    public Config<Tristate> SystemNxinit { get; private set; } = null!;
    public Config<int> SystemNxinitPriority { get; private set; } = null!;
    public Config<int> SystemNxinitStacksize { get; private set; } = null!;
    public Config<string> SystemNxinitProgname { get; private set; } = null!;
    public Config<string> SystemNxinitRcFilePath { get; private set; } = null!;
    public Config<int> SystemNxinitRcLineMax { get; private set; } = null!;
    public Config<int> SystemNxinitActionCmdArgsMax { get; private set; } = null!;
    public Config<int> SystemNxinitActionWarnSlow { get; private set; } = null!;
    public Config<int> SystemNxinitActionManagerEventMax { get; private set; } = null!;
    public Config<bool> SystemNxinitFinalinit { get; private set; } = null!;
    public Config<int> SystemNxinitServiceArgsMax { get; private set; } = null!;
    public Config<int> SystemNxinitServiceRestartPeriod { get; private set; } = null!;
    public Config<bool> SystemNxinitErr { get; private set; } = null!;
    public Config<bool> SystemNxinitWarn { get; private set; } = null!;
    public Config<bool> SystemNxinitInfo { get; private set; } = null!;
    public Config<bool> SystemNxinitDebug { get; private set; } = null!;

    internal NxinitMenu()
    {
        if (Symbols.Experimental.Value)
        {
            if (Symbols.LibcExecfuncs.Value)
            {
                if (Symbols.SchedChildStatus.Value)
                {
                    SystemNxinit = this.Config<Tristate>("SYSTEM_NXINIT")
                        .Prompt("NuttX Init")
                        .Default(static () => false)
                        .Help("Enable NxInit(NuttX Init) component for system initialization.\nThe script of NxInit(init.rc) is compatible with the Android Init Language syntax.");
                }
            }
        }

        if (Symbols.SystemNxinit.Raw)
        {
            this.Comment("NXInit Basic");

            SystemNxinitPriority = this.Config<int>("SYSTEM_NXINIT_PRIORITY")
                .Prompt("Thread priority")
                .Default(100);

            SystemNxinitStacksize = this.Config<int>("SYSTEM_NXINIT_STACKSIZE")
                .Prompt("Stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            SystemNxinitProgname = this.Config<string>("SYSTEM_NXINIT_PROGNAME")
                .Prompt("Program name")
                .Default("init");

            this.Comment("NXInit Run Control(RC)");

            SystemNxinitRcFilePath = this.Config<string>("SYSTEM_NXINIT_RC_FILE_PATH")
                .Prompt("Path to RC file")
                .Default("/etc/init.d/init.rc")
                .Help("Path to the init.rc file to use for NXInit's boot logic.");

            SystemNxinitRcLineMax = this.Config<int>("SYSTEM_NXINIT_RC_LINE_MAX")
                .Prompt("Max line length of RC file")
                .Default(128)
                .Help("Maximum line length of RC file.\nMore details: https://android.googlesource.com/platform/system/core/+/master/init/README.md");

            this.Comment("NXInit Action");

            SystemNxinitActionCmdArgsMax = this.Config<int>("SYSTEM_NXINIT_ACTION_CMD_ARGS_MAX")
                .Prompt("Max number of command arguments")
                .Default(8)
                .Help("Maximum number of command arguments.\nForm:\n```\non <trigger>\n   <command>\n   <command>\n   <command>\n   ...\n```");

            if (Symbols.SystemNxinitWarn.Value)
            {
                SystemNxinitActionWarnSlow = this.Config<int>("SYSTEM_NXINIT_ACTION_WARN_SLOW")
                    .Prompt("Slow command warning timeout")
                    .Default(50)
                    .Help("Warning if command took more than `SYSTEM_NXINIT_ACTION_WARN_SLOW` ms.");
            }

            SystemNxinitActionManagerEventMax = this.Config<int>("SYSTEM_NXINIT_ACTION_MANAGER_EVENT_MAX")
                .Prompt("Max number of action manager events")
                .Default(32)
                .Help("Maximum number of action manager events.\n```\nstruct action_manager_s\n{\n  ...\n  FAR char *events[CONFIG_SYSTEM_NXINIT_ACTION_MANAGER_EVENT_MAX];\n  ...\n};\n```");

            SystemNxinitFinalinit = this.Config<bool>("SYSTEM_NXINIT_FINALINIT")
                .Prompt("Enable NXInit final event")
                .Default(false)
                .Help("Enable support to run the \"final\" event. Currently only \"boot\",\nand \"init\" event are enabled by default, where \"netinit\" and\n\"final\" are optional.");

            this.Comment("NXInit Service");

            SystemNxinitServiceArgsMax = this.Config<int>("SYSTEM_NXINIT_SERVICE_ARGS_MAX")
                .Prompt("Max number of service arguments")
                .Default(8)
                .Range(static () => RuleValue.From("3"), static () => RuleValue.From("64"))
                .Help("Maximum number of service arguments,\nincluding \"name\", \"pathname\" and key word \"service\"(at least 3). Form:\n```\nservice <name> <pathname> [ <argument> ]*\n   <option>\n   <option>\n   ...\n```");

            SystemNxinitServiceRestartPeriod = this.Config<int>("SYSTEM_NXINIT_SERVICE_RESTART_PERIOD")
                .Prompt("Service restart period in ms")
                .Default(5000);

            this.Comment("NXInit Log level");

            SystemNxinitErr = this.Config<bool>("SYSTEM_NXINIT_ERR")
                .Prompt("Enable error log")
                .Default(static () => !Symbols.DefaultSmall.Value);

            if (SystemNxinitErr.Value)
            {
                SystemNxinitWarn = this.Config<bool>("SYSTEM_NXINIT_WARN")
                    .Prompt("Enable warning log");
            }

            if (SystemNxinitWarn.Value)
            {
                SystemNxinitInfo = this.Config<bool>("SYSTEM_NXINIT_INFO")
                    .Prompt("Enable info log");
            }

            if (SystemNxinitInfo.Value)
            {
                SystemNxinitDebug = this.Config<bool>("SYSTEM_NXINIT_DEBUG")
                    .Prompt("Enable debug log");
            }
        }
    }
}
