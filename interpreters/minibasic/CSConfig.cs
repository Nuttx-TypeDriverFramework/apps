using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Interpreters.Minibasic;

internal sealed class MinibasicMenu : Menu
{
    public Config<Tristate> InterpretersMinibasic { get; private set; } = null!;
    public Config<int> InterpretersMinibasicPriority { get; private set; } = null!;
    public Config<int> InterpretersMinibasicStacksize { get; private set; } = null!;
    public Config<int> InterpretersMinibasicIobufsize { get; private set; } = null!;
    public Config<bool> InterpretersMinibasicTestscript { get; private set; } = null!;

    internal MinibasicMenu()
    {
        InterpretersMinibasic = this.Config<Tristate>("INTERPRETERS_MINIBASIC")
            .Prompt("Mini Basic Interpreter support")
            .Default(static () => false)
            .Help("This is a Basic interpreter written by Malcolm McLean\n\nNOTE: This interpreter requires a usable math.h header file.  By\ndefault, the math library (and hence, math.h) are not provided by\nNuttX.  Therefore, when the Basic code includes math.h it will\neither fail to find the math.h header file or, worse, will take an\nincompatible version of math.h from your toolchain.  The toolchain's\nversion of math.h will be incompatible because it will have been\nimplemented to work with a different version of the C library.\n\nNormally, developers will use an optimized math library for their\nprocessor architecture and do the following:\n\n- Save a customized copy of math.h from your tool chain in\n  nuttx/arch/<arch>/include\n- Set CONFIG_ARCH_MATH_H=y in your .config file to select this\n  architecture-specific math.h header file.\n\nAn option is to use the built-in, generic, unoptimized NuttX math\nlibrary that is selected by simply by:\n\n- Set CONFIG_LIBM=y in your .config file");
        if (Symbols.InterpretersMinibasic.Raw)
        {
            Symbols.LibcFloatingpoint.Value = true;
        }

        if (Symbols.InterpretersMinibasic.Raw)
        {
            InterpretersMinibasicPriority = this.Config<int>("INTERPRETERS_MINIBASIC_PRIORITY")
                .Prompt("Basic interpreter priority")
                .Default(100)
                .Help("Task priority of the Basic interpreter main task");

            InterpretersMinibasicStacksize = this.Config<int>("INTERPRETERS_MINIBASIC_STACKSIZE")
                .Prompt("Basic interpreter stack size")
                .Default(4096)
                .Help("Size of the stack allocated for the Basic interpreter main task");

            InterpretersMinibasicIobufsize = this.Config<int>("INTERPRETERS_MINIBASIC_IOBUFSIZE")
                .Prompt("I/O buffer size")
                .Default(1024)
                .Help("Size of the statically allocated I/O buffer.");

            InterpretersMinibasicTestscript = this.Config<bool>("INTERPRETERS_MINIBASIC_TESTSCRIPT")
                .Prompt("Test script")
                .Default(false)
                .Help("By default, the path to a basic program must provided on the command\nline.  It this option is selected, then a built-in, canned script is\nenabled and will be used if no path is provided on the command line.\nThis canned script can be used for testing purposes.");
        }
    }
}
