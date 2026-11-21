using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Wireless.Gs2200m;

internal sealed class Gs2200mMenu : Menu
{
    public Config<Tristate> WirelessGs2200m { get; private set; } = null!;
    public Config<string> WirelessGs2200mProgname { get; private set; } = null!;
    public Config<int> WirelessGs2200mPriority { get; private set; } = null!;
    public Config<int> WirelessGs2200mStacksize { get; private set; } = null!;

    internal Gs2200mMenu()
    {
        if (Symbols.NetUsrsock.Value && Symbols.WlGs2200m.Value)
        {
            WirelessGs2200m = this.Config<Tristate>("WIRELESS_GS2200M")
                .Prompt("Telit GS2200M usrsock daemon")
                .Default(static () => false)
                .Help("Enable support for the gs2200m usrsock daemon");
            if (Symbols.WirelessGs2200m.Raw)
            {
                Symbols.NetUsrsockTcp.Value = true;
                Symbols.Pipes.Value = true;
            }
        }

        if (Symbols.WirelessGs2200m.Raw)
        {
            WirelessGs2200mProgname = this.Config<string>("WIRELESS_GS2200M_PROGNAME")
                .Prompt("gs2200m program name")
                .Default("gs2200m");

            WirelessGs2200mPriority = this.Config<int>("WIRELESS_GS2200M_PRIORITY")
                .Prompt("gs2200m task priority")
                .Default(50);

            WirelessGs2200mStacksize = this.Config<int>("WIRELESS_GS2200M_STACKSIZE")
                .Prompt("gs2200m stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);
        }
    }
}
