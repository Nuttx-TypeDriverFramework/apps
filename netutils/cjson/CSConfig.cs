using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Netutils.Cjson;

internal sealed class CjsonMenu : Menu
{
    public Config<bool> NetutilsCjson { get; private set; } = null!;
    public Config<string> NetutilsCjsonUrl { get; private set; } = null!;
    public Config<string> NetutilsCjsonVersion { get; private set; } = null!;
    public Config<bool> NetutilsCjsonTest { get; private set; } = null!;
    public Config<string> CjsonUnityTestDir { get; private set; } = null!;
    public Config<int> CjsonTestPriority { get; private set; } = null!;
    public Config<int> CjsonTestStacksize { get; private set; } = null!;
    public Config<int> CjsonNestingLimit { get; private set; } = null!;

    internal CjsonMenu()
    {
        NetutilsCjson = this.Config<bool>("NETUTILS_CJSON")
            .Prompt("cJSON library (current version)")
            .Default(false)
            .Help("Enables the cJSON library.");
        if (Symbols.NetutilsCjson.Value)
        {
            Symbols.LibcFloatingpoint.Value = true;
        }

        if (NetutilsCjson.Value)
        {
            NetutilsCjsonUrl = this.Config<string>("NETUTILS_CJSON_URL")
                .Prompt("URL where cJSON library can be downloaded")
                .Default("https://github.com/DaveGamble/cJSON/archive/refs/tags");

            NetutilsCjsonVersion = this.Config<string>("NETUTILS_CJSON_VERSION")
                .Prompt("Version number")
                .Default("1.7.12");

            NetutilsCjsonTest = this.Config<bool>("NETUTILS_CJSON_TEST")
                .Prompt("Enable cJSON test")
                .Default(false);

            if (NetutilsCjsonTest.Value)
            {
                CjsonUnityTestDir = this.Config<string>("CJSON_UNITY_TEST_DIR")
                    .Prompt("cJSON test directory")
                    .Default("/data");

                CjsonTestPriority = this.Config<int>("CJSON_TEST_PRIORITY")
                    .Prompt("task priority")
                    .Default(100);

                CjsonTestStacksize = this.Config<int>("CJSON_TEST_STACKSIZE")
                    .Prompt("stack size")
                    .Default(102400);

                CjsonNestingLimit = this.Config<int>("CJSON_NESTING_LIMIT")
                    .Prompt("NESTING_LIMIT")
                    .Default(100);
            }
        }
    }
}
