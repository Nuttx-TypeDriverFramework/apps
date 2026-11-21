using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.PahoMqtt;

internal sealed class PahoMqttMenu : Menu
{
    public Config<bool> LibMqtt5 { get; private set; } = null!;
    public Config<Tristate> UtilsMqtt5 { get; private set; } = null!;
    public Config<int> UtilsMqtt5Priority { get; private set; } = null!;
    public Config<int> UtilsMqtt5Stacksize { get; private set; } = null!;

    internal PahoMqttMenu()
    {
        LibMqtt5 = this.Config<bool>("LIB_MQTT5")
            .Prompt("Enable mqtt5")
            .Default(false)
            .Help("A library for accessing mqtt5 client services through C libraries calls in a simple manner.");

        if (LibMqtt5.Value)
        {
            UtilsMqtt5 = this.Config<Tristate>("UTILS_MQTT5")
                .Prompt("Enable mqtt5 tool")
                .Help("Enable mqtt utility");
        }

        if (Symbols.UtilsMqtt5.Raw)
        {
            UtilsMqtt5Priority = this.Config<int>("UTILS_MQTT5_PRIORITY")
                .Prompt("mqtt utility priority")
                .Default(100);

            UtilsMqtt5Stacksize = this.Config<int>("UTILS_MQTT5_STACKSIZE")
                .Prompt("mqtt utility statcksize")
                .Default(16384);
        }
    }
}
