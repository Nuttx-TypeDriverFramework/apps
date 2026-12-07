using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedCrcTest;

internal sealed class TypedCrcTestMenu : Menu
{
    public Config<bool> TestingTypedCrcTest { get; private set; } = null!;
    public Config<string> TestingTypedCrcTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedCrcTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedCrcTestStacksize { get; private set; } = null!;

    internal TypedCrcTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedCrcTest = this.Config<bool>("TESTING_TYPED_CRC_TEST")
                .Prompt("Typed hardware CRC verification test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for OS_FAMILY_CRC\n(e.g. STM32H7 CRC): inspect engine capabilities and telemetry,\nverify all 8 standard presets plus CRC-16/A, test odd/unaligned\nchunked streaming and dual-pthread interleaved concurrency, and\nbenchmark hardware CRC-32/IEEE throughput vs software.");

            if (TestingTypedCrcTest.Value)
            {
                TestingTypedCrcTestProgname = this.Config<string>("TESTING_TYPED_CRC_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("crc_test");

                TestingTypedCrcTestPriority = this.Config<int>("TESTING_TYPED_CRC_TEST_PRIORITY")
                    .Prompt("Typed crc test task priority")
                    .Default(100);

                TestingTypedCrcTestStacksize = this.Config<int>("TESTING_TYPED_CRC_TEST_STACKSIZE")
                    .Prompt("Typed crc test stack size")
                    .Default(4096);
            }
        }
    }
}
