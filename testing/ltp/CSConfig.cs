using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Ltp;

internal sealed class LtpMenu : Menu
{
    public Config<Tristate> TestingLtp { get; private set; } = null!;
    public Config<int> TestingLtpStacksize { get; private set; } = null!;

    internal LtpMenu()
    {
        TestingLtp = this.Config<Tristate>("TESTING_LTP")
            .Prompt("Linux Test Project")
            .Default(static () => false)
            .Help("Enable support for the Linux Test Project(LTP) framework");

        if (Symbols.TestingLtp.Raw)
        {
            TestingLtpStacksize = this.Config<int>("TESTING_LTP_STACKSIZE")
                .Prompt("Linux Test Project stack size")
                .Default(8192);
        }
    }
}
