using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Interpreters.Bas;

internal sealed class BasMenu : Menu
{
    public Config<Tristate> InterpretersBas { get; private set; } = null!;
    public Config<string> InterpretersBasVersion { get; private set; } = null!;
    public Config<int> InterpretersBasPriority { get; private set; } = null!;
    public Config<int> InterpretersBasStacksize { get; private set; } = null!;
    public Config<bool> InterpretersBasVt100 { get; private set; } = null!;
    public Config<bool> InterpretersBasUseLr0 { get; private set; } = null!;
    public Config<bool> InterpretersBasUseSelect { get; private set; } = null!;
    public Config<bool> InterpretersBasHaveFtruncate { get; private set; } = null!;
    public Config<bool> ExamplesBasShell { get; private set; } = null!;
    public Config<bool> ExamplesBasEditor { get; private set; } = null!;

    internal BasMenu()
    {
        InterpretersBas = this.Config<Tristate>("INTERPRETERS_BAS")
            .Prompt("Basic Interpreter support")
            .Default(static () => false)
            .Help("This is a Basic interpreter written by Michael Haardt\n\nNOTE: This interpreter requires a usable math.h header file.  By\ndefault, the math library (and hence, math.h) are not provided by\nNuttX.  Therefore, when the Basic code includes math.h it will\neither fail to find the math.h header file or, worse, will take an\nincompatible version of math.h from your toolchain.  The toolchain's\nversion of math.h will be incompatible because it will have been\nimplemented to work with a different version of the C library.\n\nNormally, developers will use an optimized math library for their\nprocessor architecture and do the following:\n\n- Save a customized copy of math.h from your tool chain in\n  nuttx/arch/<arch>/include\n- Set CONFIG_ARCH_MATH_H=y in your .config file to select this\n  architecture-specific math.h header file.\n\nAn option is to use the built-in, generic, unoptimized NuttX math\nlibrary that is selected by simply by:\n\n- Set CONFIG_LIBM=y in your .config file");
        if (Symbols.InterpretersBas.Raw)
        {
            Symbols.LibcFloatingpoint.Value = true;
        }

        if (Symbols.InterpretersBas.Raw)
        {
            InterpretersBasVersion = this.Config<string>("INTERPRETERS_BAS_VERSION")
                .Prompt("Version number")
                .Default("2.4");

            InterpretersBasPriority = this.Config<int>("INTERPRETERS_BAS_PRIORITY")
                .Prompt("Basic interpreter priority")
                .Default(100)
                .Help("Task priority of the Basic interpreter main task");

            InterpretersBasStacksize = this.Config<int>("INTERPRETERS_BAS_STACKSIZE")
                .Prompt("Basic interpreter stack size")
                .Default(4096)
                .Help("Size of the stack allocated for the Basic interpreter main task");

            InterpretersBasVt100 = this.Config<bool>("INTERPRETERS_BAS_VT100")
                .Prompt("VT100 terminal support")
                .Default(true);

            InterpretersBasUseLr0 = this.Config<bool>("INTERPRETERS_BAS_USE_LR0")
                .Prompt("LR0 parser")
                .Default(false)
                .Help("Select if you want LR0 parser.");

            InterpretersBasUseSelect = this.Config<bool>("INTERPRETERS_BAS_USE_SELECT")
                .Prompt("Use select()")
                .Default(false);

            InterpretersBasHaveFtruncate = this.Config<bool>("INTERPRETERS_BAS_HAVE_FTRUNCATE")
                .Default(false)
                .Help("NuttX does not currently support the ftruncate interface");

            if (Symbols.ArchHaveFork.Value && Symbols.Experimental.Value)
            {
                ExamplesBasShell = this.Config<bool>("EXAMPLES_BAS_SHELL")
                    .Prompt("Shell support")
                    .Default(false)
                    .Help("Support execution of shell commands from BASIC.");
                if (Symbols.ExamplesBasShell.Value)
                {
                    Symbols.LibcExecfuncs.Value = true;
                    Symbols.SchedWaitpid.Value = true;
                }
            }

            if (ExamplesBasShell.Value)
            {
                ExamplesBasEditor = this.Config<bool>("EXAMPLES_BAS_EDITOR")
                    .Prompt("Editor support")
                    .Default(false)
                    .Help("Support execution of an editor from BASIC.");
            }
        }
    }
}
