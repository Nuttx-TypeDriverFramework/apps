using CSConfig.Runtime;

namespace Nuttx.ConfigDescriptions.Apps.Testing.TypedAdcTest;

internal sealed class TypedAdcTestMenu : Menu
{
    public Config<bool> TestingTypedAdcTest { get; private set; } = null!;
    public Config<string> TestingTypedAdcTestProgname { get; private set; } = null!;
    public Config<int> TestingTypedAdcTestPriority { get; private set; } = null!;
    public Config<int> TestingTypedAdcTestStacksize { get; private set; } = null!;

    internal TypedAdcTestMenu()
    {
        if (Symbols.TypedDriverFramework.Value)
        {
            TestingTypedAdcTest = this.Config<bool>("TESTING_TYPED_ADC_TEST")
                .Prompt("Typed ADC and ADC stream verification test")
                .Default(false)
                .Help("Build the NSH command-line verification utility for OS_FAMILY_ADC and OS_FAMILY_ADC_STREAM:\nalias/info inspection, internal VREFINT/TempSensor/VBAT diagnostics, single/group read, and continuous DMA stream capture.");

            if (TestingTypedAdcTest.Value)
            {
                TestingTypedAdcTestProgname = this.Config<string>("TESTING_TYPED_ADC_TEST_PROGNAME")
                    .Prompt("Program name")
                    .Default("typed_adc_test");

                TestingTypedAdcTestPriority = this.Config<int>("TESTING_TYPED_ADC_TEST_PRIORITY")
                    .Prompt("Typed ADC test task priority")
                    .Default(100);

                TestingTypedAdcTestStacksize = this.Config<int>("TESTING_TYPED_ADC_TEST_STACKSIZE")
                    .Prompt("Typed ADC test stack size")
                    .Default(4096);
            }
        }
    }
}
