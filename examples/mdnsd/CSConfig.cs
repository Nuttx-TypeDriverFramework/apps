using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Mdnsd;

internal sealed class MdnsdMenu : Menu
{
    public Config<Tristate> ExamplesMdnsd { get; private set; } = null!;
    public Config<string> ExamplesMdnsService { get; private set; } = null!;
    public Config<string> ExamplesMdnsServicePort { get; private set; } = null!;

    internal MdnsdMenu()
    {
        if (Symbols.NetutilsMdnsDaemon.Raw)
        {
            ExamplesMdnsd = this.Config<Tristate>("EXAMPLES_MDNSD")
                .Prompt("MDNS daemon example")
                .Default(static () => false)
                .Help("Enable the MDNS daemon example");
        }

        if (Symbols.ExamplesMdnsd.Raw)
        {
            ExamplesMdnsService = this.Config<string>("EXAMPLES_MDNS_SERVICE")
                .Prompt("Name of the mdns service")
                .Default("_nuttx._tcp.local")
                .Help("This is the name of the service to be advertised by this example.\nThe format is _service.protocol.domain where\n        - \"service\" identifies the type of service being advertised such as\n          _http, or _printer\n        - \"protocol\" as used by the service (e.g. _udp or _tcp)\n        - \"domain\" which for mDNS is most likely _local");

            ExamplesMdnsServicePort = this.Config<string>("EXAMPLES_MDNS_SERVICE_PORT")
                .Prompt("The port that the advertised service uses")
                .Default("32000")
                .Help("The port the advertised service uses. The default is randomly chosen.");
        }
    }
}
