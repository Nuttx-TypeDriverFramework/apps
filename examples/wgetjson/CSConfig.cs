using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Examples.Wgetjson;

internal sealed class WgetjsonMenu : Menu
{
    public Config<Tristate> ExamplesWgetjson { get; private set; } = null!;
    public Config<int> ExamplesWgetjsonMaxsize { get; private set; } = null!;
    public Config<string> ExamplesWgetjsonUrl { get; private set; } = null!;
    public Config<string> ExamplesWgetpostUrl { get; private set; } = null!;

    internal WgetjsonMenu()
    {
        if (Symbols.NetutilsCjson.Value)
        {
            ExamplesWgetjson = this.Config<Tristate>("EXAMPLES_WGETJSON")
                .Prompt("wget JSON Example")
                .Default(static () => false)
                .Help("Enable the wget JSON example");
        }

        if (Symbols.ExamplesWgetjson.Raw)
        {
            ExamplesWgetjsonMaxsize = this.Config<int>("EXAMPLES_WGETJSON_MAXSIZE")
                .Prompt("Max. JSON Buffer Size")
                .Default(1024);

            ExamplesWgetjsonUrl = this.Config<string>("EXAMPLES_WGETJSON_URL")
                .Prompt("wget URL")
                .Default("http://10.0.0.1/wgetjson/json_cmd.php");

            ExamplesWgetpostUrl = this.Config<string>("EXAMPLES_WGETPOST_URL")
                .Prompt("wget_post URL")
                .Default("http://10.0.0.1/wgetjson/post_cmd.php");
        }
    }
}
