using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Interpreters.Python;

internal sealed class PythonMenu : Menu
{
    public Config<Tristate> InterpretersCpython { get; private set; } = null!;
    public Config<string> InterpretersCpythonVersion { get; private set; } = null!;
    public Config<int> InterpretersCpythonStacksize { get; private set; } = null!;
    public Config<int> InterpretersCpythonPriority { get; private set; } = null!;
    public Config<string> InterpretersCpythonProgname { get; private set; } = null!;
    public Config<bool> InterpretersCpythonEnablePip { get; private set; } = null!;
    public Config<bool> InterpretersCpythonInstallNuttxPackage { get; private set; } = null!;
    public Config<string> InterpretersCpythonPythonpath { get; private set; } = null!;

    internal PythonMenu()
    {
        if (Symbols.LibZlib.Raw)
        {
            if (!Symbols.LibcDlfcn.Value || Symbols.LibLibffi.Value)
            {
                if (Symbols.Experimental.Value)
                {
                    InterpretersCpython = this.Config<Tristate>("INTERPRETERS_CPYTHON")
                        .Prompt("CPython")
                        .Default(static () => false)
                        .Help("Enable the CPython port to NuttX. This is a port of the Python\ninterpreter to NuttX. Initially, it is tweaked to work with the\nRISC-V QEMU virtual board (`rv-virt`).");
                }
            }
        }

        if (Symbols.InterpretersCpython.Raw)
        {
            InterpretersCpythonVersion = this.Config<string>("INTERPRETERS_CPYTHON_VERSION")
                .Prompt("Python Version")
                .Default("3.13.0");

            InterpretersCpythonStacksize = this.Config<int>("INTERPRETERS_CPYTHON_STACKSIZE")
                .Prompt("CPython stack size")
                .Default(307200)
                .Help("This is the stack size allocated when the CPython task runs.");

            InterpretersCpythonPriority = this.Config<int>("INTERPRETERS_CPYTHON_PRIORITY")
                .Prompt("CPython task priority")
                .Default(100)
                .Help("This is the priority of the CPython task.");

            InterpretersCpythonProgname = this.Config<string>("INTERPRETERS_CPYTHON_PROGNAME")
                .Prompt("CPython name")
                .Default("python")
                .Help("This is the name of the program that will be used from the nsh.");

            InterpretersCpythonEnablePip = this.Config<bool>("INTERPRETERS_CPYTHON_ENABLE_PIP")
                .Prompt("Enable bundled pip")
                .Default(false)
                .Help("Enable bundling pip into the CPython module image. When enabled, the\nbuild downloads the pip wheel and pre-installs it through a\nsite-packages .pth entry that points to ensurepip's bundled wheel.\nDisable this to skip pip wheel download/integration entirely.");

            InterpretersCpythonInstallNuttxPackage = this.Config<bool>("INTERPRETERS_CPYTHON_INSTALL_NUTTX_PACKAGE")
                .Prompt("Install NuttX Python package")
                .Default(true)
                .Help("Installs the nuttx-periphery Python package into the CPython module image.\nThis allows importing the nuttx-periphery package into the CPython interpreter,\nwhich provides a Python interface to the NuttX's peripheral drivers.");

            InterpretersCpythonPythonpath = this.Config<string>("INTERPRETERS_CPYTHON_PYTHONPATH")
                .Prompt("CPython Python path")
                .Default("/tmp")
                .Help("This is the Python default search path for modules files. This is\nrequired to be a writable path.");
        }
    }
}
