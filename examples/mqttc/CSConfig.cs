using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Mqttc;

internal sealed class MqttcMenu : Menu
{
    public Config<Tristate> ExamplesMqttc { get; private set; } = null!;
    public Config<string> ExamplesMqttcProgname { get; private set; } = null!;
    public Config<int> ExamplesMqttcStacksize { get; private set; } = null!;
    public Config<int> ExamplesMqttcTxsize { get; private set; } = null!;
    public Config<int> ExamplesMqttcRxsize { get; private set; } = null!;
    public Config<bool> ExamplesMqttcAllowUnverifiedTls { get; private set; } = null!;

    internal MqttcMenu()
    {
        if (Symbols.NetutilsMqttc.Raw)
        {
            ExamplesMqttc = this.Config<Tristate>("EXAMPLES_MQTTC")
                .Prompt("Enable MQTT-C Example")
                .Default(static () => false)
                .Help("Enable a simple MQTT-C publisher example");
        }

        if (Symbols.ExamplesMqttc.Raw)
        {
            ExamplesMqttcProgname = this.Config<string>("EXAMPLES_MQTTC_PROGNAME")
                .Prompt("Program name")
                .Default("mqttc_pub");

            ExamplesMqttcStacksize = this.Config<int>("EXAMPLES_MQTTC_STACKSIZE")
                .Prompt("Task's stack size")
                .Default(8192);

            ExamplesMqttcTxsize = this.Config<int>("EXAMPLES_MQTTC_TXSIZE")
                .Prompt("TX Buffer size")
                .Default(256);

            ExamplesMqttcRxsize = this.Config<int>("EXAMPLES_MQTTC_RXSIZE")
                .Prompt("RX Buffer size")
                .Default(256);

            ExamplesMqttcAllowUnverifiedTls = this.Config<bool>("EXAMPLES_MQTTC_ALLOW_UNVERIFIED_TLS")
                .Prompt("Allow unverified TLS")
                .Default(false)
                .Help("Do not fail TLS connection if certificate verification fails. Usually\nthis is useful during development when connection to server with\nself-signed certificates");
        }
    }
}
