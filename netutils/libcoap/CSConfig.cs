using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Libcoap;

internal sealed class LibcoapMenu : Menu
{
    public Config<bool> NetutilsLibcoap { get; private set; } = null!;
    public Config<string> LibcoapVersion { get; private set; } = null!;
    public Config<Tristate> NetutilsLibcoapExample { get; private set; } = null!;
    public Config<int> NetutilsLibcoapExamplePriority { get; private set; } = null!;
    public Config<int> NetutilsLibcoapExampleStacksize { get; private set; } = null!;

    internal LibcoapMenu()
    {
        NetutilsLibcoap = this.Config<bool>("NETUTILS_LIBCOAP")
            .Prompt("LIBCOAP")
            .Default(false)
            .Help("libcoap is a C implementation of a lightweight application-protocol\nfor devices that are constrained their resources such as computing\npower, RF range, memory, bandwidth, or network packet sizes. This\nprotocol, CoAP, is standardized by the IETF as RFC 7252.");

        if (NetutilsLibcoap.Value)
        {
            LibcoapVersion = this.Config<string>("LIBCOAP_VERSION")
                .Prompt("libcoap version")
                .Default("4.3.4");

            NetutilsLibcoapExample = this.Config<Tristate>("NETUTILS_LIBCOAP_EXAMPLE")
                .Prompt("Example coap-server and coap-client")
                .Default(static () => false);

            if (Symbols.NetutilsLibcoapExample.Raw)
            {
                NetutilsLibcoapExamplePriority = this.Config<int>("NETUTILS_LIBCOAP_EXAMPLE_PRIORITY")
                    .Prompt("libcoap example priority")
                    .Default(100);

                NetutilsLibcoapExampleStacksize = this.Config<int>("NETUTILS_LIBCOAP_EXAMPLE_STACKSIZE")
                    .Prompt("libcoap example stacksize")
                    .Default(2048);
            }
        }
    }
}
