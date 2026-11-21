using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Mqttc;

internal sealed class MqttcMenu : Menu
{
    public Config<Tristate> NetutilsMqttc { get; private set; } = null!;
    public Config<Tristate> NetutilsMqttcExample { get; private set; } = null!;
    public Config<Tristate> NetutilsMqttcTest { get; private set; } = null!;
    public Config<int> NetutilsMqttcExampleStacksize { get; private set; } = null!;
    public Config<int> NetutilsMqttcTestStacksize { get; private set; } = null!;
    public Config<bool> NetutilsMqttcWithMbedtls { get; private set; } = null!;
    public Config<string> NetutilsMqttcVersion { get; private set; } = null!;

    internal MqttcMenu()
    {
        NetutilsMqttc = this.Config<Tristate>("NETUTILS_MQTTC")
            .Prompt("Enable MQTT-C")
            .Default(static () => false)
            .Help("Enable MQTT-C");

        if (Symbols.NetutilsMqttc.Raw)
        {
            NetutilsMqttcExample = this.Config<Tristate>("NETUTILS_MQTTC_EXAMPLE")
                .Prompt("Enable MQTT-C example")
                .Default(static () => false)
                .Help("Enable MQTT-C example");

            if (!Symbols.NetutilsMqttcWithMbedtls.Value)
            {
                NetutilsMqttcTest = this.Config<Tristate>("NETUTILS_MQTTC_TEST")
                    .Prompt("Enable MQTT-C test")
                    .Default(static () => false);
            }

            if (Symbols.NetutilsMqttcExample.Raw)
            {
                NetutilsMqttcExampleStacksize = this.Config<int>("NETUTILS_MQTTC_EXAMPLE_STACKSIZE")
                    .Prompt("Task's stack size")
                    .Default(8192);
            }

            if (Symbols.NetutilsMqttcTest.Raw)
            {
                NetutilsMqttcTestStacksize = this.Config<int>("NETUTILS_MQTTC_TEST_STACKSIZE")
                    .Prompt("Task's stack size")
                    .Default(8192);
            }

            if (Symbols.CryptoMbedtls.Value)
            {
                NetutilsMqttcWithMbedtls = this.Config<bool>("NETUTILS_MQTTC_WITH_MBEDTLS")
                    .Prompt("Enable MQTT-C with mbedtls")
                    .Default(false);
                if (Symbols.NetutilsMqttcWithMbedtls.Value)
                {
                    Symbols.DevUrandom.Value = true;
                }
            }

            NetutilsMqttcVersion = this.Config<string>("NETUTILS_MQTTC_VERSION")
                .Prompt("MQTT-C Version")
                .Default("1.1.5");
        }
    }
}
