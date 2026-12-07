using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedRngTest;

internal sealed class TypedRngTestMenu : Menu
{
    public Config<bool> TestingTypedRngTest { get; private set; } = null!;
    public Config<string> TestingTypedRngTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedRngTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedRngTestStacksize { get; private set; } = null!;

    internal TypedRngTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedRngTest = this.Config<bool>("TESTING_TYPED_RNG_TEST")
                .Prompt("Typed hardware TRNG verification test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for OS_FAMILY_RNG\n(e.g. STM32H7 TRNG): inspect capabilities and kernel clock, verify\nodd/unaligned fill and read_u32/u64 extraction, run NIST Monobit /\n256-bucket chi-square / Shannon entropy / RCT health tests, and\nbenchmark throughput with dual-pthread concurrency and clock parking.");

            if (TestingTypedRngTest.Value)
            {
                TestingTypedRngTestProgname = this.Config<string>("TESTING_TYPED_RNG_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("rng_test");

                TestingTypedRngTestPriority = this.Config<int>("TESTING_TYPED_RNG_TEST_PRIORITY")
                    .Prompt("Typed rng test task priority")
                    .Default(100);

                TestingTypedRngTestStacksize = this.Config<int>("TESTING_TYPED_RNG_TEST_STACKSIZE")
                    .Prompt("Typed rng test stack size")
                    .Default(4096);
            }
        }
    }
}
