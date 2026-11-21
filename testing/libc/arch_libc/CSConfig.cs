using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Libc.ArchLibc;

internal sealed class ArchLibcMenu : Menu
{
    public Config<Tristate> TestingArchLibc { get; private set; } = null!;
    public Config<bool> TestingArchLibcStrcpy { get; private set; } = null!;
    public Config<string> TestingArchLibcProgname { get; private set; } = null!;
    public Config<int> TestingArchLibcPriority { get; private set; } = null!;
    public Config<int> TestingArchLibcStacksize { get; private set; } = null!;
    public Config<bool> TestingArchLibcVerbose { get; private set; } = null!;

    internal ArchLibcMenu()
    {
        if (Symbols.ArchToolchainGnu.Value)
        {
            TestingArchLibc = this.Config<Tristate>("TESTING_ARCH_LIBC")
                .Prompt("arch-specific libc function test")
                .Default(static () => false)
                .Help("Enable the arch libc test");
        }

        if (Symbols.TestingArchLibc.Raw)
        {
            TestingArchLibcStrcpy = this.Config<bool>("TESTING_ARCH_LIBC_STRCPY")
                .Prompt("test strcpy")
                .Default(true);

            TestingArchLibcProgname = this.Config<string>("TESTING_ARCH_LIBC_PROGNAME")
                .Prompt("Program name")
                .Default("arch_libctest")
                .Help("This is the name of the program that will be used when the NSH ELF\nprogram is installed.");

            TestingArchLibcPriority = this.Config<int>("TESTING_ARCH_LIBC_PRIORITY")
                .Prompt("arch libc test priority")
                .Default(100);

            TestingArchLibcStacksize = this.Config<int>("TESTING_ARCH_LIBC_STACKSIZE")
                .Prompt("arch libc test stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            TestingArchLibcVerbose = this.Config<bool>("TESTING_ARCH_LIBC_VERBOSE")
                .Prompt("Verbose output")
                .Default(false);
        }
    }
}
