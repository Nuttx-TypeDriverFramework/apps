using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.Nettest;

internal sealed class NettestMenu : Menu
{
    public Config<Tristate> TestingNetTest { get; private set; } = null!;
    public Config<int> TestingNetTestPriority { get; private set; } = null!;
    public Config<int> TestingNetTestStacksize { get; private set; } = null!;
    public Config<bool> TestingNetTcp { get; private set; } = null!;
    public Config<int> TestingNetTcpPort { get; private set; } = null!;
    public Config<bool> TestingNetOthers { get; private set; } = null!;

    internal NettestMenu()
    {
        if (Symbols.TestingCmocka.Value)
        {
            if (Symbols.Net.Value)
            {
                TestingNetTest = this.Config<Tristate>("TESTING_NET_TEST")
                    .Prompt("vela cmocka net test")
                    .Default(static () => false)
                    .Help("Enable the cmocka net test");
            }
        }

        if (Symbols.TestingNetTest.Raw)
        {
            TestingNetTestPriority = this.Config<int>("TESTING_NET_TEST_PRIORITY")
                .Prompt("Task priority")
                .Default(100);

            TestingNetTestStacksize = this.Config<int>("TESTING_NET_TEST_STACKSIZE")
                .Prompt("Stack size")
                .Default(static () => Symbols.DefaultTaskStacksize.Raw);

            if (Symbols.NetTcp.Value && Symbols.NetTcpbacklog.Value)
            {
                if (Symbols.NetIpv4.Value || Symbols.NetIpv6.Value)
                {
                    TestingNetTcp = this.Config<bool>("TESTING_NET_TCP")
                        .Prompt("Enable cmocka net tcp test")
                        .Default(true);
                }
            }

            if (TestingNetTcp.Value)
            {
                TestingNetTcpPort = this.Config<int>("TESTING_NET_TCP_PORT")
                    .Prompt("TCP port of test server")
                    .Default(5471);
            }

            TestingNetOthers = this.Config<bool>("TESTING_NET_OTHERS")
                .Prompt("Enable cmocka net other test")
                .Default(true);
        }
    }
}
