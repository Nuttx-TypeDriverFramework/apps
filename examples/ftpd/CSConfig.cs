using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Ftpd;

internal sealed class FtpdMenu : Menu
{
    public Config<Tristate> ExamplesFtpd { get; private set; } = null!;
    public Config<int> ExamplesFtpdPort { get; private set; } = null!;
    public Config<int> ExamplesFtpdStacksize { get; private set; } = null!;

    internal FtpdMenu()
    {
        ExamplesFtpd = this.Config<Tristate>("EXAMPLES_FTPD")
            .Prompt("FTP server example")
            .Default(static () => false)
            .Help("Enable the FTP server example");

        if (Symbols.ExamplesFtpd.Raw)
        {
            ExamplesFtpdPort = this.Config<int>("EXAMPLES_FTPD_PORT")
                .Prompt("FTP Daemon Port")
                .Default(21);

            ExamplesFtpdStacksize = this.Config<int>("EXAMPLES_FTPD_STACKSIZE")
                .Prompt("FTP Daemon Stack Size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
