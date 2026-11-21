using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Jsoncpp;

internal sealed class JsoncppMenu : Menu
{
    public Config<bool> NetutilsJsoncpp { get; private set; } = null!;
    public Config<string> JsoncppVersion { get; private set; } = null!;

    internal JsoncppMenu()
    {
        NetutilsJsoncpp = this.Config<bool>("NETUTILS_JSONCPP")
            .Prompt("JSONCPP")
            .Default(false)
            .Help("JsonCpp is a C++ library that allows manipulating JSON values,\nincluding serialization and deserialization to and from strings.\nIt can also preserve existing comment in unserialization/\nserialization steps, making it a convenient format to store user\ninput files.");

        if (NetutilsJsoncpp.Value)
        {
            JsoncppVersion = this.Config<string>("JSONCPP_VERSION")
                .Prompt("Jsoncpp Version")
                .Default("1.9.5");
        }
    }
}
