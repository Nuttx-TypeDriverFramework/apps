using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Libffi;

internal sealed class LibffiMenu : Menu
{
    public Config<bool> LibLibffi { get; private set; } = null!;
    public Config<string> LibLibffiVersion { get; private set; } = null!;

    internal LibffiMenu()
    {
        LibLibffi = this.Config<bool>("LIB_LIBFFI")
            .Prompt("libffi")
            .Default(false)
            .Help("Enable the libffi Foreign Function Interface library. libffi\nprovides a portable way to call C functions with arguments\ndetermined at runtime. It is required by CPython's _ctypes module.");

        if (LibLibffi.Value)
        {
            LibLibffiVersion = this.Config<string>("LIB_LIBFFI_VERSION")
                .Prompt("libffi commit hash")
                .Default("9760868682cc9a33008761f158d86481d56738aa")
                .Help("Git commit hash of the libffi repository to download and build.\nThe source is fetched from https://github.com/libffi/libffi at\nthe specified commit.");
        }
    }
}
