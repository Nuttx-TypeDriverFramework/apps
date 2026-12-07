using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedDacTest;

internal sealed class TypedDacTestMenu : Menu
{
    public Config<bool> TestingTypedDacTest { get; private set; } = null!;
    public Config<string> TestingTypedDacTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedDacTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedDacTestStacksize { get; private set; } = null!;

    internal TypedDacTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedDacTest = this.Config<bool>("TESTING_TYPED_DAC_TEST")
                .Prompt("Typed DAC & DMA waveform streaming verification test")
                .Default(false)
                .Help("Build the NSH command-line verification utility (dac_test) for\nOS_FAMILY_DAC: inspect capabilities and live DOR readback, test\nsingle/dual writes, ramp sweep, TIM+DMA circular/one-shot sine\nstreaming, self-calibration, DTCM reachability rejection, and\nlatency benchmarks.");

            if (TestingTypedDacTest.Value)
            {
                TestingTypedDacTestProgname = this.Config<string>("TESTING_TYPED_DAC_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("dac_test");

                TestingTypedDacTestPriority = this.Config<int>("TESTING_TYPED_DAC_TEST_PRIORITY")
                    .Prompt("Typed dac test task priority")
                    .Default(100);

                TestingTypedDacTestStacksize = this.Config<int>("TESTING_TYPED_DAC_TEST_STACKSIZE")
                    .Prompt("Typed dac test stack size")
                    .Default(4096);
            }
        }
    }
}
