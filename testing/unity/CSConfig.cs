using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Unity;

internal sealed class UnityMenu : Menu
{
    public Config<bool> TestingUnity { get; private set; } = null!;
    public Config<string> TestingUnityUrl { get; private set; } = null!;
    public Config<string> TestingUnityVersion { get; private set; } = null!;
    public Config<bool> TestingUnityExcludeSetjmp { get; private set; } = null!;
    public Config<bool> TestingUnityOutputColor { get; private set; } = null!;
    public Config<bool> TestingUnityPrintFormatted { get; private set; } = null!;

    internal UnityMenu()
    {
        TestingUnity = this.Config<bool>("TESTING_UNITY")
            .Prompt("Unity testing support")
            .Default(false)
            .Help("Enable support for the Unity testing framework");

        if (TestingUnity.Value)
        {
            TestingUnityUrl = this.Config<string>("TESTING_UNITY_URL")
                .Prompt("URL where Unity can be downloaded")
                .Default("https://github.com/ThrowTheSwitch/Unity/archive");

            TestingUnityVersion = this.Config<string>("TESTING_UNITY_VERSION")
                .Prompt("Version number")
                .Default("2.5.2");

            TestingUnityExcludeSetjmp = this.Config<bool>("TESTING_UNITY_EXCLUDE_SETJMP")
                .Prompt("Exclude SETJMP")
                .Default(true)
                .Help("Select this if your toolchain does not support setjmp");

            TestingUnityOutputColor = this.Config<bool>("TESTING_UNITY_OUTPUT_COLOR")
                .Prompt("Output color")
                .Default(false)
                .Help("Select this if you want to add some colors to your tests");

            TestingUnityPrintFormatted = this.Config<bool>("TESTING_UNITY_PRINT_FORMATTED")
                .Prompt("Unity printf")
                .Default(true)
                .Help("Select this if you you want to use the Unity TEST_PRINTF macro.");
        }
    }
}
