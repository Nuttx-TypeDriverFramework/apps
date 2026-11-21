using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.System.Ptpd;

internal sealed class PtpdMenu : Menu
{
    public Config<Tristate> SystemPtpd { get; private set; } = null!;
    public Config<int> SystemPtpdPriority { get; private set; } = null!;
    public Config<int> SystemPtpdStacksize { get; private set; } = null!;

    internal PtpdMenu()
    {
        SystemPtpd = this.Config<Tristate>("SYSTEM_PTPD")
            .Prompt("PTP daemon commands")
            .Default(static () => false)
            .Help("Enable 'ptpd' command to start the PTP daemon");
        if (Symbols.SystemPtpd.Raw)
        {
            Symbols.NetutilsPtpd.Value = true;
        }

        if (Symbols.SystemPtpd.Raw)
        {
            SystemPtpdPriority = this.Config<int>("SYSTEM_PTPD_PRIORITY")
                .Prompt("PTPD utility command task priority")
                .Default(100);

            SystemPtpdStacksize = this.Config<int>("SYSTEM_PTPD_STACKSIZE")
                .Prompt("PTPD utility command stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
