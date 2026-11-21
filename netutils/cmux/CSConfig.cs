using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Cmux;

internal sealed class CmuxMenu : Menu
{
    public Config<bool> NetutilsCmux { get; private set; } = null!;

    internal CmuxMenu()
    {
        NetutilsCmux = this.Config<bool>("NETUTILS_CMUX")
            .Prompt("Cmux tool")
            .Default(false)
            .Help("Enable the CMUX (GSM 07.10) multiplexing protocol utility.\nCMUX allows multiplexing multiple virtual serial connections\nover a single physical serial link, commonly used with GSM/LTE\nmodems to simultaneously handle AT commands, data connections,\nand other communication channels.");

        if (NetutilsCmux.Value)
        {
        }
    }
}
